// Steam 下一站江湖Ⅱ 1.1.51(95) | Optional offline single-player BepInEx 5 plug-in
using System;
using BepInEx;
using SweetPotato;
using UnityEngine;

namespace JianghuSolo {
    [BepInPlugin("ko.jianghu2.solo", "Jianghu Solo", "0.2.0")]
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

        void ResetFlags() {
            hp = mp = qg = energy = false;
            tier = group = index = step = 0;
        }
        void OnDisable() {
            ResetFlags();
            current = null;
            panel = false;
            if (font != null) Destroy(font);
            box = null;
        }
        void Stop(Exception ex) {
            ResetFlags();
            broken = true;
            panel = true;
            status = "작동 중단 · LogOutput.log 확인";
            Logger.LogError(ex);
        }
        void Update() {
            if (!Application.isFocused) return;
            if (broken) {
                if (Input.GetKeyDown(KeyCode.F10) || Input.GetKeyDown(KeyCode.F8)) panel = false;
                return;
            }
            try { Tick(); } catch (Exception ex) { Stop(ex); }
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
        void Choose(int g) { group = g; index = step = 0; }
        void Tick() {
            if (Input.GetKeyDown(KeyCode.F8)) panel = !panel;
            if (Input.GetKeyDown(KeyCode.F10)) {
                ResetFlags();
                status = "회복 해제 · 추가량 초기화";
                panel = false;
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
            if (panel) {
                if (Input.GetKeyDown(KeyCode.F1)) Toggle(0);
                if (Input.GetKeyDown(KeyCode.F2)) Toggle(1);
                if (Input.GetKeyDown(KeyCode.F3)) Toggle(2);
                if (Input.GetKeyDown(KeyCode.F4)) Toggle(3);
                if (Input.GetKeyDown(KeyCode.F5)) tier = (tier + 1) % Mult.Length;
                if (Input.GetKeyDown(KeyCode.F6)) Choose((group+1)%Groups.Length);
                if (Input.GetKeyDown(KeyCode.F7)) index = (index+1)%Keys[group].Length;
                if (Input.GetKeyDown(KeyCode.F9)) step = (step+1)%Step.Length;
                if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) {
                    if (Input.GetKeyDown(KeyCode.Alpha1)) Give(0);
                    else if (Input.GetKeyDown(KeyCode.Alpha2)) Give(1);
                    else if (Input.GetKeyDown(KeyCode.Alpha3)) Give(2);
                    else if (Input.GetKeyDown(KeyCode.Alpha4)) Improve();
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
            return hit && Application.isFocused && panel && !broken;
        }
        void Draw() {
            Paint(new Rect(0,0,550,532),Ink);
            Paint(new Rect(0,0,550,3),Gold);
            Text(11,"강호  /  SOLO   0.2",title);
            if (Button(294,10,124,"F10  회복 해제")) { ResetFlags(); panel=false; return; }
            if (Button(424,10,106,"F8  접기")) { panel=false; return; }
            if (broken || current == null) { Text(60,status,box); return; }
            Text(49,"지속 회복     ·     창을 접어도 유지됩니다",label);
            for (int i=0;i<4;i++) {
                bool on = i==0 ? hp : i==1 ? mp : i==2 ? qg : energy;
                if (Button(20+129*i,81,123,"F"+(i+1)+"   "+Toggles[i]+(on?"  ON":"  OFF"),on))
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
                if (Button(20+(i%5)*103,303+(i/5)*37,98,Names[group][i],index==i)) index=i;
            for (int i=0;i<Step.Length;i++)
                if (Button(20+103*i,384,98,"+"+Step[i],step==i)) step=i;
            if (Button(20,425,510,"Ctrl + 4      "+Names[group][index]+"  +"+Step[step]+"  적용",true))
                Improve();
            Text(464,status,box);
            Text(495,"^ = Ctrl     ·     추가한 수치는 저장 후에도 남습니다.",label);
        }
        void OnGUI() {
            if (!panel || !Application.isFocused) return;
            var previous=GUI.matrix;
            int depth=GUI.depth;
            try {
                Styles();
                float s=Mathf.Min(1f,Mathf.Min(Screen.width/582f,Screen.height/568f));
                GUI.depth=-1000;
                GUI.matrix=Matrix4x4.TRS(new Vector3(14*s,16*s,0),Quaternion.identity,new Vector3(s,s,1));
                Draw();
            } catch (Exception ex) {
                Stop(ex);
                panel=false;
            } finally {
                GUI.matrix=previous;
                GUI.depth=depth;
            }
        }
    }
}
