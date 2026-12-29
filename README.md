# 하일참강호 2 한글패치

**최신 공개판 v1.3** · 下一站江湖Ⅱ · Windows Steam **1.1.51(95)** 기준 · 2026-12-30

[한글패치 생성 도구 ZIP](https://github.com/szara7678/Jianghu2-KO/raw/refs/heads/main/downloads/Jianghu2_KO_Builder_v13.zip)　|　[최신 릴리스](https://github.com/szara7678/Jianghu2-KO/releases/latest)　|　[싱글플레이 트레이너 v0.1](trainer/README.md)

게임 폴더를 통째로 복사할 필요 없이 Steam에서 그대로 실행합니다. 오프라인 사전과 번역 DB를 사용하며 실시간 AI 번역이나 API 키가 필요 없습니다. 게임 제작사와 무관한 비공식 패치입니다.

> **무엇을 받나요?** 공개용 ZIP은 패치 생성 도구입니다. 원작 게임 DB와 기존 모드 묶음은 재배포하지 않습니다. 아래 두 ZIP 중 **생성 도구만** 압축을 풀고 0511 ZIP은 그대로 두세요. 기존에 완성본 Jianghu2_KO_v13.zip을 받았다면 바로 2단계로 가세요. 트레이너는 선택 사항입니다.

## 1. 내 PC에서 한글패치 ZIP 만들기

1. [생성 도구](https://github.com/szara7678/Jianghu2-KO/raw/refs/heads/main/downloads/Jianghu2_KO_Builder_v13.zip)를 받아 게임 밖의 빈 폴더에 풉니다.
2. [netnk9151의 0511Koreanpatch.zip](https://github.com/netnk9151/Xyzj2OverLlm_KO/releases/download/Korean0511/0511Koreanpatch.zip)을 받아 **압축을 풀지 말고** Build.cmd 옆에 둡니다. 이 원본은 Windows 기본 압축 해제 시 오류가 날 수 있습니다. 생성 도구가 직접 읽습니다.
3. [Python 3.10 이상 Windows용](https://www.python.org/downloads/windows/)이 필요합니다. 일반 설치의 tkinter를 포함하세요. 별도 pip 패키지는 필요 없습니다.
4. Steam 라이브러리에서 게임 우클릭 → 관리 → 로컬 파일 탐색으로 **下一站江湖Ⅱ.exe와 UnityPlayer.dll이 같이 있는 폴더**를 찾습니다. 같은 이름의 폴더가 두 겹이면 안쪽입니다.
5. 게임을 종료하고 **Build.cmd**를 실행합니다. 폴더 선택 창에서 위 실행 파일이 있는 폴더를 고릅니다. 이미 패치를 설치했다면 원본 db1.txt와 패치 전 db2.txt를 함께 둔 백업 폴더를 골라도 됩니다. DB 위치는 下一站江湖Ⅱ_Data/StreamingAssets/DB입니다.
6. 검증을 통과하면 Build.cmd 옆에 **Jianghu2_KO_v13.zip**이 생깁니다. 생성 도구는 게임 폴더를 읽기만 합니다. 원본 버전이나 해시가 다르면 중단합니다. 다른 버전의 DB를 억지로 덮어쓰지 마세요.

## 2. 완성된 ZIP 설치

**v1.2에서 한글이 잘 나오고 게임 버전도 같다면** 아래 두 파일을 백업하고 같은 경로에 교체하는 것으로 충분합니다. v1.2의 메뉴 보정 DLL은 유지하세요.

- 下一站江湖Ⅱ_Data/StreamingAssets/DB/db2.txt
- BepInEx/Translation/ko/Text/JianghuKO.txt

**처음 설치하거나 숫자 메뉴가 나온다면** 다음 순서를 따르세요.

1. 게임 종료 후 세이브와 원본 db2.txt를 별도 보관합니다. 기존 BepInEx, winhttp.dll, doorstop_config.ini, .doorstop_version, ansungtangmyun, unstripped_corlib가 있다면 게임 밖으로 옮겨 백업합니다. 다른 모드도 함께 비활성화됩니다.
2. 완성된 Jianghu2_KO_v13.zip의 **내용물**을 게임 실행 파일 옆에 풉니다. Data 폴더는 병합합니다. 실행 파일 옆에 BepInEx 폴더와 winhttp.dll이 바로 보여야 합니다.
3. Steam에서 게임을 실행합니다. 오른쪽 아래 언어 책 아이콘에서 **맨 왼쪽 노란 폴더(중국어 간체)**를 선택합니다. 글자가 네모로 보여도 위치는 같습니다. 게임을 완전히 종료하고 다시 실행합니다.
4. 첫 화면에 ‘새 게임 / 불러오기 / 산해몽 / 설정’이 보이는지 확인합니다.

## 3. 문제 해결과 원상복구

| 증상 | 확인할 점 |
|---|---|
| 압축 뒤 파일이 없음 | 0511 ZIP은 그대로 둡니다. 생성 도구와 결과 ZIP은 일반 ZIP입니다. |
| 원본 파일이 다르다는 오류 | 기존 번역 DB가 아닌 원본 DB 두 개와 0511 배포 ZIP을 확인합니다. 업데이트된 게임에는 사용을 보류하세요. |
| 영어 또는 중국어가 표시됨 | 간체 슬롯 선택, 재시작, 안쪽 실행 폴더와 db2.txt 위치를 확인합니다. |
| 메뉴에 119150 등 숫자가 나타남 | BepInEx/LogOutput.log에서 Jianghu Menu KO를 확인합니다. English Patch by FanslationStudio 또는 Hooked LoadDB가 보이면 구버전 혼용을 확인합니다. 새 FanslationStudio.EnglishPatch.dll은 이름만 같은 메뉴 보정용입니다. |
| 0 plugins to load | BepInEx/plugins 폴더가 비어 있거나 BepInEx가 두 겹인지 확인합니다. |

복구하려면 게임을 종료하고 이번 설치 파일을 치운 뒤 원래 백업을 복원합니다. Data 폴더 전체를 삭제하지 마세요. 원본 DB가 없거나 게임이 업데이트되면 외부 모드를 치운 뒤 Steam → 속성 → 설치된 파일 → 게임 파일 무결성 검사를 이용하세요.

## v1.3 변경점과 확인 범위

- v1.2 번역을 유지하며 DB 1,543행(일반 1,363행, UI 180행)과 오프라인 사전 181항목을 수정했습니다. 일부는 원문에 맞춘 일괄 용어 교정입니다.
- 계승 화면의 ‘상속 선택’을 ‘계승할 항목’으로 고치고 능력치 설명과 첫 화면 하단 안내를 정리했습니다. 초반 임무, 운학촌 인물의 호칭, 평로 지명, 규화 등 무공 이름을 다듬었습니다.
- ID 1500034116~1500034177 구간에서 뒤엉킨 공격 범위, 확률, 지속 시간 및 미사용 항목을 바로잡았습니다. 색상·크기 태그와 일부 줄바꿈도 복원했습니다.
- 원문 235,422행의 ID·필드와 자리표시자, 좌표, 수치를 검사했습니다. v1.2에서 보정한 원문 색상 태그 5행을 유지했습니다. 한자 수사와 숫자 표기 차이 및 원문 오탈자가 남아 있어 모든 수치의 의미까지 검증한 것은 아닙니다.
- 게임 1.1.51(95)에서 **v1.2**의 메인 메뉴·모드 선택·계승 화면이 한글로 표시된 것을 확인했습니다. v1.3은 생성 결과 75개 파일을 기준본과 대조했습니다. v1.3 실제 게임 실행, 전체 대사, 이미지 속 문자와 화면 폭은 확인 전입니다.

## 선택 사항 · 싱글플레이 트레이너

[강호 Solo v0.1 ZIP](https://github.com/szara7678/Jianghu2-KO/raw/refs/heads/main/downloads/JianghuSolo_v01.zip) · [설치 및 단축키](trainer/README.md) · [C# 소스](trainer/JianghuSolo.cs)

별도 슬롯에 저장한 뒤 사용하세요. F8로 창을 열고 F1~F4로 기혈·진기·경공·활력 지속 회복을 전환합니다. Ctrl+1은 소지금, Ctrl+2는 수련치 추가입니다. F10은 회복을 끕니다. 재화 변경은 저장에 남을 수 있습니다. 게임 DLL을 참조해 컴파일하고 모의 테스트 16건을 통과했으며 실게임 검증 전입니다.

## 출처와 기술 정보

[원작 Steam](https://store.steampowered.com/app/1606180/) · [netnk9151의 0511 한글패치](https://github.com/netnk9151/Xyzj2OverLlm_KO/releases/tag/Korean0511) · [Xyzj2OverLlm](https://github.com/joshfreitas1984/Xyzj2OverLlm) · [BepInEx](https://github.com/BepInEx/BepInEx) · [XUnity.AutoTranslator](https://github.com/bbepis/XUnity.AutoTranslator)

원작 및 기존 패치의 권리는 각 권리자에게 있습니다. 저장소에는 보정 데이터, 신규 메뉴 DLL 및 소스, 로컬 생성 코드와 두 DLL의 경로 처리 수정 차이만 포함합니다. 적용 대상 SHA-256은 build_patch.py, 결과 파일별 SHA-256은 manifest.json에 있습니다. translations.json은 해당 DB 버전에 한정된 LF 기준 행 번호와 사전 보정값입니다.

오류 제보는 [Issues](https://github.com/szara7678/Jianghu2-KO/issues)에 게임 버전, 패치 버전, 화면 위치, 문제가 된 문구를 남겨 주세요. 로그의 개인 경로와 계정 정보는 가리고 게임 DB나 세이브는 공개하지 마세요.
