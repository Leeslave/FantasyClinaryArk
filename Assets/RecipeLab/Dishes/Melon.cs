using static FantasyClinaryArk.FinalCourse;
namespace FantasyClinaryArk
{
    internal static class Melon
    {
        public static PotatoKitchen.CustomCourse Course(Recipe r)=>Create(r,"멜론 과일 접시",
            "씨와 껍질 없이 한입에 쏙. 차갑고 향긋한 멜론 살이 부드럽게 씹히네!",
            "씨와 단단한 껍질을 남기지 않고, 먹기 좋은 크기로 잘라 차게 담아 보자.",s=>new[]
        {
            Step(s,"멜론 반 가르고 씨 긁어내기","원문 목록에는 멜론만 있으며, 이 손질법은 문서의 보완 예시를 따른 것이에요. 원문에 없어 정한 값: 멜론 ½통 분량을 반 가르는 연출 1번, 씨 긁기 4~6번. 숟가락으로 씨 주머니를 비워요.","반 가르기 1 → 씨 긁기 4~6","보완 예시 1 · 멜론을 반으로 잘라 씨를 긁어냅니다","meloncut",false,C(s,"half","멜론 반 가르기"),C(s,"seed","씨 주머니 긁기",4,6)),
            Step(s,"껍질 벗겨 한입 크기로 차게","원문의 손질·서빙 보완 예시를 이어갑니다. 원문에 없어 정한 값: 껍질 벗기기 4~6번, 한입 칼질 10번으로 끝조각 포함 12조각, 덮어 냉장 30~60분, 4조각씩 3번 담기. 냉장 시간은 게임 연출용이며 제품·재료에 맞게 보관해요.","껍질 4~6 → 칼질 10 → 덮기 → 냉장 → 담기 3","보완 예시 2 · 껍질을 벗기고 한입 크기로 썰어 차게 담아냅니다","melonserve",false,C(s,"peel","단단한 껍질 벗기기",4,6),C(s,"bite","한입 크기 칼질",10,10),C(s,"cover","덮어 냉장고에 넣기"),W(s,"chill","차게 두기",30,60),C(s,"plate","네 조각씩 담기",3,3,"번",Sfx.Plop))
        });
    }
}
