# 강호 Solo v0.1 · 선택 설치

Steam Windows 1.1.51(95) 싱글플레이용 BepInEx 5 플러그인입니다. 한글패치와 독립적으로 켜고 끌 수 있습니다. 기본값은 모두 꺼짐입니다. 네트워크 요청, 외부 실행 파일, 메모리 주소 검색 없이 게임의 플레이어 속성 API를 호출합니다.

**별도 슬롯에 먼저 저장하세요.** 소지금·수련치는 저장에 남을 수 있으며 F10이나 모드 제거로 되돌아가지 않습니다. 게임 업데이트 뒤에는 호환성을 확인하기 전까지 빼 두세요.

## 설치

1. 게임을 종료합니다. 한글패치 v1.2 또는 v1.3으로 BepInEx가 작동 중이면 그대로 사용합니다.
2. JianghuSolo_v01.zip을 별도 폴더에 풀고 그 안의 BepInEx 폴더를 게임 실행 파일 옆의 BepInEx와 병합합니다. 최종 위치는 BepInEx\plugins\JianghuSolo.dll입니다. 한글패치 파일과 이름이 겹치지 않습니다.
3. Steam에서 게임을 시작하고 캐릭터를 조작할 수 있을 때 F8로 창을 엽니다. F1~F4와 Ctrl+숫자는 창이 열려 있어야 작동합니다. 기존 게임 단축키와 겹치면 게임 키 설정을 조정하세요.
4. 비활성화하려면 게임을 종료하고 JianghuSolo.dll만 게임 밖으로 옮깁니다.

| 키 | 기능 |
|---|---|
| F8 | 창 표시 또는 숨기기. 숨겨도 켜 둔 회복은 지속 |
| F1 / F2 | 기혈 / 진기 지속 회복 전환 |
| F3 / F4 | 경공 / 활력 지속 회복 전환 |
| Ctrl + 상단 1 | 소지금 1,000 추가 요청 |
| Ctrl + 상단 2 | 수련치 100 추가 요청 |
| F10 | 지속 회복 전부 끄고 창 닫기 |

회복은 약 0.12초 간격으로 최대치를 확인합니다. 즉사 방지나 부활 기능은 없습니다. 재화 증가량에는 게임 자체의 한도나 조건이 적용될 수 있습니다. 화면에는 변경 전후 값을 표시합니다. 플레이어 객체가 바뀌거나 확인되지 않으면 지속 회복은 해제됩니다.

## 검증과 소스

제공된 게임 어셈블리와 BepInEx를 참조해 컴파일했습니다. 동일한 C# 소스에 모의 객체를 적용한 테스트 16건을 통과했습니다. 실제 게임에서 단축키, 폰트, 전투·저장 동작은 확인 전입니다. 화면이 뜨지 않으면 BepInEx\LogOutput.log에서 Jianghu Solo 로딩 여부를 확인하세요. DLL SHA-256은 아래와 같습니다.

~~~text
b44f952f90d952ee4cc9b3df42aef5c8962fb644524e964134093fb452a4c854
~~~

직접 빌드하려면 Visual Studio 개발자 명령 프롬프트에서 소스 폴더로 이동하고 GAME에 실행 파일이 들어 있는 경로를 지정합니다. 게임 어셈블리와 BepInEx는 로컬 설치본을 이용합니다. 컴파일러 버전 등에 따라 파일 해시는 달라질 수 있습니다.

~~~bat
set "GAME=D:\SteamLibrary\steamapps\common\下一站江湖Ⅱ\下一站江湖Ⅱ"
csc /nologo /target:library /nostdlib /optimize+ /deterministic /lib:"%GAME%\下一站江湖Ⅱ_Data\Managed" /lib:"%GAME%\BepInEx\core" /r:mscorlib.dll,netstandard.dll,System.dll,System.Core.dll,BepInEx.dll,Assembly-CSharp.dll,UnityEngine.dll,UnityEngine.CoreModule.dll,UnityEngine.InputLegacyModule.dll,UnityEngine.IMGUIModule.dll,UnityEngine.TextRenderingModule.dll /out:JianghuSolo.dll JianghuSolo.cs
~~~

기능 참고 [WeMod의 게임별 목록](https://www.wemod.com/cheats/unknown-title-1713404051-trainers). 외부 트레이너 파일은 사용하지 않았습니다.
