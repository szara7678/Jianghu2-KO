// Steam 下一站江湖Ⅱ 1.1.51(95) | Optional offline single-player BepInEx 5 plug-in
using System;
using System.Collections.Generic;
using BepInEx;
using SweetPotato;
using UnityEngine;

namespace JianghuSolo {
    [BepInPlugin("ko.jianghu2.solo", "Jianghu Solo", "0.5.0")]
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
        static readonly string[] Resources = {"소지금","수련치","깨달음","현재 경공"};
        static readonly AttriType[] ResourceKeys = {AttriType.Money,AttriType.XiuWei,AttriType.GanWu,AttriType.FieldQingGong};
        static readonly int[] BaseAmount = {1000,100,100};
        static readonly string[] Toggles = {"기혈","진기","경공","활력"};

        // Only index item templates from the current mode. String IDs are NOT item IDs.
        sealed class Entry {
            public ItemPrototype proto;
            public long id;
            public string name, folded, category;
            public int kind,outer,inner,life;
            public Band q,lv;
            public string tip,tags;
            public bool exact;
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
        void Hide() { gear=null;panel=false; Capture(false); }
        void ClearList() {
            ResetSearch(); source=null; catalog.Clear(); matches.Clear(); picked=null;
            confirmQuest=false; page=filter=sourceCount=0; qty="1"; query="";
        }
        static string Fold(string s) {
            var b=new System.Text.StringBuilder();
            foreach (char c in s) if (char.IsLetterOrDigit(c)) b.Append(char.ToLowerInvariant(c));
            return b.ToString();
        }
        static string Short(string s,int max) {return s.Length>max?s.Substring(0,max-1)+"…":s;}
        // Reading weights never rolls an item or changes the game's random state.
        sealed class Band {
            public int min,max,mask;
            public float chance;
            public bool fixedValue { get {return min>0 && min==max;} }
            public string range { get {return min==0?"?":min==max?min.ToString():min+"~"+max;} }
        }
        readonly Dictionary<int,Band> bands=new Dictionary<int,Band>();
        Band Decode(int code) {
            Band v;
            if (bands.TryGetValue(code,out v)) return v;
            v=new Band();
            var weights=BaseProbability.GetRatioDic(code);
            if (weights!=null) {
                long sum=0;
                foreach(var pair in weights) {
                    if (pair.Value<=0 || pair.Key<0 || pair.Key>9) continue;
                    int n=pair.Key+1;v.mask|=1<<n;
                    if(v.min==0 || n<v.min)v.min=n;
                    v.max=Math.Max(v.max,n);sum+=pair.Value;
                }
                if(sum>0) v.chance=weights[v.max-1]*100f/sum;
            }
            bands[code]=v;
            return v;
        }
        static readonly Dictionary<long,string> Tips=new Dictionary<long,string>{
            {54058, "지상 질주 · 이동 중 경공 키를 길게"},
            {18095, "현재 경공 +150 회복"},
            {18096, "현재 경공 회복 · 최대치의 50%"},
            {18097, "현재 경공 회복 · 최대치의 100%"},
            {54057, "현재 경공 회복 · 설명과 효과표 불일치"},
            {18100, "경공 최대치 +500 · 사용 횟수 조건 있음"},
            {54603, "저공 비행 · 초상비로 달리는 중 경공 키"},
            {54602, "공중 이동 · 공중에서 점프"},
            {54060, "공중 도약 · 수련하면 3단 점프"},
            {54601, "빠른 착지 · 공중에서 경공 키"},
            {54063, "벽을 타고 달리기"},
            {54059, "물 위에서 달리기"},
            {54604, "수상 이동 중 전환"},
            {54064, "수면을 딛고 도약"},
            {100017, "검 · 외공 중심"},
            {100018, "검 · 내공 중심"},
            {100012, "도 · 외공 중심"},
            {100013, "도 · 내공 중심"},
            {100002, "창곤 · 외공 중심"},
            {100003, "창곤 · 내공 중심"},
            {100007, "격투 · 외공 중심"},
            {100008, "격투 · 내공 중심"},
            {50569, "신병 검 · 외공 중심"},
            {50586, "신병 검 · 외공 중심"},
            {50533, "신병 도 · 내공 중심"},
            {50539, "신병 창곤 · 명중 중심"},
            {50609, "신병 창곤 · 명중 중심"},
            {50607, "신병 격투 · 요해 중심"},
            {50618, "신병 격투 · 요해 중심"},
            {100022, "암기 · 외공 중심"},
            {100023, "암기 · 내공 중심"},
            {82601, "검 · 명중 중심"},
            {82602, "도 · 요해 중심"},
            {82711, "검 · 외공 중심"},
            {50620, "갑옷 · 기혈과 내외공 방어"},
            {50622, "신발 · 진기와 경공 관련 능력"},
            {50621, "허리띠 · 진기와 회피"},
            {50623, "반지 · 내공 공격"},
            {50625, "목걸이 · 외공 공격과 회피"},
            {50624, "패옥 · 요해"},
            {100046, "보물 · 사용 조건 확인"},
            {34216, "창곤 · 7단계 무공"},
            {34330, "격투 · 7단계 무공"},
            {34719, "내공 계열 · 음속성 무학서"},
            {34045, "검술 · 6단계 무공"},
            {34046, "검술 · 6단계 무공"},
            {34525, "검술 · 6단계 무공"},
            {34410, "검술 계열 무학서"},
            {34485, "검술 계열 무학서"},
            {34118, "도법 · 6단계 무공"},
            {34121, "도법 · 6단계 무공"},
            {34122, "도법 · 6단계 무공"},
            {34220, "창곤 · 6단계 무공"},
            {34521, "격투 · 6단계 무공"},
            {34466, "내공 계열 무학서"},
            {34467, "내공 계열 무학서"},
            {34615, "암기 · 5단계 무공"},
            {34609, "암기 · 5단계 무공"},
            {5039, "단조용 광물"},
            {5045, "단조용 광물"},
            {5042, "제작용 광물"},
            {9114, "연단용 약초"},
            {9113, "연단용 약초"},
            {13038, "제작용 목재"},
            {13039, "단조용 재료"},
            {54451, "무학 수련 보조 재료"},
            {54458, "무학 수련 보조 재료"},
            {54042, "경맥 강화 재료"},
            {54014, "합성 시 특수 효과 부여용"},
            {18176, "설명상 15초간 생명력 최소 1 유지"},
            {18175, "설명상 10초간 초식 재사용 시간 10% 감소"},
            {18015, "기혈 +4,932"},
            {18057, "진기 +1,357"},
            {18114, "수련치 +5,203"},
            {18107, "깨달음 +5,203"},
            {18140, "음속성 +5"},
            {18141, "양속성 +5"},
            {18142, "강속성 +5"},
            {18143, "유속성 +5"},
            {18144, "독속성 +5"},
            {2701200, "암흑 전용 검 · 신법 3,131 이상"},
            {2702200, "암흑 전용 도 · 신법 3,131 이상"},
            {2703200, "암흑 전용 창 · 신법 3,131 이상"},
            {2704200, "암흑 전용 격투 · 신법 3,131 이상"},
            {2705200, "암흑 전용 암기 · 신법 3,131 이상"},
            {2506200, "암흑 전용 갑옷 · 체격 3,131 이상"},
            {2507200, "암흑 전용 신발 · 체격 3,131 이상"},
            {2508200, "암흑 전용 허리띠 · 체격 3,131 이상"},
            {2801200, "암흑 전용 검 · 집중 3,131 이상"},
            {2802200, "암흑 전용 도 · 집중 3,131 이상"},
            {2803200, "암흑 전용 창 · 집중 3,131 이상"},
            {2804200, "암흑 전용 격투 · 집중 3,131 이상"},
            {2805200, "암흑 전용 암기 · 집중 3,131 이상"},
        };
        static readonly string[] Skill={"검술","도법","창곤","격투","내공","암기"};
        static readonly string[] Parts={"기타 장비","무기","갑옷","신발","허리띠","반지","목걸이","패옥","보물","탈것","칭호","의상"};
        static readonly string[] Sorts={"추천순","품질 높은순","단계 높은순","이름순","번호순","외공순","내공순","기혈순","품질 낮은순","단계 낮은순"};
        static readonly string[] Grades={"모든 품질","고정 품질","고정 5 이상","무작위 품질"};
        int sorter,grade,onlyQ,onlyLv;
        string detail="",jump="";
        readonly List<string> subs=new List<string>();
        bool favorites;
        void ResetSearch() {gear=null;onlyQ=onlyLv=filter=grade=sorter=0;detail=jump="";favorites=false;query="";}
        static string Classify(ItemPrototype p,out int kind) {
            int t=p.type,sub=p.subType;
            if(t==3 && (sub==15||sub==16)) {kind=1;return sub==15?"경공":"비권";}
            if(t==4 && (sub==15||sub==16||sub==17||sub==20||sub==21)) {
                kind=1;
                int w;
                if((sub==15||sub==20) && int.TryParse(p.miscvalue2,out w) && w>=0 && w<6)
                    return Skill[w]+(sub==20?" 무학서":" 비급");
                return sub==16?"서책":sub==17?"비술":sub==21?"무공서":"기타 비급";
            }
            if(t==1||t==8) {
                kind=2;
                if(t==8)return "특수 장비";
                ItemEquip slot;
                if(sub==1 && ItemEquip.mTemplateList!=null && ItemEquip.mTemplateList.TryGetValue(p.itemId,out slot) && slot!=null) {
                    int w=(int)slot.subTypeId;
                    if(w>=0 && w<6)return new[]{"검","도","창곤","격투","기타 무기","암기"}[w];
                }
                return sub>0 && sub<Parts.Length?Parts[sub]:"기타 장비";
            }
            if(t==3) {
                kind=3;
                switch(sub) {
                    case 1:return "일반 재료";case 2:return "광물";case 3:return "약초";
                    case 4:return "미끼";case 5:return "씨앗";case 11:case 12:return "경맥";
                    case 18:case 19:case 20:return "무학 수련";case 21:return "비법 재료";
                    case 23:return "영물";case 24:return "단련";default:return "기타 재료";
                }
            }
            if(t==4) {
                kind=4;
                switch(sub) {
                    case 3:return "선물";case 4:return "음식";case 5:return "단약";case 6:return "술";
                    case 7:return "제조법";case 8:return "기예서";case 9:return "독약";case 10:return "낚싯대";
                    case 11:return "투척";case 19:return "도보";case 22:return "언기";
                    case 28:case 30:return "지도";default:return "기타 소비";
                }
            }
            kind=5;return t==2?"임무 주의":t==5?"카드":t==7?"문파":"기타";
        }
        static void ReadStats(Entry e) {
            // Compare the upper endpoint of base rolls, excluding affixes and upgrades.
            if(e.kind!=2 || e.proto.attributeId<=0 || e.q.min==0 || e.lv.min==0) return;
            List<FormulaBaseAttri> rows;
            if(FormulaBaseAttri.mTemplateGroupList==null || !FormulaBaseAttri.mTemplateGroupList.TryGetValue(e.proto.attributeId,out rows) || rows==null) return;
            foreach(var row in rows) {
                int level=row.rate/10,quality=row.rate%10;
                if(level<e.lv.min || level>e.lv.max || quality<e.q.min || quality>e.q.max) continue;
                int top=row.maxRandom>row.minRandom?row.maxRandom-1:row.minRandom;
                if(row.attriType==20)e.outer=Math.Max(e.outer,top);
                if(row.attriType==21)e.inner=Math.Max(e.inner,top);
                if(row.attriType==0)e.life=Math.Max(e.life,top);
            }
        }
        static string Stats(Entry e) {
            return (e.outer>0?"외공 "+e.outer+"  ":"")+(e.inner>0?"내공 "+e.inner+"  ":"")+(e.life>0?"기혈 "+e.life:"");
        }
        int Compare(Entry a,Entry b) {
            int c=b.exact.CompareTo(a.exact);
            if(c!=0)return c;
            if(sorter==8 || sorter==9){
                var aa=sorter==8?a.q:a.lv;var bb=sorter==8?b.q:b.lv;
                c=(aa.min==0).CompareTo(bb.min==0);if(c!=0)return c;
                c=aa.min.CompareTo(bb.min);if(c!=0)return c;
                c=aa.max.CompareTo(bb.max);if(c!=0)return c;
                c=(sorter==8?a.lv.min:a.q.min).CompareTo(sorter==8?b.lv.min:b.q.min);
                return c!=0?c:a.id.CompareTo(b.id);
            }
            if(sorter==4)return a.id.CompareTo(b.id);
            if(sorter==3) {c=string.CompareOrdinal(a.name,b.name);return c!=0?c:a.id.CompareTo(b.id);}
            if(sorter==0) {
                c=(b.tip!=null).CompareTo(a.tip!=null);
                if(c!=0)return c;
                if(a.tip==null)return a.id.CompareTo(b.id);
            }
            if(sorter==5)c=b.outer.CompareTo(a.outer);
            if(sorter==6)c=b.inner.CompareTo(a.inner);
            if(sorter==7)c=b.life.CompareTo(a.life);
            if(c!=0)return c;
            if(sorter==2) { c=b.lv.min.CompareTo(a.lv.min); if(c!=0)return c; }
            c=b.q.min.CompareTo(a.q.min);if(c!=0)return c;
            c=b.lv.min.CompareTo(a.lv.min);if(c!=0)return c;
            c=b.q.max.CompareTo(a.q.max);if(c!=0)return c;
            c=b.lv.max.CompareTo(a.lv.max);if(c!=0)return c;
            return a.id.CompareTo(b.id);
        }
        int NextRank(int last,bool quality) {
            for(int n=last+1;n<=10;n++)
                foreach(var e in catalog)if((filter==0 || filter==e.kind) && (detail=="" || detail==e.category)
                    && ((quality?e.q:e.lv).mask & (1<<n))!=0)return n;
            return 0;
        }
        void Find() {
            gear=null;
            matches.Clear();picked=null;page=0;qty="1";jump="";confirmQuest=false;
            string q=Fold(query);subs.Clear();
            long num;
            bool digits=long.TryParse(q,out num);
            foreach(var e in catalog) {
                if(filter!=0 && filter!=e.kind) continue;
                if(filter!=0 && !subs.Contains(e.category))subs.Add(e.category);
                if(detail!="" && detail!=e.category || favorites && e.tip==null) continue;
                if(onlyQ!=0 && (e.q.mask & (1<<onlyQ))==0 ||
                   onlyLv!=0 && (e.lv.mask & (1<<onlyLv))==0)continue;
                if(grade==1 && !e.q.fixedValue || grade==2 && (!e.q.fixedValue || e.q.min<5) ||
                   grade==3 && (e.q.min==0 || e.q.fixedValue))continue;
                e.exact=digits?e.id==num:e.folded==q && q.Length>0;
                if(!e.exact && q.Length>0 && !(digits?e.id.ToString().StartsWith(q,StringComparison.Ordinal):
                    e.folded.Contains(q) || e.tags.Contains(q)))continue;
                if(q.Length==0 && query.Trim().Length!=0)continue;
                matches.Add(e);
            }
            subs.Sort(StringComparer.Ordinal);
            matches.Sort(Compare);
        }
        void BuildList() {
            gear=null;var db=ItemPrototype.mTemplateList;bands.Clear();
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
                e.category=Classify(p,out e.kind);
                e.q=Decode(p.quality); e.lv=Decode(p.levelPro);
                Tips.TryGetValue(e.id,out e.tip);
                if(e.tip!=null && e.kind==2 && e.id<2000000 && p.attributeId>=30000 && p.attributeId<=30003)
                    e.tip="장비 · 모드별 기본 수치 확인";
                e.tags=Fold(e.category+" "+e.tip+((p.type==3 && p.subType==15 || p.itemId==18100)?" 이동 속도 경공":""));
                ReadStats(e);
                catalog.Add(e);
            }

            Find();
            status="이름이나 번호로 검색하고 아래 목록에서 선택하세요";
        }
        bool Live() { return panel && !broken && current!=null && ReferenceEquals(current,Player()); }
        static bool Number(string s,int min,int max,out int n) {
            n=0;
            if (s.Length==0 || s.Length>10) return false;
            foreach(char c in s) if (c<'0' || c>'9') return false;
            return int.TryParse(s,out n) && n>=min && n<=max;
        }
        // Only edit a newly returned, non-stacking equipment instance.
        sealed class Option {
            public WordEntry row;
            public string name,description,value;
            public int lo,hi;
            public bool locked;
        }
        sealed class Plan {
            public Entry item;
            public int q,lv,page;
            public bool peak,manual;
            public List<Option> pool=new List<Option>(), chosen=new List<Option>();
            public int Slots {get{return q==1?0:Math.Max(0,Math.Min(pool.Count,Math.Min(8,(int)item.proto.wordentrycountMax)));}}
        }
        Plan gear;
        static readonly string[] Qual={"","열등","보통","정교","무결","완벽"};
        static bool CanGear(ItemPrototype p) {
            return p.type==1 && p.subType>=1 && p.subType<=8 && p.overlapMax==1 &&
                p.randomattricount==0 && p.attributeId>0 && ItemEquip.mTemplateList!=null &&
                ItemEquip.mTemplateList.ContainsKey(p.itemId) && FormulaBaseAttri.mTemplateGroupList!=null &&
                FormulaBaseAttri.mTemplateGroupList.ContainsKey(p.attributeId);
        }
        static bool ValidPair(Plan g,int q,int lv) {
            return q>=1 && q<=5 && lv>=1 && lv<=7 &&
                FormulaBaseAttri.mTemplateGroupList[g.item.proto.attributeId].Exists(r=>r.rate==10*lv+q);
        }
        static bool BestPair(Plan g) {
            for(int q=5;q>0;q--)for(int lv=7;lv>0;lv--)
                if(ValidPair(g,q,lv)){g.q=q;g.lv=lv;return true;}
            return false;
        }
        static string Plain(string s) {
            return System.Text.RegularExpressions.Regex.Replace(s??"","<[^>]*>","").Replace("\n"," ").Replace("\r"," ").Trim();
        }
        static bool Eligible(ItemPrototype p,WordEntry w) {
            if(w==null || w.id<=0 || w.groupId!=p.wordentrygroup || w.rate<=0 || w.ratetype==100)return false;
            var type=w.wordEntryType??WordEntryType.GetWordEntryType(w.worldType);
            return type!=null && type.wordfunction!=13 && (p.partType==0 || type.partType==p.partType)
                && (w.condition==null || AnswerViewNew.IsMatchAnswerExtraConditions(w.condition,null));
        }
        static List<Option> Options(ItemPrototype p) {
            var result=new List<Option>();
            if(p.wordentrygroup<=0 || p.wordentrycountMax<=0)return result;
            var rows=WordEntry.GetWordEntryByGroup(p.wordentrygroup);
            if(rows==null)return result;
            var ids=new HashSet<long>();
            foreach(var w in rows) {
                if(!Eligible(p,w) || !ids.Add(w.id))continue;
                var a=new Option{row=w,locked=w.ratetype==2 && w.rate==10000,
                    lo=Math.Min((int)w.min,(int)w.max),hi=Math.Max((int)w.min,(int)w.max)};
                a.value=a.hi.ToString();
                try {
                    var sample=new WordEntryItem(w.id,a.hi);
                    a.name=Plain(sample.Name_NOS());
                    a.description=Plain(sample.Description_NOSNew(false));
                } catch(Exception){a.description="효과 설명 없음";}
                if(string.IsNullOrEmpty(a.name))a.name="#"+w.id;
                result.Add(a);
            }
            result.Sort((a,b)=>{
                int c=b.locked.CompareTo(a.locked);if(c!=0)return c;
                c=b.row.quality.CompareTo(a.row.quality);if(c!=0)return c;
                c=b.hi.CompareTo(a.hi);return c!=0?c:a.row.id.CompareTo(b.row.id);
            });
            return result;
        }
        void OpenGear(Entry e) {
            if(!Live() || !CanGear(e.proto))return;
            var g=new Plan{item=e};
            if(!BestPair(g)){status="이 장비에는 지원하는 단계가 없습니다";return;}
            if(ValidPair(g,e.q.max,e.lv.max)){g.q=e.q.max;g.lv=e.lv.max;}
            try {g.pool=Options(e.proto);}catch(Exception ex){Logger.LogError(ex);status="옵션을 읽을 수 없습니다. 일반 추가를 이용하세요";return;}
            gear=g;qty="1";status="품질과 단계를 고른 뒤 아래에서 추가하세요";
        }
        static void ResetWords(Plan g,bool manual) {
            g.chosen.Clear();g.manual=manual && g.Slots>0 && g.pool.Count>0;
            foreach(var a in g.pool) {
                a.value=a.hi.ToString();
                if(g.manual && a.locked)g.chosen.Add(a);
            }
        }
        static void CompleteWords(Plan g) {
            if(!g.manual)ResetWords(g,true);
            for(int pass=0;pass<2 && g.chosen.Count<g.Slots;pass++)foreach(var a in g.pool) {
                if(g.chosen.Count>=g.Slots)break;
                if(g.chosen.Contains(a) || pass==0 && g.chosen.Exists(b=>b.row.worldType==a.row.worldType))continue;
                g.chosen.Add(a);
            }
            foreach(var a in g.chosen)a.value=a.hi.ToString();
        }
        static int Ceiling(FormulaBaseAttri r) {return r.maxRandom>r.minRandom?r.maxRandom-1:r.minRandom;}
        static string Preview(Plan g) {
            string s="";
            foreach(var r in FormulaBaseAttri.mTemplateGroupList[g.item.proto.attributeId]) {
                if(r.rate!=g.lv*10+g.q)continue;
                string stat=r.attriType==0?"기혈":r.attriType==1?"진기":r.attriType==20?"외공":r.attriType==21?"내공":
                    r.attriType==22?"외방":r.attriType==23?"내방":r.attriType==74?"명중":r.attriType==75?"회피":"";
                if(stat!="")s+=stat+" "+Ceiling(r)+"   ";
            }
            return s;
        }
        bool Prepare(Plan g,out List<WordEntryItem> words) {
            words=null;
            if(g==null || g.item!=picked || !CanGear(picked.proto) || !ValidPair(g,g.q,g.lv)){
                status="장비와 단계를 다시 선택하세요";return false;
            }
            if(!g.manual)return true;
            var p=g.item.proto;
            var live=WordEntry.GetWordEntryByGroup(p.wordentrygroup);
            if(live==null || g.chosen.Count==0 || g.chosen.Count>g.Slots ||
                live.Exists(w=>w.ratetype==2 && w.rate==10000 && Eligible(p,w) && !g.chosen.Exists(a=>a.row.id==w.id))){
                status="선택 수와 고정 옵션을 확인하세요";return false;
            }
            words=new List<WordEntryItem>();
            foreach(var a in g.chosen) {
                int n;
                if(!live.Contains(a.row) || !Eligible(p,a.row)){status="옵션 조건이 바뀌었습니다. 다시 선택하세요";return false;}
                if(!int.TryParse(a.value,out n) || n<a.lo || n>a.hi){
                    status=Short(a.name,13)+" 입력 범위   "+a.lo+" ~ "+a.hi;return false;
                }
                words.Add(new WordEntryItem(a.row.id,n));
            }
            return true;
        }
        void CustomAdd(int before) {
            var g=gear;
            List<WordEntryItem> words;
            if(!Prepare(g,out words))return;
            var bag=current.m_itemStorage;
            var snapshot=new List<Item>(bag.m_ItemLocker);
            var fresh=bag.CreateAndAddByItemId(g.item.id,1,true,0,g.q-1);
            if(fresh==null || !Live() || !ReferenceEquals(current.m_itemStorage,bag) ||
                fresh.m_pProtoId!=g.item.id || snapshot.Exists(x=>ReferenceEquals(x,fresh)) ||
                !bag.m_ItemLocker.Exists(x=>ReferenceEquals(x,fresh)) || bag.GetItemCount(g.item.id,false)!=before+1){
                status="신규 장비 식별 실패 · 변경 중단, 가방을 확인하세요";return;
            }
            fresh.CreateData(g.q-1,g.lv-1);
            if(fresh.m_Quality!=g.q-1 || fresh.m_Level!=g.lv-1){status="장비 추가됨 · 품질과 단계를 확인하세요";return;}
            if(g.peak)foreach(var r in FormulaBaseAttri.mTemplateGroupList[g.item.proto.attributeId])
                if(r.rate==10*g.lv+g.q && Ceiling(r)!=0)fresh.m_BaseAttri[r.attriType]=Ceiling(r);
            if(words!=null)fresh.ReplaceWordItem(words);
            status=Short(g.item.name,12)+" · "+Qual[g.q]+" Lv."+g.lv+" · 옵션 "+(fresh.m_WordEntryList==null?0:fresh.m_WordEntryList.Count)+"개 추가 완료";
        }
        void DrawGear() {
            var g=gear;
            var p=g.item.proto;
            if(Button(551,12,126,"목록으로")){gear=null;status="일반 추가는 게임의 기본 확률을 따릅니다";return;}
            if(Button(685,12,231,"전체 최대",true)){
                BestPair(g);g.peak=true;ResetWords(g,true);CompleteWords(g);
                status="최대 설정 미리보기 · 추가 버튼으로 확정하세요";
            }
            Line(551,53,365,Short(g.item.name,14)+"   #"+g.item.id,box);
            Line(20,94,60,"품질",label);
            for(int i=1;i<=5;i++)
                if(Button(80+(i-1)*90,92,84,i+" "+Qual[i],g.q==i)) {
                    if(ValidPair(g,i,g.lv)){g.q=i;if(i==1)ResetWords(g,false);}
                    else status="이 단계에서는 해당 품질을 사용할 수 없습니다";
                }
            Line(20,133,60,"단계",label);
            for(int i=1;i<=7;i++)
                if(Button(80+(i-1)*64,131,59,"Lv."+i,g.lv==i)){
                    if(ValidPair(g,g.q,i))g.lv=i;else status="이 품질에서는 해당 단계를 사용할 수 없습니다";
                }
            if(Button(550,92,169,g.peak?"기본 수치 최대":"기본 수치 무작위",g.peak))g.peak=!g.peak;
            if(Button(725,92,191,"옵션 자동 채우기"))CompleteWords(g);
            Line(550,132,370,"기본 상한   "+Short(Preview(g),32),label);
            Line(20,174,245,"추가 옵션   /   등급 높은순",box);
            int last=Math.Max(0,(g.pool.Count-1)/8);
            if(Button(269,171,74,"앞쪽") && g.page>0)g.page--;
            Line(359,174,84,(g.page+1)+" / "+(last+1),label);
            if(Button(448,171,82,"뒤쪽") && g.page<last)g.page++;
            if(Button(550,171,116,"게임 추첨",!g.manual))ResetWords(g,false);
            if(Button(672,171,116,"선택 초기화"))ResetWords(g,true);
            if(Button(794,171,122,"선택값 최대"))foreach(var a in g.chosen)a.value=a.hi.ToString();
            if(g.Slots==0 || g.pool.Count==0)Text(250,g.q==1?"열등 품질에는 추가 옵션이 없습니다":"직접 선택할 수 있는 옵션이 없습니다",label);
            else for(int i=0;i<8 && g.page*8+i<g.pool.Count;i++) {
                var a=g.pool[g.page*8+i];bool on=g.chosen.Contains(a);
                string s=(a.locked?"고정  ":"등급 "+(a.row.quality+1)+"  ")+Short(a.name,14)+"   "+a.lo+"~"+a.hi+"   #"+a.row.id;
                if(Button(20,209+i*37,510,s,on)){
                    if(!g.manual)ResetWords(g,true);
                    if(on && !a.locked)g.chosen.Remove(a);
                    else if(!a.locked && g.chosen.Count<g.Slots)g.chosen.Add(a);
                    else if(!a.locked){status="오른쪽에서 옵션을 하나 해제하세요";continue;}
                    status=Short(a.description??a.name,31);
                }
            }
            Line(550,209,369,g.manual?"선택 "+g.chosen.Count+" / "+g.Slots+"     옵션 범위와 입력값":"게임 추첨   ·   직접 선택 가능 "+g.Slots+"개",box);
            for(int i=0;i<g.chosen.Count && i<8;i++){
                var a=g.chosen[i];int y=240+i*35;
                Line(550,y,219,Short(a.name,8)+"  "+a.lo+"~"+a.hi,label);
                a.value=InputBox(775,y,80,"js_roll"+a.row.id,a.value);
                if(a.locked)Line(865,y,52,"고정",box);
                else if(Button(861,y,55,"빼기")){g.chosen.RemoveAt(i);break;}
            }
            Text(510,"기본 품질 "+g.item.q.range+" / Lv."+g.item.lv.range+"    ·    맞춤 품질 "+g.q+" / Lv."+g.lv,label);
            if(Button(550,544,366,"설정 장비 1개 추가",true))AddSelected(true);
            Line(550,582,370,"전체 최대는 기존 옵션 선택을 초기화합니다.",label);
        }
        void AddSelected(bool custom=false) {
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
                if(custom){CustomAdd(before);return;}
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
            int n, max=resource==3?Value(current.m_AttriManager,AttriType.QingGongMax):resource>=0?999999999:9999;
            if (!Number(target,0,max,out n)) {status="0~"+max.ToString("N0")+" 범위의 정수만 입력하세요";return;}
            var m=current.m_AttriManager;
            var k=DirectKey;
            if(resource==3){
                qg=false;int old=Value(m,k);
                m.SetAttriField(k,n,-1,-1,false);
                status="현재 경공   "+old+" → "+Value(m,k)+" / "+max+"   · 자동 회복 해제";
                target="";return;
            }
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
        void Line(int x,int y,int w,string text,GUIStyle style) {GUI.Label(new Rect(x,y,w,28),text,style);}
        void Go(int p) {page=p;picked=null;confirmQuest=false;jump="";qty="1";}
        void DrawItems() {
            if(!ReferenceEquals(source,ItemPrototype.mTemplateList) || (source!=null && source.Count!=sourceCount)) BuildList();
            if(gear!=null){if(!CanGear(gear.item.proto)){gear=null;BuildList();return;}DrawGear();return;}
            string s=InputBox(20,95,226,"js_query",query);
            if(Button(252,95,85,"붙여넣기"))s=GUIUtility.systemCopyBuffer??"";
            if(Button(343,95,100,"신행백변")) {ResetSearch();s="신행백변";}
            if(Button(449,95,81,"지우기")) {ResetSearch();s="";Find();}
            s=s.Replace("\n","").Replace("\r","");
            if(s.Length>64)s=s.Substring(0,64);
            if(s!=query) {query=s;Find();}
            for(int i=0;i<Filters.Length;i++)
                if(Button(20+i*86,135,80,Filters[i],filter==i)) {filter=i;detail="";Find();}
            if(Button(551,12,125,"추천만 보기",favorites)) {favorites=!favorites;Find();}
            if(Button(684,12,123,Grades[grade],grade!=0)) {grade=(grade+1)%4;Find();}
            if(Button(815,12,103,"갱신")) BuildList();
            for(int i=0;i<Sorts.Length;i++)
                if(Button(551+i%4*93,54+i/4*38,88,Sorts[i],sorter==i)){sorter=i;Find();}
            if(Button(737,130,88,onlyQ==0?"품질 전체":"품질 "+onlyQ,onlyQ!=0)){onlyQ=NextRank(onlyQ,true);Find();}
            if(Button(830,130,88,onlyLv==0?"단계 전체":"단계 "+onlyLv,onlyLv!=0)){onlyLv=NextRank(onlyLv,false);Find();}
            if(filter==0) {
                Line(551,183,370,"종류별 빠른 검색",title);
                for (int i=1;i<Filters.Length;i++)
                    if(Button(551+(i-1)%3*124,224+(i-1)/3*38,117,Filters[i]+" 보기")){filter=i;detail="";Find();}
                if(Button(799,262,117,"이동 추천")){ResetSearch();favorites=true;query="이동";Find();}
                Line(551,316,365,"종류를 고르면 세부 분류가 열립니다.",label);
                if(Button(551,352,176,"경공 회복약")){ResetSearch();filter=4;detail="단약";query="현재 경공";favorites=true;Find();}
                Line(740,354,177,"현재 게이지 회복",label);
            } else {
                Line(551,177,365,Filters[filter]+"   /   세부 분류",box);
                for(int i=0;i<=subs.Count;i++) {
                    string cat=i==0?"":subs[i-1];
                    if(Button(551+(i%3)*124,213+i/3*37,117,cat==""?"모두":cat,detail==cat)){detail=cat;Find();}
                }
            }
            int last=Math.Max(0,(matches.Count-1)/PageSize);
            Line(20,177,200,matches.Count.ToString("N0")+"건    "+(page+1)+" / "+(last+1)+"쪽",label);
            if(Button(219,174,65,"이전") && page>0)Go(page-1);
            if(Button(290,174,65,"다음") && page<last)Go(page+1);
            jump=InputBox(361,174,87,"js_jump",jump);
            if(Button(454,174,76,"쪽 이동")) {
                int n;if(Number(jump,1,last+1,out n))Go(n-1);else status="쪽 번호를 확인하세요";
            }
            if(matches.Count==0)Text(252,"검색 결과 없음 · 지우기로 검색 조건을 초기화하세요",box);
            for(int i=0;i<PageSize;i++) {
                int j=page*PageSize+i;if(j>=matches.Count)break;
                var e=matches[j];
                string col=sorter==5?"외공 "+e.outer:sorter==6?"내공 "+e.inner:sorter==7?"기혈 "+e.life:"품질 "+e.q.range+"   Lv."+e.lv.range;
                if(Button(20,214+i*36,510,e.id+"    "+(e.tip!=null?"★ ":"")+Short(e.name,12)+"    "+e.category+"    "+col,picked==e)){
                    picked=e;qty="1";confirmQuest=false;status="선택한 항목과 수량을 확인하세요";
                }
            }
            Paint(new Rect(549,442,370,161),Slate);
            if(picked!=null) {
                var v=picked;
                Text(470,Short(v.name,20)+"   #"+v.id+"   · "+v.category,box);
                Line(561,450,351,"품질 "+v.q.range+"   /   단계 "+v.lv.range,box);
                string labelQ=v.q.min==0?"품질 자료 없음":v.q.fixedValue?"고정 품질":"무작위 · 품질 "+v.q.max+" 확률 "+v.q.chance.ToString("0.##")+"%";
                if(v.q.fixedValue && v.kind==2 && v.q.min<=5)labelQ+=" · "+new[]{"","열등","보통","정교","무결","완벽"}[v.q.min];
                Line(561,482,351,labelQ,label);
                string stats=Stats(v);
                Line(561,513,351,stats.Length==0?"": "기본 상한   "+stats,label);
                Line(561,551,349,Short(v.tip??(v.proto.type==2?"임무 진행에 영향을 줄 수 있습니다":v.category),24),box);
                if(CanGear(v.proto)){
                    if(Button(20,508,322,"장비 맞춤 설정"))OpenGear(v);
                }else{
                Text(510,"수량",label);
                string n=InputBox(68,508,89,"js_qty",qty);
                if(n!=qty){qty=n;confirmQuest=false;}
                if(Button(164,508,56,"1")){qty="1";confirmQuest=false;}
                if(Button(225,508,56,"10")){qty="10";confirmQuest=false;}
                if(Button(286,508,56,"99")){qty="99";confirmQuest=false;}
                }
                if(Button(348,508,182,confirmQuest?"임무 영향 확인 · 지급":"가방에 추가",true))AddSelected();
            } else {
                Text(483,"목록을 선택하면 오른쪽에 품질과 추천 용도가 표시됩니다.",label);
                Line(561,459,345,"★   추천 아이템",title);
                Line(561,501,345,"품질 1~5는 생성할 때 결정됩니다.",label);
                Line(561,536,345,"Lv.은 품질과 별개인 아이템 단계입니다.",label);
                Line(561,568,345,"무작위 옵션과 강화 효과는 제외됩니다.",label);
            }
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
            if (Input.GetKeyDown(KeyCode.F8)) { panel = !panel; if(!panel)gear=null; }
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
            Paint(new Rect(0,0,items?940:550,625),Ink);
            Paint(new Rect(0,0,items?940:550,3),Gold);
            Text(11,"강호  /  SOLO   0.5",title);
            if (Button(294,10,124,"F10  회복 해제")) { ResetFlags(); Hide(); return; }
            if (Button(424,10,106,"F8  접기")) { Hide(); return; }
            if (broken || current == null) { Text(60,status,box); return; }
            if (Button(20,50,251,"회복 · 능력치",!items) && items) {
                gear=null; items=false; picked=null; confirmQuest=false; GUI.FocusControl(null); status="기본값을 직접 입력할 수 있습니다";
            }
            if (Button(277,50,253,"비급 · 아이템 검색",items) && !items) {
                items=true; Paint(new Rect(530,0,410,625),Ink); target=""; GUI.FocusControl(null); BuildList();
            }
            if (items) DrawItems(); else DrawStats();
            string focus=GUI.GetNameOfFocusedControl();
            editing=focus=="js_query" || focus=="js_qty" || focus=="js_target";

            Text(553,status,box);
            Text(587,gear!=null?"옵션 수치는 게임 내부 단위 · % 표기와 다를 수 있습니다":items?"입력 불가 시 붙여넣기 · 비급을 얻은 후 게임에서 습득하세요":"기본값은 장비 효과 제외 · 변경 전 별도 슬롯 저장 권장",label);
        }
        void DrawStats() {
            for (int i=0;i<4;i++) {
                bool on = i==0 ? hp : i==1 ? mp : i==2 ? qg : energy;
                if (Button(20+129*i,89,123,"F"+(i+1)+"   "+Toggles[i]+(on?"  ON":"  OFF"),on))
                    Toggle(i);
            }
            if(Button(365,123,165,"현재 경공 입력",resource==3)){resource=resource==3?-1:3;target="";}
            Text(121,"재화 추가량     /     F5로 배수 전환",label);
            for (int i=0;i<4;i++)
                if (Button(20+129*i,156,123,"× "+Mult[i].ToString("N0"),tier==i)) tier=i;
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
            if (resource>=0) Text(426,resource==3?"현재 경공만 설정합니다. 적용 시 F3 자동 회복이 꺼집니다.":"재화 직접 설정 중 · 능력치를 선택하면 능력 설정으로 돌아갑니다",label);
            var m=current.m_AttriManager;
            Text(466,resource==3?"현재 경공 "+Value(m,DirectKey)+" / "+Value(m,AttriType.QingGongMax):DirectName+"   기본 "+BaseValue(m,DirectKey)+"  /  합계 "+Value(m,DirectKey),label);
            for (int i=0;i<3;i++) if (Button(292+i*81,464,76,Resources[i],resource==i)) {
                resource=resource==i?-1:i;target="";
            }
            Text(510,resource==3?"목표값":"목표 기본값",label);
            target=InputBox(114,508,150,"js_target",target);
            if (Button(270,508,84,"현재값")) target=(resource==3?Value(m,DirectKey):BaseValue(m,DirectKey)).ToString();
            if (Button(360,508,170,DirectName+" 값 설정",true)) {SetTarget(); GUI.FocusControl(null);}
        }
        void OnGUI() {
            if (!panel || !Application.isFocused) return;
            var previous=GUI.matrix;
            int depth=GUI.depth;
            try {
                Styles();
                float s=Mathf.Min(1f,Mathf.Min(Screen.width/(items?972f:582f),Screen.height/660f));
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
