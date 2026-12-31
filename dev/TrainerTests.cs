using System;
using System.Collections.Generic;
using System.IO;
using SweetPotato;
using UnityEngine;
public class ItemPrototype {
 public static Dictionary<long,ItemPrototype> mTemplateList=new Dictionary<long,ItemPrototype>();
 public long wordentrygroup; public int wordentrycountMax,partType,randomattricount;public long itemId,nameId,attributeId;public string miscvalue2;public int levelPro=16;public int type,subType,quality,overlapMax;public string name;
 public static string GetNameStr(ItemPrototype p,bool color)=>p.name;
 public static void Add(long id,int t,int sub,string name,int limit=99999,int quality=14,long key=-1) {
  mTemplateList[id]=new ItemPrototype{itemId=id,type=t,subType=sub,nameId=key<0?id:key,name=name,overlapMax=limit,quality=quality};
 }
}
public class ItemEquip {
 public static Dictionary<long,ItemEquip> mTemplateList=new Dictionary<long,ItemEquip>();
 public uint subTypeId;
}
public class FormulaBaseAttri {
 public static Dictionary<long,List<FormulaBaseAttri>> mTemplateGroupList=new Dictionary<long,List<FormulaBaseAttri>>();
 public int rate,attriType,maxRandom,minRandom;
}
public static class BaseProbability {
 public static Dictionary<int,Dictionary<int,int>> db=new Dictionary<int,Dictionary<int,int>>{
 {1,new Dictionary<int,int>{{0,1000},{1,2000},{2,5000}}},
 {10,new Dictionary<int,int>{{0,10000}}},
 {11,new Dictionary<int,int>{{1,10000}}},
 {12,new Dictionary<int,int>{{2,10000}}},
 {13,new Dictionary<int,int>{{3,10000}}},
 {14,new Dictionary<int,int>{{4,10000}}},
 {15,new Dictionary<int,int>{{5,10000}}},
 {16,new Dictionary<int,int>{{6,10000}}},
 {17,new Dictionary<int,int>{{7,10000}}},
 {18,new Dictionary<int,int>{{8,10000}}},
 {19,new Dictionary<int,int>{{9,10000}}},
 {20,new Dictionary<int,int>{{0,8000},{1,2000}}},
 {21,new Dictionary<int,int>{{0,6500},{1,3000},{2,500}}},
 {22,new Dictionary<int,int>{{1,8000},{2,2000}}},
 {23,new Dictionary<int,int>{{2,8000},{3,2000}}},
 {24,new Dictionary<int,int>{{2,5000},{3,4500},{4,500}}},
 {25,new Dictionary<int,int>{{3,7000},{4,3000}}},
 {26,new Dictionary<int,int>{{4,7000},{5,3000}}},
 {27,new Dictionary<int,int>{{4,8000},{5,1700},{6,300}}},
 {28,new Dictionary<int,int>{{5,9500},{6,500}}},
 {29,new Dictionary<int,int>{{0,4000},{1,3000},{2,1200},{3,800},{4,500},{5,300},{6,200}}},
 {30,new Dictionary<int,int>{{1,4000},{2,3000},{3,2000},{4,1000}}},
 {1000,new Dictionary<int,int>{{0,4500},{1,2500},{2,1650},{3,1050},{4,300}}},
 {1001,new Dictionary<int,int>{{0,4500},{1,3000},{2,2500}}},
 {1002,new Dictionary<int,int>{{0,4500},{1,2500},{2,1650},{3,1350}}},
 {1003,new Dictionary<int,int>{{1,4800},{2,2950},{3,1650},{4,600}}},
 {1004,new Dictionary<int,int>{{2,5400},{3,2850},{4,1750}}},
 {1005,new Dictionary<int,int>{{3,6750},{4,3250}}},

 };
 public static Dictionary<int,int> GetRatioDic(int k)=>db.ContainsKey(k)?db[k]:null;
}
public class WordEntryType {
 public int partType,wordfunction;
 public static WordEntryType GetWordEntryType(int i)=>null;
}
public class AnswerViewNew {
 public static bool IsMatchAnswerExtraConditions(object c,object r)=>false;
}
public class WordEntry {
 public static Dictionary<long,List<WordEntry>> table=new Dictionary<long,List<WordEntry>>();
 public static List<WordEntry> GetWordEntryByGroup(long g)=>table.ContainsKey(g)?table[g]:null;
 public long id,groupId;public int worldType,min,max,quality,rate,ratetype;
 public object condition;public string name;public WordEntryType wordEntryType;
}
public class WordEntryItem {
 public long id;public int value;
 public WordEntryItem(long key,int v){id=key;value=v;}
 public string Name_NOS()=>"<color=red>옵션</color>";
 public string Description_NOSNew(bool b)=>Name_NOS()+value;
}
public class Item {
 public long m_pProtoId;
 public int m_Quality,m_Level;
 public Dictionary<int,int> m_BaseAttri=new Dictionary<int,int>();
 public List<WordEntryItem> m_WordEntryList=new List<WordEntryItem>();
 public void CreateData(int q,int lv){m_Quality=q;m_Level=lv;m_BaseAttri.Clear();m_WordEntryList.Clear();}
 public void ReplaceWordItem(List<WordEntryItem> w){m_WordEntryList.Clear();m_WordEntryList.AddRange(w);}
}
public class ItemStorage {
 public List<Item> m_ItemLocker=new List<Item>();public Item reuse;
 public bool full;public int calls;public long last;
 public Dictionary<long,int> bag=new Dictionary<long,int>();
 public int GetItemCount(long id,bool eq)=>bag.ContainsKey(id)?bag[id]:0;
 public bool CheckCanCreateAndAddByItemId(long id,int n)=>!full;
 public Item CreateAndAddByItemId(long id,int n,bool popup,int w,int q) {
  calls++;last=id;bag[id]=GetItemCount(id,false)+n;
  if(reuse!=null)return reuse;
  var it=new Item{m_pProtoId=id,m_Quality=q};m_ItemLocker.Add(it);return it;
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
  public static List<string> labels=new List<string>(); public static List<string> buttons=new List<string>();
  public static void SetNextControlName(string id){control=id;}
  public static void FocusControl(string id){focus=id;}
  public static string GetNameOfFocusedControl()=>focus;
  public static string TextField(Rect r,string v,GUIStyle s) {
    if (pending!=control) return v; focus=control; pending=null; return input;
  }
  public static Color color;public static Matrix4x4 matrix;public static int depth;
  public static string click;
  public static void DrawTexture(Rect r,Texture2D tex){}
  public static void Label(Rect r,string v,GUIStyle s){labels.Add(v);}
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
  GUI.labels.Clear();GUI.buttons.Clear();GUI.click=s;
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
  click("비급 · 아이템 검색");click("번호순");click("다음");check(find("8")!=null);click("이전");check(find("1")!=null);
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
  click("회복 · 능력치");q.m_AttriManager.a[89]=900;q.m_AttriManager.a[33]=123;
  click("현재 경공 입력");edit("target","901");click("현재 경공 값 설정");check(q.m_AttriManager.a[33]==123);
  click("F3   경공  OFF");edit("target","345");click("현재 경공 값 설정");tick();
  check(q.m_AttriManager.a[33]==345 && q.m_AttriManager.a[89]==900);
  click("비급 · 아이템 검색");
  foreach(var path in args) {
   ItemPrototype.mTemplateList=new Dictionary<long,ItemPrototype>();
   ItemEquip.mTemplateList.Clear();FormulaBaseAttri.mTemplateGroupList.Clear();
   foreach(var l in File.ReadAllLines(Path.ChangeExtension(path,"stats"))) {
    var kv=l.Split('\t');var table=new List<FormulaBaseAttri>();
    foreach(string pack in kv[1].Split(';')) {
     string[] a1=pack.Split(',');
     table.Add(new FormulaBaseAttri{rate=int.Parse(a1[0]),attriType=int.Parse(a1[1]),minRandom=int.Parse(a1[2]),maxRandom=int.Parse(a1[3])});
    }
    FormulaBaseAttri.mTemplateGroupList.Add(long.Parse(kv[0]),table);
   }
   int expected=0;
   foreach(string line in File.ReadAllLines(path)) {
    string[] r=line.Split('\t');
    if (r.Length!=11)throw new Exception("invalid test row");
    ItemPrototype.Add(long.Parse(r[0]),int.Parse(r[1]),int.Parse(r[2]),r[6],int.Parse(r[4]),int.Parse(r[3]),long.Parse(r[5]));
    long id=long.Parse(r[0]);
    var proto=ItemPrototype.mTemplateList[id];proto.levelPro=int.Parse(r[7]);proto.miscvalue2=r[8];proto.attributeId=long.Parse(r[9]);
    if(r[10]!="-1")ItemEquip.mTemplateList[id]=new ItemEquip{subTypeId=uint.Parse(r[10])};
    if(r[6]!="" && r[5]!="0")expected++;
   }
   WordEntry.table.Clear();
   foreach(string line in File.ReadAllLines(Path.ChangeExtension(path,"gear"))){
    var r=line.Split('\t');var pr=ItemPrototype.mTemplateList[long.Parse(r[0])];
    pr.wordentrygroup=long.Parse(r[1]);pr.wordentrycountMax=int.Parse(r[2]);pr.partType=int.Parse(r[3]);
   }
   foreach(string line in File.ReadAllLines(Path.ChangeExtension(path,"affix"))){
    var r=line.Split('\t');
    var w=new WordEntry{id=long.Parse(r[0]),worldType=int.Parse(r[1]),groupId=long.Parse(r[2]),ratetype=int.Parse(r[3]),rate=int.Parse(r[4]),
     min=int.Parse(r[5]),max=int.Parse(r[6]),condition=r[7]=="0"?null:new object(),quality=int.Parse(r[8]),
     wordEntryType=new WordEntryType{wordfunction=int.Parse(r[9]),partType=int.Parse(r[10])},name=r[11]};
    if(!WordEntry.table.ContainsKey(w.groupId))WordEntry.table[w.groupId]=new List<WordEntry>();
    WordEntry.table[w.groupId].Add(w);
   }
   click("갱신");click("지우기");
   var rows=(System.Collections.IList)typeof(JianghuSolo.Trainer).GetField("matches",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(t);
   Console.WriteLine(path+" indexed "+rows.Count+" / "+ItemPrototype.mTemplateList.Count);
   check(expected==rows.Count);
   edit("query","신행백변");check(rows.Count==1 && find("54601")!=null);select("54601");
   int prev=bag.calls;click("가방에 추가");check(bag.last==54601 && bag.calls==prev+1);
   edit("query","태극검");click("비급·경공");check(find("34042")!=null);
   click("전체");edit("query","철광석");click("재료");check(find("5002")!=null);
   click("지우기");click("이동 추천");check(find("18100")!=null || rows.Count>=8);
   check(rows.Count==10);edit("query","초상비");check(find("54058")!=null);
   click("지우기");click("비급·경공");click("창곤 비급");click("품질 높은순");
   check(find("34216")!=null && find("34216").Contains("품질 7"));
   click("모두");click("격투 비급");check(find("34330")!=null);
   click("장비");click("검");click("외공순");
   bool dark=path.Contains("dangmo");
   if(dark)check(find("2701200")!=null && find("2701200").Contains("43581"));
   else check(GUI.buttons.Find(v=>v.Contains("    검    외공 ")).EndsWith("2212"));
   if(!dark){edit("query","100017");check(find("100017").Contains("2212"));edit("query","");}
   click("장비");click("갑옷");click("기혈순");check(rows.Count>0);
   edit("query","50620");check(find("50620")!=null);
   click("지우기");click("장비");edit("query","37009");check(find("37009").Contains("1~5"));
   select("37009");check(GUI.labels.Exists(l=>l.Contains("확률 3%")));
   click("모든 품질");check(rows.Count==0);
   click("고정 품질");edit("query","50569");check(find("50569")!=null);
   click("고정 5 이상");check(rows.Count==0);
   click("무작위 품질");check(find("50569")!=null);
   click("지우기");click("재료");click("광물");click("추천만 보기");check(rows.Count==3 && find("5045")!=null);
   click("지우기");click("소비");click("단약");edit("query","재사용");check(find("18175")!=null);
   click("지우기");click("번호순");edit("jump","3");click("쪽 이동");refresh();
   check(GUI.labels.Exists(l=>l.Contains("3 / ")));
   click("이름순");click("단계 높은순");click("내공순");click("품질 높은순");
   check(expected==rows.Count);
   click("지우기");click("경공 회복약");
   check(rows.Count==4 && find("18095")!=null && find("18096")!=null && find("18097")!=null && find("18100")==null);
   click("지우기");click("장비");click("품질 낮은순");
   check(GUI.buttons.Exists(s=>s.Contains("품질 1")));
   click("단계 낮은순");click("품질 전체");click("단계 전체");
   check(rows.Count>0 && GUI.buttons.Exists(s=>s.Contains("Lv.1")));
   click("지우기");edit("query","50569");select("50569");click("가방에 추가");
   var old=bag.m_ItemLocker[bag.m_ItemLocker.Count-1];
   click("장비 맞춤 설정");click("전체 최대");refresh();
   int topCount=GUI.buttons.FindAll(s=>s=="빼기").Count+1;
   Console.WriteLine("50569 slots "+topCount);
   int expectedSlots=path.Contains("xiane")?6:7;check(topCount==expectedSlots);
   int price=bag.calls;bag.full=true;click("설정 장비 1개 추가");check(price==bag.calls);bag.full=false;
   click("설정 장비 1개 추가");check(price+1==bag.calls);
   var newGear=bag.m_ItemLocker[bag.m_ItemLocker.Count-1];
   check(newGear.m_Quality==4 && newGear.m_Level==6 && old.m_Quality==-1 && newGear!=old);
   var eq=ItemPrototype.mTemplateList[50569];
   var formula=FormulaBaseAttri.mTemplateGroupList[eq.attributeId].Find(r=>r.rate==75 && r.attriType==20);
   check(newGear.m_BaseAttri[20]==Math.Max(formula.minRandom,formula.maxRandom-1));
   check(newGear.m_WordEntryList.Count==expectedSlots && newGear.m_WordEntryList[0].id==8007000);
   var available=WordEntry.table[eq.wordentrygroup];
   foreach(var row in newGear.m_WordEntryList){
    var opt=available.Find(x=>x.id==row.id);
    check(row.value==Math.Max(opt.min,opt.max) && opt.wordEntryType.partType==eq.partType);
   }
   click("3 정교");click("Lv.4");click("선택 초기화");refresh();
   string manual=GUI.buttons.Find(s=>s.StartsWith("등급 ") && s.Contains("#"));
   click(manual);var key1=manual.Split('#')[1];var chosen=available.Find(r=>r.id==long.Parse(key1));
   edit("roll"+key1,"999999");click("설정 장비 1개 추가");check(bag.calls==price+1);
   edit("roll"+key1,chosen.min.ToString());
   chosen.condition=new object();click("설정 장비 1개 추가");check(bag.calls==price+1);chosen.condition=null;
   click("설정 장비 1개 추가");check(bag.calls==price+2);
   var direct=bag.m_ItemLocker[bag.m_ItemLocker.Count-1];
   check(direct.m_Quality==2 && direct.m_Level==3 && direct.m_WordEntryList.Count==2 && direct.m_WordEntryList[1].value==chosen.min);
   bag.reuse=direct;click("전체 최대");click("설정 장비 1개 추가");check(direct.m_Level==3 && direct.m_WordEntryList.Count==2);bag.reuse=null;
   click("1 열등");click("설정 장비 1개 추가");check(bag.m_ItemLocker[bag.m_ItemLocker.Count-1].m_WordEntryList.Count==0);
   click("목록으로");click("지우기");edit("query","37009");select("37009");click("장비 맞춤 설정");click("전체 최대");click("설정 장비 1개 추가");
   var plain=bag.m_ItemLocker[bag.m_ItemLocker.Count-1];
   check(plain.m_pProtoId==37009 && plain.m_WordEntryList.Count==0 && plain.m_Quality==4 && plain.m_Level==6);
   click("목록으로");click("지우기");
   if(dark){
    edit("query","2701200");select("2701200");click("장비 맞춤 설정");click("전체 최대");
    click("Lv.3");click("설정 장비 1개 추가");
    var sword=bag.m_ItemLocker[bag.m_ItemLocker.Count-1];
    check(sword.m_pProtoId==2701200 && sword.m_Level==6 && sword.m_BaseAttri[20]==43581 && sword.m_WordEntryList.Count==8);
    click("목록으로");click("지우기");
   }
   click("장비");
   foreach(var order in new[]{"품질 높은순","품질 낮은순","단계 높은순","단계 낮은순"}){
    click(order);int prevRank=0;bool sorted=true;
    foreach(var obj in rows){
     var band=obj.GetType().GetField(order.StartsWith("품질")?"q":"lv").GetValue(obj);
     int rank=(int)band.GetType().GetField("min").GetValue(band);
     if(rank==0)continue;
     if(prevRank>0 && (order.EndsWith("낮은순")?prevRank>rank:prevRank<rank))sorted=false;
     prevRank=rank;
    }
    check(sorted && prevRank>0);
   }
   click("지우기");
   click("지우기");click("추천만 보기");Console.WriteLine("Picks "+rows.Count);check(rows.Count>=65);
   click("지우기");
   foreach(string category in new[]{"비급·경공","장비","재료","소비","기타"}) {
     click(category);
     var sub=(List<string>)typeof(JianghuSolo.Trainer).GetField("subs",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(t);
     Console.Write(category+" "+sub.Count+" ");check(sub.Count<=17);
   }
   Console.WriteLine();
   click("지우기");
   if(Environment.GetEnvironmentVariable("EXPORT_CATALOG")=="1") {
    using(var writer=new StreamWriter(path+".list")) {
     foreach(var entry in rows) {
      var type=entry.GetType();
      string line="";
      foreach(var field in new[]{"id","name","kind","category","outer","inner","life","tip"})line+=type.GetField(field).GetValue(entry)+"\t";
      foreach(var field in new[]{"q","lv"}) {
       var band=type.GetField(field).GetValue(entry);
       foreach(var value in new[]{"min","max","chance"})line+=band.GetType().GetField(value).GetValue(band)+"\t";
      }
      writer.WriteLine(line.TrimEnd());
     }
    }
   }
  }
  Console.WriteLine("PASS "+count);
 }
}

