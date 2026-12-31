// Steam 下一站江湖Ⅱ 1.1.51(95) | Optional offline single-player BepInEx 5 plug-in
using System;
using System.Collections.Generic;
using BepInEx;
using SweetPotato;
using UnityEngine;

namespace JianghuSolo {
    [BepInPlugin("ko.jianghu2.solo", "Jianghu Solo", "0.3.0")]
    public sealed class Trainer : BaseUnityPlugin {
        bool panel, hp, mp, qg, energy, broken;
        PlayerEntity current;
        float next;
        string status = "게임에 들어간 뒤 사용하세요";
        GUIStyle box, button, selected, label, title;
        Font font;
        int tier, group, index, step;
        static readonly int[] Mult = {1,10,100,1000};
        static readonly int[] Step = {1,5,10,50,100};
        static readonly string[] Groups = {"무기","기본 능력","생활","학문·기예"};
        static readonly string[][] Names = {
            new[]{"검술","도법","격투","창곤","암기"},
            new[]{"원기","자질","힘","내공","체격","신법","집중","행운","말솜씨","상도"},
            new[]{"연단","제련","재봉","양조","요리","채광","약초 채집","낚시","사냥","재배"},
            new[]{"의술","독술","도학","불학","유학","병법","금예","바둑","서예","그림"}
        };
        static readonly AttriType[][] Keys = {
            new[]{AttriType.JianShu,AttriType.DaoFa,AttriType.BoJi,AttriType.QiangGun,AttriType.Anqi},
            new[]{AttriType.YuanQi,AttriType.GenGu,AttriType.JinGu,AttriType.NeiXi,AttriType.TiPo,
                  AttriType.ShenFa,AttriType.ZhuanZhu,AttriType.FuQi,AttriType.KouCai,AttriType.ShangDao},
            new[]{AttriType.LianDan,AttriType.LianQi,AttriType.FengRen,AttriType.NiangJiu,AttriType.PenRen,
                  AttriType.BianKuang,AttriType.CaiYao,AttriType.ChuiDiao,AttriType.DaLie,AttriType.ZhongZhi},
            new[]{AttriType.YiDao,AttriType.DuJi,AttriType.DaoXue,AttriType.FoXue,AttriType.RuXue,
                  AttriType.BinXue,AttriType.QinYi,AttriType.QiYi,AttriType.ShuFa,AttriType.HuaDao}
        };
        static readonly string[] Resources = {"소지금","수련치","깨달음"};
        static readonly AttriType[] ResourceKeys = {AttriType.Money,AttriType.XiuWei,AttriType.GanWu};
        static readonly int[] BaseAmount = {1000,100,100};
        static readonly string[] Toggles = {"기혈","진기","경공","활력"};

        // Only index item templates from the current mode. String IDs are NOT item IDs.
        sealed class Entry {
            public ItemPrototype proto;
            public long id;
            public string name, folded, category;
            public int kind;
        }
        const int PageSize=7;
        readonly List<Entry> catalog=new List<Entry>(), matches=new List<Entry>();
        static readonly string[] Filters={"전체","비급·경공","장비","재료","소비","기타"};
        Dictionary<long,ItemPrototype> source;
        Entry picked;
        bool items, editing, captured, confirmQuest;
        CursorLockMode oldLock;
        bool oldVisible;
        IMECompositionMode oldIme;
        string query="", qty="1", target="";
        int page, filter, sourceCount, resource=-1;
        GUIStyle field;
        void Capture(bool enable) {
            if (captured==enable) return;
            if (enable) {
                oldLock=Cursor.lockState; oldVisible=Cursor.visible; oldIme=Input.imeCompositionMode;
                captured=true;
                Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
                Input.imeCompositionMode=IMECompositionMode.On;
            } else {
                captured=false; editing=false;
                Input.imeCompositionMode=oldIme;
                Cursor.lockState=oldLock; Cursor.visible=oldVisible;
            }
        }
        void LateUpdate() {
            if (captured && panel && Application.isFocused) {
                if (Cursor.lockState==CursorLockMode.Locked) Cursor.lockState=CursorLockMode.None;
                if (!Cursor.visible) Cursor.visible=true;
            }
        }
        void Hide() { panel=false; Capture(false); }
        void ClearList() {
            source=null; catalog.Clear(); matches.Clear(); picked=null;
            confirmQuest=false; page=filter=sourceCount=0; qty="1"; query="";
        }
        static string Fold(string s) {
            var b=new System.Text.StringBuilder();
            foreach (char c in s) if (char.IsLetterOrDigit(c)) b.Append(char.ToLowerInvariant(c));
            return b.ToString();
        }
        static string Short(string s,int max) {return s.Length>max?s.Substring(0,max-1)+"…":s;}
        static string Category(int t,int sub,out int kind) {
            if (t==3 && sub==15) {kind=1;return "경공 비급";}
            if (t==3 && sub==16) {kind=1;return "비권";}
            if (t==4 && (sub==15 || sub==16 || sub==17 || sub==20 || sub==21)) {
                kind=1;return sub==17?"비술":sub==16?"서책":sub==20?"무학서":"무공 비급";
            }
            if (t==1 || t==8) {kind=2;return "장비";}
            if (t==3) {kind=3;return "재료";}
            if (t==4) {kind=4;return sub==7?"제조법":"소비";}
            kind=5;return t==2?"임무 주의":"기타";
        }
        void BuildList() {
            var db=ItemPrototype.mTemplateList;
            catalog.Clear(); matches.Clear(); picked=null; confirmQuest=false; page=0;
            if (db==null || db.Count==0) {source=null;status="목록 준비 중 · 잠시 후 다시 열어 주세요";return;}
            source=db; sourceCount=db.Count;
            foreach (var pair in db) {
                var p=pair.Value;
                if (p==null || pair.Key!=p.itemId || p.itemId<=0 || p.nameId<=0 || p.type<1 || p.type>8 || p.overlapMax<=0) continue;
                string name;
                try {name=ItemPrototype.GetNameStr(p,false);} catch (Exception) {continue;}
                if (string.IsNullOrWhiteSpace(name) || name=="0") continue;
                if (name.IndexOf('<')>=0) name=System.Text.RegularExpressions.Regex.Replace(name,"<[^>]*>","");
                name=name.Replace('\n',' ').Replace('\r',' ').Trim();
                var e=new Entry {proto=p,id=pair.Key,name=name,folded=Fold(name)};
                if (p.itemId==54601 && p.nameId==54601 && p.type==3 && p.subType==15 && !e.folded.Contains("신행백변")) {
                    e.name="신행백변 ("+name+")"; e.folded=Fold(e.name);
                }
                e.category=Category(p.type,p.subType,out e.kind);
                catalog.Add(e);
            }
            catalog.Sort((a,b)=>a.id.CompareTo(b.id));
            Find();
            status="이름이나 번호로 검색하고 아래 목록에서 선택하세요";
        }
        void Find() {
            matches.Clear(); picked=null; page=0; qty="1"; confirmQuest=false;
            string q=Fold(query);
            if (query.Trim().Length!=0 && q.Length==0) return;
            long num;
            bool digits=long.TryParse(q,out num);
            foreach(var e in catalog) {
                if (filter!=0 && filter!=e.kind) continue;
                if (digits ? e.id==num : e.folded==q) matches.Insert(0,e);
                else if (q.Length==0 || (digits ? e.id.ToString().StartsWith(q,StringComparison.Ordinal) : e.folded.Contains(q))) matches.Add(e);
            }
        }
        bool Live() { return panel && !broken && current!=null && ReferenceEquals(current,Player()); }
        static bool Number(string s,int min,int max,out int n) {
            n=0;
            if (s.Length==0 || s.Length>10) return false;
            foreach(char c in s) if (c<'0' || c>'9') return false;
            return int.TryParse(s,out n) && n>=min && n<=max;
        }
        void AddSelected() {
            if (!Live() || picked==null || !items) return;
            var e=picked;
            ItemPrototype p;
            if (source==null || !ReferenceEquals(source,ItemPrototype.mTemplateList) ||
                !source.TryGetValue(e.id,out p) || !ReferenceEquals(p,e.proto) || p.itemId!=e.id || p.overlapMax<1) {
                ClearList(); status="목록이 바뀌었습니다. 다시 선택하세요"; return;
            }
            int count;
            var bag=current.m_itemStorage;
            if (bag==null) {status="가방을 불러오는 중입니다";return;}
            int limit=p.type==1 || p.type==2 || p.overlapMax==1 ? 1 : Math.Min(p.overlapMax,999);
            if (!Number(qty,1,limit,out count)) {status="수량은 1~"+limit+" 사이 정수로 입력하세요";return;}
            if (p.type==2 && !confirmQuest) {confirmQuest=true;status="임무가 진행될 수 있습니다. 확실하면 한 번 더 누르세요";return;}
            confirmQuest=false;
            try {
                int before=bag.GetItemCount(e.id,false);
                if (before<0 || before>int.MaxValue-count || !bag.CheckCanCreateAndAddByItemId(e.id,count)) {
                    status="추가할 수 없습니다. 가방 공간과 수량을 확인하세요";return;
                }
                bag.CreateAndAddByItemId(e.id,count,true,0,-1);
                int after=bag.GetItemCount(e.id,false);
                status=Short(e.name,14)+"   가방 "+before+" → "+after+(after-before==count?"   · 추가 완료":"   · 수량 확인 필요");
            } catch (Exception ex) {
                Logger.LogError(ex);status="지급 중 오류 · 다시 누르기 전에 가방을 확인하세요";
            }
        }
        AttriType DirectKey {get{return resource>=0?ResourceKeys[resource]:Keys[group][index];}}
        string DirectName {get{return resource>=0?Resources[resource]:Names[group][index];}}
        static int BaseValue(AttriManager m,AttriType key) {
            Dictionary<short,int> data;
            int v;
            return m.m_value!=null && m.m_value.TryGetValue(0,out data) && data!=null && data.TryGetValue((short)key,out v)?v:0;
        }
        void SetTarget() {
            if (!Live() || items) return;
            int n, max=resource>=0?999999999:9999;
            if (!Number(target,0,max,out n)) {status="0~"+max.ToString("N0")+" 범위의 정수만 입력하세요";return;}
            var m=current.m_AttriManager;
            var k=DirectKey;
            int before=BaseValue(m,k);
            if (before!=n) m.SetAttriField(k,n,-1,-1,true);
            int total=Value(m,k), after=BaseValue(m,k);
            status=DirectName+"   기본 "+before+" → "+after+"   · 합계 "+total+(after!=n?"   · 보정됨":"");
            target="";
        }
        void Select(int i) {index=i;resource=-1;target="";}
        string InputBox(int x,int y,int w,string id,string value) {
            GUI.SetNextControlName(id);
            return GUI.TextField(new Rect(x,y,w,32),value,field);
        }
        void DrawItems() {
            if (!ReferenceEquals(source,ItemPrototype.mTemplateList) || (source!=null && source.Count!=sourceCount)) BuildList();
            string s=InputBox(20,96,239,"js_query",query);
            if (Button(265,96,84,"붙여넣기")) s=GUIUtility.systemCopyBuffer??"";
            if (Button(355,96,104,"신행백변")) {s="신행백변";filter=0;query=s;Find();}
            if (Button(465,96,65,"지우기")) {s="";filter=0;query=s;Find();}
            s=s.Replace("\n","").Replace("\r","");
            if (s.Length>64) s=s.Substring(0,64);
            if (s!=query) {query=s;Find();}
            for (int i=0;i<Filters.Length;i++)
                if (Button(20+i*86,136,80,Filters[i],filter==i)) {filter=i;Find();}
            int last=Math.Max(0,(matches.Count-1)/PageSize);
            Text(175,"검색 "+matches.Count.ToString("N0")+"건    ·    "+(page+1)+" / "+(last+1)+"쪽",label);
            if (Button(292,174,78,"이전") && page>0) {page--;picked=null;confirmQuest=false;}
            if (Button(375,174,78,"다음") && page<last) {page++;picked=null;confirmQuest=false;}
            if (Button(458,174,72,"갱신")) BuildList();
            if (matches.Count==0) Text(234,"결과 없음 · 전체 분류 또는 아이템 번호로 검색하세요",box);
            for(int i=0;i<PageSize;i++) {
                int j=page*PageSize+i;
                if (j>=matches.Count) break;
                var e=matches[j];
                if (Button(20,214+i*36,510,e.id+"    "+Short(e.name,18)+"    · "+e.category+"   등급 "+e.proto.quality,picked==e)) {
                    picked=e; qty="1";confirmQuest=false;
                    status="선택한 항목과 수량을 확인하고 추가를 누르세요";
                }
            }
            if (picked!=null) {
                Text(470,Short(picked.name,20)+"   #"+picked.id+"   · "+picked.category,box);
                Text(510,"수량",label);
                string n=InputBox(68,508,89,"js_qty",qty);
                if (n!=qty) {qty=n; confirmQuest=false;}
                if (Button(164,508,56,"1")) {qty="1";confirmQuest=false;}
                if (Button(225,508,56,"10")) {qty="10";confirmQuest=false;}
                if (Button(286,508,56,"99")) {qty="99";confirmQuest=false;}
                if (Button(348,508,182,confirmQuest?"임무 영향 확인 · 지급":"가방에 추가",true)) AddSelected();
            } else Text(483,"목록에서 항목을 누르면 수량과 지급 버튼이 표시됩니다.",label);
        }

        void ResetFlags() {
            ClearList(); target=""; resource=-1; items=false; editing=false;
            hp = mp = qg = energy = false;
            tier = group = index = step = 0;
        }
        void OnDisable() {
            ResetFlags();
            current = null;
            Hide();
            if (font != null) Destroy(font);
            box = null;
        }
        void Stop(Exception ex) {
            ResetFlags();
            Capture(false); broken = true;
            panel = true;
            status = "작동 중단 · LogOutput.log 확인";
            Logger.LogError(ex);
        }
        void Update() {
            if (!Application.isFocused) { Capture(false);return; }
            if (broken) {
                if (Input.GetKeyDown(KeyCode.F10) || Input.GetKeyDown(KeyCode.F8)) Hide();
                return;
            }
            try { Tick(); Capture(panel && !broken); } catch (Exception ex) { Stop(ex); }
        }
        static int Value(AttriManager m, AttriType key) {
            return m.GetAttriResult(key, true, 0);
        }
        static void Fill(AttriManager m, AttriType key, AttriType cap) {
            int limit = Value(m,cap), value = Value(m,key);
            if (value >= 0 && limit > value && (key != AttriType.FieldHp || value > 0))
                m.SetAttriField(key,limit,-1,-1,false);
        }
        static PlayerEntity Player() {
            var controller = PlayerController.Instance;
            var world = WorldManager.Instance;
            if (controller == null || world == null) return null;
            var p = controller.m_PlayerEntity;
            if (p == null || !ReferenceEquals(p,world.m_PlayerEntity) || p.m_AttriManager == null) return null;
            return p;
        }
        void Grant(AttriType key, int amount, string name) {
            if (!panel || broken || current == null || !ReferenceEquals(Player(),current)) return;
            var m = current.m_AttriManager;
            int before = Value(m,key);
            if (before < 0 || amount < 1 || before > int.MaxValue - amount) {
                status = "수치 범위를 초과해 취소했습니다";
                return;
            }
            // Keep the game's progression checks. Never write save files or bypass skill limits.
            m.ModAttriField(key,amount,true,-1,-1,true,false,false,true,false);
            int after = Value(m,key);
            status = name + "   " + before.ToString("N0") + " → " + after.ToString("N0") +
                (before == after ? "   · 한도나 조건을 확인하세요" : "");
        }
        void Give(int i) { Grant(ResourceKeys[i], BaseAmount[i]*Mult[tier], Resources[i]); }
        void Improve() { Grant(Keys[group][index],Step[step],Names[group][index]); }
        void Toggle(int i) {
            if (i == 0) hp = !hp;
            if (i == 1) mp = !mp;
            if (i == 2) qg = !qg;
            if (i == 3) energy = !energy;
        }
        void Choose(int g) { group=g;step=0;Select(0); }
        void Tick() {
            if (Input.GetKeyDown(KeyCode.F8)) panel = !panel;
            if (Input.GetKeyDown(KeyCode.F10)) {
                ResetFlags();
                status = "회복 해제 · 추가량 초기화";
                Hide();
                return;
            }
            if (!panel && !hp && !mp && !qg && !energy) return;
            var p = Player();
            if (p == null) {
                current = null;
                ResetFlags();
                status = "플레이어 대기 중";
                return;
            }
            if (!ReferenceEquals(p,current)) {
                ResetFlags();
                current = p;
                status = "준비 완료 · 별도 저장 슬롯 권장";
            }
            if (panel && !items && !editing) {
                if (Input.GetKeyDown(KeyCode.F1)) Toggle(0);
                if (Input.GetKeyDown(KeyCode.F2)) Toggle(1);
                if (Input.GetKeyDown(KeyCode.F3)) Toggle(2);
                if (Input.GetKeyDown(KeyCode.F4)) Toggle(3);
                if (Input.GetKeyDown(KeyCode.F5)) tier = (tier + 1) % Mult.Length;
                if (Input.GetKeyDown(KeyCode.F6)) Choose((group+1)%Groups.Length);
                if (Input.GetKeyDown(KeyCode.F7)) Select((index+1)%Keys[group].Length);
                if (Input.GetKeyDown(KeyCode.F9)) step = (step+1)%Step.Length;
                if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) {
                    if (Input.GetKeyDown(KeyCode.Alpha1)) Give(0);
                    else if (Input.GetKeyDown(KeyCode.Alpha2)) Give(1);
                    else if (Input.GetKeyDown(KeyCode.Alpha3)) Give(2);
                    else if (resource<0 && Input.GetKeyDown(KeyCode.Alpha4)) Improve();
                }
            }
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + 0.12f;
            var m = p.m_AttriManager;
            if (hp) Fill(m, AttriType.FieldHp, AttriType.HpMax);
            if (mp) Fill(m, AttriType.FieldMp, AttriType.MpMax);
            if (qg) Fill(m, AttriType.FieldQingGong, AttriType.QingGongMax);
            if (energy) Fill(m, AttriType.FieldJingLi, AttriType.JingliMax);
        }
        static readonly Color Jade = new Color(0.13f,0.41f,0.37f,1);
        static readonly Color Gold = new Color(1f,0.84f,0.55f,1);
        static readonly Color Slate = new Color(0.16f,0.20f,0.24f,1);
        static readonly Color Ink = new Color(0.045f,0.067f,0.089f,0.97f);
        static readonly Color Pale = new Color(0.80f,0.86f,0.88f,1);
        GUIStyle Style(int size, Color color, TextAnchor anchor) {
            var s = new GUIStyle(GUI.skin.label);
            s.alignment = anchor;
            s.fontSize = size;
            s.normal.textColor = color;
            s.wordWrap = false;
            if (font != null) s.font = font;
            return s;
        }
        void Styles() {
            if (box != null) return;
            font = Font.CreateDynamicFontFromOSFont("Malgun Gothic",17);
            field=new GUIStyle(GUI.skin.textField);
            field.fontSize=17; field.alignment=TextAnchor.MiddleLeft;
            if (font!=null) field.font=font;
            title = Style(20,Gold,TextAnchor.MiddleLeft);
            label = Style(15,Pale,TextAnchor.MiddleLeft);
            button = Style(15,Color.white,TextAnchor.MiddleCenter);
            selected = Style(15,Gold,TextAnchor.MiddleCenter);
            box = Style(16,Gold,TextAnchor.MiddleLeft);
        }
        void Paint(Rect r,Color c) {
            var saved = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r,Texture2D.whiteTexture);
            GUI.color = saved;
        }
        void Text(int y, string s, GUIStyle style) {
            GUI.Label(new Rect(20,y,510,29),s,style);
        }
        bool Button(int x,int y,int w,string s,bool active=false) {
            var rect = new Rect(x,y,w,32);
            bool over = rect.Contains(Event.current.mousePosition);
            Paint(rect, active ? Jade : over ? new Color(0.25f,0.32f,0.36f,1) : Slate);
            bool hit = GUI.Button(rect,s,active ? selected : button);
            if (hit) GUI.FocusControl(null);
            return hit && Application.isFocused && panel && !broken;
        }
        void Draw() {
            Paint(new Rect(0,0,550,625),Ink);
            Paint(new Rect(0,0,550,3),Gold);
            Text(11,"강호  /  SOLO   0.3",title);
            if (Button(294,10,124,"F10  회복 해제")) { ResetFlags(); Hide(); return; }
            if (Button(424,10,106,"F8  접기")) { Hide(); return; }
            if (broken || current == null) { Text(60,status,box); return; }
            if (Button(20,50,251,"회복 · 능력치",!items) && items) {
                items=false; picked=null; confirmQuest=false; GUI.FocusControl(null); status="기본값을 직접 입력할 수 있습니다";
            }
            if (Button(277,50,253,"비급 · 아이템 검색",items) && !items) {
                items=true; target=""; GUI.FocusControl(null); BuildList();
            }
            if (items) DrawItems(); else DrawStats();
            string focus=GUI.GetNameOfFocusedControl();
            editing=focus=="js_query" || focus=="js_qty" || focus=="js_target";

            Text(553,status,box);
            Text(587,items?"입력 불가 시 붙여넣기 · 비급을 얻은 후 게임에서 습득하세요":"기본값은 장비 효과 제외 · 변경 전 별도 슬롯 저장 권장",label);
        }
        void DrawStats() {
            for (int i=0;i<4;i++) {
                bool on = i==0 ? hp : i==1 ? mp : i==2 ? qg : energy;
                if (Button(20+129*i,90,123,"F"+(i+1)+"   "+Toggles[i]+(on?"  ON":"  OFF"),on))
                    Toggle(i);
            }
            Text(121,"재화 추가량     /     F5로 배수 전환",label);
            for (int i=0;i<4;i++)
                if (Button(20+129*i,152,123,"× "+Mult[i].ToString("N0"),tier==i)) tier=i;
            for (int i=0;i<3;i++)
                if (Button(20+i*172,191,166,"^"+(i+1)+" "+Resources[i]+" +"+(BaseAmount[i]*Mult[tier]).ToString("N0")))
                    Give(i);
            Text(230,"능력·숙련     /     F6 분류     F7 항목     F9 추가량",label);
            for (int i=0;i<Groups.Length;i++)
                if (Button(20+i*129,261,123,Groups[i],group==i)) Choose(i);
            for (int i=0;i<Names[group].Length;i++)
                if (Button(20+(i%5)*103,303+(i/5)*37,98,Names[group][i],index==i && resource<0)) Select(i);
            for (int i=0;i<Step.Length;i++)
                if (Button(20+103*i,384,98,"+"+Step[i],step==i)) {step=i;resource=-1;target="";}
            if (resource<0 && Button(20,425,510,"Ctrl + 4      "+Names[group][index]+"  +"+Step[step]+"  적용",true))
                Improve();
            if (resource>=0) Text(426,"재화 직접 설정 중 · 능력치를 선택하면 능력 설정으로 돌아갑니다",label);
            var m=current.m_AttriManager;
            Text(466,DirectName+"   기본 "+BaseValue(m,DirectKey)+"  /  합계 "+Value(m,DirectKey),label);
            for (int i=0;i<3;i++) if (Button(292+i*81,464,76,Resources[i],resource==i)) {
                resource=resource==i?-1:i;target="";
            }
            Text(510,"목표 기본값",label);
            target=InputBox(114,508,150,"js_target",target);
            if (Button(270,508,84,"현재값")) target=BaseValue(m,DirectKey).ToString();
            if (Button(360,508,170,DirectName+" 값 설정",true)) {SetTarget(); GUI.FocusControl(null);}
        }
        void OnGUI() {
            if (!panel || !Application.isFocused) return;
            var previous=GUI.matrix;
            int depth=GUI.depth;
            try {
                Styles();
                float s=Mathf.Min(1f,Mathf.Min(Screen.width/582f,Screen.height/660f));
                GUI.depth=-1000;
                GUI.matrix=Matrix4x4.TRS(new Vector3(14*s,16*s,0),Quaternion.identity,new Vector3(s,s,1));
                Draw();
            } catch (Exception ex) {
                Stop(ex);
                Hide();
            } finally {
                GUI.matrix=previous;
                GUI.depth=depth;
            }
        }
    }
}
