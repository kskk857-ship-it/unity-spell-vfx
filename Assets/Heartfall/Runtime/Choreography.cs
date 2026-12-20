using UnityEngine;
using static UnityEngine.Mathf;

namespace Heartfall
{
    // All positions are local to the point of impact. No camera or physics dependency.
    internal abstract class Choreography
    {
        public static readonly string[] Layers = { "Lotus","Seal","Ripple","Thread","Jade","Sovereign","Halo","Star","Shard" };
        public static readonly int[] Capacity = { 4,4,8,512,144,32,200,160,1024 };
        const int Lotus=0, Seal=1, Ripple=2, Thread=3, Jade=4, King=5, Halo=6, Star=7, Shard=8;
        static readonly Vector3 Y=Vector3.up, O=Vector3.zero, Z=Vector3.forward;
        static readonly Color Ice=new Color(.19f,.89f,1), Gold=new Color(1,.55f,.12f),
            Pearl=new Color(1,.92f,.63f), White=Color.white, Blue=new Color(.067f,.48f,.91f);
        const float Tau=2*PI;
        public const float Duration=4.8f, Impact=3.24f;
        public float floor=-1.1f;
        public float brightness=1;
        public int detail=2;

        // f points to the tip, u is the face normal. Card dimensions are in metres.
        protected abstract void Put(int layer,Vector3 p,Vector3 f,Vector3 u,float w,float h,Color c,float a);
        static float R(int n)
        {
            uint x=unchecked((uint)n*747796405u+2891336453u);
            x=unchecked(((x>>((int)(x>>28)+4))^x)*277803737u);
            return ((x>>22)^x)/4294967296f;
        }
        static float S(float x) { x=Clamp01(x); return x*x*(3-2*x); }
        static float Out(float x) { x=1-Clamp01(x); return 1-x*x*x; }
        static Vector3 D(float a) { return new Vector3(Cos(a),0,Sin(a)); }
        static Vector3 Face(Vector3 f) { return Abs(f.y)>.94f ? Z : Y; }
        void Card(int id,Vector3 p,float w,float h,Color c,float a)
        {
            if(a>.002f) Put(id,p,Z,Y,w,h,c,a);
        }
        void Glow(Vector3 p,float s,Color c,float a) { Card(Halo,p,s,s,c,a); }
        void Ray(Vector3 start, Vector3 end,float width,Color c,float a)
        {
            Vector3 d=end-start;
            if(d.sqrMagnitude>.0001f && a>.002f) Put(Thread,(start+end)*.5f,d.normalized,Face(d.normalized),width,d.magnitude,c,a);
        }
        void Ring(int layer,Vector3 p,float size,float spin,float a,Color c)
        {
            if(a>.002f && size>.001f) Put(layer,p,D(spin),Y,size,size,c,a);
        }

        public void Sample(float t)
        {
            if(t<=0 || t>=Duration) return;
            float q=t-Impact, end=1-S((q-.04f)/.96f);
            Vector3 ground=Y*floor;
            float cast=Out(t/.84f), pulse=S((t-2.49f)/.59f)*(1-S((t-3.06f)/.18f));
            Ring(Lotus,ground,9*cast*(1+.08f*Sin(t*3)),.28f*t,.79f*cast*end,White);
            Ring(Seal,ground+Y*.014f,10.8f*Out((t-.12f)/.96f),-.21f*t,.82f*S(t/.55f)*end,White);
            Ring(Ripple,ground+Y*.03f,13*Out(t/1.22f),0,(1-S(t/1.3f))*.9f,Ice);
            Glow(ground,8*cast,Blue,cast*end*.55f);
            // Ascending strands spiral up from the outer glyphs.
            if(detail>0)
            for(int i=0;i<52;i++)
            {
                float v=(t*.69f+R(i+3000))%1;
                float angle=i*2.4f+t*.35f+v*.21f;
                Vector3 edge=D(angle)*(3.1f+R(4000+i)*1.51f);
                Vector3 tip=ground+edge+Y*v*(1.3f+R(3178+i)*3.4f);
                Ray(tip,tip-Y*(.45f+v*.74f),.093f,i%3==0?Gold:Ice,
                    Sin(v*PI)*.61f*cast*(1-S((t-1.5f)/1.3f)));
            }
            float gate=Out((t-1.58f)/1.1f);
            Vector3 top=Y*(4.47f+.18f*Sin(t*5));
            Ring(Seal,top,5.6f*gate,t*.6f,gate*(1-S((q+.18f)/.36f)),White);
            Ring(Lotus,top,4.8f*gate,-t*.9f,gate*(1-S((q+.18f)/.36f)),White);
            Glow(O,3.9f*cast,Ice,.26f*cast*end);
            Glow(O,.86f+1.8f*pulse,Pearl,cast*end*.74f);
            Card(Star,O,4,4,Pearl,cast*end*.87f);

            for(int wave=0;wave<3;wave++)
            {
                int count=(detail==0?16:24)+wave*(detail==0?10:18);
                float radius=3.23f+wave*1.25f;
                for(int i=0;i<count;i++)
                {
                    int id=wave*1000+i*11;
                    float phase=i*Tau/count, birth=.09f+wave*.184f+.19f*R(id);
                    float fire=1.37f+.39f*wave+.38f*(i%6)/6+.06f*R(id+1);
                    float a=t-birth, b=t-fire;
                    if(a<=0 || b>.53f) continue;
                    float ready=Out(a/.6f), fly=Max(0,b)/.34f, thrust=fly*fly;
                    float theta=phase+(wave%2==0?1:-1)*(.39f*Min(t,fire)+.6f*(ready-1)+.17f*Min(fly,1));
                    Vector3 radial=D(theta);
                    float y=.68f+wave*1.54f+.48f*Sin(phase*3+t*1.72f);
                    Vector3 mount=radial*(radius+.43f*S((b+.18f)/.18f))+Y*y;
                    Vector3 dir=-mount.normalized;
                    Vector3 p=mount*(1-thrust)+Y*((1-ready)*1.65f)+D(phase*7)*(.13f*Min(1,thrust));
                    float alpha=S(a/.27f)*(1-S((fly-.99f)/.47f));
                    float h=(1.66f+wave*.12f+.31f*R(id+2))*ready;
                    bool yellow=i%6==0;
                    Color tone=yellow?Gold:Ice;
                    Vector3 aim=(dir*ready-Y*(1-ready)).normalized;
                    Put(yellow?King:Jade,p,aim,-radial,h*.29f,h,White,alpha);
                    if(detail>0) Glow(p,h*.75f,tone,.19f*alpha);
                    if(detail==2 && a<.52f) Card(Star,p-aim*h*.36f,.72f,.72f,Pearl,Sin(a*PI/.52f));
                    if(b>-.12f)
                    {
                        float stretch=S((b+.12f)/.43f);
                        Ray(p+dir*.27f,p-dir*(.56f+stretch*radius*.77f*Min(1,thrust+.23f)),.27f+.29f*stretch,tone,.73f*alpha);
                        if(detail>0 && b>0)
                            Ray(p,p-dir*(.7f+stretch*radius*.74f),.14f,Pearl,.56f*alpha);
                    }
                    float hit=b-.32f;
                    if(hit>0 && hit<.17f && i%3==0)
                    {
                        Vector3 strike=dir*.32f+D(phase*17)*.42f;
                        Card(Star,strike,1.64f,1.64f,Pearl,.66f*(1-hit/.17f));
                    }
                }
            }

            // Zenith and collapse
            float rise=Out((t-1.94f)/.88f), drop=Max(0,(q+.24f)/.24f);
            Vector3 boss=Y*(5.64f+.64f*pulse-3.14f*Min(drop*drop,1.51f));
            if(detail>0 && t>2.28f && q<.1f)
            for(int i=0;i<48;i++)
            {
                float v=(t*1.37f+R(i+5000))%1;
                Vector3 p=Y*(v*5)+D(i*2.4f+t)*((1-v)*1.62f+.27f);
                Ray(p+Y*1.25f,p,.13f,Gold,rise*Sin(v*PI)*.83f*(1-S((q+.24f)/.34f)));
            }
            // The last three orbit planes close on the same focus before impact.
            if(pulse>0 && detail>0)
            {
                float radius=(1-S((q+.22f)/.22f))*(2.97f+.37f*pulse);
                for(int i=0;i<3;i++)
                {
                    float a=t*1.33f+i*Tau/3;
                    Vector3 u=(Y*.48f+D(a)*.88f).normalized;
                    Vector3 focus=Y*(radius*.37f);
                    if(radius>.005f)
                        Put(Ripple,focus,D(a+Tau*.25f),u,radius*1.8f,radius*1.8f,i==0?Ice:Gold,pulse);
                    Vector3 node=focus+D(a+Tau*.25f)*radius*.77f;
                    Card(Star,node,1.35f,1.35f,Pearl,pulse);
                }
            }
            float hero=rise*(1-S((q-.09f)/.47f)), len=5.4f*rise;
            if(hero>0)
            {
                Put(King,boss,-Y,Z,len*.335f,len,White,hero);
                Glow(boss,4.8f,Gold,.43f*hero);
                Ray(boss-Y*len*.42f,boss+Y*6,1.92f,Gold,hero*.64f);
                Card(Star,boss-Y*len*.46f,4,4,Pearl,hero);
                Ray(O,8*Y,.14f,Gold,pulse);
                Card(Star,O,10,.51f,Pearl,pulse);
            }
            if(q>0)
            {
                float flash=1-Out(q/.54f), f=1-S(q/.97f);
                Glow(O,11,Gold,flash);
                Glow(O,4.6f,Pearl,f);
                Card(Star,O,16,16,Pearl,f);
                Card(Star,O,20,1.45f,White,f);
                Ray(ground,13*Y,4.9f,Gold,f);
                Ray(ground,12*Y,1.28f,White,f);
                Ring(Ripple,O,17*Out(q/.83f),0,f,Pearl);
                Ring(Ripple,ground,19*Out(q/1.14f),0,1-S(q/1.15f),Ice);
                Ring(Seal,ground,15*Out(q/.85f),q*.32f,f,White);
                for(int i=0;i<44;i++)
                {
                    Vector3 r=(D(i*2.4f)+Y*(R(800+i)*1.65f-.31f)).normalized;
                    float l=2+R(680+i)*6;
                    Ray(r*l*S(q/.85f),r*l*Out(q/.51f),.17f+.45f*R(980+i),i%4==0?Ice:Gold,f*.8f);
                }
            }
            // Falling fragments, floating embers and the smaller hits share one Shuriken renderer.
            int density=detail==2?1:detail==1?2:3;
            for(int i=0;i<960;i+=density)
            {
                int j=20000+i*13;
                
                bool dust=i<264, fin=i>=550;
                float birth=dust?R(j+1)*3.32f:fin?Impact+R(j+1)*.115f:1.68f+R(j+1)*1.09f;
                float age=t-birth, life=(dust?.65f:fin?.48f:.22f)+R(j+2)*(dust?.81f:fin?.94f:.42f);
                if(age<0 || age>=life) continue;
                Vector3 r=D(R(j)*Tau);
                float u=age/life, size=.052f+.123f*R(j+3);
                Vector3 v=r*(1.9f+R(j+4)*9)+Y*(R(j+5)*9-1.1f);
                Vector3 p=dust?ground+r*(.48f+4.3f*R(j+6))+Y*(age*(1+R(j+7)*3)):
                    v*(fin?1:.47f)*life*(u-.4f*u*u)-Y*age*age*(fin?2.7f:1);
                if(p.y<floor) continue;
                float opacity=(dust?S(u*4):1)*(1-S(u))*(1-S((t-4.36f)/.44f));
                Vector3 axis=dust?Y:(v-Y*age*4).normalized;
                Put(Shard,p,axis,Face(axis),size*1.83f,size*(dust?1.3f:1+(fin?7:4)*(1-u)*(1-u)),i%4==0?Ice:i%3==0?Pearl:Gold,opacity);
            }
        }
    }
}
