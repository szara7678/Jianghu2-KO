using System;
using System.Collections.Generic;
using System.IO;
using SweetPotato;
using UnityEngine;
public class ItemPrototype {
 public static Dictionary<long,ItemPrototype> mTemplateList=new Dictionary<long,ItemPrototype>();
 public long itemId,nameId;public int type,subType,quality,overlapMax;public string name;
 public static string GetNameStr(ItemPrototype p,bool color)=>p.name;
 public static void Add(long id,int t,int sub,string name,int limit=99999,int quality=14,long key=-1) {
  mTemplateList[id]=new ItemPrototype{itemId=id,type=t,subType=sub,nameId=key<0?id:key,name=name,overlapMax=limit,quality=quality};
 }
}
public class ItemStorage {
 public bool full;public int calls;public long last;
 public Dictionary<long,int> bag=new Dictionary<long,int>();
 public int GetItemCount(long id,bool eq)=>bag.ContainsKey(id)?bag[id]:0;
 public bool CheckCanCreateAndAddByItemId(long id,int n)=>!full;
 public void CreateAndAddByItemId(long id,int n,bool popup,int w,int q) {
  calls++;last=id;bag[id]=GetItemCount(id,false)+n;
 }
}
namespace BepInEx {
 public class BepInPlugin:Attribute {public BepInPlugin(string a,string b,string c){}}
 public class BaseUnityPlugin {public void Destroy(object o){} public BaseUnityPlugin Logger=>this; public void LogError(Exception e){Console.WriteLine(e);} }
}
namespace UnityEngine {
 public enum CursorLockMode{None,Locked}
 public static class Cursor {public static CursorLockMode lockState=CursorLockMode.Locked;public static bool visible;}
 public enum IMECompositionMode{Auto,On}
 public static class GUIUtility {public static string systemCopyBuffer;}
 public enum KeyCode {F1,F2,F3,F4,F8,F10,LeftControl,RightControl,Alpha1,Alpha2,Alpha3,Alpha4,F5,F6,F7,F9,None}
 public static class Application {public static bool isFocused=true;}
 public static class Input {
  public static IMECompositionMode imeCompositionMode; public static KeyCode down=KeyCode.None; public static bool ctrl;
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
  public static GUI skin=new GUI();public object label,textField;
  public static string pending,focus,input,control;
  public static List<string> buttons=new List<string>();
  public static void SetNextControlName(string id){control=id;}
  public static void FocusControl(string id){focus=id;}
  public static string GetNameOfFocusedControl()=>focus;
  public static string TextField(Rect r,string v,GUIStyle s) {
    if (pending!=control) return v; focus=control; pending=null; return input;
  }
  public static Color color;public static Matrix4x4 matrix;public static int depth;
  public static string click;
  public static void DrawTexture(Rect r,Texture2D tex){}
  public static void Label(Rect r,string v,GUIStyle s){}
  public static bool Button(Rect r,string v,GUIStyle s) {buttons.Add(v);if(click!=v)return false;click=null;return true;}
 }
}
namespace SweetPotato {
 public enum AttriType {HpMax=0,MpMax=1,FieldHp=2,FieldMp=3,FieldQingGong=33,Money=68,XiuWei=69,GanWu=70,FieldJingLi=83,JingliMax=84,QingGongMax=89,
 YuanQi=4,GenGu=5,JinGu=6,NeiXi=7,TiPo=8,ShenFa=10,ZhuanZhu=11,FuQi=12,KouCai=14,ShangDao=15,
 DaoFa=34,JianShu=35,BoJi=36,QiangGun=37,Anqi=38,YiDao=40,DuJi=41,DaoXue=42,FoXue=43,RuXue=44,BinXue=45,
 LianDan=50,LianQi=51,FengRen=53,NiangJiu=54,PenRen=55,BianKuang=56,CaiYao=57,QinYi=58,QiYi=59,ShuFa=60,HuaDao=61,ChuiDiao=63,DaLie=64,ZhongZhi=65}
 public class WorldManager {public static WorldManager Instance;public PlayerEntity m_PlayerEntity;}
 public class PlayerController {public static PlayerController Instance;public PlayerEntity m_PlayerEntity;}
 public class PlayerEntity { public ItemStorage m_itemStorage=new ItemStorage();public AttriManager m_AttriManager=new AttriManager();}
 public class AttriManager {
  public Dictionary<byte,Dictionary<short,int>> m_value=new Dictionary<byte,Dictionary<short,int>>{{0,new Dictionary<short,int>()}};public int[] a=new int[90];
  public int GetAttriResult(AttriType k,bool g,int i)=>a[(int)k];
  public void SetAttriField(AttriType k,int x,int l,int h,bool b){m_value[0][(short)k]=x;a[(int)k]=x;}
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
  GUI.buttons.Clear();GUI.click=s;
  typeof(JianghuSolo.Trainer).GetMethod("OnGUI",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(t,null);
  if(GUI.click!=null)throw new Exception("missing button: "+s);
 }
 static int count;
 static void check(bool b) {if(!b)throw new Exception("case "+count);count++;}
 static void edit(string id,string value) {GUI.input=value;GUI.pending="js_"+id;click(null);if(GUI.pending!=null)throw new Exception("missing input: "+id);}
 static string find(string start) { return GUI.buttons.Find(v=>v.StartsWith(start+"    ",StringComparison.Ordinal)); }
 static void select(string start) { var s=find(start);if(s==null)throw new Exception("missing item "+start);click(s); }
 static void refresh() {click(null);}
 public static void Main(string[] args) {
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
  tick(KeyCode.F8);check(Cursor.visible && Cursor.lockState==CursorLockMode.None);
  foreach(var category in targets) {
   foreach(int key in category) {
    edit("target","347");
    string apply=GUI.buttons.Find(v=>v.EndsWith(" 값 설정"));
    int[] original=(int[])b.Clone();
    click(apply);original[key]=347;
    check(string.Join(",",original)==string.Join(",",b));
    edit("target","23");click(apply);check(b[key]==23);
    tick(KeyCode.F7);
   }
   tick(KeyCode.F6);
  }
  foreach(var invalid in new[]{"-1"," 1","500.3","1,123","문자","10000","9999999999999",""}) {
    edit("target",invalid);click("검술 값 설정");check(b[35]==23);
  }
  edit("target","0");click("검술 값 설정");check(b[35]==0);
  edit("target","9999");click("검술 값 설정");check(b[35]==9999);
  string[] res={"소지금","수련치","깨달음"};
  for(int k=0;k<3;k++){click(res[k]);edit("target","12345678");click(res[k]+" 값 설정");check(b[68+k]==12345678);}
  click("검술");edit("target","42");tick(KeyCode.Alpha1,true);check(b[68]==12345678);
  click("도법");click("도법 값 설정");check(b[34]==23);
  var bag=q.m_itemStorage;
  ItemPrototype.Add(54601,3,15,"신행백변");
  ItemPrototype.Add(6100960,3,15,"",0);
  ItemPrototype.Add(34042,4,15,"태극검");
  ItemPrototype.Add(5002,3,2,"철광석");
  ItemPrototype.Add(77016,2,2,"철광석");
  ItemPrototype.Add(80001,1,1,"검",1);
  for(int i=1;i<=18;i++)ItemPrototype.Add(i,4,4,"음식"+i);
  click("비급 · 아이템 검색");click("다음");check(find("8")!=null);click("이전");check(find("1")!=null);
  click("신행백변");check(find("54601")!=null && find("6100960")==null);
  select("54601");check(bag.calls==0);click("가방에 추가");check(bag.last==54601 && bag.bag[54601]==1);
  edit("query","신 행 백");select("54601");edit("qty","5");click("가방에 추가");check(bag.bag[54601]==6);
  foreach(var bad in new[]{"","0","1000","-5","1.5","10000000000"}) {edit("qty",bad);click("가방에 추가");check(bag.calls==2);}
  edit("qty","1");bag.full=true;click("가방에 추가");check(bag.calls==2);bag.full=false;
  edit("query","34042");select("34042");click("가방에 추가");check(bag.last==34042);
  edit("query","태극");click("재료");check(find("34042")==null);click("비급·경공");check(find("34042")!=null);
  GUIUtility.systemCopyBuffer="철 광석";click("붙여넣기");click("전체");check(find("5002")!=null && find("77016")!=null);
  select("5002");click("99");click("가방에 추가");check(bag.bag[5002]==99);
  select("77016");click("가방에 추가");check(bag.last==5002);click("임무 영향 확인 · 지급");check(bag.last==77016);
  edit("query","80001");select("80001");click("10");click("가방에 추가");check(!bag.bag.ContainsKey(80001));
  click("1");ItemPrototype.Add(80001,1,1,"다른 검",1);click("가방에 추가");check(!bag.bag.ContainsKey(80001));
  refresh();edit("query","신행");select("54601");WorldManager.Instance.m_PlayerEntity=null;click("가방에 추가");check(bag.bag[54601]==6);
  WorldManager.Instance.m_PlayerEntity=q;
  tick(KeyCode.F10);check(!Cursor.visible && Cursor.lockState==CursorLockMode.Locked && Input.imeCompositionMode==IMECompositionMode.Auto);
  tick(KeyCode.F8);click("비급 · 아이템 검색");
  foreach(var path in args) {
   ItemPrototype.mTemplateList=new Dictionary<long,ItemPrototype>();
   int expected=0;
   foreach(string line in File.ReadAllLines(path)) {
    string[] r=line.Split('\t');
    if (r.Length!=7)throw new Exception("invalid test row");
    ItemPrototype.Add(long.Parse(r[0]),int.Parse(r[1]),int.Parse(r[2]),r[6],int.Parse(r[4]),int.Parse(r[3]),long.Parse(r[5]));
    if(r[6]!="" && r[5]!="0")expected++;
   }
   click("갱신");click("지우기");
   var rows=(System.Collections.IList)typeof(JianghuSolo.Trainer).GetField("matches",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(t);
   Console.WriteLine(path+" indexed "+rows.Count+" / "+ItemPrototype.mTemplateList.Count);
   check(expected==rows.Count);
   edit("query","신행백변");check(rows.Count==1 && find("54601")!=null);select("54601");
   int prev=bag.calls;click("가방에 추가");check(bag.last==54601 && bag.calls==prev+1);
   edit("query","태극검");click("비급·경공");check(find("34042")!=null);
   click("전체");edit("query","철광석");click("재료");check(find("5002")!=null);
  }
  Console.WriteLine("PASS "+count);
 }
}

