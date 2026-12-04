# 미니게임 모음 실행 방법

Unity에서 저장소 루트의 프로젝트를 엽니다. `tmp/ScenarioStageQA`를 열 필요가 없습니다.

1. 상단 메뉴의 **하츠의 식당 → 레시피 연구소 열기 (개발용)**를 선택합니다.
2. Unity의 재생(▶) 버튼을 누릅니다.
3. 왼쪽에서 요리를 고릅니다. 잠겨 있으면 **레시피 개방**, 전체를 보려면 **보이는 목록 모두 개방**을 누릅니다.
4. **미니게임 플레이**로 직접 요리하거나 **성공 자동 재생 / 실패 자동 재생**으로 과정을 확인합니다.

씬을 직접 열어도 됩니다: `Assets/Scenes/RecipeLab.unity`.

코드와 전용 그림은 `Assets/RecipeLab/`에 있습니다. 앞으로 미니게임 수정은 이 폴더를 기준으로 합니다. 본편 조리와 공유하는 픽셀 캔버스는 `Assets/PotatoPancake/Kitchen/KitchenPixels.cs`에 있습니다.

2026-12-04 재점검: `tmp/ScenarioStageQA/Assets`의 1,050개 파일(메타 포함)이 정식 `Assets`와 내용까지 모두 같습니다. 빠진 코드·그림·씬·레시피 데이터는 없고, 실행 코드에서 `tmp` 경로를 참조하는 곳도 발견되지 않았습니다. 게임 메뉴의 계란볶음밥 그림도 `Assets/Resources/Business/Menus/EggFriedRice.png`에 있습니다. 확인 기록: `evidence/TmpAssetsAudit_20261204.json`.

`tmp/AIStudioHistoryWork`는 다른 앱의 대화 기록 UI 작업입니다. `tmp/StashReview`는 복원용 사본이고, 나머지 Python 스크립트는 수정·검수 도구입니다. 이 파일들과 Unity의 `Library`, `Logs`, 별도 프로젝트 설정은 게임용 Assets로 가져오지 않습니다. 파일 배치와 경로 확인은 전체 요리의 플레이·아트 품질 합격을 뜻하지 않습니다.

연구소의 개방 상태는 본편 저장과 따로 관리합니다. 본편 이야기를 진행할 필요가 없으며, 본편 씬과 빌드 목록을 변경하지 않습니다.

2026-12-04에 `tmp/ScenarioStageQA`의 미니게임 작업본을 정식 경로로 복사했습니다. 이후 사용자 요청으로 필요한 검수 원본·도구·복구 자료를 `Assets/Editor/RecipeQAArchive`에 보관하고, 중복 작업본과 캐시는 정리했습니다. 앞으로 실행·수정 기준은 정식 Assets입니다.
