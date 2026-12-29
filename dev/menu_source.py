"""Developer reference for the v1.2/v1.3 menu DLL.
Use pythonnet with Mono.Cecil from the original extracted 0511 BepinEx folder.
Run from that folder. Output is placed in the current folder, outside plugins.
"""
import os, clr
clr.AddReference(os.path.abspath("core/Mono.Cecil.dll"))
from Mono.Cecil import *
from Mono.Cecil.Cil import *
import System
m=ModuleDefinition.CreateModule("JianghuKo.dll",ModuleKind.Dll)
m.Assembly.Name.Name='JianghuKo'
syslib=AssemblyNameReference.Parse("System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");m.AssemblyReferences.Add(syslib)
def typ(s):
 ns,n=s.rsplit('.',1);return TypeReference(ns,n,m,syslib if n=="Regex" else m.TypeSystem.CoreLibrary)
v,s,b,i,o=m.TypeSystem.Void,m.TypeSystem.String,m.TypeSystem.Boolean,m.TypeSystem.Int32,m.TypeSystem.Object
ht=typ('System.Collections.Hashtable');file=typ('System.IO.File');path=typ('System.IO.Path');rd=typ('System.IO.StreamReader');wr=typ('System.IO.StreamWriter');disp=typ('System.IDisposable')
def ref(t,name,ret,*params,inst=True):
 a=MethodReference(name,ret,t);a.HasThis=inst
 for x in params:a.Parameters.Add(ParameterDefinition(x))
 return a
def sta(*args):return ref(*args,inst=False)
t=TypeDefinition('JianghuKo','Bridge',TypeAttributes.Public|TypeAttributes.Abstract|TypeAttributes.Sealed,o);m.Types.Add(t)
def method(name,ret,*params):
 global d,il,labels
 d=MethodDefinition(name,MethodAttributes.Public|MethodAttributes.Static,ret)
 for a in params:d.Parameters.Add(ParameterDefinition(a))
 t.Methods.Add(d);il=d.Body.GetILProcessor();d.Body.InitLocals=True;labels={};return d
def var(a):
 x=VariableDefinition(a);d.Body.Variables.Add(x);return x
def label(x):
 if x not in labels:labels[x]=il.Create(OpCodes.Nop)
 return labels[x]
def emit(*args):
 for x in args:
  if type(x)==tuple:
   op,y=x
   if type(y)==str:y=System.String(y) if op=='Ldstr' else label(y)
   il.Emit(getattr(OpCodes,op),y)
  elif x.endswith(':'):il.Append(label(x[:-1]))
  else:il.Emit(getattr(OpCodes,x))
def L(v):return ('Ldloc',v)
def S(v):return ('Stloc',v)
def lit(v):return ('Ldstr',v)
def call(a):return ('Call',a)
def vc(a):return ('Callvirt',a)
cat=sta(s,'Concat',s,s,s);eq=sta(s,'op_Equality',b,s,s);exists=sta(file,'Exists',b,s);combine=sta(path,'Combine',s,s,s)
src=ModuleDefinition.ReadModule('plugins/FanslationStudio.EnglishPatch.dll')
def ext(assembly,ns,name):
 ar=next(x for x in src.AssemblyReferences if x.Name==assembly)
 if not any(x.Name==assembly for x in m.AssemblyReferences):m.AssemblyReferences.Add(ar)
 return TypeReference(ns,name,m,next(x for x in m.AssemblyReferences if x.Name==assembly))
def u(name):return ext('UnityEngine.CoreModule','UnityEngine',name)
base=ext('BepInEx','BepInEx','BaseUnityPlugin');attr=ext('BepInEx','BepInEx','BepInPlugin')
m.Assembly.Name.Name='JianghuMenuKo';m.Name='JianghuMenuKo.dll'
t.Name='MainMenu';t.BaseType=base;t.Attributes=TypeAttributes.Public|TypeAttributes.Sealed
a=CustomAttribute(ref(attr,'.ctor',v,s,s,s))
for x in ['jianghu2.menuko','Jianghu Menu KO','1.1.0']:a.ConstructorArguments.Add(CustomAttributeArgument(s,System.String(x)))
t.CustomAttributes.Add(a)
def instance(n,ret,*args):
 d=method(n,ret,*args);d.Attributes=MethodAttributes.Public|MethodAttributes.HideBySig;d.HasThis=True;return d
ctor=instance('.ctor',v);ctor.Attributes=ctor.Attributes|MethodAttributes.SpecialName|MethodAttributes.RTSpecialName
emit('Ldarg_0',call(ref(base,'.ctor',v)),'Ret')
labelsKo=['새 게임','불러오기','산해몽','설정','제작진','게임 종료','추가 콘텐츠','모드 편집기']
mapping={str(119150+k):labelsKo[k//2] for k in range(14)}
mapping.update({str(110138+k):a for k,a in enumerate(labelsKo)})
mapping.update({'1172':'현재 버전','1861':'재생 중','110175':'','新的江湖':'새 게임','旧的回忆':'불러오기','山海忆梦':'산해몽','设置':'설정','制作组':'제작진','隐退江湖':'게임 종료','追加内容':'추가 콘텐츠','Mod编辑':'모드 편집기'})
mapping['110175']='ISBN 978-7-498-13258-1   蜀ICP备2020028310号-3A   © 成都忆墨轩网络科技有限公司'
# Standalone resolver separated from component and limited to title hierarchy.
component=t
t=TypeDefinition('JianghuKo','MenuLabels',TypeAttributes.Public|TypeAttributes.Abstract|TypeAttributes.Sealed,o);m.Types.Add(t)
labelFor=method('Resolve',s,s)
for k,val in mapping.items():emit('Ldarg_0',lit(k),call(eq),('Brfalse','n'+k),lit(val),'Ret','n'+k+':')
emit('Ldnull','Ret')
t=component
tr=u('Transform');cp=u('Component');obj=u('Object');mono=u('MonoBehaviour');typeT=typ('System.Type');rh=TypeReference('System','RuntimeTypeHandle',m,m.TypeSystem.CoreLibrary,True)
belongs=method('IsLogin',b,cp);p=var(tr);emit('Ldarg_0',vc(ref(cp,'get_transform',tr)),S(p),'asc:',L(p),('Brfalse','missing'),L(p),vc(ref(obj,'get_name',s)),lit('LoginView'),vc(ref(s,'Contains',b,s)),('Brtrue','yes'),L(p),vc(ref(tr,'get_parent',tr)),S(p),('Br','asc'),'yes:','Ldc_I4_1','Ret','missing:','Ldc_I4_0','Ret')
def scan(cls,name):
 f=method(name,v);a=var(ArrayType(obj));j=var(i);c=var(cls);v1=var(s)
 emit(('Ldtoken',cls),call(sta(typeT,'GetTypeFromHandle',typeT,rh)),'Ldc_I4_1',call(sta(obj,'FindObjectsOfType',ArrayType(obj),typeT,b)),S(a),'check:',L(j),L(a),'Ldlen','Conv_I4',('Bge','end'),L(a),L(j),'Ldelem_Ref',('Castclass',cls),S(c),L(c),vc(ref(cls,'get_text',s)),call(labelFor),S(v1),L(v1),('Brfalse','next'),L(c),call(belongs),('Brfalse','next'),L(c),L(v1),vc(ref(cls,'set_text',v,s)),'next:',L(j),'Ldc_I4_1','Add',S(j),('Br','check'),'end:','Ret')
 return f
tmp=scan(ext('Unity.TextMeshPro','TMPro','TMP_Text'),'ScanTMP')
ui=scan(ext('UnityEngine.UI','UnityEngine.UI','Text'),'ScanUI')
tick=instance('ApplyLabels',v);emit(call(tmp),call(ui),'Ret')
def fl(n):return ('Ldc_R4',System.Single(n))
instance('Start',v);emit('Ldarg_0',lit('ApplyLabels'),fl(.25),fl(1.25),call(ref(mono,'InvokeRepeating',v,s,m.TypeSystem.Single,m.TypeSystem.Single)),'Ldarg_0',lit('StopScan'),fl(90),call(ref(mono,'Invoke',v,s,m.TypeSystem.Single)),'Ret')
instance('StopScan',v);emit('Ldarg_0',lit('ApplyLabels'),call(ref(mono,'CancelInvoke',v,s)),'Ret')
m.Write('JianghuMenuKo.dll')
