하일참강호 2 (下一站江湖Ⅱ) 비공식 한글패치 v1.3
Windows Steam 1.1.51(95) 기준 · 간체 슬롯 · 2026-12-30

■ v1.2에서 이미 한글이 나온다면
게임을 종료하고 아래 두 파일을 게임 폴더 밖에 백업한 뒤 이 ZIP에서 같은 위치의 두 파일만 교체해도 됩니다.
下一站江湖Ⅱ_Data/StreamingAssets/DB/db2.txt
BepInEx/Translation/ko/Text/JianghuKO.txt
메뉴 보정 DLL은 v1.2와 같습니다. 다른 게임 버전이면 이전 DB를 덮어쓰지 마세요.

■ 처음 설치하거나 구형 패치가 섞인 경우
1. 게임 종료 후 Steam 라이브러리에서 관리 → 로컬 파일 탐색. 下一站江湖Ⅱ.exe와 UnityPlayer.dll이 함께 보이는 안쪽 폴더가 기준입니다.
2. 원본 db2.txt와 기존 저장을 백업하세요. 기존 BepInEx, winhttp.dll, doorstop_config.ini, .doorstop_version, ansungtangmyun, unstripped_corlib 등 겹치는 파일은 게임 폴더 밖에 따로 보관합니다. 다른 모드는 함께 비활성화됩니다.
3. ZIP 내용물을 실행 파일 옆에 풀고 Data 폴더를 병합하세요. 게임 원본 db1.txt, 실행 파일과 세이브는 바꾸지 않습니다.
4. Steam에서 실행해 오른쪽 아래 언어 책 아이콘 → 맨 왼쪽 중국어 간체를 선택한 뒤 완전히 종료하고 다시 실행하세요.
5. 새 게임, 불러오기가 보이는지 확인하세요. 숫자 메뉴가 보이면 BepInEx/LogOutput.log에서 Jianghu Menu KO를 찾으세요. English Patch by FanslationStudio 또는 Hooked LoadDB가 나오면 이전 모드가 남아 있을 수 있습니다. 새 FanslationStudio.EnglishPatch.dll은 메뉴 보정용이므로 유지하세요.

■ 복구
게임을 끄고 이번 ZIP으로 추가한 파일을 치운 뒤 백업한 파일을 복원합니다. Data 폴더 전체를 삭제하지 마세요. 게임이 업데이트됐거나 원본 백업이 없으면 모드를 치우고 Steam의 설치된 파일 → 게임 파일 무결성 검사를 이용하세요.

■ 변경
v1.2 대비 DB 1,543행과 사전 181항목 수정. 계승·능력치·시작 안내, 운학촌과 평로 지명, 인명과 호칭, 무공 설명과 수치, 색상 및 크기 태그 등을 보완했습니다.
v1.2 게임 메뉴 표시 확인. v1.3은 DB 구조와 파일 무결성 검사 완료. 게임 실행, 글자 폭, 전체 대사와 이미지의 번역은 검증되지 않았습니다.
원본 게임 DB 및 netnk9151의 0511Koreanpatch 기반. 원본 패치 https://github.com/netnk9151/Xyzj2OverLlm_KO
https://github.com/szara7678/Jianghu2-KO
