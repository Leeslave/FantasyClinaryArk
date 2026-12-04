# 대파·양파 손질 그림 교체 · 2026-11-26

사용자 요청으로 완성 음식 추가 제작을 미루고 기존 연구소 손질 화면의 대파·양파를 먼저 교체했다.

## 제작

- Scenario GPT Image 2.5 Sunburst (`model_openai-gpt-image-2-5-sunburst`). 양파8상태·대파8상태의4×2 PNG를 각각1회 생성했다. 사전 견적과 실제 사용은 각13 CU, 합계 **26 CU**. 재생성·학습·추가 유료 후처리 없음.
- 실제 레퍼런스 PNG: 현재 `Assets/Resources/Market/Icons/onion.png`, `scallion.png`를 그대로 업로드한 `asset_TLZFe7HantuJekoM2iyZdKWn`, `asset_G1Kdu7XUXe93PFy1M4TEPSsu`. 기존 감자전 `asset_moMYcg3v2PT66CxJ4hcccnm5`도 도트와 따뜻한 색감 참고용으로 전달했다. 기존 파일은 수정하지 않았다.
- 결과: 양파 `asset_TcV599Trm1Z1pWEPM4YgN7Gm`, 대파 `asset_KpRJgjKGpSJDmKabXdRMmtXt`. 생성 원본은 `onion_raw.png`, `scallion_raw.png`에 보존한다. 요청·견적·완료·실제CU는 `scenario-request.json`, `scenario-result.json`.
- 양파: 통째/껍질 벗김/반쪽 밑면 아래/단면 위/반달/큰 조각/다진 더미/1/4쪽. 대파: 뿌리 있음/정리 후/흰 토막/초록 토막/흰 고리/초록 고리/흰 어슷/초록 어슷. 다진 더미에서 개별 조각 하나도 추출해17 PNG를 저장했다.
- `Tools/RecipeQA/extract_vegetable_sprites.py`로 셀별 알파 범위를 자르고 최근접 축소했다. 원본의 알파1 외곽을 그대로 넣지 않고 알파128 기준0/255, 완전 투명 RGB0으로 정리했다. 보간·색상 교체·팔레트 양자화·샤프닝 없음. 크기는 `sprite-extraction.json`에 기록했다.

## 적용

`Assets/RecipeLab/Resources/Vegetables/*.png`, `VegetableSprites.cs`, `VegetablePrepArt.cs`. 읽기 가능·Point·밉맵 없음·무압축으로 가져와 기존320×180 캔버스에 그린다. 남은 원물은 절단한 만큼 오른쪽을 잘라내며, 크기를 압축하지 않는다. 준비 조각·그릇·앞서 손질한 재료의 상태는 유지한다. 새 양파 층을 가리던 전체 안내선 격자는 다음 절단선 하나로 줄여 칼 위치에 맞췄다.

레시피 양·순서·점수·시간·ID·쪽파 그림은 유지했다. 원문·본편 읽기 전용 파일·본편 씬·설정·RecipePilot·브랜치 변경과 커밋 없음. 새로운 레시피값을 정하지 않았다.

## 확인한 범위

- `VegetablePreparationAudit`: 기존 손질16코스 정상 완료·100점·준비됨16/16, 무입력0점·조리 차단16/16, 오류0. 쪽파1코스도 회귀 대상에 포함했다.
- `VegetableSpriteScreenPreview`: 실제 RecipeLab/PotatoKitchen UI를 독립된 Unity 미리보기 장면에서 자동 입력했다. A03/A07/A08/A20/C10/C27의 손질 구간 모두100점. 다지기/채썰기/큰 조각/어슷/세 토막/1/4쪽의 단계·중간 화면은 `Screens/`, 완료 기록은 `Screens/report.txt`.
- 두 원본·추출한 그림·실제 화면을 직접 열어 원물/단면/준비 조각 식별, 투명 배경, 도마 배치, 칼/안내선 정렬, 원물 감소와 조각 누적을 확인했다.
- `before-after.png`는 이전에 보존한320×180 캡처와 새 캡처의 같은 도마 영역을3배 최근접 확대한 비교다. 전체 UI는 `Screens/A03_07_mid.png`, `Screens/A03_13_mid.png` 등이다.
- 독립 미술 평가·사람 전체 완주·소리·새 웹 빌드는 미검증이다. **이번 적용은 기존 손질 구간**이며, 다른 조리 단계 안에 별도로 그려진 모든 채소 그림의 일괄 교체는 아니다. 강된장 애호박·고추 손질 누락과 기존 HTML 확대 시안 전체 구현도 별도로 남는다.

사용한 Scenario 스킬: `skill://scenario/scenario/SKILL.md`, `skill://scenario/scenario-game-assets/SKILL.md`. 사용자 제한과 프로젝트 규칙이 우선이다.
