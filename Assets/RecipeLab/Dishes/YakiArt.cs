using UnityEngine;
using static FantasyClinaryArk.Px;
namespace FantasyClinaryArk
{
    internal static class YakiArt
    {
        private static float Coat(FinalState s)=>Mathf.Clamp01(s["sauce"]/2)*Mathf.Clamp01(s["shake"]/6);
        private static Color32 Sauce(FinalState s)=>Mix(Hex("#94512b"),Hex("#30201b"),Mathf.Clamp01((s["toss"]-40)/30));
        private static void Pork(PixelCanvas a,float x,float y,float cooked,float coat,int seed,float k=1)
        {
            Color32 c=Mix(Hex("#dc9991"),Hex("#ad7852"),Mathf.Clamp01(cooked));c=Mix(c,Hex("#744021"),coat*.7f);
            for(int i=0;i<23;i++)
            {float yy=Mathf.Sin(i*.19f+seed)*3;FinalArt.Line(a,x+(i-11)*k,y+yy*k,x+(i-11)*k,y+(yy+4)*k,DongpoArt.Shade(c,.9f-i*.009f,(int)x+i,(int)y),Mathf.Max(1,Mathf.RoundToInt(k)));if(i%3!=0)a.FillRect(x+(i-11)*k,y+yy*k,Mathf.Max(1,k),1,Hex("#e5d6b9"));}
        }
        private static void Carrot(PixelCanvas a,float x,float y,float cook,float k=1)
        {FinalArt.Line(a,x-5*k,y-3*k,x+6*k,y+2*k,Hex("#a34d26"),2);FinalArt.Line(a,x-5*k,y-3*k,x+6*k,y+1*k,Mix(Hex("#f5a34c"),Hex("#d48836"),Mathf.Clamp01(cook)));}
        private static void Onion(PixelCanvas a,float x,float y,float cook,float k=1)
        {
            Color32 c=Mix(Hex("#eee5cd"),Hex("#c6b17c"),Mathf.Clamp01(cook));
            for(int i=0;i<15;i++){float t=i*.19f;float xx=x+Mathf.Cos(t)*7*k,yy=y+Mathf.Sin(t)*3*k; a.FillRect(xx,yy,2,1,c);}
        }
        private static void Veggies(PixelCanvas a,FinalState s,float x,float y,float amount,float k,float move=0)
        {
            float cook=Mathf.Clamp01(s["vegtime"]/2),coat=Coat(s);
            for(int i=0;i<Mathf.Min(11,s["cabbage"]*2)*amount;i++){float xx=x+(Hash(i,3)-.5f)*87*k+Mathf.Sin(i+move)*2,yy=y+(Hash(i,4)-.5f)*27*k;JwArt.CabbageBit(a,xx,yy,cook,coat*.4f,i,k*1.7f);}
            for(int i=0;i<Mathf.Min(9,s["carrot"]*1.5f)*amount;i++)Carrot(a,x+(Hash(i,7)-.5f)*83*k,y+(Hash(i,9)-.5f)*28*k,cook,k);
            for(int i=0;i<Mathf.Min(8,s["onion"]*1.6f)*amount;i++)Onion(a,x+(Hash(i,11)-.5f)*85*k,y+(Hash(i,13)-.5f)*28*k,cook,k);
        }
        private static void Food(PixelCanvas a,FinalState s,float x,float y,float amount,float time,float lift=0)
        {
            if(amount<=0)return;
            float loose=Mathf.Clamp01(s["loose"]/5)*Mathf.Clamp01(s["water"]/2),coat=Coat(s);
            if(s["noodle"]>0)
            {
                Color32 c=Mix(Hex("#edcf8e"),Sauce(s),coat*.8f);
                if(loose<.8f)
                {
                    a.FillRect(x-30,y-12,60,21,Hex("#ad9057"));
                    for(int j=0;j<8;j++)for(int i=0;i<58;i++)a.FillRect(x-29+i,y-12+j*2+Mathf.Sin(i*.65f+j)*1.2f,1,1,c);
                }
                if(loose>0)AlioArt.Noodles(a,x,y-lift,68*amount,27*amount,c,30,time*.2f,31);
            }
            Veggies(a,s,x,y-lift,s["vegin"]/3*amount,1, time*.3f);
            if(s["pork"]>0)for(int i=0;i<5*amount;i++)Pork(a,x+(Hash(i,23)-.5f)*82,y+(Hash(i,25)-.5f)*23-lift,s["porktime"]/2,coat,i,1f);
            if(s["noodle"]>0&&s["water"]>0&&s["toss"]<20)
                for(int i=0;i<3;i++)a.FillRect(x-30+i*25,y+13,8,1,Hex("#c3a779"));
        }
        public static void Serve(PixelCanvas a,FinalState s,float x,float y,float time)
        {
            FinalArt.Plate(a,x,y,70,28);Food(a,s,x,y-5,Mathf.Clamp01(s["plate"]/3),time);
            if(s["bonito"]>0)for(int i=0;i<13;i++){float xx=x+(Hash(i,31)-.5f)*70,yy=y-15+(Hash(i,32)-.5f)*13;FinalArt.Line(a,xx,yy,xx+5,yy+2,Hex("#e4b988"));}
            if(s["nori"]>0)for(int i=0;i<30;i++)a.FillRect(x+(Hash(i,34)-.5f)*67,y-14+(Hash(i,35)-.5f)*18,1,1,Hex("#3d5633"));
        }
        public static void Scene(PixelCanvas a,FinalState s,string view,string key,float time,float act)
        {
            if(view=="veg")
            {
                FinalArt.Board(a);
                if(s["cabbage"]<4)JwArt.CabbageStack(a,77,112,Mathf.Max(0,1-s["cabbage"]/5));
                if(s["carrot"]<5){FinalArt.Line(a,145,99,170,123,Hex("#a34d26"),8);FinalArt.Line(a,146,99,170,121,Hex("#ed9a43"),5);}
                if(s["onion"]<4)JwArt.OnionHalf(a,249,113,Mathf.Max(0,1-s["onion"]/5));
                Veggies(a,s,164,139,1,.9f);return;
            }
            if(view=="yakiserve")
            {
                GrArt.Stove(a,0,time,243,114);Food(a,s,243,112,Mathf.Max(0,1-s["plate"]/3),time);Serve(a,s,101,119,time);return;
            }
            GrArt.Stove(a,s["high"]>0?4:3,time,126,114);
            if(s["oil"]>0)GrArt.Oil(a,Mathf.Clamp01(s["oil"]*.2f),.5f,time,126,114);
            float lift=key=="shake"&&act>=0?Mathf.Sin(act*Mathf.PI)*18:0;
            Food(a,s,126,111,1,time,lift);
            if(s["sauce"]>0&&s["shake"]==0)a.Ellipse(127,118,18,5,Sauce(s));
            if(s["vegin"]<3){FinalArt.Plate(a,254,109,42,18);Veggies(a,s,254,107,1-s["vegin"]/3,.7f);}
            if(view=="loosen"||view=="coat")JokbalTacoArt.Steam(a,126,96,55,view=="coat"?.3f:.6f,time);
        }
        public static void Tool(PixelCanvas a,FinalState s,string view,string key,float time,float t)
        {
            if(key=="cabbage"||key=="carrot"||key=="onion"){FinalArt.Knife(a,key=="cabbage"?78:key=="carrot"?157:249,121-(t>=0?Mathf.Sin(t*Mathf.PI)*12:13));return;}
            if(t<0){FinalArt.Arrow(a,126,80);return;}
            float x=Mathf.Lerp(248,126,t),y=92-Mathf.Sin(t*Mathf.PI)*15;
            if(key=="plate"){x=Mathf.Lerp(242,101,t);AlioArt.Noodles(a,x,y,23,10,Mix(Hex("#edcf8e"),Sauce(s),Coat(s)*.8f),8);RamenArt.Chopsticks(a,x+12,y-24,x,y);}
            else if(key=="pork")Pork(a,x,y,0,0,2);
            else if(key=="vegin")Veggies(a,s,x,y,.33f,.65f);
            else if(key=="noodle"){a.FillRect(x-25,y-8,50,18,Hex("#ddc484"));for(int i=0;i<6;i++)FinalArt.Line(a,x-24,y-7+i*3,x+23,y-7+i*3,Hex("#b49659"));}
            else if(key=="loose"){a.Blit(KitchenArt.Turner,112+Mathf.Sin(t*6.28f)*24,76+Mathf.Cos(t*6.28f)*7);}
            else if(key=="shake"){a.Blit(KitchenArt.Turner,185,93-Mathf.Sin(t*Mathf.PI)*15);}
            else if(key=="sauce"||key=="water"||key=="oil")DongpoArt.Spoon(a,x,y,key=="sauce"?Hex("#824522"):key=="oil"?Hex("#dcc16a"):Hex("#c6d9db"),t>.65f?1:0);
            else if(key=="bonito"||key=="nori")DongpoArt.Spoon(a,102,91,key=="bonito"?Hex("#d7a77e"):Hex("#3d5633"),t>.5f?1:0);
        }
    }
}
