"""Build Jianghu2 Korean v1.3 from local originals. Python 3.10+, no network."""
import argparse
import bz2
import hashlib
import io
import json
import lzma
from pathlib import Path
import re
import struct
import sys
import tempfile
import zipfile
import zlib

HOME = Path(__file__).resolve().parent
DB = '下一站江湖Ⅱ_Data/StreamingAssets/DB'
DICT = 'BepInEx/Translation/ko/Text/JianghuKO.txt'
MENU = 'BepInEx/plugins/FanslationStudio.EnglishPatch.dll'
FILES = {
    '0511Koreanpatch.zip':'2a7ed16d70cdbe02af44b411b631d20fab48e44a687fe67b00c03b95455afd83',
    'db1.txt':'acca2a6d24b3079c63d28b77eabca1355151cd9aaf3d2284d94c42b00f2dd063',
    'db2.txt':'ce1edb86105f03fff47abaed2ad01993bbd4ad14ed01b3e8039c4fcdc0b915be'
}

def checked(file, expected):
    if not file.is_file():
        raise FileNotFoundError(f'파일을 찾을 수 없습니다. {file}')
    data = file.read_bytes()
    if hashlib.sha256(data).hexdigest() != expected:
        raise ValueError(f'{file.name} 원본이 다릅니다. 0511 원본 ZIP과 패치 전 Steam 1.1.51(95)의 DB가 필요합니다.')
    return data

def member(z, path):
    info = z.getinfo(path)
    if info.compress_type != 95:
        return z.read(info)
    # XZ in a ZIP local record, unsupported by some Windows extractors.
    z.fp.seek(info.header_offset + 26)
    name, extra = struct.unpack('<HH', z.fp.read(4))
    z.fp.seek(name + extra, 1)
    data = lzma.decompress(z.fp.read(info.compress_size))
    if len(data) != info.file_size or zlib.crc32(data) != info.CRC:
        raise ValueError('ZIP 멤버 오류 ' + path)
    return data

def patch(old, delta):
    """Apply a BSDIFF40 delta. Output hashes are checked against manifest.json."""
    def number(x):
        return int.from_bytes(x,'little') if x[-1]<128 else -(int.from_bytes(x,'little')-(1<<63))
    if delta[:8] != b'BSDIFF40':
        raise ValueError('Invalid delta')
    start = 32 + number(delta[8:16])
    end = start + number(delta[16:24])
    length = number(delta[24:32])
    ctrl = bz2.decompress(delta[32:start])
    diff = bz2.decompress(delta[start:end])
    extra = bz2.decompress(delta[end:])
    src = d = e = 0
    out = bytearray()
    for k in range(0,len(ctrl),24):
        a,b,c = (number(ctrl[j:j+8]) for j in (k,k+8,k+16))
        if min(a,b)<0 or len(out)+a+b>length:
            raise ValueError('Invalid delta size')
        for i in range(a):
            byte = old[src+i] if 0 <= src+i < len(old) else 0
            out.append((diff[d+i]+byte)&255)
        out.extend(extra[e:e+b])
        src += a+c
        d += a
        e += b
    if len(out)!=length:
        raise ValueError('Incomplete delta')
    return bytes(out)

def records(data):
    f = io.TextIOWrapper(io.BytesIO(data), encoding='utf-8-sig', newline='\n')
    for header in f:
        table,count = header.rstrip().split('|')
        for _ in range(int(count)):
            yield table,next(f).rstrip('\r\n').split('#')

def baseline(z, db1, db2):
    korean = {}
    ui = {}
    fields = {}
    words = {}
    conflicts = set()
    han = re.compile('[一-龥]').search
    ko = re.compile('[가-힣]').search
    def add(c,v):
        if not han(c) or not ko(v) or len(c)>450 or any(x in c+v for x in ('\r','\n','\t','=','<TEMP_','//','{','}')):
            return
        if c in words and words[c] != v:
            conflicts.add(c)
        words[c]=v
    for table,a in records(member(z,'BepinEx/resources/db1.txt')):
        if table=='stringlang':
            korean[a[0]]=a[1]
        elif table=='local_text_string':
            ui[a[1]]=a[2]
        else:
            for j,x in enumerate(a):
                if ko(x):
                    fields[table,a[0],j]=x
    for table,a in records(db1):
        for j,x in enumerate(a):
            if (table,a[0],j) in fields:
                add(x,fields[table,a[0],j])
    del fields
    dynamic = member(z,'BepinEx/resources/dynamicStrings.txt').decode('utf-8-sig').replace('\r\n','\n')
    for c,v in re.findall(r'^  raw: (.*)\n  translation: (.*)$',dynamic,re.M):
        try:
            add(json.loads(c),json.loads(v))
        except (ValueError,TypeError):
            continue
    prefab = member(z,'BepinEx/resources/dumpedPrefabText.txt').decode('utf-8-sig').replace('\r\n','\n')
    for c,v in re.findall(r'^- raw: (.*)\n  result: (.*)$',prefab,re.M):
        add(c,v)
    def signature(x):
        return sorted(re.findall(r'\{[^{}]*\}|<TEMP_[^>]*>|%[sdif]|</?color\b|</?size\b',x))
    def safe(c,v):
        return v and ko(v) and not any(x in v for x in '#\r\n') and signature(c)==signature(v)
    lines = db2.decode('utf-8').split('\n')
    for k,line in enumerate(lines):
        if '#' not in line:
            continue
        a = line.split('#')
        j = 2 if k>212701 else 1
        c = a[j]
        v = (ui if j==2 else korean).get(a[j-1])
        if safe(c,v):
            if j==2:
                add(c,v)
            if han(c):
                a[j]=v
                lines[k]='#'.join(a)
    return lines,{k:v for k,v in words.items() if k not in conflicts and safe(k,v)}

def build(archive, folder, dest):
    if dest.exists():
        raise FileExistsError(f'기존 결과 파일을 옮긴 후 다시 실행하세요. {dest}')
    if (folder/DB).is_dir():
        folder=folder/DB
    print('1/3  원본 파일 확인',flush=True)
    z=zipfile.ZipFile(io.BytesIO(checked(archive,FILES['0511Koreanpatch.zip'])))
    d1,d2=[checked(folder/f,FILES[f]) for f in ('db1.txt','db2.txt')]
    print('2/3  한글 DB와 오프라인 사전 생성',flush=True)
    lines,words=baseline(z,d1,d2)
    changes=json.loads((HOME/'translations.json').read_text(encoding='utf-8'))
    for k,v in changes['rows'].items():
        k=int(k)
        a=lines[k].split('#')
        a[2 if k>212701 else 1]=v
        lines[k]='#'.join(a)
    for k,v in changes['dictionary'].items():
        if v is None:
            words.pop(k,None)
        else:
            words[k]=v
    generated={
        DB+'/db2.txt':'\n'.join(lines).encode(),
        DICT:''.join(k+'='+v+'\n' for k,v in sorted(words.items())).encode(),
        MENU:(HOME/'JianghuMenuKo.dll').read_bytes(),
        'KO_README.txt':(HOME/'KO_README.txt').read_bytes().replace(b'\r\n',b'\n')
    }
    print('3/3  75개 파일 검증 및 ZIP 생성',flush=True)
    manifest=json.loads((HOME/'manifest.json').read_text(encoding='utf-8'))
    with tempfile.TemporaryDirectory(dir=dest.parent) as tmp:
        path=Path(tmp)/'output.zip'
        with zipfile.ZipFile(path,'w',zipfile.ZIP_DEFLATED,compresslevel=5) as output:
            for name,digest in manifest.items():
                if name in generated:
                    data=generated[name]
                else:
                    data=member(z,name.replace('BepInEx/','BepinEx/'))
                    if name.endswith(('MonoMod.Utils.dll','XUnity.AutoTranslator.Plugin.Core.dll')):
                        data=patch(data,(HOME/(Path(name).name+'.bsdiff')).read_bytes())
                    if name.endswith('BepInEx.cfg'):
                        data=data.replace(b'Enabled = true',b'Enabled = false',1)
                    if name.endswith('AutoTranslatorConfig.ini'):
                        data=data.replace(b'DisableCertificateValidation=True',b'DisableCertificateValidation=False').replace(b'EnableIMGUI=False',b'EnableIMGUI=True').replace(b'EnableUIResizing=True',b'EnableUIResizing=False')
                if hashlib.sha256(data).hexdigest()!=digest:
                    raise ValueError('결과 검증 실패 '+name)
                output.writestr(name,data)
        with zipfile.ZipFile(path) as result:
            if len(result.namelist())!=75 or result.testzip() is not None:
                raise ValueError('ZIP 검사 실패')
        path.rename(dest)
    print('완료',dest)

def main():
    p=argparse.ArgumentParser()
    p.add_argument('--archive',type=Path,default=HOME/'0511Koreanpatch.zip')
    p.add_argument('--game',type=Path)
    p.add_argument('--output',type=Path,default=HOME/'Jianghu2_KO_v13.zip')
    args=p.parse_args()
    if not args.game:
        from tkinter import Tk,filedialog
        root=Tk()
        root.withdraw()
        if not args.archive.is_file():
            path=filedialog.askopenfilename(title='0511Koreanpatch.zip 원본 선택',filetypes=[('ZIP','*.zip')])
            if not path:return
            args.archive=Path(path)
        path=filedialog.askdirectory(title='下一站江湖Ⅱ.exe가 있는 폴더 또는 원본 DB 폴더 선택')
        if not path:return
        args.game=Path(path)
    build(args.archive,args.game,args.output)

if __name__=='__main__':
    try:
        main()
    except Exception as err:
        print('생성 중단 -',err)
        sys.exit(1)
