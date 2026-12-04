using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    // Existing Scenario art, cropped to one real ingredient; no generated full-screen replacement.
    internal static class GangCutArt
    {
        internal const int TofuCubes = 24, ChiliRings = 8;
        private static readonly Dictionary<string, PixelSprite> Cache = new Dictionary<string, PixelSprite>();
        internal static PixelSprite Shape(string key, int w, int h)
        {
            string id = key + w + ":" + h;
            if (Cache.TryGetValue(id, out var s)) return s;
            var source = key == "block" ? ScenarioCookingSprites.Trim("A11/01_tofu_plain")
                : key == "ring" ? ScenarioCookingSprites.Crop("A03/04_chili_rings", 11, 26, 16, 16)
                : key == "chili" ? ScenarioCookingSprites.Trim("A03/03_chili_whole")
                : ScenarioCookingSprites.Trim("A11/01_tofu_plain");
            s = new PixelSprite(w, h);
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                s.Px[y * w + x] = ScenarioCookingSprites.Sample(source, (x + .5f) / w, (y + .5f) / h);
            Cache[id] = s; return s;
        }
        internal static void TofuCube(PixelCanvas a, Vector2 p, Color32? coat = null)
        {
            var s = Shape("cube", 7, 6);
            if (!coat.HasValue) { a.Blit(s, Mathf.Round(p.x), Mathf.Round(p.y)); return; }
            for (int y = 0; y < s.H; y++) for (int x = 0; x < s.W; x++)
            {
                var c = s.Px[y * s.W + x]; if (c.a == 0) continue;
                a.Blend(Mathf.RoundToInt(p.x) + x, Mathf.RoundToInt(p.y) + y, Mix(c, coat.Value, .25f));
            }
        }
        internal static void ChiliRing(PixelCanvas a, float x, float y, float scale = 1)
            => a.BlitScaled(Shape("ring", 5, 5), Mathf.Round(x), Mathf.Round(y), 5 * scale, 5 * scale);
        internal static void ChiliHeap(PixelCanvas a, float x, float y, int count, float scale = 1)
        { for (int i = 0; i < count; i++) ChiliRing(a, x + (i % 4 - 1.5f) * 6 * scale, y - i / 4 * 5 * scale, scale); }
        private static PixelSprite ChiliRemainder(int cuts, bool stem)
        {
            string id = "chili-rest" + cuts + stem;
            if (Cache.TryGetValue(id, out var result)) return result;
            var s = Shape("chili", 73, 24); result = new PixelSprite(73, 24);
            int left = (stem ? 0 : 13) + cuts * 7;
            for (int y = 0; y < s.H; y++) for (int x = left; x < s.W; x++)
                result.Px[y * s.W + x] = s.Px[y * s.W + x];
            Cache[id] = result; return result;
        }
        internal static void ChiliScene(PixelCanvas a, VegetablePrepState state, string action, float t)
        {
            var v = state.Vegetable; int cuts = Mathf.RoundToInt(v.V("cut"));
            if (action == "cut" && t >= 0 && t < .5f) cuts--;
            cuts = Mathf.Clamp(cuts, 0, 8);
            a.Blit(KitchenArt.CuttingBoard(198, 78), 13, 64);
            FinalArt.Plate(a, 171, 121, 23, 13);
            bool collected = v.V("collect") >= 1, flying = action == "collect" && t >= 0;
            if (!collected && cuts < 8) a.Blit(ChiliRemainder(cuts, v.V("trim") < 1), 49, 91);
            if (!flying) ChiliHeap(a, collected ? 171 : 98, collected ? 120 : 126, cuts);
            if (v.V("trim") >= 1) a.Blit(ScenarioCookingSprites.Crop("A03/03_chili_whole", 8, 22, 12, 18), 24, 77);
            if (action == "cut" && cuts < 8)
                for (int y = 90; y < 113; y += 4) a.FillRect(62 + cuts * 7, y, 1, 2, Hex("#8fc9b1"));
            for (int i = 0; i < state.Current; i++)
            {
                var previous = state.Items[i]; FinalArt.Plate(a, 39 + i * 45, 145, 20, 9);
                VegetablePrepArt.Prepared(a, previous, 39 + i * 45, 143, Mathf.RoundToInt(previous.V("cut")), Mathf.RoundToInt(previous.V("cross")), true, .65f);
            }
        }
        internal static void ChiliTool(PixelCanvas a, PrepVegetable v, string action, float t)
        {
            if (action == "wash") return;
            if (action == "collect" && t >= 0)
            {
                var p = Vector2.Lerp(new Vector2(98,126), new Vector2(171,120), t);
                ChiliHeap(a,p.x,p.y - Mathf.Sin(t * Mathf.PI) * 17,8); return;
            }
            if (action == "dry")
            { a.FillRect(67 + (t >= 0 ? t * 15 : 0), 86, 28, 20, Hex("#eee9d6")); VegetablePrepArt.Claw(a, 80, 75); return; }
            if (action == "cut")
            {
                int cuts = Mathf.Clamp(Mathf.RoundToInt(v.V("cut")) - (t >= 0 && t < .5f ? 1 : 0),0,7);
                float x = 62 + cuts * 7;
                FinalArt.Knife(a, x, 99 + (t >= 0 ? Mathf.Sin(t * Mathf.PI) * 13 : 0));
                VegetablePrepArt.Claw(a, x + 15, 80); return;
            }
            VegetablePrepArt.Claw(a, 55, 80);
        }
    }

    internal sealed class GdTofuGame : PhaseGame
    {
        private readonly GdState state;
        internal string Action => Finished ? "done" : Cur.Key;
        internal float Animation => Acting ? T : -1;
        internal float Value(string key) => V(key);
        internal GdState State => state;
        internal GdTofuGame(KitchenContext k, GdState state) : base(k)
        {
            this.state = state; state.Heat = 1; state.L.Tofu = state.L.Crumble = state.L.Reduce = 0;
            Count("drain", "두부 1/2모의 포장 물 따라 버리기", 1);
            Count("place", "두부를 도마에 평평하게 놓기", 1);
            Count("layers", "① 옆으로 1번 잘라 판 2장 만들기", 1, true);
            Count("strips", "② 판 한 장씩 길게 썰어 막대 만들기", 4, true);
            Count("rotate", "칼 내려놓고 막대 방향을 90° 바꾸기", 1);
            Count("cross", "③ 막대를 가로로 3번 썰어 큐브 만들기", 3, true);
            Count("transfer", "썬 두부를 모두 뚝배기에 넣기", 1, true);
            Add(new Phase { Key="slide", Label="두부 큐브 옮기는 중", Kind=PhaseKind.Anim, Dur=.9f, Graded=false,
                Set=v=> { if(v>=1) state.L.Tofu=1; } });
            Add(new Phase { Key="knob", Label="불 한 칸 올려 중약불", Lo=1, Hi=1, Max=3, Sound=Sfx.Tick, Set=v=>state.Heat=1+Mathf.RoundToInt(v) });
            Add(new Phase { Key="simmer", Label="국물이 자작할 때 누르기", Kind=PhaseKind.Timed, Rate=.085f, Lo=.85f, Hi=1.05f, Max=1.5f, Weight=2,
                Set=v=> { state.L.Reduce=v; state.Boil=.4f+state.Heat*.2f; }, Text=v=>v>=.85f ? "자작해요" : "아직 국물이 많아요" });
        }
        private void Count(string key,string label,int count,bool graded=false)
            => Add(new Phase { Key=key,Label=label,Lo=count,Hi=count,Max=count,Graded=graded,Act=.65f,Sound=Sfx.Tap });
        protected override string Hint => Action switch {
            "layers" => "칼 위에 손을 두지 않아요 · 두께 1.5cm",
            "strips" => "판 1장씩 · 폭 1.5cm · 판마다 2번",
            "rotate" => "칼을 내려놓고 막대를 세로로 돌려요",
            "cross" => "손끝은 칼 뒤로 · 끝부터 1.5cm 간격",
            "simmer" => "국물이 재료보다 낮아져 자작하면 눌러요",
            _ => Finished ? "두부 큐브가 그대로 이어져요" : Cur.Label };
        protected override string GoodNote() => "두부를 큐브로 썰어 넣고 중약불에서 자작하게 끓였어요";
        protected override void Commit() => state.Changed?.Invoke();
        protected override void Tick(float dt) { if(Is("simmer")) Get("simmer").Rate=state.Heat>=2 ? .085f : .045f; }
        public override void Skip() { foreach(var p in Phases) { p.Value=p.Lo; p.Set?.Invoke(p.Lo); } state.L.Tofu=1; state.L.Crumble=0; Commit(); }
        public override string Measure() => $"두부 가로 썰기 {V("cross"):0}/3 · {(state.L.Tofu>0 ? "넣음" : "도마에서 준비 중")}";
        public override void Gauges(List<Gauge> list)
        {
            base.Gauges(list);
            if(list.Count>0) { var g=list[0]; g.ZoneLabel=Hint; list[0]=g; }
        }
        private bool Cooking => Reached("slide");
        public override void Art(PixelCanvas a)
        {
            if (Cooking)
            {
                GdGame.Pot(a,state.L,150,88,50,20,30,Is("simmer") ? .65f : .25f,K.Time);
                KimchiJeonArt.Knob(a,34,150,state.Heat);
                return;
            }
            GdGame.Pot(a,state.L,267,104,29,12,18,.15f,K.Time);
            a.Blit(KitchenArt.CuttingBoard(198,88),13,63);
            FinalArt.Plate(a,171,123,26,15);
            int cross=Mathf.RoundToInt(V("cross"));
            if(Is("cross") && Acting && T<.5f) cross--;
            cross=Mathf.Clamp(cross,0,3);
            if(!Reached("strips"))
            {
                if(V("layers")>0) {
                    a.Blit(GangCutArt.Shape("block",53,18),60,87);
                    a.Blit(GangCutArt.Shape("block",53,18),63,110);
                } else a.Blit(GangCutArt.Shape("block",53,40),60,87);
            }
            else if(!Reached("rotate"))
            {
                int cuts=Mathf.RoundToInt(V("strips"));
                for(int slab=0;slab<2;slab++)
                {
                    int n=Mathf.Clamp(cuts-slab*2,0,2);
                    for(int bar=0;bar<=n;bar++) a.Blit(GangCutArt.Shape("cube",(bar==n ? 3-n : 1)*14,16),48+bar*17,86+slab*28);
                }
            }
            else
            {
                bool rotated=V("rotate")>=1;
                for(int bar=0;bar<6;bar++)
                    if(cross<3)
                        a.Blit(GangCutArt.Shape("cube",rotated ? 10 : 40,rotated ? (4-cross)*8 : 7),rotated ? 37+bar*16 : 47,rotated ? 86 : 78+bar*10);
            }
            int cubes = cross==3 ? GangCutArt.TofuCubes : cross*6;
            for(int i=0;i<cubes;i++) GangCutArt.TofuCube(a,new Vector2(148+(i%6)*7,119-(i/6)*6));
            if(Is("strips")) {
                float guide=62+(Mathf.RoundToInt(V("strips"))%2)*17;
                for(int y=88;y<130;y+=4) a.FillRect(guide,y,1,2,Hex("#8fc9b1"));
            }
            if(Is("cross") && cross<3)
                for(int x=37;x<127;x+=4) a.FillRect(x,118-cross*8,2,1,Hex("#8fc9b1"));
            if(Is("drain"))
            {
                FinalArt.Plate(a,73,132,23,8);
                if(Acting) for(int i=0;i<5;i++) a.FillRect(88+i*3,127+T*9,1,3,Hex("#aedbe2"));
            }
        }
        public override void ArtTop(PixelCanvas a)
        {
            if(Done) return;
            if(Is("slide"))
            {
                float t=V("slide");
                for(int i=0;i<24;i++)
                {
                    var p=Vector2.Lerp(new Vector2(148+i%6*7,119-i/6*6),new Vector2(130+i%6*7,87-i/6*3),t);
                    p.y-=Mathf.Sin(t*Mathf.PI)*25; GangCutArt.TofuCube(a,p);
                }
                return;
            }
            if(Cooking) return;
            if(Is("rotate") || Is("transfer")) { FinalArt.Knife(a,195,78); VegetablePrepArt.Claw(a,83,69); return; }
            float x=Is("strips") ? 62+(Mathf.RoundToInt(V("strips"))%2)*17 : 54;
            float y=Is("cross") ? 115-Mathf.Min(V("cross"),2)*8 : 88;
            if(Is("layers"))
            {
                // Horizontal slice: blade enters from the right; the support hand stays above the block.
                float edge=x+47-(Acting ? T*15 : 0);
                a.FillRect(edge,109,30,6,KitchenArt.Out); a.FillRect(edge+1,110,27,4,Hex("#b5c5ca"));
                a.FillRect(edge+29,110,12,5,Hex("#704329")); VegetablePrepArt.Claw(a,70,74);
            }
            else if(Is("cross"))
            {
                int cuts=Mathf.Clamp(Mathf.RoundToInt(V("cross"))-(Acting && T<.5f ? 1 : 0),0,2);
                float yy=118-cuts*8-10+(Acting ? Mathf.Sin(T*Mathf.PI)*10 : 0);
                a.FillRect(35,yy-4,93,5,KitchenArt.Out); a.FillRect(36,yy-3,90,3,Hex("#b5c5ca"));
                a.FillRect(127,yy-3,15,5,Hex("#704329")); VegetablePrepArt.Claw(a,85,74);
            }
            else if(Is("strips"))
            {
                FinalArt.Knife(a,x,100+(Acting ? Mathf.Sin(T*Mathf.PI)*14 : 0));
                VegetablePrepArt.Claw(a,x-17,73);
            }
            else VegetablePrepArt.Claw(a,75,74);
        }
    }
}
