using UnityEngine;
using static UnityEngine.Mathf;

namespace Caldera
{
    // All positions are local to the point of impact. No camera or physics dependency.
    internal abstract class Choreography
    {
        public static readonly string[] Layers = { "Crust","Sigil","Wave","Flame","Flow","Bomb","Halo","Smoke","Ember" };
        public static readonly int[] Capacity = { 48,4,64,256,640,192,200,160,1024 };
        const int Crust=0, Sigil=1, Wave=2, Flame=3, Flow=4, Bomb=5, Halo=6, Smoke=7, Ember=8;
        static readonly Vector3 Y=Vector3.up, O=Vector3.zero, Z=Vector3.forward;
        static readonly Color Red=new Color(1,.18f,.03f), Gold=new Color(1,.55f,.12f),
            Pearl=new Color(1,.92f,.63f), White=Color.white;
        const float Tau=2*PI;
        public const float Duration=7.2f, Impact=2f, Radius=3.2f, BurnEnd=6f;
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
        void Ring(int id,Vector3 p,float s,float spin,Color c,float a)
        {
            if(a>.002f && s>.001f) Put(id,p,D(spin),Y,s,s,c,a);
        }
        void Fire(Vector3 root,Vector3 lean,float width,float height,float a,float phase)
        {
            if(a<=.003f || height<.001f) return;
            Vector3 axis=(Y+lean).normalized;
            Put(Flame,root+axis*(height*.46f),axis,D(phase),width,height,White,a);
        }

        static Vector3 Flight(Vector3 radial,float dist,float life,float age)
        {
            float u=age/life;
            return radial*(.24f+(dist-.24f)*u)+Y*(.065f+10.7f*age*(life-age));
        }

        void Fountain(float t,int i)
        {
            int n=320+i*13;
            bool main=i<12;
            float launch=i==0?.92f:.92f+R(n)*(.82f+(main?0:.32f));
            float age=t-launch;
            float life=i==0?1.08f:Max(Impact-launch+.014f,.87f+R(n+1)*.61f);
            if(age<0 || age>life+.85f) return;
            Vector3 r=D(i*2.4f+.44f*R(n+2));
            float dist=(main?1.84f:1.08f)+R(n+3)*(main?1.23f:2.01f);
            float size=(main?.387f:.112f)+R(n+4)*(main?.27f:.19f);
            Vector3 head=Flight(r,dist,life,Min(age,life));
            if(age<=life)
            {
                Card(Bomb,head,size,size*(.87f+R(n+7)*.52f),White,1);
                Glow(head,size*2.12f,Gold,.52f);
            }
            // A delayed stream follows the ballistic head along the same parabola.
            float span=main?.63f:.17f;
            float a=Max(0,age-span), b=Min(life,age);
            if(b>a && (main || detail>0))
            {
                int count=main?(detail==0?7:14):3;
                Vector3 prev=Flight(r,dist,life,b);
                for(int j=1;j<=count;j++)
                {
                    float tau=b-(b-a)*j/count;
                    Vector3 next=Flight(r,dist,life,tau);
                    Vector3 d=prev-next;
                    if(d.sqrMagnitude>.000002f)
                    {
                        float k=Clamp01(1-(age-tau)/span);
                        float w=size*(main?.929f:.71f)*(.31f+.69f*k)*(.94f+.093f*Sin(tau*39+i));
                        Put(Flow,(prev+next)*.5f,d.normalized,new Vector3(-r.z,0,r.x),w,d.magnitude*1.29f,White,main?S(k*2):k);
                    }
                    prev=next;
                }
            }
            float q=age-life;
            if(q<0) return;
            Vector3 spot=r*dist;
            float pulse=1-S(q/.53f);
            if(main)
            {
                Ring(Wave,spot+Y*.06f,1.91f*Out(q/.53f),i,Gold,pulse);
                Fire(spot,r*.18f,1.21f,1.66f*pulse,.94f,i+t);
                Ring(Crust,spot+Y*.036f,1.54f*Out(q/.24f),i,White,1-S(q/.85f));
            }
            Glow(spot+Y*.19f,size*3.6f,Gold,pulse);
            int pieces=main?8:3;
            for(int k=0;k<pieces;k++)
            {
                Vector3 dir=D(k*2.4f+i);
                float h=q*(1.1f+R(n+5+k)*3.82f-9.6f*q);
                if(h<=0) continue;
                Vector3 p=spot+Y*h+dir*q*(1+R(n+7+k)*2);
                float sz=.034f+R(n+10+k)*.084f;
                Put(Ember,p,(Y*(2-12*q)+dir).normalized,Y,sz,sz*2.47f,Gold,pulse);
            }
        }

        public void Sample(float t)
        {
            if(t<=0 || t>=Duration) return;
            float q=t-Impact, fade=1-S((t-BurnEnd)/1.12f);
            float cast=Out(t/.72f), burn=S(q/.18f)*(1-S((t-BurnEnd)/.52f));
            float beat=q>=0 && t<BurnEnd?1-Out((q%.5f)/.45f):0;
            float blast=Out((t-.81f)/.24f)*(1-S((t-1.49f)/1.15f));
            float cool=S((t-BurnEnd)/.83f);
            float seal=cast*(1-.80f*S((t-1.03f)/1.25f)+beat*.10f)*fade;
            Ring(Sigil,Y*.035f,7.2f*cast,-t*.19f-.49f*blast,White,seal);
            Ring(Crust,Y*.018f,(2.4f*cast+5.02f*Out(q/.32f)),.36f,new Color(1-.66f*cool,1-.92f*cool,1-.96f*cool),
                (.39f*cast+.60f*Max(blast,Max(burn,cool)))*fade);
            Ring(Wave,Y*.048f,Radius*2/.86f,.2f,Red,(.26f+.69f*burn)*fade*cast);
            Ring(Wave,Y*.05f,8*Out(t/.94f),0,Gold,1-S(t/.99f));
            Ring(Wave,Y*.07f,10*Out((t-.85f)/.66f),0,Gold,1-S((t-.85f)/.67f));
            if(beat>0) Ring(Wave,Y*.052f,Radius*2/.86f*Out((q%.5f)/.49f),0,Gold,beat);
            Glow(Y*.23f,6,Red,cast*.32f*fade);
            Glow(Y*.34f,2.8f,Gold,.72f*cast*(1-S((t-1.2f)/1.8f)));

            // Flames emerge around the engraved points and feed the central jet.
            for(int i=0;i<12;i++)
            {
                float a=i*Tau/12-t*.19f-.49f*blast;
                float f=Out((t-.29f-.14f*R(i))/.49f)*(1-S((t-1.01f)/.41f));
                Vector3 r=D(a);
                Fire(r*2.96f*cast,-r*.17f,.62f,(.84f+.19f*Sin(t*19+i))*f,f,a+t*2);
            }
            if(blast>0)
            {
                for(int j=0;j<12;j++)
                {
                    float k=(t*1.44f+R(j+71))%1;
                    Vector3 r=D(j*2.4f+t*.77f);
                    float h=(3.72f+R(j+25)*2.88f)*blast*(.63f+.38f*k);
                    Fire(r*(.22f+R(j)*.54f),r*(.08f+.21f*R(j+103)),1.53f+.82f*k,h,
                        Sin(PI*k)*.92f,j+t*.74f);
                }
                Glow(Y*1.88f*blast,5*blast,Gold,.39f*blast);
                Glow(Y*.37f,9,Red,.65f*blast);
            }
            for(int i=0;i<(detail==0?19:detail==1?30:44);i++) Fountain(t,i);

            // Ground fire persists at the exact radius used by the receiver queries.
            if(q>0 && burn>0)
            for(int i=0;i<(detail==0?28:detail==1?46:69);i++)
            {
                int n=i*17+1500;
                float k=(t*(1.13f+R(n)*.71f)+R(n+1))%1;
                Vector3 r=D(i*2.4f);
                float distance=i<22?2.94f:2.85f*R(n+2);
                Vector3 pos=r*distance;
                float h=(.54f+R(n+3)*.87f)*(.61f+.49f*k+.27f*beat);
                float a=Sin(PI*k)*burn*.87f;
                Fire(pos,D(i+t)*.23f,.74f+.49f*R(n+4),h,a,i+t*.88f);
                if(i<28) Glow(pos+Y*.21f,1.42f,Red,.42f*a);
            }
            // Charcoal plumes and buoyant sparks.
            for(int i=0;i<(detail==0?32:74);i++)
            {
                int n=5400+11*i;
                bool early=i<28;
                float birth=early?.96f+R(n)*1.1f:2+R(n)*3.68f;
                float age=t-birth, life=1.06f+R(n+1)*1.05f;
                if(age<=0 || age>=life) continue;
                float u=age/life;
                Vector3 p=D(i*2.4f)*((early?.6f:2.58f)*R(n+2)+age*.43f)+Y*(.24f+age*(early?3.19f:1.35f));
                float s=(1.43f+R(n+3)*1.77f)*(.49f+u);
                Card(Smoke,p,s,s,White,Sin(u*PI)*(early?.235f:.35f)*fade);
            }
            int step=detail==0?3:detail==1?2:1;
            for(int i=0;i<935;i+=step)
            {
                int n=i*7+8000;
                bool jet=i<440;
                float birth=jet?.83f+R(n)*1.05f:R(n)*5.99f;
                float age=t-birth, life=jet?1.7f:.54f+R(n+1)*1.13f;
                if(age<0 || age>=life) continue;
                Vector3 r=D(R(n+2)*Tau);
                float v=jet?4.21f+R(n+3)*10.6f:1.63f+R(n+3)*2.33f;
                float g=jet?9.71f:1.17f;
                float y=age*(v-g*age);
                if(y<0) continue;
                float w=jet?.58f+R(n+4)*3.4f:.37f;
                Vector3 p=r*((jet?.49f:2.88f*R(n+5))+age*w)+Y*y;
                Vector3 axis=(r*w+Y*(v-2*g*age)).normalized;
                float size=.041f+R(n+6)*.076f;
                Put(Ember,p,axis,Face(axis),size,size*(jet?1.16f+.37f*Abs(v-2*g*age):1.46f),
                    i%5==0?Pearl:i%3==0?Red:Gold,fade*(1-S(age/life)));
            }
        }
    }
}
