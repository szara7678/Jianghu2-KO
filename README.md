# 하일참강호 2 한글패치

**下一站江湖Ⅱ · Windows Steam 1.1.51(95) 기준** · 비공식 한글패치 v1.3 · [최신 릴리스](https://github.com/szara7678/Jianghu2-KO/releases/latest)

| 설치 대상 | 바로 다운로드 | 내용 |
|---|---|---|
| **처음 설치** | **[전체 한글패치 v1.3 ZIP](https://github.com/szara7678/Jianghu2-KO/releases/download/v1.3/Jianghu2_KO_v13.zip)** | BepInEx, 글꼴, 번역 DB, 사전, 메뉴 보정 포함 |
| v1.2에서 한글이 나오는 분 | [업데이트 ZIP](https://github.com/szara7678/Jianghu2-KO/releases/download/v1.3/Jianghu2_KO_v12_to_v13.zip) | db2.txt와 JianghuKO.txt만 교체 |
| 선택 사항 | [강호 Solo v0.5 ZIP](https://github.com/szara7678/Jianghu2-KO/releases/download/v1.3/JianghuSolo_v05.zip) | 맞춤 장비 · 등급 정렬 · 현재 경공 입력 |

전체판과 업데이트판 중 **하나만** 받으세요. 한글패치 v1.3이 이미 설치돼 있으면 트레이너 ZIP만 받으면 됩니다. Python, Build.cmd, 0511 ZIP은 필요 없습니다. GitHub 아래쪽의 Source code는 개발용입니다.

## 처음 설치 · 전체 ZIP

1. 게임을 종료합니다. Steam 라이브러리에서 게임 우클릭 → 관리 → 로컬 파일 탐색을 선택합니다. 같은 이름의 폴더가 두 겹이면 **`下一站江湖Ⅱ.exe`와 `UnityPlayer.dll`이 함께 보이는 안쪽 폴더**를 엽니다.
2. 원본 `下一站江湖Ⅱ_Data/StreamingAssets/DB/db2.txt`와 저장 파일을 게임 밖에 백업합니다. 예전 모드가 있으면 기존 `BepInEx`, `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version`, `ansungtangmyun`, `unstripped_corlib`도 따로 옮겨 보관합니다.
3. **Jianghu2_KO_v13.zip의 내용물 전부**를 실행 파일 옆에 풀고 폴더 병합과 덮어쓰기를 선택합니다. 실행 파일 옆에 BepInEx 폴더와 winhttp.dll이 바로 보이면 됩니다.
4. Steam에서 실행하세요. 영어로 나오면 오른쪽 아래 언어 책 아이콘에서 **맨 왼쪽 노란 폴더(중국어 간체)**를 선택하고 게임을 완전히 종료한 뒤 다시 실행합니다. 첫 화면에 ‘새 게임 / 불러오기’가 보이면 적용된 것입니다.

트레이너는 전체판에 포함되지 않습니다. 게임이 업데이트되어 버전이 달라지면 이전 DB를 덮어쓰지 마세요.

## 기존 한글패치 v1.2 → v1.3

게임을 끄고 아래 두 파일을 백업합니다. 업데이트 ZIP 속 `BepInEx`와 `下一站江湖Ⅱ_Data` 폴더를 실행 파일 옆에 붙여넣고 덮어쓰세요. 메뉴 플러그인과 기존 트레이너는 유지됩니다. 계승 화면에 ‘계승할 항목’이 보이는지 확인하세요.

- `下一站江湖Ⅱ_Data/StreamingAssets/DB/db2.txt`
- `BepInEx/Translation/ko/Text/JianghuKO.txt`

## 선택 설치 · 강호 Solo v0.5

**별도 슬롯에 먼저 저장하세요.** 게임 종료 후 트레이너 ZIP의 BepInEx 폴더를 실행 파일 옆에 병합합니다. v0.1~v0.4 사용자는 기존 `BepInEx/plugins/JianghuSolo.dll`만 교체해도 됩니다.

- **현재 경공**은 F8 → 회복 · 능력치 → 현재 경공 입력에서 0부터 기존 상한까지 지정합니다. 적용 시 F3 자동 회복이 꺼집니다. 비급 · 아이템 검색 → 지우기 → 경공 회복약에서 경신단 18095, 답운단 18096, 능소단 18097을 찾을 수 있습니다.
- **맞춤 장비**는 장비 선택 → 장비 맞춤 설정 → 전체 최대 또는 품질·단계·옵션 직접 설정 → 설정 장비 1개 추가 순으로 사용합니다. 일반 드롭 범위를 벗어날 수 있으며 지원되는 조합은 장비와 모드에 따라 다릅니다.
- **등급별 찾기**는 품질과 단계별로 높은순·낮은순을 선택합니다. 품질 전체 또는 단계 전체 버튼을 반복해서 눌러 해당 등급을 뽑을 수 있는 항목만 볼 수 있습니다.
- **[추천 아이템 93종과 ID 보기](https://github.com/szara7678/Jianghu2-KO/blob/main/trainer/ITEMS.md)**. F8 → 비급 · 아이템 검색 → 추천만 보기 → 장비 → 검 → 외공순으로 골라 보세요. 이동 추천은 초상비, 답설, 침랑단 등을 모아 보여 줍니다.
- v0.3의 등급 1000은 품질 확률표 번호였습니다. v0.5에서는 품질 1~5와 최고 품질 확률 3%로 표시합니다. 단계(Lv.)는 품질과 분리했습니다. 외공·내공·기혈순은 현재 모드에서 생성 가능한 기본 수치 상한을 비교합니다.
- **F8 → 비급 · 아이템 검색 → 신행백변 → 54601 신행백변 선택 → 수량 1 → 가방에 추가**. 비급을 얻은 다음 경공 화면에서 습득하세요. 다른 아이템은 이름 일부나 번호로 검색합니다. 붙여넣기도 가능합니다.
- **회복 · 능력치 → 분류 → 항목 → 목표 기본값 입력 → 값 설정**으로 35종의 기본값을 0~9,999 범위에서 바꿉니다. 소지금·수련치·깨달음은 하단에서 각각 선택해 0~999,999,999 범위로 설정합니다. 장비나 게임 보정으로 합계는 달라질 수 있습니다.
- 임무 물품과 큰 수치 변경은 진행에 영향을 줄 수 있습니다. 저장 전 결과를 확인하세요. 단축키는 회복 · 능력치 탭에서 입력칸을 벗어난 후 사용합니다. F1~F4는 기혈·진기·경공·활력 회복입니다.
- F5로 추가량을 바꾸고 Ctrl+1 / 2 / 3으로 소지금·수련치·깨달음을 추가합니다. 최대 배수에서 각각 100만 / 10만 / 10만을 요청합니다.
- F6 분류 → F7 항목 → F9 추가량 → Ctrl+4로 능력과 숙련 35개 중 한 항목을 올립니다. 게임의 한도 및 돌파 조건이 적용됩니다.
- F10은 회복을 끄고 선택과 배수를 초기화합니다. **이미 추가한 수치는 되돌리지 않습니다.**

v0.5는 게임 DLL을 참조해 컴파일하고 모의 테스트 404건을 통과했습니다. 네 가지 모드의 DB를 사용해 장비 선택, 옵션 범위, 등급 정렬과 모의 지급을 검사했습니다. 현재 경공 입력도 모의 환경에서 확인했습니다. 실제 게임에서의 한글 입력, 지급 및 저장·재접속은 확인 전입니다.

[단축키와 복구 방법](https://github.com/szara7678/Jianghu2-KO/blob/main/trainer/README.md) · [C# 소스](https://github.com/szara7678/Jianghu2-KO/blob/main/trainer/JianghuSolo.cs) · [이전 v0.4](https://github.com/szara7678/Jianghu2-KO/releases/download/v1.3/JianghuSolo_v04.zip) · [이전 v0.3](https://github.com/szara7678/Jianghu2-KO/releases/download/v1.3/JianghuSolo_v03.zip) · [이전 v0.2](https://github.com/szara7678/Jianghu2-KO/releases/download/v1.3/JianghuSolo_v02.zip) · [이전 v0.1](https://github.com/szara7678/Jianghu2-KO/raw/refs/heads/main/downloads/JianghuSolo_v01.zip)

## 문제 해결과 원상복구

| 증상 | 확인할 점 |
|---|---|
| 압축 뒤 파일이 없음 | 전체 ZIP을 새로 받아 Windows의 모두 압축 풀기를 사용합니다. |
| 원본 파일이 다르다는 오류 | 게임 버전이 다르면 사용을 보류하세요. 일반 설치에는 생성 도구가 필요 없습니다. |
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


## 다운로드 검증

[SHA-256 목록](https://github.com/szara7678/Jianghu2-KO/blob/main/downloads/SHA256SUMS.txt) · 전체 ZIP 75개 파일의 개별 해시는 [manifest.json](manifest.json)에 있습니다.

## 출처와 기술 정보

[원작 Steam](https://store.steampowered.com/app/1606180/) · [netnk9151의 0511 한글패치](https://github.com/netnk9151/Xyzj2OverLlm_KO/releases/tag/Korean0511) · [Xyzj2OverLlm](https://github.com/joshfreitas1984/Xyzj2OverLlm) · [BepInEx](https://github.com/BepInEx/BepInEx) · [XUnity.AutoTranslator](https://github.com/bbepis/XUnity.AutoTranslator)

원작 및 기존 패치의 권리는 각 권리자에게 있습니다. 업데이트 ZIP에는 번역된 DB와 사전이 포함됩니다. 전체 ZIP은 0511 패치의 구성 요소를 포함합니다. 개발자용 생성 도구는 별도로 보존합니다. 적용 대상 SHA-256은 build_patch.py, 결과 파일별 SHA-256은 manifest.json에 있습니다. translations.json은 해당 DB 버전에 한정된 LF 기준 행 번호와 사전 보정값입니다.

### 업데이트 배포 방식

같은 게임 버전과 기존 플러그인에 맞는 번역 업데이트는 게임 실행 폴더에 그대로 덮어쓸 수 있는 ZIP으로 제공합니다. [패키지 생성 스크립트](dev/package_update.py)는 이전 전체본과 새 전체본의 DB 구조 및 플러그인 변경 여부를 검사하고 두 파일을 원래 경로로 묶습니다. 이 작업은 배포자가 수행합니다.

오류 제보는 [Issues](https://github.com/szara7678/Jianghu2-KO/issues)에 게임 버전, 패치 버전, 화면 위치, 문제가 된 문구를 남겨 주세요. 로그의 개인 경로와 계정 정보는 가리고 게임 DB나 세이브는 공개하지 마세요.
