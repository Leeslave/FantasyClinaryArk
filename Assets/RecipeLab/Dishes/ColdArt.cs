using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    internal static class ColdArt
    {
        private static PixelSprite board;
        private static readonly Color32 Skin=Hex("#345b36"),CuFlesh=Hex("#d7e2a4"),Bran=Hex("#b48c5d"),Red=Hex("#e86b65"),Out=KitchenArt.Out;
        private static void Counter(PixelCanvas a)
        {
            for(int y=84;y<180;y++)for(int x=0;x<320;x++)
                a.Blend(x,y,y%27==3?Hex("#663c29"):DongpoArt.Shade(Hex("#b8865a"),.76f+(Hash(x/7,y/3)-.5f)*.13f,x,y));
        }
        private static void Board(PixelCanvas a)=>a.Blit(board??=KitchenArt.CuttingBoard(284,82),18,77);
        private static void BluePlate(PixelCanvas a,float x,float y,float rx,float ry)
        {
            a.Ellipse(x+2,y+5,rx,ry,Out);a.Ellipse(x,y+1,rx,ry,Hex("#7b9aab"));
            a.Ellipse(x,y,rx-2,ry-2,Hex("#334d65"));a.Ellipse(x,y-1,rx-5,ry-5,Hex("#243d54"));
            for(int i=0;i<12;i++) {float t=i*6.28f/12;a.FillRect(x+Mathf.Cos(t)*(rx-3),y+Mathf.Sin(t)*(ry-3),1,1,Hex("#c7d6ce"));}
        }
        // Long ridged cucumber, narrowed at both ends, with a crooked stem rather than an oval token.
        public static void Cucumber(PixelCanvas a,float cx,float cy,float len,float width,float pickle,float bran=0,float angle=0)
        {
            cx=Mathf.Round(cx);cy=Mathf.Round(cy);
            float ca=Mathf.Cos(angle),sa=Mathf.Sin(angle);
            Color32 c=Mix(Skin,Hex("#6b7e33"),Mathf.Clamp01(pickle));
            for(int v=-Mathf.CeilToInt(width);v<=width;v++)for(int u=-Mathf.CeilToInt(len/2);u<=len/2;u++)
            {
                float q=u/(len*.5f),w=width*Mathf.Pow(Mathf.Max(0,1-q*q),.28f);
                if(Mathf.Abs(v)>w)continue;
                int x=Mathf.RoundToInt(cx+u*ca-v*sa),y=Mathf.RoundToInt(cy+u*sa+v*ca);
                float light=.76f-v/width*.19f+(v%4==0?.18f:0)+(Hash(u/3,v/3)-.5f)*.08f;
                Color32 cc=Mathf.Abs(v)>w-1?Out:DongpoArt.Shade(c,light,x,y);
                if(bran>0&&Hash(u,v+12)<bran*.7f)cc=DongpoArt.Shade(Bran,.7f+Hash(v,u)*.3f,x,y);
                a.Blend(x,y,cc);
            }
            a.FillRect(cx-len/2-3,cy-1,5,3,Hex("#6c8050"));
        }
        public static void CuSlice(PixelCanvas a,float cx,float cy,float r,float pickle,bool diagonal=false)
        {
            float ry=r*(diagonal?.53f:.68f);
            a.Ellipse(cx+1,cy+2,r,ry,Out);a.Ellipse(cx,cy,r,ry,Mix(Skin,Hex("#6b7735"),Mathf.Clamp01(pickle)));
            Color32 flesh=Mix(CuFlesh,Hex("#d8cf86"),Mathf.Clamp01(pickle)*.4f);
            flesh=Mix(flesh,Hex("#ae9b5c"),Mathf.Clamp01(pickle-2)*.55f);
            a.Ellipse(cx-1,cy-1,r-1.5f,Mathf.Max(1,ry-1.3f),flesh);
            a.Ellipse(cx,cy,r*.45f,ry*.46f,Hex("#e7e7b8"));
            for(int i=0;i<5;i++){float t=i*6.28f/5;a.FillRect(cx+Mathf.Cos(t)*r*.38f,cy+Mathf.Sin(t)*ry*.38f,1,1,Hex("#9fab72"));}
        }
        private static void BranBox(PixelCanvas a,ColdState s,float cx,float cy,float k=1,bool closed=false)
        {
            float w=112*k,h=46*k,x0=cx-w/2,y0=cy-h/2;
            a.FillRect(x0-2,y0-2,w+4,h+13*k,Out);a.FillRect(x0,y0,w,h+10*k,Hex("#96b0a7"));
            for(int y=(int)y0+3;y<y0+h-2;y++)for(int x=(int)x0+3;x<x0+w-3;x++)
                a.Blend(x,y,DongpoArt.Shade(Bran,.66f+Hash(x,y)*.3f,x,y));
            float hole=Mathf.Clamp01(s["hollow"]/3),cover=Mathf.Clamp01(s["coverbran"]/4);
            if(hole>0&&cover<1)
            {
                a.Ellipse(cx,cy-9*k,45*k*hole,8*k,Hex("#775436"));a.Ellipse(cx,cy+9*k,45*k*hole,8*k,Hex("#775436"));
                for(int i=0;i<Mathf.Min(2,s["bury"]);i++)
                    Cucumber(a,cx,cy+(-9+i*18)*k,80*k,5*k,s.Cure,cover*.8f);
                // Covering advances in four broad scoops from left to right and actually hides the cucumbers.
                float end=x0+4+(w-8)*cover;
                for(int y=(int)y0+3;y<y0+h-2;y++)for(int x=(int)x0+3;x<end;x++)
                    a.Blend(x,y,DongpoArt.Shade(Bran,.65f+Hash(x,y)*.3f,x,y));
            }
            a.FillRect(x0,y0+h,w,3*k,Hex("#c1d0c0"));
            if(closed){a.FillRect(x0-3,y0-5*k,w+6,6*k,Hex("#d3dfd3"));a.FillRect(x0+3,y0-4*k,w-6,1,Hex("#f6f7df"));}
        }
        private static void Faucet(PixelCanvas a,float time,bool running)
        {
            a.FillRect(59,93,7,39,Out);a.FillRect(60,94,5,37,Hex("#a5bcc0"));
            a.FillRect(60,90,58,7,Out);a.FillRect(61,91,56,5,Hex("#bdcecb"));
            a.FillRect(112,94,6,15,Hex("#a6bdc1"));a.FillRect(60,89,51,1,Hex("#e8efdc"));
            if(running)for(int j=109;j<132;j++)a.FillRect(114+Mathf.Sin(time*13+j*.4f),j,2,1,Hex("#bedcdd"));
        }
        public static void Cloth(PixelCanvas a,float x,float y,float t)
        {
            x+=Mathf.Sin(t*6.28f)*10;
            a.FillRect(x-16,y-5,31,15,Hex("#eee4c8"));a.FillRect(x-16,y+7,31,3,Hex("#ada68f"));
            for(int i=0;i<4;i++)a.FillRect(x-13+i*8,y-4,1,11,Hex("#c3c7b0"));
        }
        private static void PicklePlate(PixelCanvas a,ColdState s,float x,float y,float k=1)
        {
            BluePlate(a,x,y,65*k,25*k);
            int n=s["slice"]>0?Mathf.Min(20,Mathf.RoundToInt(s["slice"])+2):0;
            float leftBran=Mathf.Clamp01(1-s["scrub"]/3);
            for(int i=0;i<n;i++)
            {
                int row=i/5,rowN=Mathf.Min(5,n-row*5);
                float xx=x-(rowN-1)*10*k+(i%5)*20*k,yy=y-11*k+row*11*k;
                CuSlice(a,xx,yy,9*k,s.Cure,true);
                if(leftBran>0)a.FillRect(xx-2,yy,3,2,DongpoArt.Shade(Bran,.8f,(int)xx,(int)yy));
            }
        }
        // Flesh, pale rind, striped green skin and a darker side plane form a triangular wedge.
        public static void MelonWedge(PixelCanvas a,float cx,float by,float w,float h,int seed,float cold=0)
        {
            cx=Mathf.Round(cx);by=Mathf.Round(by);h=Mathf.Max(1,Mathf.Round(h));
            for(int y=0;y<=h;y++)for(int x=-Mathf.CeilToInt(w);x<=w+4;x++)
            {
                float half=w*y/h,px=cx+x,py=by-h+y;
                if(x< -half-1||x>half+3)continue;
                Color32 c;
                if(x>half){if(y<5)continue;c=y>h-4?Hex("#264c35"):Hex("#a84343");}
                else if(Mathf.Abs(x)>half-.8f)c=Out;
                else if(y>h-3)c=((x+seed*3)/4)%2==0?Hex("#386a3f"):Hex("#284d35");
                else if(y>h-6)c=Hex("#e6e2b4");
                else c=DongpoArt.Shade(Red,.92f-x/(w*5)+Hash(x/3,y/3+seed)*.07f,(int)px,(int)py);
                a.Blend(Mathf.RoundToInt(px),Mathf.RoundToInt(py),c);
            }
            for(int i=0;i<6;i++)
            {
                float v=.35f+Hash(i,seed)*.39f,xx=cx+(Hash(seed,i)-.5f)*w*v*1.5f,yy=by-h+h*v;
                a.FillRect(xx,yy,1,3,Hex("#4b2930"));a.FillRect(xx+1,yy+1,1,2,Hex("#734334"));
            }
            if(cold>0)for(int i=0;i<3;i++)a.FillRect(cx-w*.6f+i*w*.5f,by-8-i%2*5,1,2,Hex("#f9b9ae"));
        }
        private static void MelonPlate(PixelCanvas a,ColdState s,float x,float y,float k=1,bool all=false,bool remaining=false)
        {
            GrArt.LongPlate(a,x,y+4,140*k,60*k);
            int count=all?Mathf.Min(7,Mathf.RoundToInt(s["meloncut"])+1):Mathf.Min(Mathf.RoundToInt(s["plate"]),Mathf.RoundToInt(s["meloncut"])+1);
            if(remaining)count=Mathf.Max(0,count-Mathf.RoundToInt(s["plate"]));
            for(int i=0;i<count;i++)
            {
                float xx=x-43*k+(i%4)*28*k,yy=y+13*k-(i%2)*8*k;
                MelonWedge(a,xx,yy,14*k,41*k,31+i,s["chill"]/45);
            }
            if(s["salt"]>0)for(int i=0;i<count*4;i++)a.FillRect(x-39*k+(i%4)*24*k+(Hash(i,3)-.5f)*8,y-6*k+(Hash(i,9)-.5f)*10,1,1,Hex("#fff7e6"));
        }
        // Fine long radish ribbons curve over one another; drainage removes their watery blue-grey cast.
        private static void Strands(PixelCanvas a,float cx,float cy,float rx,float height,float amount,float wet,int seed=3)
        {
            int n=Mathf.RoundToInt(Mathf.Min(1.7f,amount)*135);
            for(int i=0;i<n;i++)
            {
                float dx=(Hash(i,seed)-.5f)*rx*1.65f,baseY=cy+(Hash(seed,i)-.5f)*9;
                float topY=baseY-height*Mathf.Sqrt(Mathf.Max(0,1-Sq(dx/rx)))*(.55f+Hash(i,12)*.45f);
                for(float t=0;t<1;t+=.02f)
                {
                    float x=cx+dx+Mathf.Sin(t*6.28f+i)*(3+Hash(i,4)*3),y=Mathf.Lerp(topY,baseY,t);
                    Color32 c=i%4==0?Hex("#a9b8b1"):Mix(Hex("#fffdf0"),Hex("#c9dedc"),wet*.35f);
                    a.Blend(Mathf.RoundToInt(x),Mathf.RoundToInt(y),c);
                }
            }
        }
        private static void Leaf(PixelCanvas a,float cx,float cy,float k)
        {
            for(int y=-15;y<=10;y++)for(int x=-12;x<=12;x++)
            {
                float w=12*Mathf.Sin((y+16)/27f*Mathf.PI)*(y%3==0?1:.9f);
                if(Mathf.Abs(x)>w)continue;
                a.FillRect(cx+x*k,cy+y*k,k,k,DongpoArt.Shade(Hex("#46755a"),.85f-x*.015f-y*.006f,x,y));
            }
            for(int y=-12;y<14;y++)a.FillRect(cx,cy+y*k,1,k,Hex("#9bb18a"));
        }
        private static void TsumaPlate(PixelCanvas a,ColdState s,float x,float y,float k=1)
        {
            BluePlate(a,x,y+6,67*k,24*k);
            for(int i=0;i<Mathf.Min(2,s["leaf"]);i++)Leaf(a,x+(-31+i*61)*k,y-13*k,k);
            float qty=Mathf.Clamp01(s["shred"]/12)*Mathf.Min(1.5f,s["pile"]/3);
            float intact=Mathf.Clamp(1-Mathf.Max(0,s["shred"]-14)*.035f,.5f,1);
            Strands(a,x,y+10*k,38*k,34*k*intact,qty,Mathf.Clamp01(1-s["drain"]/3));
            if(s["optionalcu"]>0)for(int i=0;i<9;i++)a.FillRect(x+30*k+(i%3)*3*k,y+3*k-(i/3)*4*k,1,15*k,i%2==0?Skin:CuFlesh);
            if(s["lemon"]>0){a.Ellipse(x-40*k,y+10*k,9*k,6*k,Hex("#c7a54c"));a.Ellipse(x-40*k,y+9*k,7*k,4*k,Hex("#f8e2a4"));}
            if(s["sidefish"]>0)Fish(a,x+40*k,y+12*k,.45f,1,1);
            if(s["drain"]<2&&s["pile"]>0)a.Ellipse(x,y+12*k,35*k,7*k,Rgba(170,210,215,.25f));
        }
        private static void Ice(PixelCanvas a,float x,float y)
        {
            a.FillRect(x-5,y-3,10,7,Hex("#adcbd0"));a.FillRect(x-4,y-4,8,4,Hex("#e0eeee"));a.FillRect(x-3,y-3,5,1,Hex("#fbffff"));
        }
        private static void Colander(PixelCanvas a,float x,float y,ColdState s,float time)
        {
            a.Ellipse(x,y+8,46,18,Hex("#6d8588"));a.Ellipse(x,y,49,16,Hex("#d2dbce"));a.Ellipse(x,y,45,13,Hex("#607b7c"));
            for(int j=0;j<6;j++)for(int i=0;i<12;i++)a.FillRect(x-36+i*6,y+4+j*3,2,1,Hex("#354c56"));
            Strands(a,x,y,34,12,Mathf.Clamp01(s["shred"]/12),Mathf.Clamp01(1-s["drain"]/3));
            for(int i=0;i<Mathf.Max(0,6-s["drain"]*2);i++)a.FillRect(x-25+i*10,y+20+Mathf.Repeat(time*12+i*4,14),1,2,Hex("#a6cdd3"));
        }
        private static void Mandoline(PixelCanvas a,ColdState s,float time,bool holding)
        {
            a.FillRect(64,91,125,54,Out);a.FillRect(66,92,121,50,Hex("#9baea8"));
            for(int i=0;i<7;i++)a.FillRect(74,97+i*6,105,1,Hex("#6c8582"));
            a.FillRect(112,96,7,42,Hex("#e6e6d4"));a.FillRect(114,96,2,42,Out);
            for(int i=0;i<7;i++)a.FillRect(112,98+i*5,5,1,Out);
            float left=Mathf.Clamp01(1-s["shred"]/15),xx=94+(holding?Mathf.Sin(time*9)*18:0);
            a.FillRect(xx-13,99,26,Mathf.Max(3,23*left),Hex("#f1ead0"));a.Ellipse(xx,99,13,7,Hex("#f9f4df"));
            BluePlate(a,247,132,53,22);Strands(a,245,132,38,11,s["shred"]/12,0);
        }
        public static void Fish(PixelCanvas a,float cx,float cy,float k,float top,float bottom)
        {
            float cook=Mathf.Clamp01((top+bottom)/2);
            for(int yy=-Mathf.CeilToInt(13*k);yy<=13*k;yy++)for(int xx=-Mathf.CeilToInt(37*k);xx<=37*k;xx++)
            {
                float y=yy/k,x=xx/k;
                float u=x/37f,v=y/13f,w=Mathf.Pow(Mathf.Max(0,1-u*u),.45f);
                if(Mathf.Abs(v)>w||u<-.88f)continue;
                bool rim=Mathf.Abs(v)>w-.1f;
                Color32 c=rim?Out:Mix(Hex("#739fa6"),Hex("#7f8e7e"),cook*.55f);
                float l=.9f-v*.17f-u*.08f;
                if(!rim&&Mathf.Sin(x*.43f+y*.7f)>.62f)c=Mix(Hex("#2b465b"),Hex("#515a4c"),cook);
                if(v>.32f)c=Mix(Hex("#d49b91"),Hex("#f0e5ce"),Mathf.Clamp01(bottom));
                if(u<-.78f)c=Mix(Hex("#d49b91"),Hex("#f0e5ce"),cook);
                if(top>1.35f&&Hash((int)x,(int)y)>.65f)c=Hex("#4c372b");
                a.Blend(Mathf.RoundToInt(cx)+xx,Mathf.RoundToInt(cy)+yy,DongpoArt.Shade(c,l,(int)x,(int)y));
            }
        }
        private static void Flake(PixelCanvas a,float x,float y,float r,int seed,float cooked)
        {
            for(int j=-Mathf.CeilToInt(r*.6f);j<=r*.6f;j++)for(int i=-Mathf.CeilToInt(r);i<=r;i++)
            {
                if(Mathf.Abs(i)/r+Mathf.Abs(j)/(r*.75f)>1.2f+(Hash(j,seed)-.5f)*.3f)continue;
                Color32 c=Mix(Hex("#d6a39a"),Hex("#f1e8ce"),Mathf.Clamp01(cooked));
                a.Blend(Mathf.RoundToInt(x+i),Mathf.RoundToInt(y+j),DongpoArt.Shade(c,j%3==0?.55f:.95f,i,j));
            }
        }
        private static void FishFlakes(PixelCanvas a,ColdState s,float x,float y,float k,float portion=1)
        {
            int n=Mathf.RoundToInt(Mathf.Min(24,Mathf.RoundToInt(s["flake"])*3)*portion);float cook=(s["grill1"]/3.5f+s["grill2"]/2.5f)/2;
            for(int i=0;i<n;i++)Flake(a,x+(Hash(i,31)-.5f)*55*k,y+(Hash(16,i)-.5f)*17*k,(5-2*Mathf.Clamp01(s["flake"]/8))*k,i,cook);
        }
        public static void Pestle(PixelCanvas a,float x,float y)
        {a.FillRect(x-4,y-25,8,26,Out);a.FillRect(x-3,y-24,6,24,Hex("#c6a47b"));a.Ellipse(x,y,6,4,Hex("#a67d54"));}
        private static void MisoBowl(PixelCanvas a,ColdState s,float x,float y,float remaining=1)
        {
            a.Ellipse(x,y+9,43,19,Out);a.Ellipse(x,y+8,41,18,Hex("#846044"));a.Ellipse(x,y,44,18,Hex("#b08b63"));a.Ellipse(x,y,40,15,Hex("#78523b"));
            for(int i=0;i<15;i++){float t=i*6.28f/15;for(float r=.2f;r<1;r+=.1f)a.FillRect(x+Mathf.Cos(t)*r*38,y+Mathf.Sin(t)*r*13,1,1,Hex("#a77f53"));}
            if(s["sesame"]>0)for(int i=0;i<55*remaining;i++){float xx=x+(Hash(i,7)-.5f)*50,yy=y+(Hash(8,i)-.5f)*17;a.FillRect(xx,yy,s["grind"]<5?2:1,1,Hex("#e8d3a5"));}
            if(s["miso"]>0&&remaining>0){a.Ellipse(x,y,(12+s["miso"]*4)*remaining,8,Hex("#b28c53"));for(int i=0;i<40*remaining;i++)a.FillRect(x+(Hash(i,3)-.5f)*30,y+(Hash(2,i)-.5f)*11,1,1,Hex("#d1b478"));}
        }
        private static Color32 Broth(ColdState s)
        {
            float strength=Mathf.Clamp01(s["miso"]/3)*Mathf.Clamp01(s["dissolve"]/4)*Mathf.Clamp01(7/Mathf.Max(1,s["stock"]));
            Color32 c=Mix(Hex("#e8dec0"),Hex("#d8c599"),strength);
            return Mix(c,Hex("#93724c"),Mathf.Clamp01((s["toast"]-.55f)/.5f)*.4f);
        }
        private static void HyContents(PixelCanvas a,ColdState s,float x,float y,float k,float portion=1)
        {
            if(s["fishin"]>0)FishFlakes(a,s,x,y,k*.9f,portion);
            if(s["cuin"]>0)for(int i=0;i<Mathf.Min(8,s["cucumbercut"])*portion;i++)CuSlice(a,x+(Hash(i,61)-.5f)*72*k,y+(Hash(25,i)-.5f)*26*k,6*k,0);
            for(int i=0;i<Mathf.Min(6,s["tofu"])*portion;i++)
            {
                float xx=x+(-34+(i%2)*65)*k,yy=y+(-9+(i/2)*18)*k;
                a.FillRect(xx-6*k,yy-3*k,13*k,10*k,Hex("#b4c2b6"));a.FillRect(xx-7*k,yy-6*k,13*k,9*k,Hex("#f4f1dc"));a.FillRect(xx-6*k,yy-6*k,11*k,2*k,Hex("#fffceb"));
            }
            for(int i=0;i<Mathf.Min(2,s["leaf"]);i++)Leaf(a,x+(-14+i*29)*k,y-5*k,k*.5f);
            if(s["ginger"]>0)for(int i=0;i<8;i++)a.FillRect(x+(Hash(i,12)-.5f)*40*k,y+(Hash(2,i)-.5f)*20*k,1,1,Hex("#d6b86e"));
        }
        private static void HyBowl(PixelCanvas a,ColdState s,float x,float y,float k,bool served=false)
        {
            float liquid=served?s["ladle"]/2:Mathf.Clamp01(s["stock"]/7)*(1-s["ladle"]*.25f);
            RbArt.Chawan(a,x,y,57*k,20*k,23*k,RbArt.Glaze.White,served?s["rice"]/3:0,liquid,Broth(s),c=>
            {
                if(liquid>0){HyContents(c,s,x,y,Mathf.Min(1,k),served?Mathf.Clamp01(s["ladle"]/4):Mathf.Clamp01(1-s["ladle"]/4));}
                else if(s["miso"]>0&&!served)c.Ellipse(x,y+6,19*k,7*k,Hex("#b18b53"));
            });
        }
        private static void Fridge(PixelCanvas a,ColdState s,float time)
        {
            bool inside=s["fridge"]>0;
            a.FillRect(208,70,89,91,Out);a.FillRect(210,72,85,87,Hex("#94b0b9"));a.FillRect(215,78,74,75,Hex("#e0e9df"));
            a.FillRect(216,134,72,3,Hex("#77969f"));
            float x=inside?250:113,y=inside?117:127,k=inside?.42f:.9f;
            if(s.Id=="C12")BranBox(a,s,x,y,k,s["lid"]>0);
            else if(s.Id=="C13")MelonPlate(a,s,x,y,k,true);
            else HyBowl(a,s,x,y,k);
            if(s["cover"]>0&&s.Id!="C12")a.Ellipse(x,y-4*k,58*k,19*k,Rgba(204,226,224,.28f));
            if(inside){a.FillRect(209,72,10,87,Hex("#c2d5d3"));a.FillRect(212,103,3,20,Hex("#68838e"));}
            else {a.FillRect(296,73,11,85,Hex("#c2d5d3"));a.FillRect(299,103,3,20,Hex("#68838e"));}
        }
        public static void Scene(PixelCanvas a,ColdState s,string view,string key,float time,float anim,bool holding)
        {
            Counter(a);
            switch(view)
            {
                case "cucumber":
                    GrArt.LongPlate(a,138,123,143,40);Cucumber(a,138,116,89,6,0);Cucumber(a,143,130,89,6,0);
                    if(key=="wash")Faucet(a,time,anim>=0);
                    if(s["dry"]<3)for(int i=0;i<7;i++)a.FillRect(112+i*7,119+(i%2)*13,1,2,Hex("#d5ece4"));
                    if(s["saltRub"]>0)for(int i=0;i<18;i++)a.FillRect(103+Hash(i,5)*76,113+Hash(7,i)*20,1,1,Hex("#e7ebca"));break;
                case "bran":
                    BranBox(a,s,126,117);GrArt.LongPlate(a,264,124,76,39);
                    for(int i=0;i<Mathf.Max(0,2-s["bury"]);i++)Cucumber(a,262,117+i*13,60,4,0);break;
                case "chill":Fridge(a,s,time);break;
                case "pickleslice":
                    if(key==""&&s["slice"]>0){Served(a,s,time);break;}
                    if(key=="slice"||s["slice"]>0)
                    {Board(a);for(int i=0;i<2;i++){float left=Mathf.Clamp01(1-Mathf.Clamp(s["slice"]-i*6,0,6)/6);if(left>0)Cucumber(a,85,110+i*18,75*left,6,s.Cure);}PicklePlate(a,s,226,126,.8f);}
                    else
                    {BranBox(a,s,250,118,.7f);GrArt.LongPlate(a,125,123,135,40);for(int i=0;i<Mathf.Min(2,s["retrieve"]);i++)Cucumber(a,125,115+i*13,84,6,s.Cure,Mathf.Clamp01(1-s["scrub"]/3));if(key=="scrub")Faucet(a,time,anim>=0);}
                    break;
                case "melon":
                    Board(a);
                    if(s["meloncut"]<1)MelonWedge(a,135,140,47,60,31);
                    else for(int i=0;i<Mathf.Min(7,s["meloncut"]+1);i++)MelonWedge(a,74+i*43,141-(i%2)*5,18,48,31+i);
                    break;
                case "melonserve":MelonPlate(a,s,107,110);if(s["plate"]<4)MelonPlate(a,s,258,115,.42f,true,true);break;
                case "mandoline":Mandoline(a,s,time,holding);break;
                case "icebath":
                    if(s["strain"]>0){Colander(a,126,108-(key=="drain"&&anim>=0?Mathf.Sin(anim*3.14159f)*7:0),s,time);a.Ellipse(126,147,41,5,Rgba(150,191,200,.35f));}
                    else
                    {RbArt.Chawan(a,126,114,54,21,24,RbArt.Glaze.Celadon,0,1,Hex("#b4cfce"),c=>{c.Ellipse(126,114,48,16,Hex("#b4cfce"));for(int i=0;i<5;i++)Ice(c,96+i*14,110+(i%2)*7);if(s["bath"]>0)Strands(c,126,117,36,13,s["shred"]/12,.8f);});}
                    break;
                case "tsumaserve":TsumaPlate(a,s,107,113);break;
                case "fishgrill":
                    GrArt.Stove(a,2,time);if(s["fishpan"]>0)Fish(a,126,106,1,s["grill1"]/3.5f,s["grill2"]/2.5f);
                    GrArt.LongPlate(a,264,127,80,36);if(s["fishpan"]==0)Fish(a,264,124,.78f,0,0);break;
                case "fishflake":
                    Board(a);if(s["flake"]<5)Fish(a,113,115,1.1f*Mathf.Max(.25f,1-s["flake"]/5),s["grill1"]/3.5f,s["grill2"]/2.5f);FishFlakes(a,s,239,124,1.25f);
                    for(int i=0;i<3;i++)if(s["bones"]<=i)a.FillRect(100+i*11,108,1,14,Hex("#f8f0d7"));
                    for(int i=0;i<Mathf.Min(3,s["bones"]);i++){a.FillRect(273+i*5,92,1,15,Hex("#e3e0c7"));a.FillRect(271+i*5,96,4,1,Hex("#e3e0c7"));}break;
                case "miso":
                    if(key=="toastin"||key=="toast"||s["toastin"]>0){GrArt.Stove(a,1,time);if(s["toastin"]>0){a.Ellipse(126,107,29,10,s["toast"]>.8f?Hex("#63412c"):Hex("#b08a4f"));for(int i=0;i<45;i++)a.FillRect(102+Hash(i,7)*47,102+Hash(12,i)*12,1,1,Hex("#d0ad72"));}MisoBowl(a,s,264,130,s["toastin"]>0?0:1);}
                    else MisoBowl(a,s,126,116);break;
                case "coldmix":HyBowl(a,s,126,110,1);GrArt.LongPlate(a,264,125,77,37);if(s["fishin"]==0)FishFlakes(a,s,264,122,.75f);break;
                case "hyveg":
                    HyBowl(a,s,102,113,.9f);a.Blit(KitchenArt.CuttingBoard(99,54),215,82);
                    if(s["cucumbercut"]<8)Cucumber(a,260,100,61*(1-s["cucumbercut"]/12),4,0);
                    if(s["cuin"]==0)for(int i=0;i<Mathf.Min(12,s["cucumbercut"]);i++)CuSlice(a,231+(i%5)*14,122+(i/5)*8,5,0);
                    break;
                case "hyserve":HyBowl(a,s,264,109,.54f);Served(a,s,time);break;
            }
        }
        public static bool Transfer(PixelCanvas a,ColdState s,string key,float t)
        {
            float x=Mathf.Lerp(255,126,t),y=112-Mathf.Sin(t*3.14159f)*28;
            switch(key)
            {
                case "bury":Cucumber(a,x,y,69,5,0);break;
                case "retrieve":Cucumber(a,Mathf.Lerp(251,126,t),y,69,5,s.Cure,1);break;
                case "coverbran":DongpoArt.Spoon(a,x,y,Bran,t>.6f?1:0);break;
                case "hollow":DongpoArt.Spoon(a,Mathf.Lerp(126,255,t),y,Bran,0);break;
                case "plate":
                    if(s.Id!="C13")return false;
                    MelonWedge(a,Mathf.Lerp(258,107,t),y+10,14,41,31+Mathf.RoundToInt(s["plate"]),s["chill"]/45);break;
                case "pile":Strands(a,Mathf.Lerp(247,107,t),y,21,15,Mathf.Clamp01(s["shred"]/12)*.35f,Mathf.Clamp01(1-s["drain"]/3));break;
                case "bones":
                    x=Mathf.Lerp(113,276,t);y=110-Mathf.Sin(t*3.14159f)*17;
                    a.FillRect(x-3,y-22,2,25,Hex("#b6c5c3"));a.FillRect(x+3,y-22,2,25,Hex("#d4dfd5"));a.FillRect(x-2,y-24,6,2,Out);
                    a.FillRect(x,y,1,14,Hex("#f2eddb"));a.FillRect(x-2,y+4,5,1,Hex("#dddcca"));break;
                case "toastin":DongpoArt.Spoon(a,x,y,Hex("#b18b53"),t>.6f?1:0);break;
                case "stock":
                    a.FillRect(x-7,y-12,15,17,Out);a.FillRect(x-6,y-11,13,15,Hex("#bbc9c3"));a.FillRect(x-5,y-10,11,3,Hex("#d9e7dc"));
                    a.FillRect(x+7,y-9,6,3,Hex("#a0b5b5"));a.FillRect(x+11,y-7,2,7,Hex("#a0b5b5"));a.FillRect(x+7,y-2,6,2,Hex("#a0b5b5"));
                    if(t>.6f)a.FillRect(126,95,2,16,Hex("#e8dec0"));break;
                case "fishpan":Fish(a,x,y,.8f,0,0);break;
                case "flip":Fish(a,126,106-Mathf.Sin(t*3.14159f)*17,Mathf.Max(.15f,Mathf.Abs(Mathf.Cos(t*3.14159f))),s["grill1"]/3.5f,s["grill2"]/2.5f);break;
                case "fishin":FishFlakes(a,s,x,y,.65f);break;
                case "cuin":CuSlice(a,x,y,7,0);break;
                case "leaf":Leaf(a,x,y,.7f);break;
                case "tofu":a.FillRect(x-7,y-6,14,12,Hex("#f4f0d8"));a.FillRect(x+4,y-5,3,11,Hex("#c5caba"));break;
                case "rice":RbArt.Lump(a,Mathf.Lerp(258,103,t),y,8);break;
                case "ladle":DongpoArt.Spoon(a,Mathf.Lerp(255,107,t),y,Broth(s),t>.6f?1:0);if(t>.6f)a.FillRect(108,94,2,16,Broth(s));break;
                default:return false;
            }
            return true;
        }
        public static void Served(PixelCanvas a,ColdState s,float time)
        {
            if(s.Id=="C12")PicklePlate(a,s,107,111,1);
            else if(s.Id=="C13")MelonPlate(a,s,107,111,1);
            else if(s.Id=="C15")TsumaPlate(a,s,107,112,1);
            else {HyBowl(a,s,105,104,1.05f,true);if(s["rice"]>0&&s["ladle"]==0)JokbalTacoArt.Steam(a,105,86,32,.25f,time);}
        }
    }
}
