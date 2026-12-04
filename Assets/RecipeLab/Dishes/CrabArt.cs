using UnityEngine;
using static FantasyClinaryArk.Px;
namespace FantasyClinaryArk
{
    internal static class CrabArt
    {
        private static readonly Color32 Out=KitchenArt.Out,Shell=Hex("#dc7950"),White=Hex("#f2e9d4");
        public static void Leg(PixelCanvas a,float x,float y,float len,float angle,float open,float heat,float scale=1)
        {
            float ca=Mathf.Cos(angle),sa=Mathf.Sin(angle);
            float ex=x+len*ca,ey=y+len*sa;
            int pad=Mathf.CeilToInt(10*scale+2);
            for(int py=Mathf.FloorToInt(Mathf.Min(y,ey))-pad;py<=Mathf.Max(y,ey)+pad;py++)
            for(int px=Mathf.FloorToInt(Mathf.Min(x,ex))-pad;px<=Mathf.Max(x,ex)+pad;px++)
            {
                float dx=px-x,dy=py-y,u=dx*ca+dy*sa;
                if(u<0||u>=len)continue;
                float q=u/len,v=-dx*sa+dy*ca-Mathf.Sin(q*2.7f)*3*scale;
                float r=(q<.58f?4.3f:3.4f)*(1-q*.46f)*scale;
                bool spike=((int)u%13>=5&&(int)u%13<=6)&&v<0;
                if(Mathf.Abs(v)>r+(spike?2*scale:1))continue;
                Color32 c=Mathf.Abs(v)>r?Out:DongpoArt.Shade(Shell,.88f-v/(r+1)*.22f,px,py);
                if(open>0&&q>.08f&&q<.92f&&Mathf.Abs(v+.4f)<r*.62f)
                {
                    c=DongpoArt.Shade(Mix(White,Hex("#b9b0a1"),Mathf.Clamp01(1-heat)*.25f),.95f-v*.06f,px,py);
                    if(((int)u+(int)v)%7==0)c=Hex("#dfc3b0");
                    if(heat>1.8f)c=Mix(c,Hex("#bfac8d"),.3f);
                }
                if(Mathf.Abs(q-.57f)<.025f)c=Hex("#f5b58a");
                a.Blend(px,py,c);
            }
        }

        private static void Legs(PixelCanvas a,FinalState s,float x,float y,int n,bool opened,float k=1)
        {
            for(int i=0;i<n;i++)
            {float xx=x-42*k+(i%2)*10*k,yy=y-24*k+i*8.5f*k;Leg(a,xx,yy,70*k,-.13f+(i%2)*.18f,opened&&i<s["snip"]?1:0,s["steam"]/5*Mathf.Clamp01(s["thaw"]),k);}
        }
        private static void Sauce(PixelCanvas a,FinalState s,float x,float y,float k=1)
        {
            a.Ellipse(x,y+4*k,22*k,12*k,Out);a.Ellipse(x,y,22*k,11*k,Hex("#e2d6b8"));a.Ellipse(x,y-1*k,18*k,8*k,Hex("#b9b096"));
            float total=s["lemon"]+s["soy"]+s["vinegar"]+s["saucewater"];
            if(total>0)
            {
                Color32 c=Mix(Hex("#dfd4a8"),Hex("#4c2c1c"),Mathf.Clamp01(s["soy"]/Mathf.Max(1,total)*3));
                a.Ellipse(x,y-2*k,17*k,7*k*Mathf.Clamp01(total/4),c);
                if(s["mix"]<3&&s["soy"]>0)a.Ellipse(x-7*k,y-3*k,6*k,3*k,Hex("#412518"));
                FinalArt.Line(a,x-11*k,y-5*k,x-4*k,y-6*k,Hex("#b98f55"));
                if(s["radish"]>0){a.Ellipse(x+4*k,y-2*k,7*k,4*k,Hex("#e6e6c9"));for(int i=0;i<8;i++)a.FillRect(x+(Hash(i,3)*10-1)*k,y+(Hash(i,5)*5-5)*k,1,1,White);}
            }
        }
        private static void Steamer(PixelCanvas a,FinalState s,float time,bool lid)
        {
            PuddingArt.Burner(a,126,137,52,17,s["boil"]>0,time);
            a.Ellipse(126,137,58,18,Out);a.FillRect(68,105,117,31,Hex("#758e94"));a.FillRect(69,107,6,28,Hex("#b7c8c5"));a.FillRect(179,108,5,26,Hex("#4c656f"));
            a.Ellipse(126,106,60,22,Out);a.Ellipse(126,105,57,20,Hex("#b5c6c2"));a.Ellipse(126,105,52,17,Hex("#788c8a"));
            for(int i=0;i<40;i++){float xx=126+(Hash(i,3)-.5f)*91,yy=105+(Hash(i,7)-.5f)*24;a.FillRect(xx,yy,2,1,Hex("#435a61"));}
            if(s["boil"]>0&&!lid)JokbalTacoArt.Steam(a,126,92,85,.6f,time);
            int n=Mathf.Clamp(Mathf.RoundToInt(s["load"])*2,0,6);if(!lid)Legs(a,s,126,103,n,false,.77f);
            if(lid)
            {
                a.Ellipse(126,106,60,22,Out);a.Ellipse(126,104,58,21,Hex("#9eb3b2"));a.Ellipse(119,100,48,15,Hex("#becfca"));
                a.FillRect(112,80,29,10,Out);a.FillRect(115,81,23,7,Hex("#526d73"));
                if(s["steam"]>0)JokbalTacoArt.Steam(a,126,73,90,.7f,time);
            }
        }
        public static void Serve(PixelCanvas a,FinalState s,float x,float y,float time)
        {
            FinalArt.Plate(a,x,y,73,33);int n=Mathf.Clamp(Mathf.RoundToInt(s["plate"])*2,0,6);
            Legs(a,s,x-5,y-2,n,true,.82f);
            if(s["sauceserve"]>0)Sauce(a,s,x+42,y+19,.67f);
            if(s["steam"]>=5&&n>0)JokbalTacoArt.Steam(a,x,y-19,70,.28f,time);
        }
        public static void Scene(PixelCanvas a,FinalState s,string view,string key,float time,float act)
        {
            if(view=="thaw")
            {
                if(s["fridge"]==0)
                {
                    GrArt.LongPlate(a,126,117,149,53);Legs(a,s,126,115,6,false,.9f);
                    a.FillRect(72,90,40,16,Hex("#ede4ca"));a.FillRect(75,94,29,2,Hex("#4d5e5c"));a.FillRect(75,99,22,2,Hex("#4d5e5c"));
                }
                else FinalArt.Fridge(a,208,77,()=>{GrArt.LongPlate(a,241,128,52,25);Legs(a,s,241,128,6,false,.32f);},true);
            }
            else if(view=="steam")
            {
                Steamer(a,s,time,s["lid"]>0);if(s["load"]<3){GrArt.LongPlate(a,254,118,83,44);Legs(a,s,253,118,6-Mathf.RoundToInt(s["load"])*2,false,.6f);}
            }
            else if(view=="ponzu")
            {
                Sauce(a,s,132,122,1.65f);GrArt.LongPlate(a,260,121,81,46);Legs(a,s,258,119,6,false,.57f);
                if(s["steam"]>=5)JokbalTacoArt.Steam(a,258,100,50,.25f,time);
            }
            else
            {
                FinalArt.Board(a);int n=Mathf.Max(0,6-Mathf.RoundToInt(s["plate"])*2);Legs(a,s,239,113,n,true,.73f);
                Serve(a,s,101,117,time);if(s["sauceserve"]==0)Sauce(a,s,294,150,.75f);
            }
        }
        public static void Scissors(PixelCanvas a,float x,float y,float t)
        {
            float spread=3+Mathf.Sin(t*Mathf.PI)*7;
            FinalArt.Line(a,x,y,x+27,y-spread,Hex("#a5bbc0"),3);FinalArt.Line(a,x,y,x+27,y+spread,Hex("#d1dad2"),2);
            a.Ellipse(x-11,y-6,9,5,Out);a.Ellipse(x-11,y-6,6,3,Hex("#c38649"));a.Ellipse(x-10,y+7,9,5,Out);a.Ellipse(x-10,y+7,6,3,Hex("#c38649"));a.Ellipse(x,y,2,2,Hex("#e4e3cd"));
        }
        public static void Tool(PixelCanvas a,FinalState s,string view,string key,float time,float t)
        {
            if(key=="snip"){Scissors(a,207,99,t>=0?t:0);return;}
            if(t<0){FinalArt.Arrow(a,view=="thaw"?240:126,77);return;}
            if(key=="load"||key=="plate")
            {
                float x=Mathf.Lerp(246,key=="load"?126:101,t),y=87-Mathf.Sin(t*Mathf.PI)*16;
                Leg(a,x-23,y,46,.1f,key=="plate"?1:0,s["steam"]/5,.8f);BlArt.Tongs(a,x+28,y-28,x,y,0);
            }
            else if(key=="lemon"||key=="soy"||key=="vinegar"||key=="saucewater"||key=="mix"||key=="radish")
            {
                float x=key=="mix"?132+Mathf.Sin(t*6.28f)*22:Mathf.Lerp(244,132,t);
                DongpoArt.Spoon(a,x,95-Mathf.Sin(t*Mathf.PI)*10,key=="soy"?Hex("#51301c"):key=="lemon"?Hex("#ded49a"):Hex("#d5dfd6"),t>.6f?1:0);
            }
            else if(key=="sauceserve")Sauce(a,s,Mathf.Lerp(284,143,t),Mathf.Lerp(126,136,t),.67f);
        }
    }
}
