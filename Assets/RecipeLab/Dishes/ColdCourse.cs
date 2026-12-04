using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    internal sealed class ColdState
    {
        private readonly Dictionary<string,float> values = new Dictionary<string,float>();
        public readonly string Id;
        public Action Changed;
        public ColdState(string id) => Id=id;
        public float this[string key] { get => values.TryGetValue(key,out float v)?v:0; set {values[key]=value;Changed?.Invoke();} }
        public void Reset(){values.Clear();Changed?.Invoke();}
        public float Cure => this["pickle"]/24*Mathf.Clamp01(this["bury"]/2)*Mathf.Clamp01(this["coverbran"]/4);
        public string Summary() => Id=="C12"?$"오이 2개 · 절임 {this["pickle"]:0}시간 · 사선 {this["slice"]:0}번":
            Id=="C13"?$"수박 500g · 냉장 {this["chill"]:0}분 · {Mathf.Min(this["plate"],this["meloncut"]+1):0}조각"+(this["salt"]>0?" · 소금":""):
            Id=="C15"?$"무채 {this["shred"]:0}회 · 얼음물 {this["soak"]:0.#}분 · 물기 뺌 {Mathf.Min(100,this["drain"]/3*100):0}%":
            $"생선 {this["grill1"]+this["grill2"]:0.#}분 · 다시 {this["stock"]*50:0}mL · 냉장 {this["chill"]:0}분";
    }

    internal static class ColdCourse
    {
        public static PotatoKitchen.CustomCourse Create(Recipe r,string name,string good,string bad,Func<ColdState,PotatoKitchen.StepDef[]> steps)
        {
            var s=new ColdState(r.Id);
            var c=new PotatoKitchen.CustomCourse {Dish=name,Stage=r.Id,FinishLabel="완성된 요리 보기",GoodLine=good,BadLine=bad};
            s.Changed=()=>c.Measure=s.Summary();c.Reset=s.Reset;c.DrawResult=(a,k)=>ColdArt.Served(a,s,k.Time);c.Steps=steps(s);c.Measure=s.Summary();return c;
        }
        public static PotatoKitchen.StepDef Step(ColdState s,string name,string desc,string hint,string clue,string view,bool stove,params Phase[] phases)=>
            new PotatoKitchen.StepDef {Name=name,Desc=desc,Hint=hint,Clue=clue,Stove=stove,Time=Mathf.Max(35,phases.Length*11),
                Demo=phases.Length==1&&phases[0].Kind==PhaseKind.Hold?PotatoKitchen.Demo.Hold:PotatoKitchen.Demo.Tap,
                Make=k=>new ColdGame(k,s,view,hint,phases)};
        public static Phase C(ColdState s,string key,string label,int lo=1,int hi=1,string unit="번",Sfx sound=Sfx.Tap)=>new Phase
        {Key=key,Label=label,Lo=lo,Hi=hi,Max=Mathf.Max(4,hi*2+2),Zone=$"{lo}~{hi}{unit}",Sound=sound,Act=.35f,Set=v=>s[key]=v,
            Text=v=>$"{v:0}{unit}",Note=v=>v<lo?label+" 부족해요":label+" 너무 많아요"};
        public static Phase W(ColdState s,string key,string label,float lo,float hi,string unit="분",float rate=-1)=>new Phase
        {Key=key,Label=label,Kind=PhaseKind.Timed,Lo=lo,Hi=hi,Max=hi*1.8f+1,Rate=rate>0?rate:(lo+hi)/12,Weight=2,Zone=$"{lo:0.#}~{hi:0.#}{unit}",
            Sound=Sfx.Tick,Set=v=>s[key]=v,Text=v=>$"{v:0.#}{unit} · "+(v<lo?"아직이에요":v<=hi?"지금이에요":"너무 오래예요"),
            Note=v=>v<lo?label+" 너무 짧아요":label+" 너무 오래예요",Shout="지금 멈춰요!"};
        public static Phase H(ColdState s,string key,string label,float lo,float hi,float rate,string unit)=>new Phase
        {Key=key,Label=label,Kind=PhaseKind.Hold,Lo=lo,Hi=hi,Max=hi*2,Rate=rate,Zone=$"{lo}~{hi}{unit}",Weight=2,
            Set=v=>s[key]=v,Text=v=>$"{v:0}{unit}",Note=v=>v<lo?"무채가 아직 부족해요":"무가 너무 짧게 부서졌어요"};
    }

    internal sealed class ColdGame:PhaseGame
    {
        private readonly ColdState s;
        private readonly string view,hint;
        public ColdGame(KitchenContext k,ColdState state,string scene,string help,Phase[] phases):base(k)
        {
            s=state;view=scene;hint=help;
            foreach(Phase p in phases)Add(new Phase {Key=p.Key,Label=p.Label,Kind=p.Kind,Lo=p.Lo,Hi=p.Hi,Max=p.Max,Rate=p.Rate,
                Weight=p.Weight,Zone=p.Zone,Sound=p.Sound,Act=p.Act,Text=p.Text,Set=p.Set,Note=p.Note,Shout=p.Shout});
        }
        protected override string Hint=>hint;
        protected override string GoodNote()=>"재료의 모양과 양, 시간을 맞췄어요.";
        protected override void Commit()=>s.Changed?.Invoke();
        protected override void Tick(float dt)
        {
            if(!Finished&&Cur.Kind==PhaseKind.Hold&&Holding&&Mathf.FloorToInt(Cur.Value)!=Mathf.FloorToInt(Cur.Value-dt*Cur.Rate))K.Play(Sfx.Grate);
        }
        public override void Skip(){foreach(Phase p in Phases){p.Value=p.Counted?p.Lo:(p.Lo+p.Hi)/2;p.Set?.Invoke(p.Value);}}
        public override void Art(PixelCanvas a)=>ColdArt.Scene(a,s,view,Finished?"":Cur.Key,K.Time,Acting?T:-1,Holding);
        public override void ArtTop(PixelCanvas a)
        {
            if(Done||Finished)return;
            string key=Cur.Key;
            if(Cur.Kind==PhaseKind.Timed) {TacoGame.Clock(a,32,79,Cur.Value);return;}
            if(key=="slice"||key=="meloncut"||key=="cucumbercut")
            {
                float x=key=="meloncut"?116:key=="cucumbercut"?258:85+37.5f*Mathf.Max(.15f,1-(s["slice"]%6)/6);
                float y=key=="slice"?(s["slice"]<6?110:128):117;
                Knife(a,x,y-(Acting?Mathf.Sin(T*Mathf.PI)*13:13));
            }
            else if(key=="grind"&&Acting)ColdArt.Pestle(a,126+Mathf.Sin(T*6.28f)*15,93+Mathf.Cos(T*6.28f)*5);
            else if(key=="wash"||key=="dry"||key=="saltRub"||key=="scrub"||key=="wipe")
            {
                if(Acting)a.Blit(HandDown,117+Mathf.Sin(T*6.28f)*20,91);
                if(key=="dry"||key=="wipe")ColdArt.Cloth(a,124,111,Acting?T:0);
            }
            else if(key=="shred")
            {
                a.Blit(HandDown,100+Mathf.Sin(K.Time*9)*(Holding?18:0),78);
            }
            else if(key=="drain"||key=="strain")
            {
                if(Acting)a.Blit(HandDown,164,96-Mathf.Sin(T*Mathf.PI)*7);
                else Arrow(a,174,94);
            }
            else if(Acting&&ColdArt.Transfer(a,s,key,T)){}
            else if(Acting&&(key=="dissolve"||key=="mix"))
                DongpoArt.Spoon(a,126+Mathf.Sin(T*6.28f)*28,112+Mathf.Cos(T*6.28f)*9,Hex("#d1b67e"),0);
            else if(Acting&&key!="lid"&&key!="fridge"&&key!="cover")
                DongpoArt.Spoon(a,Mathf.Lerp(245,128,T),87-Mathf.Sin(T*Mathf.PI)*15,key=="miso"?Hex("#a2743e"):Hex("#e8dec0"),T>.6f?1:0);
            else if(!Acting)Arrow(a,view=="chill"?245:126,78);
        }
    }
}
