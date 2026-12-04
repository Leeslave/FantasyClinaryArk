# A14 가게식 수제 볼로네제 적용 · 2026-11-30

사용자가 방금 추가한 [노션 가게식 수제 소스](https://app.notion.com/p/4282c768d7e48110a2d8c703e45a49d7)를 기존 A14에 적용했다. 레시피ID/이름/분류/해금/총64개는 유지한다. 원문 HartsRecipes.txt와 기존 시판 소스 코드는 보존하고 요리책 보완본·A14 코스 등록만 변경했다. 노션은 읽기만 했다.

**계량은 노션의 테스트용 권장량이다. 실제 가게 배합·완성 수율은 아직 확정되지 않았다.** 실조리/시식을 한 레시피라고 표시하지 않는다.

10단계: 양파 손질·60g 계량 → 깐마늘10g 손질 → 오일15ml/소고기150g/후추0.5g, 갈색 볶음 → 와인50ml 졸임 → 양파60g·마늘10g 볶기 → 토마토홀·즙200g 으깨기/소금2g → 약불2시간/젓기/수분·간 확인 → 건면100g 삶고 면수50ml 남기기 → 소스/면/면수30~50ml 섞기 → 모두 담기.

당근·셀러리·페이스트·스톡·허브와 이전 레시피의 브로콜리·올리브·치즈·토치·파슬리를 추가하지 않았다. 원문 탭의 옛 레시피는 남는다.

게임에서 정한 값과 한계:

- 양파3mm/뿌리 앞5mm/대표 칼질/60g 계량, 깐마늘 대표3쪽·얇게썰기3번·다지기6번, 고기 풀기6번·바닥 긁기3번·채소 섞기4번·토마토 으깨기6번.
- 중불2/약불1, 물1L·삶는 소금10g·센불4에서 끓여 면 넣고 중불2. 포장9분인 면을8분 삶은 뒤 팬에서1~2분 더 익히는 예시다. 제품 포장을 우선한다. Pasta/PastaPan 상태의 g는 건면 환산량이며 삶은 면의 실측 중량이 아니다.
- 소스는 실제10분씩12구간, 1게임초=실제5분, 구간마다 바닥까지 대표 젓기1번. 허용10~11분이므로 정상 자동 입력은126분으로 마쳤다. 각 구간의 실제 경과 값을 합산하며 미완료 구간을10분으로 채우지 않는다. 물은 필요할 때20ml씩/마지막 소금0.25g씩 선택, 충분하면 '선택 완료'로 즉시 넘긴다.
- 그 외 타이머1게임초=실제1분, 팬 소스 데우기1분·섞기6번·담기2번. 증발량/농도/소스중량의 화면 계산은 연출용 근삿값이며 실제 조리 수율이나 증발 실측값이 아니다.
- 미손질 양파는 이후 조리를 막고, 다지지 않은 마늘을 준비된10g으로 바꾸지 않는다. 고기·와인·토마토·물·면은 넣은 상태를 계속 사용한다. 굽기/끓이기 실패 값도 남는다. 횟수 완료 자동 진행/손 떼기 즉시 확정/선택 완료 버튼을 그대로 따른다.

Scenario:

- 프로젝트의 실제 주방 참조 asset_RpR58sh7PE8pHH68ohujvuMh 입력을 사용했다. 입력/출력/프롬프트/비용은 scenario-request.json·validation.json에 기록했다.
- 생/갈색 다진 소고기, 마늘 통/다진 상태, 토마토홀/으깬 상태, 와인 피처, 오일병8개를 생성. 원본1536×768 보존 → 셀별 실제 실루엣 추출 →64×64 점 필터 PNG. 알파0/255, 보간/팔레트 양자화/언샤프 없음. 예상/실제12 CU. 새 완성 음식 통이미지는 만들지 않았다.
- 기존 양파·면 가닥·주방 도구를 재사용했다. 이전 소스 질감의 초록 허브 조각은 새 소스에 사용하지 않는다. 다진 고기 큰 덩어리 복제가 미트볼처럼 보이는 부분을 없애고, 토마토·양파·마늘이 오래 끓으며 소스에 섞이게 했다. 면 가닥 대비를 보완하고 체/냄비/컵이 겹치지 않게 배치했다.

검증:

- 별도 Unity6000.3.8f1 사본에서 전체64개407단계 자동 완주, 진행 실패0·결과 카드 넘침0.
- A14 10단계 모두100점. 전체 무입력0 /0.15초 연타79 /1.6초 느린 입력82점. 손질만 자동으로 끝낸 조리 무입력은10점이다.
- 공통 손질17코스 정상/무입력 오류0. 원래16코스에 A14 양파60g 계량 준비를 추가했다. 미계량/미손질은 조리를 시작하지 못한다.
- 실제 편집기 UI의 각 단계 시작/동작 중간/끝과 결과, 물·소금·면수 선택 버튼, 재료량·시간 상태를 확인했다. UI/의 PNG는1280×720이다. 전체 상태 추적은 report.txt, 입력별 결과는 A14-simulation.txt와 simulation.txt에 있다.
- 빠른 입력 소스 누적6.75분, 다지지 않은 마늘 투입0g 확인. 소스120분이나 마늘10g을 자동 부여하지 않는다. 임포트8 PNG Point/무압축/밉맵 없음/ReadWrite·이진 알파 확인. 보호8개 파일 해시 유지, 브랜치 그대로/커밋 없음.
- 사람 전체 플레이·웹 재빌드/녹화·소리·독립 검수·실조리/시식은 미검증. 새 Gate 완료나 전체64개 최종 품질 합격을 뜻하지 않는다.

```
missing garlic prep: garlic in pot 0
rapid simmer actual accumulated minutes 6.75; no synthetic 120-minute grant
STATE stage0: garlicPrep=6, oil=0, beef=0, brown=0.00, wine=0, wineMin=0.00, onion=0, garlic=0, tomato=0, crush=0, salt=0, simmer=0.00, addedWater=0, pasta=0, reserve=0, pastaPan=0, pastaWater=0, plated=0
STATE stage1: garlicPrep=6, oil=15, beef=150, brown=5.60, wine=0, wineMin=0.00, onion=0, garlic=0, tomato=0, crush=0, salt=0, simmer=0.00, addedWater=0, pasta=0, reserve=0, pastaPan=0, pastaWater=0, plated=0
STATE stage2: garlicPrep=6, oil=15, beef=150, brown=5.60, wine=50, wineMin=3.65, onion=0, garlic=0, tomato=0, crush=0, salt=0, simmer=0.00, addedWater=0, pasta=0, reserve=0, pastaPan=0, pastaWater=0, plated=0
STATE stage3: garlicPrep=6, oil=15, beef=150, brown=5.60, wine=50, wineMin=3.65, onion=60, garlic=10, tomato=0, crush=0, salt=0, simmer=0.00, addedWater=0, pasta=0, reserve=0, pastaPan=0, pastaWater=0, plated=0
STATE stage4: garlicPrep=6, oil=15, beef=150, brown=5.60, wine=50, wineMin=3.65, onion=60, garlic=10, tomato=200, crush=6, salt=2, simmer=0.00, addedWater=0, pasta=0, reserve=0, pastaPan=0, pastaWater=0, plated=0
STATE stage5: garlicPrep=6, oil=15, beef=150, brown=5.60, wine=50, wineMin=3.65, onion=60, garlic=10, tomato=200, crush=6, salt=2, simmer=126.00, addedWater=0, pasta=0, reserve=0, pastaPan=0, pastaWater=0, plated=0
STATE stage6: garlicPrep=6, oil=15, beef=150, brown=5.60, wine=50, wineMin=3.65, onion=60, garlic=10, tomato=200, crush=6, salt=2, simmer=126.00, addedWater=0, pasta=100, reserve=50, pastaPan=0, pastaWater=0, plated=0
STATE stage7: garlicPrep=6, oil=15, beef=150, brown=5.60, wine=50, wineMin=3.65, onion=60, garlic=10, tomato=200, crush=6, salt=2, simmer=126.00, addedWater=0, pasta=100, reserve=50, pastaPan=100, pastaWater=30, plated=0
STATE stage8: garlicPrep=6, oil=15, beef=150, brown=5.60, wine=50, wineMin=3.65, onion=60, garlic=10, tomato=200, crush=6, salt=2, simmer=126.00, addedWater=0, pasta=100, reserve=50, pastaPan=100, pastaWater=30, plated=1
SUMMARY A14: normal 100, no-input 10
```
