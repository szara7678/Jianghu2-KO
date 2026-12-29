// Steam 下一站江湖Ⅱ 1.1.51(95) | Optional offline single-player BepInEx 5 plug-in
using System;
using BepInEx;
using SweetPotato;
using UnityEngine;

namespace JianghuSolo {
    [BepInPlugin("ko.jianghu2.solo", "Jianghu Solo", "0.1.0")]
    public sealed class Trainer : BaseUnityPlugin {
        bool panel, hp, mp, qg, energy;
        PlayerEntity current;
        float next;
        string status = "게임에 들어간 뒤 사용하세요";
        GUIStyle style;
        Font font;
        bool broken;

        void ResetFlags() {
            hp = mp = qg = energy = false;
        }

        void OnDisable() {
            ResetFlags();
            current = null;
            panel = false;
            if (font != null) Destroy(font);
            style = null;
        }

        void Update() {
            if (!Application.isFocused) return;
            if (broken) {
                if (Input.GetKeyDown(KeyCode.F10) || Input.GetKeyDown(KeyCode.F8)) panel = false;
                return;
            }
            try {
                Tick();
            } catch (Exception ex) {
                ResetFlags();
                broken = true;
                panel = true;
                status = "작동 중단 · LogOutput.log 확인";
                Logger.LogError(ex);
            }
        }

        static int Value(AttriManager m, AttriType key) {
            return m.GetAttriResult(key, true, 0);
        }

        static void Fill(AttriManager m, AttriType key, AttriType cap) {
            int limit = Value(m, cap), value = Value(m, key);
            if (value >= 0 && limit > value && (key != AttriType.FieldHp || value > 0))
                m.SetAttriField(key, limit, -1, -1, false);
        }

        void Grant(AttriManager m, AttriType key, int amount, string label) {
            int before = Value(m, key);
            if (before < 0 || before > int.MaxValue - amount) {
                status = "수치 범위 확인 필요";
                return;
            }
            m.ModAttriField(key, amount, true, -1, -1, true, false, false, true, false);
            status = label + "  " + before + " → " + Value(m, key);
        }

        void Tick() {
            if (Input.GetKeyDown(KeyCode.F8)) panel = !panel;
            if (Input.GetKeyDown(KeyCode.F10)) {
                ResetFlags();
                status = "지속 회복 해제";
                panel = false;
                return;
            }
            if (!panel && !hp && !mp && !qg && !energy) return;
            var controller = PlayerController.Instance;
            var world = WorldManager.Instance;
            var p = controller == null ? null : controller.m_PlayerEntity;
            if (p == null || world == null || !ReferenceEquals(p, world.m_PlayerEntity) || p.m_AttriManager == null) {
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
            var m = p.m_AttriManager;
            if (panel) {
                if (Input.GetKeyDown(KeyCode.F1)) hp = !hp;
                if (Input.GetKeyDown(KeyCode.F2)) mp = !mp;
                if (Input.GetKeyDown(KeyCode.F3)) qg = !qg;
                if (Input.GetKeyDown(KeyCode.F4)) energy = !energy;
                bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
                if (ctrl && Input.GetKeyDown(KeyCode.Alpha1)) Grant(m, AttriType.Money, 1000, "소지금");
                if (ctrl && Input.GetKeyDown(KeyCode.Alpha2)) Grant(m, AttriType.XiuWei, 100, "수련치");
            }
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + 0.12f;
            if (hp) Fill(m, AttriType.FieldHp, AttriType.HpMax);
            if (mp) Fill(m, AttriType.FieldMp, AttriType.MpMax);
            if (qg) Fill(m, AttriType.FieldQingGong, AttriType.QingGongMax);
            if (energy) Fill(m, AttriType.FieldJingLi, AttriType.JingliMax);
        }

        string Flag(bool on) { return on ? "ON" : "OFF"; }
        void OnGUI() {
            if (!panel || Event.current.type != EventType.Repaint) return;
            if (style == null) {
                style = new GUIStyle(GUI.skin.box);
                style.alignment = TextAnchor.MiddleLeft;
                style.fontSize = 17;
                style.normal.textColor = Color.white;
                font = Font.CreateDynamicFontFromOSFont("Malgun Gothic",17);
                if (font != null) style.font = font;
            }
            GUI.Box(new Rect(16,68,395,238),
                "  강호  |  SOLO 0.1                F8  접기\n\n" +
                "  F1  기혈 회복   " + Flag(hp) + "       F2  진기 회복   " + Flag(mp) +
                "\n  F3  경공 회복   " + Flag(qg) + "       F4  활력 회복   " + Flag(energy) +
                "\n\n  Ctrl+1   소지금 +1,000    Ctrl+2   수련치 +100" +
                "\n  F10  회복 모두 해제 및 닫기\n\n  " + status, style);
        }
    }
}
