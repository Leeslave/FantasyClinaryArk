# 검수 기록·도구·복구 자료 보관함

2026-12-04 사용자 요청으로 tmp에서 보관할 자료만 추렸습니다. Unity의 Editor 폴더 아래에 두며, 게임의 Resources에 넣지 않습니다. 게임 실행용 파일은 기존 Assets/RecipeLab과 Assets/Resources에 있습니다.

## Logs

별도 프로젝트의 검수 로그와 캡처 원본을 ZIP으로 보관합니다. 각 ZIP은 서로 독립적이며 원하는 파일이 들어 있는 ZIP만 풀면 됩니다. 압축을 풀면 이전 Logs 폴더 기준 상대 경로가 나옵니다. manifest.json에서 원래 경로, 압축 파일, 크기와 SHA-256을 찾을 수 있습니다. 압축 후 모든 파일을 다시 읽어 원본과 같은지 검증했습니다.

과거 검사 자료이며, 현재 코드의 전체 품질 합격을 뜻하지 않습니다. 압축을 푸는 곳은 Assets 바깥을 사용하세요.

## Tools

저장소 루트에서 Python으로 직접 실행하는 도구입니다. Unity가 자동 실행하지 않습니다.

- audit_game_assets.py: 별도 Unity Assets 폴더와 정식 Assets의 파일·해시 및 실행 코드의 임시 경로 참조를 검사합니다. `python Assets/Editor/RecipeQAArchive/Tools/audit_game_assets.py --source "별도프로젝트/Assets"`
- gang_asset_bounds.py: 강된장 고추·두부 PNG의 불투명 조각 영역을 출력합니다. Pillow가 필요합니다.
- extract_house_bolognese.py: 과거 볼로네제 원본 재료 시트에서 그림을 추출한 제작 도구입니다. Pillow가 필요합니다. 경로·분할 수치가 당시 제작본 기준이며 재실행하면 PNG와 GUID를 새로 쓰므로, 새 에셋 제작 시 복사본에서 경로를 바꿔 사용하세요. 현재 게임 에셋에 그대로 재실행하지 않습니다.

## Recovery

StashRecovery.zip에 스태시 복원 직전 7개 파일의 원본(before 폴더)과 적용 파일 목록을 보관했습니다. 복구가 필요할 때 Assets 밖에 풀어 현재 파일과 비교해서 사용합니다. 스태시에만 있던 코드는 이미 정식 Assets와 같아 별도 중복 보관하지 않았습니다.

## 정리한 항목

tmp의 중복 Unity Assets, 재생성 가능한 Library, 별도 프로젝트 설정, 스태시 복원 사본, 이미 실제 C:/AIStudio와 같은 다른 앱 작업본, 과거 일회성 수정·문서 생성 도구는 제거 대상으로 분류했습니다. 원본 게임 코드·씬·빌드 목록·프로젝트 플레이어 설정은 이 정리로 변경하지 않습니다.
