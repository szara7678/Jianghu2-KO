using System;
using SweetPotato;
using UnityEngine;
namespace BepInEx {
 public class BepInPlugin:Attribute {public BepInPlugin(string a,string b,string c){}}
 public class BaseUnityPlugin {public void Destroy(object o){} public BaseUnityPlugin Logger=>this; public void LogError(Exception e){Console.WriteLine(e);} }
}
namespace UnityEngine {
 public enum KeyCode {F1,F2,F3,F4,F8,F10,LeftControl,RightControl,Alpha1,Alpha2,Alpha3,Alpha4,F5,F6,F7,F9,None}
 public static class Application {public static bool isFocused=true;}
 public static class Input {
  public static KeyCode down=KeyCode.None; public static bool ctrl;
  public static bool GetKeyDown(KeyCode k)=>k==down;
  public static bool GetKey(KeyCode k)=>ctrl;
 }
 public static class Time {public static float unscaledTime;}
 public class Color {public static Color white; public Color(float r,float g,float b,float a){}}
 public class Font {public static Font CreateDynamicFontFromOSFont(string a,int i)=>null;}
 public enum TextAnchor {MiddleLeft,MiddleCenter}
 public class Event {public static Event current=new Event();public object mousePosition;}
 public class Rect {public Rect(float a,float b,float c,float d){}public bool Contains(object p)=>false;}
 public class GUIStyle {public GUIStyle(object a){}public GUIStyle normal=>this;public Color textColor;public Font font;public TextAnchor alignment;public int fontSize;public bool wordWrap;}
 public class Texture2D {public static Texture2D whiteTexture;}
 public class Vector3 {public Vector3(float a,float b,float c){}}
 public class Quaternion {public static Quaternion identity;}
 public class Matrix4x4 {public static Matrix4x4 TRS(Vector3 a,Quaternion b,Vector3 c)=>null;}
 public static class Screen {public static int width=1280,height=720;}
 public static class Mathf {public static float Min(float x,float y)=>Math.Min(x,y);}
 public class GUI {
  public static GUI skin=new GUI();public object label;
  public static Color color;public static Matrix4x4 matrix;public static int depth;
  public static string click;
  public static void DrawTexture(Rect r,Texture2D tex){}
  public static void Label(Rect r,string v,GUIStyle s){}
  public static bool Button(Rect r,string v,GUIStyle s) {if(click!=v)return false;click=null;return true;}
 }
}
namespace SweetPotato {
 public enum AttriType {HpMax=0,MpMax=1,FieldHp=2,FieldMp=3,FieldQingGong=33,Money=68,XiuWei=69,GanWu=70,FieldJingLi=83,JingliMax=84,QingGongMax=89,
 YuanQi=4,GenGu=5,JinGu=6,NeiXi=7,TiPo=8,ShenFa=10,ZhuanZhu=11,FuQi=12,KouCai=14,ShangDao=15,
 DaoFa=34,JianShu=35,BoJi=36,QiangGun=37,Anqi=38,YiDao=40,DuJi=41,DaoXue=42,FoXue=43,RuXue=44,BinXue=45,
 LianDan=50,LianQi=51,FengRen=53,NiangJiu=54,PenRen=55,BianKuang=56,CaiYao=57,QinYi=58,QiYi=59,ShuFa=60,HuaDao=61,ChuiDiao=63,DaLie=64,ZhongZhi=65}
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
 static void click(string s) {
  GUI.click=s;
  typeof(JianghuSolo.Trainer).GetMethod("OnGUI",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(t,null);
  if(GUI.click!=null)throw new Exception("missing button: "+s);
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
  Application.isFocused=true;
  a[68]=0;a[69]=0;
  for(int i=0;i<3;i++) tick(KeyCode.F5);
  tick(KeyCode.Alpha1,true);tick();check(a[68]==1000000);
  tick(KeyCode.Alpha2,true);check(a[69]==100000);
  tick(KeyCode.Alpha3,true);check(a[70]==100000);
  tick(KeyCode.F5);tick(KeyCode.Alpha1,true);check(a[68]==1001000);
  tick(KeyCode.Alpha3);check(a[70]==100000);
  int[][] targets={new[]{35,34,36,37,38},new[]{4,5,6,7,8,10,11,12,14,15},new[]{50,51,53,54,55,56,57,63,64,65},new[]{40,41,42,43,44,45,58,59,60,61}};
  foreach(var category in targets) {
   foreach(int k in category) {
    var before=(int[])a.Clone();
    tick(KeyCode.Alpha4,true);tick();
    before[k]+=1;
    check(System.Collections.Generic.EqualityComparer<string>.Default.Equals(string.Join(",",before),string.Join(",",a)));
    tick(KeyCode.F7);
   }
   tick(KeyCode.F6);
  }
  for(int i=0;i<4;i++)tick(KeyCode.F9);
  tick(KeyCode.Alpha4,true);check(a[35]==101);
  click("생활");click("요리");click("+50");click("Ctrl + 4      요리  +50  적용");check(a[55]==51);
  click("× 100");tick(KeyCode.Alpha1,true);check(a[68]==1101000);
  tick(KeyCode.F8);tick(KeyCode.Alpha4,true);check(a[55]==51);
  tick(KeyCode.F8);tick(KeyCode.F10);tick(KeyCode.F8);tick(KeyCode.Alpha1,true);check(a[68]==1102000);
  tick(KeyCode.Alpha4,true);check(a[35]==102);
  tick(KeyCode.F1);tick(KeyCode.F5);
  var q=new PlayerEntity();var b=q.m_AttriManager.a;b[0]=140;b[2]=77;
  PlayerController.Instance.m_PlayerEntity=q;WorldManager.Instance.m_PlayerEntity=q;
  tick();tick(KeyCode.Alpha1,true);check(b[2]==77&&b[68]==1000);
  b[69]=-10;tick(KeyCode.Alpha2,true);check(b[69]==-10);
  tick(KeyCode.F10);tick(KeyCode.Alpha1,true);check(b[68]==1000);
  Console.WriteLine("PASS "+count);
 }
}

