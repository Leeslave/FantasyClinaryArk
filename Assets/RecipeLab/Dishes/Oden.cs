using static FantasyClinaryArk.StewCourse;

namespace FantasyClinaryArk
{
    internal static class Oden
    {
        public static PotatoKitchen.CustomCourse Course(Recipe r) => Create(r,"소힘줄·무·달걀 오뎅",
            "맑은 국물에 푹 익은 무와 부드러운 힘줄. 달걀에도 간이 은은하게 배었어!",
            "음… 힘줄은 충분히 삶고, 국물은 약불로 맑게 끓여보자.",s => new[]
        {
            Step(s,"힘줄 데쳐 씻고 푹 삶기", "소힘줄 250g을 5분 데쳐 불순물을 씻고 새 물에 60~90분 삶아요. 원문에 없어 정한 값: 씻기 3~5번, 데침·삶음 물 각 700mL(별도 조리용 물), 건져 옮기기 1번.","힘줄 → 5분 → 씻기 3~5 → 새 물 → 60~90분","1 · 5분 데쳐 씻고 새 물에서 60~90분","tendon",true,
                Count(s,"tendonin","힘줄 끓는 물에"),Time(s,"blanch","힘줄 데치기",4.5f,5.5f),Count(s,"wash","불순물 씻어내기",3,5,"번",Sfx.Drip),Count(s,"freshwater","새 물로 바꾸기"),Time(s,"tender","힘줄 부드럽게 삶기",60,90)),
            Step(s,"무 두툼하게, 달걀 껍질 벗기기", "무 300g을 2~3cm로 썰어 모서리를 깎고 10분 데쳐요. 달걀은 완숙으로 삶아 껍질을 벗겨요. 원문에 없어 정한 값: 무 4조각(3번 썰기), 모서리 4번, 데침 9~11분, 완숙 10~12분, 달걀 2개 벗기기.","무 3번 → 모서리 4 → 10분 → 달걀 완숙 → 껍질 2","2 · 무 2~3cm, 모서리 깎기, 10분 데침; 달걀 완숙","radish",true,
                Count(s,"radishcut","무 2~3cm 썰기",3,3),Count(s,"bevel","무 모서리 깎기",4,4),Time(s,"radishboil","무 데치기",9,11),Time(s,"eggboil","달걀 완숙으로 삶기",10,12),Count(s,"eggpeel","달걀 껍질 벗기기",2,2,"개",Sfx.Peel)),
            Step(s,"다시마 국물과 선택 가쓰오", "물 800mL와 다시마 8×8cm 1장을 천천히 데워 끓기 직전에 건져요. 가쓰오부시 10g은 선택, 넣으면 3분 뒤 거릅니다. 원문에 없어 정한 값: 물 200mL씩 4번, 다시마 건지는 온도 85~95℃, 가쓰오 3분의 판정 범위 2.8~3.2분.","물 4 → 다시마 → 85~95℃ 건지기 → 가쓰오 0~1 → 3분 → 거르기","3 · 끓기 직전 다시마 건지고, 가쓰오 선택 3분 후 거르기","dashi",true,
                Count(s,"dashiwater","물 200mL",4,4),Count(s,"kombu","다시마 넣기"),Time(s,"dashitemp","다시마 건질 온도",85,95,"℃",10),Count(s,"kombuout","다시마 건지기"),Count(s,"flakes","가쓰오부시 10g (선택)",0,1),Time(s,"extract","선택 가쓰오 우림·국물 대기",2.8f,3.2f),Count(s,"strain","국물 거르기")),
            Step(s,"양념·힘줄·무 넣고 약불 조림", "맑은 국물에 간장 2큰술·미림 2큰술·설탕 1작은술, 힘줄과 무를 넣고 약불에 25~35분 끓여요. 세게 끓이면 국물이 탁해져요. 원문에 없어 정한 값: 약불은 4칸 중 1칸.","간장 2 → 미림 2 → 설탕 1 → 힘줄·무 → 약불 1 → 25~35분","4 · 양념과 힘줄·무를 약불 25~35분","stew",true,
                Count(s,"soy","간장 1큰술",2,2),Count(s,"mirin","미림 1큰술",2,2),Count(s,"sugar","설탕 1작은술"),Count(s,"tendonpot","삶은 힘줄 넣기"),Count(s,"radishpot","데친 무 넣기"),Count(s,"fire","약불 한 칸",1,1),Time(s,"stew","약불로 조리기",25,35)),
            Step(s,"달걀 넣고 10분, 국물째 담기", "껍질 벗긴 달걀 2개를 넣고 10분 더 끓여 간을 맞춘 뒤 국물과 담아요. 원문에 없어 정한 값: 10분 판정 9~11분, 소금 0~1꼬집(선택), 1인분 무 2조각·힘줄·달걀 1개·국물 2국자.","달걀 2 → 10분 → 소금 0~1 → 건더기 → 국물 2","5 · 달걀 넣고 10분 더 끓여 간 맞추고 국물과 담기","odenserve",true,
                Count(s,"eggin","삶은 달걀 넣기",2,2,"개",Sfx.Plop),Time(s,"eggstew","달걀 간 배기",9,11),Count(s,"salt","소금 (선택)",0,1),Count(s,"plate","건더기 담기"),Count(s,"ladle","국물 담기",2,2,"국자",Sfx.Pour))
        });
    }
}
