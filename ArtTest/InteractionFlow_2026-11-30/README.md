# 동파육 고기 가림·대파/양파 손질 자동 진행 · 2026-11-30

사용자 요청의 두 문제를 현재 연구소 씬 UI로 재현하고 수정했다.

- 동파육 A07의 냄비 재료 투입에서 고기 접시 중심276/54와 고기/화살표가 우측 진행 표시 아래에 있었다. 접시/드래그 시작점을269/101로 함께 옮기고 대파270/134·생강232/144·팔각301/141로 간격을 확보했다. 실제 고기를 집어 냄비에서 놓는 입력으로0→1→2→3→4개를 확인했다. 시간 초과 시 실제 넣은 수를 유지한다.
- 공통 준비 과정의 양파/대파/쪽파는 마지막 클릭 직후 '완료!'를 띄운다. 칼질/회전/담기 애니메이션이 끝나면 다음 동작으로 자동 진행하며 기존1.1초 무입력/손 떼기 대기를 요구하지 않는다. 실제 필요한 칼질 수·방향·모양은 유지한다. 다른 재료/두부/익힘·붓기·젓기 판정은 기존 동작을 유지한다.
- Phase의 자동 진행은 기본 false, 대상 준비 동작에만 true다. 클릭을 안 하거나 횟수가 부족하면 완료/준비됨을 주지 않는다. 표준1동작은0.42초, 상세 칼질0.75초, 회전1초의 기존 애니메이션만 유지한다. 조작 안내도 자동 진행으로 수정한다.
- 새 그림 생성/추가 CU0. 기존 Scenario 재료 그림 사용. 원문·재료량·요리 순서·본편/자동 플레이어·프로젝트 설정 보호8개 해시 유지, 브랜치 그대로/커밋 없음.

검증은 별도 Unity6000.3.8f1 사본에서 실제 UI 렌더와 직접 포인터 입력 재현/자동 입력으로 했다. 전체 사람이 한 플레이·웹 재빌드/녹화·소리·독립 검수는 미검증이다. Before/After 폴더의 PNG와 report.txt, preparation.txt를 함께 확인한다.

```
onion/scallion without Up or idle: done True, ready True, score 100, completed phases 16, max animation-only delay 1.025s
untouched tofu phase drain; empty dongpo pot after timeout 0
SUMMARY A03: normal 100, no-input 15
pointer meat source (269.00, 101.00): 0 -> 1
meat source and arrow clear of gauge True
pointer meat source (269.00, 101.00): 1 -> 2
pointer meat source (269.00, 101.00): 2 -> 3
pointer meat source (269.00, 101.00): 3 -> 4
SUMMARY A07: normal 100, no-input 25
```

공통 준비16코스 정상/무입력 검사 오류0. 자세한 단계 점수는 After/report.txt에 기록했다.
