using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    // A14 keeps its save/unlock ID. This is the user's 2026-11-30 Notion working recipe,
    // whose ingredient amounts are explicitly provisional, not verified shop quantities.
    internal sealed class HouseBologneseState
    {
        internal float GarlicWash, GarlicTrim, GarlicSlices, GarlicTurn, GarlicChop, GarlicCollected, Oil, Beef, Pepper, Break, BrownMin;
        internal float Wine, WineMin, Onion, Garlic, SweatMin, Tomato, Crush, TomatoMin, Salt, Heat;
        internal readonly float[] Simmer = new float[12], Stir = new float[12], Water = new float[3];
        internal float FinalSalt, BoilWater, BoilSalt, BoilHeat, BringBoil, Pasta, Loosen, BoilMin, Reserve, Drained;
        internal float SaucePan, Reheat, PastaPan, PastaWater, ExtraWater, Mix, FinishMin, Plated;
        internal Action Changed;
        internal float SimmerMin { get { float n=0; foreach(float v in Simmer) n+=v; return n; } }
        internal float AddedWater { get { float n=0; foreach(float v in Water) n+=v; return n*20; } }
        internal float Liquid => Mathf.Max(0, Tomato*.9f + Wine*(1-Mathf.Clamp01(WineMin/4)*.85f) + AddedWater - SimmerMin*.85f);
        internal float Burn => Mathf.Clamp01(Mathf.Max(Mathf.Max((BrownMin-8)/4,(SweatMin-7)/4),(SimmerMin-132)/40));
        internal float SauceMass => Mathf.Max(0,Beef+Onion+Garlic+Tomato+Oil+Wine+AddedWater-SimmerMin*.85f-Wine*Mathf.Clamp01(WineMin/4)*.85f);
        internal string Summary() => $"소고기 {Beef:0}g · 소스 {SimmerMin:0}분 · 면수 {PastaWater+ExtraWater:0}ml";
        internal void Reset()
        {
            GarlicWash=GarlicTrim=GarlicSlices=GarlicTurn=GarlicChop=GarlicCollected=Oil=Beef=Pepper=Break=BrownMin=Wine=WineMin=Onion=Garlic=SweatMin=Tomato=Crush=TomatoMin=Salt=Heat=BoilHeat=0;
            Array.Clear(Simmer,0,12); Array.Clear(Stir,0,12); Array.Clear(Water,0,3);
            FinalSalt=BoilWater=BoilSalt=BringBoil=Pasta=Loosen=BoilMin=Reserve=Drained=SaucePan=Reheat=PastaPan=PastaWater=ExtraWater=Mix=FinishMin=Plated=0;
            Changed?.Invoke();
        }
    }

    internal static class HouseBolognese
    {
        internal const string Source="https://app.notion.com/p/4282c768d7e48110a2d8c703e45a49d7";
        internal static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s=new HouseBologneseState();
            var course=new PotatoKitchen.CustomCourse {
                Dish="볼로네제 파스타",Stage=recipe.Id,FinishLabel="수제 볼로네제 보기",
                GoodLine="고기를 갈색으로 볶고 토마토와 오래 끓여 맛이 깊어졌어. 면에 고기 소스가 잘 감겼네!",
                BadLine="고기 색, 약불에 끓인 시간, 면의 익힘을 다시 살펴보자.",
                Reset=s.Reset,
                DrawResult=(a,k)=>HouseBologneseArt.Served(a,s,91,100,k.Time,s.Plated)
            };
            s.Changed=()=>course.Measure=s.Summary();
            string provisional="노션의 테스트용 권장량이며 가게 확정 배합은 아니에요. ";
            string chosen=" 원문에 없어 정한 값: ";
            var names=new[] {"마늘 씻고 잘게 다지기","소고기 풀어 갈색으로 볶기","와인 넣고 충분히 졸이기","양파·마늘 함께 볶기","토마토홀 넣어 으깨기","약불로 2시간 끓이기","스파게티 삶고 면수 남기기","소스·면·면수 함께 섞기","접시에 담기"};
            var desc=new[] {
                provisional+"양파60g 손질에 이어 깐마늘10g을 씻고 단단한 뿌리 끝을 잘라요. 한쪽 평평한 면을 아래로 놓고 손끝을 오므려 잡아, 얇게 썬 뒤 방향을 바꿔 잘게 다져요. 양파·마늘 준비는 합쳐 실제 약5분이에요."+chosen+"깐마늘 사용, 약3mm·대표 칼질6번.",
                provisional+"냄비에 올리브오일15ml, 다진 소고기150g, 후추0.5g을 넣어요. 주걱으로 덩어리를 풀며 중불에서5~7분 볶아 분홍빛과 바닥의 물기가 줄고 갈색이 나게 해요. 고기를 넣자마자 갈색으로 바꾸지 않아요."+chosen+"중불2칸·대표 풀기6번. 게임1초=실제1분.",
                "레드와인50ml를 넣고3~5분 졸여요. 바닥에 붙은 갈색 고기 맛을 주걱으로 긁어 섞어요. 와인의 강한 향이 줄고 물기가 줄어드는 상태를 봐요. 완전히 무알코올이 됐다는 뜻은 아니에요."+chosen+"대표 긁어 섞기3번. 게임1초=실제1분.",
                "앞에서 다진 마늘10g과 양파60g을 고기에 넣고 약5분 함께 볶아요. 마늘이 타지 않도록 바닥까지 저어요. 고기·와인은 앞 단계의 실제 상태 그대로 남아요."+chosen+"대표 섞기4번·게임1초=실제1분.",
                "토마토홀200g은 통조림 속 토마토즙까지 함께 넣어요. 주걱으로2분 정도 으깨고 소금 약2g을 넣어요. 당근·셀러리·페이스트·스톡·허브는 넣지 않아요."+chosen+"대표 으깨기6번·소금0.5g씩4번·게임1초=실제1분.",
                "불을 약불로 줄이고 실제2시간 끓여요. 게임1초는 실제5분이며, 실제10분씩12구간으로 나눠 바닥까지 저어요. 수분 기준선보다 낮으면 물을 조금 보충하고, 충분하면 선택 완료로 바로 넘어가요. 마지막에 농도·간을 확인해요."+chosen+"대표 젓기10분마다1번·물20ml씩·마지막 소금0.25g씩. 게임의 시간 허용은 구간당10~11분.",
                "물1L에 소금10g을 넣어 팔팔 끓인 뒤 마른 스파게티100g을 넣어요. 붙지 않게 젓고 삶은 뒤 면수50ml를 떠 두고 체에 건져요. 제품마다 달라 포장 시간을 우선해요."+chosen+"이 면은 포장9분 기준, 팬 조리1~2분을 고려해8분 삶기·대표 젓기2번·물1L/소금10g. 게임1초=실제1분.",
                "완성된 소스를 팬으로 모두 옮겨 데워요. 삶은 면을 넣고 면수30ml부터 넣어요. 뻑뻑하면10ml씩 추가해 총30~50ml로 조절해요. 중불에서1~2분 섞어 소스가 면에 고루 묻게 해요."+chosen+"팬 데우기1분·대표 섞기6번·게임1초=실제1분.",
                "집게로 면을 돌돌 말아 담고 팬에 남은 고기 소스도 함께 옮겨요. 이번 수제 레시피에는 치즈·토치·브로콜리·올리브·파슬리 토핑이 없어요."+chosen+"옮기기2번. 분량은 노션의 테스트용 권장량을 사용했어요."
            };
            var hints=new[] {"씻기 → 뿌리 끝 정리 → 얇게 썰고 다지기","오일15ml → 고기150g·후추0.5g → 풀기 → 갈색","와인50ml → 바닥 긁기 → 3~5분 졸이기","마늘10g → 양파60g → 저으며5분","토마토·즙200g → 으깨기 → 2분 → 소금2g","약불 → 10분씩 끓이고 젓기 → 농도·간 확인","물·소금 → 끓으면 면100g → 8분 → 면수50ml","소스 데우기 → 면 → 면수30~50ml → 1~2분","면과 고기 소스 모두 담기"};
            var times=new[] {40,45,40,40,40,110,65,60,25};
            course.Steps=new PotatoKitchen.StepDef[names.Length];
            for(int i=0;i<names.Length;i++) {
                int stage=i;
                course.Steps[i]=new PotatoKitchen.StepDef {Name=names[i],Desc=desc[i],Hint=hints[i],Time=times[i],Stove=i>0&&i<8,Demo=PotatoKitchen.Demo.Tap,
                    Clue="사용자 승인 수제 소스 · 노션 "+Source+" · 계량은 테스트용",Make=k=>new HouseBologneseGame(k,s,stage)};
            }
            course.Measure=s.Summary(); return course;
        }
    }

    internal sealed class HouseBologneseGame : PhaseGame
    {
        internal readonly HouseBologneseState State;
        internal readonly int Stage;
        internal string Action => Finished ? "done" : Cur.Key;
        internal float Animation => Acting ? T : -1;
        private readonly string hint;
        internal HouseBologneseGame(KitchenContext k,HouseBologneseState s,int stage) : base(k)
        {
            State=s; Stage=stage; hint="표시된 횟수를 채우면 자동으로 넘어가요";
            switch(stage)
            {
                case 0:
                    Count("wash","깐마늘10g 씻기",1,v=>s.GarlicWash=v,false);
                    Count("trim","단단한 뿌리 끝 자르기",3,v=>s.GarlicTrim=v,false);
                    Count("slice","마늘 얇게 썰기 · 손끝은 오므려요",3,v=>s.GarlicSlices=v);
                    Count("turn","칼 내려놓고 마늘 방향 바꾸기",1,v=>s.GarlicTurn=v,false);
                    Count("chop","첫 칼집과 직각으로 잘게 다지기",6,v=>s.GarlicChop=v);
                    Count("collect","다진 마늘 그릇에 담기",1,v=>s.GarlicCollected=v,false);
                    hint="칼을 잡지 않는 손은 손끝을 오므려 칼날 뒤에 두어요"; break;
                case 1:
                    Count("oil","올리브오일15ml 두르기",1,v=>s.Oil=v*15);
                    Count("beef","다진 소고기150g 넣기",1,v=>s.Beef=v*150);
                    Count("pepper","후추0.5g 넣기",1,v=>s.Pepper=v*.5f);
                    Count("break","주걱으로 고기 덩어리 풀기",6,v=>s.Break=v);
                    Time("brown","물기 날리고 갈색으로 · 실제5~7분",5,7,10,1,v=>s.BrownMin=v);
                    s.Heat=2; hint="분홍빛이 줄고 바닥의 물기가 날아가 갈색이 나면 눌러요"; break;
                case 2:
                    Count("wine","레드와인50ml 넣기",1,v=>s.Wine=v*50);
                    Count("scrape","주걱으로 바닥의 갈색 맛 긁어 섞기",3,null);
                    Time("wineReduce","와인 졸이기 · 실제3~5분",3,5,7,1,v=>s.WineMin=v);
                    hint="강한 와인 향과 물기가 줄어요. 전부 무알코올이 되는 것은 아니에요"; break;
                case 3:
                    Count("garlic","다진 마늘10g 넣기",1,v=>s.Garlic=v*10*Mathf.Clamp01(s.GarlicChop/6));
                    Count("onion","손질해 둔 양파60g 넣기",1,v=>s.Onion=v*60);
                    Count("sweatStir","마늘이 타지 않게 바닥까지 젓기",4,null);
                    Time("sweat","양파·마늘 함께 볶기 · 실제5분",4.5f,5.5f,8,1,v=>s.SweatMin=v);
                    hint="양파가 반투명해져요. 마늘 가장자리가 검어지기 전에 눌러요"; break;
                case 4:
                    Count("tomato","토마토홀과 통조림 즙200g 넣기",1,v=>s.Tomato=v*200);
                    Count("crush","주걱으로 토마토홀 으깨기",6,v=>s.Crush=v);
                    Time("tomatoTime","토마토 으깨며 익히기 · 실제2분",1.8f,2.2f,4,1,v=>s.TomatoMin=v);
                    Count("salt","소금0.5g씩 · 합계 약2g",4,v=>s.Salt=v*.5f);
                    hint="큰 토마토 덩어리가 줄고 고기와 토마토즙이 섞여요"; break;
                case 5:
                    Count("low","불을 약불로 줄이기",1,v=>s.Heat=1);
                    for(int i=0;i<12;i++) {
                        int n=i;
                        Time("simmer"+i,$"약불10분 · {i+1}/12구간",10,11,15,5,v=>s.Simmer[n]=v);
                        Count("stir"+i,$"{i+1}번째 · 주걱으로 바닥까지 젓기",1,v=>s.Stir[n]=v);
                        if(i==2||i==5||i==8) {
                            int water=i/3;
                            Optional("water"+water,"수분 확인 · 필요하면 물20ml씩",1,2,v=>s.Water[water]=v);
                        }
                    }
                    Count("check","불 끄고 농도·간 확인하기",1,v=>s.Heat=0,false);
                    Optional("finalSalt","마지막 간 · 부족할 때만 소금0.25g",1,2,v=>s.FinalSalt=v*.25f);
                    hint="기준선 아래로 마르면 물 보충, 충분하면 선택 완료를 눌러요"; break;
                case 6:
                    Count("waterPot","물250ml씩 · 1L 준비",4,v=>s.BoilWater=v*250);
                    Count("waterSalt","면 삶을 소금5g씩 · 합계10g",2,v=>s.BoilSalt=v*5);
                    Count("boilFire","센불4칸으로 켜기",1,v=>s.BoilHeat=4);
                    Time("bringBoil","물이 팔팔 끓으면 누르기",5,6,8,1,v=>s.BringBoil=v);
                    Count("pasta","건면100g 넣고 넘치지 않게 중불",1,v=> {s.Pasta=v*100;s.BoilHeat=2;});
                    Count("loosen","면이 붙지 않게 젓기",2,v=>s.Loosen=v);
                    Time("boil","포장9분 면 · 여기서는8분 삶기",7.5f,8.5f,11,1,v=>s.BoilMin=v);
                    Count("reserve","면수10ml씩 · 50ml 남기기",5,v=>s.Reserve=v*10);
                    Add(new Phase {Key="drain",Label="체에 건져 물 빼기",Kind=PhaseKind.Anim,Dur=1.1f,Graded=false,Set=v=>s.Drained=v});
                    hint="이 면은 포장9분, 팬에서1~2분 더 익혀요. 면수는 먼저 남겨요"; break;
                case 7:
                    Count("saucePan","만든 고기 소스를 팬으로 옮기기",1,v=>s.SaucePan=s.Tomato>0&&s.Beef>0 ? v : 0);
                    Time("reheat","소스 데워 보글보글",.8f,1.2f,3,1,v=>s.Reheat=v);
                    Count("pastaPan","체에 건진 면 모두 넣기",1,v=>s.PastaPan=Mathf.Min(s.Pasta,s.Pasta*s.Drained)*v);
                    Count("pastaWater","면수10ml씩 · 우선30ml",3,v=>s.PastaWater=Mathf.Min(s.Reserve,v*10));
                    Optional("extraWater","뻑뻑하면 면수10ml씩 추가",2,2,v=>s.ExtraWater=Mathf.Min(Mathf.Max(0,s.Reserve-s.PastaWater),v*10));
                    Count("mix","면과 소스 고루 섞기",6,v=>s.Mix=v);
                    Time("finish","중불에서 실제1~2분 마무리",1,2,3,1,v=>s.FinishMin=v);
                    s.Heat=2; hint="면수는 총30~50ml예요. 면 사이에 고기 소스가 고루 묻도록 섞어요"; break;
                default:
                    Count("plate","집게로 면과 고기 소스 모두 담기",2,v=>s.Plated=Mathf.Clamp01(v/2));
                    s.Heat=0; hint="팬에 남은 고기 소스도 함께 담아요. 추가 토핑은 없어요"; break;
            }
        }
        private void Count(string key,string label,int n,Action<float> set,bool grade=true)
            => Add(new Phase {Key=key,Label=label,Lo=n,Hi=n,Max=n,Act=.5f,Graded=grade,Set=set,Sound=key.Contains("stir")||key=="mix" ? Sfx.Stir:Sfx.Tap,Text=v=>$"{v:0}/{n}"});
        private void Optional(string key,string label,float hi,float max,Action<float> set)
            => Add(new Phase {Key=key,Label=label,Lo=0,Hi=hi,Max=max,Act=.4f,Set=set,Text=v=>v==0 ? "추가 없음" : $"{v:0}번 추가"});
        private void Time(string key,string label,float lo,float hi,float max,float rate,Action<float> set)
            => Add(new Phase {Key=key,Label=label,Kind=PhaseKind.Timed,Lo=lo,Hi=hi,Max=max,Rate=rate,Weight=2,Set=set,Sound=Sfx.Tick,Text=v=>$"실제 {v:0.#}분"});
        protected override string Hint => hint;
        protected override string GoodNote() => Stage==5 ? $"약불에 {State.SimmerMin:0}분 끓이며 바닥까지 저었어요" : "양과 조리 상태를 맞췄어요. 앞 단계의 재료가 그대로 이어져요";
        protected override void Commit() => State.Changed?.Invoke();
        public override void Skip() { foreach(var p in Phases) {p.Value=p.Lo;p.Set?.Invoke(p.Lo);} Commit(); }
        public override void Art(PixelCanvas a) => HouseBologneseArt.Scene(a,State,Stage,Action,Animation,K.Time);
        public override void ArtTop(PixelCanvas a) => HouseBologneseArt.Tools(a,State,Stage,Action,Animation,K.Time);
        public override void Gauges(List<Gauge> list)
        {
            base.Gauges(list);
            if(Stage==5) {
                int stirs=0; foreach(float v in State.Stir) if(v>=1) stirs++;
                list.Add(Gauge.Meter("소스 · 실제 누적 시간",Mathf.Clamp01(State.SimmerMin/120),$"{State.SimmerMin:0} / 120분 · 젓기 {stirs}/12"));
            }
        }
    }
}
