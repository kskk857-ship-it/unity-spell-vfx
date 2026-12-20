using UnityEngine;
using static UnityEngine.Mathf;

namespace Fulmen
{
    internal abstract class Choreography
    {
        public static readonly string[] Layers={"Seal","Mark","Rift","Nimbus","Shaft","Halo","Arc","Bolt","Shock","Spark"};
        public static readonly int[] Capacity={4,8,4,112,256,120,1280,320,12,640};
        const int Seal=0,Mark=1,Rift=2,Nimbus=3,Shaft=4,Halo=5,Arc=6,Bolt=7,Shock=8,Spark=9;
        static readonly Vector3 O=Vector3.zero,Y=Vector3.up,Z=Vector3.forward;
        static readonly Color White=Color.white,Violet=new Color(.61f,.18f,1),Pink=new Color(.97f,.41f,1),
            Blue=new Color(.32f,.29f,1),Silver=new Color(.92f,.79f,1);
        public const float Duration=6.8f;
        public static readonly float[] Hits={1.66f,2.78f,3.69f,5.13f};
        public readonly Vector3[] goals=new Vector3[4];
        public int detail=2;
        public float brightness=1, radius=4.4f;
        readonly Vector3[] trunk=new Vector3[65],fork=new Vector3[33],twig=new Vector3[17];
        protected Choreography() { for(int i=0;i<4;i++) goals[i]=DefaultPoint(i,radius); }
        protected abstract void Put(int layer,Vector3 p,Vector3 f,Vector3 u,float w,float h,Color c,float a);
        public static Vector3 DefaultPoint(int i,float r)
        {
            return i==3?O:D(i*2.4f+2.94f)*(r*(i==2?.38f:.53f));
        }
        static float R(int n)
        {
            uint x=unchecked((uint)n*747796405u+2891336453u);
            x=unchecked(((x>>((int)(x>>28)+4))^x)*277803737u);
            return ((x>>22)^x)/4294967296f;
        }
        static float S(float x) { x=Clamp01(x);return x*x*(3-2*x); }
        static float Out(float x) { x=1-Clamp01(x);return 1-x*x*x; }
        static Vector3 D(float a) { return new Vector3(Cos(a),0,Sin(a)); }
        static Vector3 Ground(Vector3 p) {return p-Y*p.y;}
        void Flat(int id,Vector3 p,float angle,float size,Color tint,float a)
        {
            if(a>.002f && size>.001f) Put(id,p,D(angle),Y,size,size,tint,a);
        }
        void Glow(Vector3 p,float size,Color tint,float a)
        {
            if(a>.002f && size>.001f) Put(Halo,p,Z,Y,size,size,tint,a);
        }
        void Line(int id,Vector3 p,Vector3 q,float width,Color tint,float a)
        {
            Vector3 d=q-p;
            if(a<=.003f || width<=.001f || d.sqrMagnitude<.00001f) return;
            Vector3 f=d.normalized;
            Put(id,(q+p)*.5f,f,Abs(f.y)>.91f?Z:Y,width,d.magnitude*1.16f+width*.084f,tint,a);
        }
        // Midpoint displacement builds a persistent channel for each return stroke.
        int strokePhase;
        void Path(Vector3[] path,int n,Vector3 p,Vector3 q,int seed,float spread,float vertical=1)
        {
            path[0]=p;
            path[n]=q;
            for(int step=n/2;step>0;step/=2)
            {
                for(int j=step;j<n;j+=step*2)
                {
                    // A re-strike perturbs small bends while the trunk and endpoints persist.
                    int a=seed+7*j+(step<=2?strokePhase*3059:0);
                    Vector3 jitter=new Vector3(R(a)-.5f,(R(a+1)-.5f)*.58f*vertical,R(a+2)-.5f);
                    path[j]=(path[j-step]+path[j+step])*.5f+jitter*spread;
                }
                spread*=.59f;
            }
        }
        void Wire(int layer,Vector3[] path,int n,float width,float strength,float taper=0,float fraction=1)
        {
            int count=(int)(Clamp01(fraction)*n);
            for(int j=0;j<count;j++)
            {
                float w=1-taper*j/n;
                Line(layer,path[j],path[j+1],width*w,White,strength*w);
            }
        }
        Vector3 Origin(int hit)
        {
            return Ground(goals[hit])*.53f+D(1.89f+hit*2.39f)*(hit==3?.36f:radius*.28f)+Y*6.44f;
        }
        static float Pulse(float q)
        {
            if(q<0) return .29f*S((q+.46f)/.46f);
            return .82f*(1-S(q/.17f))+.54f*(1-S(Abs(q-.19f)/.092f))+.18f*(1-S(q/.61f));
        }
        void Storm(float t,float birth,float end)
        {
            float cloudPower=birth*end;
            int step=detail==0?3:detail==1?2:1;
            float loud=0;
            for(int j=0;j<4;j++) loud+=Pulse(t-Hits[j]);
            for(int i=0;i<99;i++)
            {
                if(i>=39 && i%step!=0) continue;
                int n=341+i*23;
                float a=i*2.39996f+t*(.11f+.12f*R(n));
                float r=radius*(.1f+.85f*Sqrt(R(n+2)));
                float u=S((t-.49f*R(n+1))/1.23f);
                float life=u*end;
                if(life<.002f) continue;
                float y=6.25f+1.05f*R(n+3)+.13f*Sin(i+t*1.61f)+.98f*(1-r/radius);
                if(i>=62)y-=.54f;
                Vector3 p=D(a)*(r*(1.36f-.36f*u)+1.36f*(1-end))+Y*(y+.91f*(1-u)+.89f*(1-end));
                float size=(i<39?3.42f:i<62?2.38f:1.61f)*(.76f+.48f*R(n+5))*(.44f+.56f*life);
                float charge=0;
                for(int j=0;j<4;j++)
                {
                    float q=t-Hits[j];
                    if(q<-.51f || q>.65f) continue;
                    Vector3 delta=Origin(j)-p;
                    charge+=Pulse(q)*(.013f+1.63f/(1+.55f*delta.sqrMagnitude));
                }
                float glow=.05f+.047f*Sin(t*4.64f+i*.7f)+.14f*(1-r/radius);
                Put(Nimbus,p,Z,Y,size*1.22f,size*(i<39?.9f:.82f),
                    new Color(Clamp01(charge),glow,(i%4)/3f),life*(i>=62?.85f:1));
            }
            // Thin rain threads and drifting static over the marked area.
            for(int i=0;i<187;i+=step)
            {
                int n=8843+i*8;
                float age=(R(n)+t*(.62f+.86f*R(n+1)))%1;
                Vector3 p=D(i*2.4f)*radius*Sqrt(R(n+2))+Y*(6.04f*(1-age)+.16f);
                float intensity=Sin(age*PI)*cloudPower;
                Line(Shaft,p,p+Y*(.25f+R(n+3)*1.06f),.044f+.043f*R(n+4),i%2==0?Violet:Silver,
                    intensity*(.18f+.2f*loud));
                if(i%2==0)
                {
                    float size=.033f+.052f*R(n+6);
                    Put(Spark,p,Y,Z,size,size*1.69f,i%4==0?Pink:Silver,intensity*.73f);
                }
            }
            for(int i=0;i<11;i++)
            {
                float start=.77f+.485f*i;
                float age=(t-start)/.34f;
                if(age<=0 || age>=1) continue;
                float a=i*2.4f;
                Vector3 p=D(a)*radius*.86f+Y*6.31f;
                Vector3 q=D(a+1.7f)*radius*.83f+Y*5.97f;
                Path(trunk,32,p,q,i*663,1.44f);
                float energy=Sin(PI*age)*cloudPower;
                Wire(Arc,trunk,32,.164f,energy*.8f,.23f,Out(age*2));
                Glow(trunk[16],3.12f,Violet,energy*.38f);
                Path(fork,16,trunk[12],trunk[12]+D(a+3)*1.54f-Y*.55f,i*411,1.15f);
                Wire(Arc,fork,16,.108f,energy*.69f,.59f);
            }
        }
        void Channel(int j,float q,Vector3 src,Vector3 dst,bool last)
        {
            if(q<-.154f || q>.49f) return;
            int n=9001+3403*j;
            float reach=Clamp01(1+q/.154f);
            float power=q<0?.29f*reach:.31f*(1-S(q/.49f))+.69f*(1-S(q/.18f))+.55f*(1-S(Abs(q-.19f)/.09f));
            float w=(last?.76f:.56f)*(q<0?.37f:.58f+.42f*power);
            Path(trunk,64,src,dst,n,last?2.38f:1.84f);
            Wire(Bolt,trunk,64,w,power,.11f,reach);
            for(int k=1;k<8 && k<=reach*8;k++) Glow(trunk[k*8],last?2.47f:1.84f,Violet,power*.56f);
            int branches=(last?10:6)+detail;
            for(int k=0;k<branches;k++)
            {
                int seed=n+k*887+811;
                int a=3+(int)(R(seed)*44);
                float progress=Clamp01((reach-a/64f)*3);
                if(progress<=0) continue;
                Vector3 start=trunk[a];
                Vector3 dir=D(k*2.4f+n);
                float length=.79f+R(seed+1)*(last?2.32f:1.64f);
                Vector3 tip=start+dir*length-Y*Min(start.y-.1f,length*(.35f+1.31f*R(seed+2)));
                Path(fork,32,start,tip,seed,1.27f);
                float strength=power*(.66f+.34f*R(seed+3+strokePhase*299));
                Wire(Arc,fork,32,w*.52f,strength,.77f,progress);
                if(detail>0 && progress>.56f)
                {
                    Path(twig,16,fork[15],fork[15]+D(k*2.4f+n+1)*.81f-Y*.85f,seed+72,.48f);
                    Wire(Arc,twig,16,w*.24f,strength*.75f,.72f,(progress-.56f)*2.4f);
                }
            }
            if(last)
            {
                for(int k=0;k<2;k++)
                {
                    Vector3 origin=D(k*PI+.41f)*radius*.74f+Y*6.38f;
                    Path(fork,32,origin,dst,3129+k*361,2.27f);
                    Wire(Bolt,fork,32,w*.57f,power*.84f,.26f,reach);
                    Glow(origin,3.91f,Violet,power*.86f);
                    for(int a=0;a<3+detail;a++)
                    {
                        int start=2+5*a;
                        Vector3 p=fork[start];
                        Vector3 tip=p+D(k*3.14f+1.68f*a)*1.45f-Y*(a==0?.16f:1.26f);
                        Path(twig,16,p,tip,4391+a*283+k*967,.94f);
                        Wire(Arc,twig,16,.23f,power,.66f,Clamp01((reach-start/32f)*3));
                    }
                }
            }
        }
        void Strike(int j,float q)
        {
            if(q<-.71f || q>1.31f) return;
            strokePhase=q<.12f?0:q<.244f?1:2;
            Vector3 target=goals[j],ground=Ground(target),src=Origin(j);
            bool last=j==3;
            float mass=last?1.39f:1;
            float charge=S((q+.71f)/.56f);
            Flat(Mark,ground+Y*.063f,q*2.41f,(3.21f-1.26f*charge)*mass,White,charge*(1-S(q/.25f)));
            float power=Pulse(q);
            Glow(src,6.31f,Blue,1.37f*power);
            Glow(src,2.9f,Pink,power);
            Channel(j,q,src,target,last);
            if(q>-.43f && q<.42f)
            {
                for(int k=0;k<4+detail;k++)
                {
                    int n=1683+j*3157+k*443;
                    float a=k*2.4f+j;
                    Vector3 tip=D(a)*(.54f+.33f*R(n))*radius+Y*(5.72f+R(n+3));
                    Path(fork,32,src,tip,n,.93f);
                    float extent=Out((q+.43f)*3.5f);
                    Wire(Arc,fork,32,.244f,Min(1,power+.32f*extent)*(1-S((q-.21f)/.21f)),.58f,extent);
                    Glow(fork[14],3.21f,k%2==0?Violet:Blue,power*.54f);
                }
            }
            if(q<0) return;
            float explosion=Out(q/.51f);
            float linger=1-S(q/.87f);
            Vector3 hit=target+Y*.087f;
            Glow(hit,7.2f*mass,Violet,power);
            if(q<.43f)
            {
                for(int k=0;k<19;k++)
                {
                    Vector3 d=D(k*2.4f);
                    Vector3 end=hit+(d*(.31f+.68f*R(k+43))+Y*(.49f+1.54f*R(k+7)))*mass*Out(q/.22f);
                    Line(Shaft,hit,end,.09f+.169f*R(k),k%3==0?Blue:Pink,(1-S(q/.43f)));
                }
            }
            Glow(hit,2.96f*mass,Silver,power);
            Glow(hit,1.77f*mass,White,linger);
            Flat(Rift,ground+Y*.034f,j*2.39f,4.55f*mass*Out((q+.03f)/.32f),White,1-S((q-.24f)/1.04f));
            Flat(Shock,ground+Y*.087f,0,7.11f*mass*explosion,Silver,1-S(q/.58f));
            Flat(Shock,ground+Y*(.114f+.38f*q),.6f,5.07f*mass*explosion,Pink,1-S(q/.36f));
            if(target.y>.1f && power>.02f)
            {
                Path(fork,16,target,ground,3331+j,.58f);
                Wire(Arc,fork,16,.33f,power,.27f);
            }
            if(q<.52f)
            {
                for(int k=0;k<8;k++)
                {
                    int n=j*2003+k*131;
                    Vector3 tip=ground+D(n)*mass*(1.24f+1.25f*R(n+1))*explosion+Y*.11f;
                    Path(fork,16,ground+Y*.12f,tip,n,.83f,.26f);
                    Wire(Arc,fork,16,.235f,1-S(q/.52f),.62f);
                }
            }
            int step=detail==0?3:detail==1?2:1;
            for(int i=0;i<(last?324:208);i+=step)
            {
                int n=5231+i*17+j*2029;
                float t=q-R(n)*.091f,life=.31f+.69f*R(n+1);
                if(t<0 || t>=life) continue;
                Vector3 d=D(i*2.4f+j);
                Vector3 velocity=d*(1.03f+5.77f*R(n+2))*mass+Y*(.76f+R(n+3)*8.73f);
                Vector3 p=hit+velocity*t-Y*(9.61f*t*t);
                if(p.y<.015f) continue;
                Vector3 f=(velocity-Y*(19.22f*t)).normalized;
                float size=.038f+.093f*R(n+4);
                float a=1-S(t/life);
                Color tint=i%3==0?Pink:i%3==1?Violet:Silver;
                Put(Spark,p,f,Abs(f.y)>.92f?Z:Y,size,size*(1.5f+7*a*R(n+5)),tint,a);
                if(i<25 && t<.24f) Line(Shaft,p,hit,.132f,tint,1-S(t/.24f));
            }
        }
        public void Sample(float t)
        {
            if(t<=0 || t>=Duration) return;
            float birth=Out(t/1.31f),end=1-S((t-5.43f)/1.37f);
            Flat(Seal,Y*.021f,t*.22f,radius*2.38f*birth,White,birth*end*.39f);
            Flat(Shock,Y*.042f,t,radius*2.36f*Out(t/.91f),Violet,1-S(t/1.03f));
            strokePhase=0;
            Storm(t,birth,end);
            for(int j=0;j<4;j++) Strike(j,t-Hits[j]);
        }
    }
}
