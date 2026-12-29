using System;
using SweetPotato;
using UnityEngine;
namespace BepInEx {
 public class BepInPlugin:Attribute {public BepInPlugin(string a,string b,string c){}}
 public class BaseUnityPlugin {public void Destroy(object o){} public BaseUnityPlugin Logger=>this; public void LogError(Exception e){Console.WriteLine(e);} }
}
namespace UnityEngine {
 public enum KeyCode {F1,F2,F3,F4,F8,F10,LeftControl,RightControl,Alpha1,Alpha2,None}
 public static class Application {public static bool isFocused=true;}
 public static class Input {
  public static KeyCode down=KeyCode.None; public static bool ctrl;
  public static bool GetKeyDown(KeyCode k)=>k==down;
  public static bool GetKey(KeyCode k)=>ctrl;
 }
 public static class Time {public static float unscaledTime;}
 public class Color {public static Color white;}
 public class Font {public static Font CreateDynamicFontFromOSFont(string a,int i)=>null;}
 public enum TextAnchor {MiddleLeft}
 public enum EventType {Repaint}
 public class Event {public static Event current;public EventType type;}
 public class Rect {public Rect(int a,int b,int c,int d){}}
 public class GUIStyle {public GUIStyle(object a){}public GUIStyle normal=>this;public Color textColor;public Font font;public TextAnchor alignment;public int fontSize;}
 public class GUI {public static GUI skin; public object box; public static void Box(Rect x,string s,GUIStyle y){}}
}
namespace SweetPotato {
 public enum AttriType {HpMax=0,MpMax=1,FieldHp=2,FieldMp=3,FieldQingGong=33,Money=68,XiuWei=69,FieldJingLi=83,JingliMax=84,QingGongMax=89}
 public class WorldManager {public static WorldManager Instance;public PlayerEntity m_PlayerEntity;}
 public class PlayerController {public static PlayerController Instance;public PlayerEntity m_PlayerEntity;}
 public class PlayerEntity {public AttriManager m_AttriManager=new AttriManager();}
 public class AttriManager {
  public int[] a=new int[90];
  public int GetAttriResult(AttriType k,bool g,int i)=>a[(int)k];
  public void SetAttriField(AttriType k,int x,int l,int h,bool b){a[(int)k]=x;}
  public int ModAttriField(AttriType k,int x,bool b,int l,int h,bool p,bool c,bool i,bool j,bool f)=>a[(int)k]+=x;
 }
}
public class Tests {
 static JianghuSolo.Trainer t=new JianghuSolo.Trainer();
 static void tick(KeyCode key=KeyCode.None,bool ctrl=false,float step=0.2f) {
  Input.down=key;Input.ctrl=ctrl;Time.unscaledTime+=step;
  typeof(JianghuSolo.Trainer).GetMethod("Update",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(t,null);
 }
 static int count;
 static void check(bool b) {if(!b)throw new Exception("case "+count);count++;}
 public static void Main() {
  tick(KeyCode.F8);tick(KeyCode.F8);
  var p=new PlayerEntity();var a=p.m_AttriManager.a;
  PlayerController.Instance=new PlayerController{m_PlayerEntity=p};
  WorldManager.Instance=new WorldManager{m_PlayerEntity=p};
  a[0]=100;a[1]=123;a[89]=132;a[84]=78;a[2]=50;
  tick(KeyCode.F1);tick(KeyCode.Alpha1,true);check(a[2]==50&&a[68]==0);
  tick(KeyCode.F8);tick(KeyCode.F1);check(a[2]==100);
  tick(KeyCode.F2);check(a[3]==123);tick(KeyCode.F3);check(a[33]==132);
  tick(KeyCode.F4);check(a[83]==78);tick(KeyCode.Alpha1);check(a[68]==0);
  tick(KeyCode.Alpha1,true);tick();check(a[68]==1000);
  tick(KeyCode.Alpha2,true);check(a[69]==100);
  a[2]=0;tick();check(a[2]==0);a[2]=120;tick();check(a[2]==120);
  tick(KeyCode.F8);a[2]=3;tick();check(a[2]==100);
  tick(KeyCode.F10);a[2]=2;tick();check(a[2]==2);
  tick(KeyCode.F8);tick(KeyCode.F1);a[2]=1;
  WorldManager.Instance.m_PlayerEntity=null;tick(KeyCode.Alpha1,true);check(a[2]==1&&a[68]==1000);
  WorldManager.Instance.m_PlayerEntity=p;tick();check(a[2]==1);
  a[68]=int.MaxValue;tick(KeyCode.Alpha1,true);check(a[68]==int.MaxValue);
  Application.isFocused=false;tick(KeyCode.Alpha2,true);check(a[69]==100);
  Console.WriteLine("PASS "+count);
 }
}
