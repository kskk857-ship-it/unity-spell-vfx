using UnityEngine;
using static UnityEngine.Mathf;

namespace Tidebreaker
{
    // All positions are local to the point of impact. No camera or physics dependency.
    internal abstract class Choreography
    {
        public static readonly string[] Layers = { "Font","Ripple","Jet","Spiral","Spray","Streak","Mist","Halo","Drop" };
        public static readonly int[] Capacity = { 8,48,8,16,128,384,192,128,1280 };
        const int Font=0,Ripple=1,Jet=2,Spiral=3,Spray=4,Streak=5,Mist=6,Halo=7,Drop=8;
        static readonly Vector3 Y=Vector3.up, Z=Vector3.forward, O=Vector3.zero;
        static readonly Color Blue=new Color(.08f,.44f,1), Aqua=new Color(.19f,.94f,1),
             Ice=new Color(.72f,1,1),White=Color.white;
        const float Tau=2*PI;
        public const float Duration=4.8f, Launch=.72f, Impact=.96f, Release=3.53f;
        public float length=8;
        public Vector3 down=-Vector3.up;
        public float brightness=1;
        public int detail=2;
        protected abstract void Put(int layer,Vector3 p,Vector3 f,Vector3 u,float w,float h,Color c,float a);
        static float R(int n)
        {
            uint x=unchecked((uint)n*747796405u+2891336453u);
            x=unchecked(((x>>((int)(x>>28)+4))^x)*277803737u);
            return ((x>>22)^x)/4294967296f;
        }
        static float S(float x) { x=Clamp01(x); return x*x*(3-2*x); }
        static float Out(float x) { x=1-Clamp01(x); return 1-x*x*x; }
        static Vector3 D(float a) { return new Vector3(Cos(a),Sin(a),0); }
        static Vector3 Face(Vector3 f) { return Abs(f.y)>.91f ? Z : Y; }
        void Haze(int id,Vector3 p,float size,Color c,float a)
        {
            if(a>.002f && size>.001f) Put(id,p,Z,Y,size,size,c,a);
        }
        void Ring(int id,float z,float size,float spin,Color c,float a)
        {
            if(a>.002f && size>.001f) Put(id,Z*z,D(spin),Z,size,size,c,a);
        }
        void Fleck(int id,Vector3 p,Vector3 f,float width,float h,Color c,float a)
        {
            if(a<=.002f || f.sqrMagnitude<.00001f || h<=.001f) return;
            Vector3 axis=f.normalized;
            Put(id,p,axis,Face(axis),width,h,c,a);
        }

        void Source(float t)
        {
            float on=Out(t/.68f), off=1-S((t-Release+.11f)/.59f);
            float pull=on*off, pressure=S((t-.41f)/.34f)*(1-S((t-.75f)/.31f));
            float scale=on*(1-.37f*S((t-Release)/.52f));
            Ring(Font,0,3.86f*scale,t*.93f,Aqua,pull);
            Ring(Font,-.28f,2.46f*scale,-t*1.36f,White,pull*.65f);
            Ring(Ripple,.022f,4.81f*Out(t/.85f),0,Blue,1-S(t/.86f));
            Haze(Halo,O,3.2f*scale,Blue,.66f*pull);
            Haze(Halo,O,1.18f*scale,White,pull);
            Haze(Halo,O,2.41f,Aqua,pressure);
            for(int i=0;i<7;i++)
            {
                float u=(i/7f+t*.77f)%1;
                Ring(Ripple,-.78f*(1-u),(.78f+2.71f*(1-u))*scale,0,i%2==0?Aqua:Ice,
                        Sin(PI*u)*pull*.43f);
            }
            int count=detail==2?132:68;
            for(int i=0;i<count;i++)
            {
                float h=(t*(.84f+R(51+i)*.71f)+R(i))%1;
                float angle=i*2.4f+h*1.91f+t*.76f;
                Vector3 axis=D(angle);
                Vector3 p=(axis*(.21f+(1-h)*(1.82f+R(900+i)*.69f))-Z*(1-h)*R(i+300))*scale;
                float s=.031f+.071f*R(i+88);
                Fleck(Drop,p,-axis+D(angle+PI*.5f)*.83f+Z*.43f,s,s*(1+3*h),Ice,Sin(h*PI)*pull);
            }
        }

        void Column(float t)
        {
            float u=t-Launch;
            float head=length*Clamp01(u/(Impact-Launch));
            float tail=length*Clamp01((t-Release+.19f)/.19f);
            float span=head-tail;
            if(span<.003f) return;
            float power=S(u/.12f)*(1-S((t-Release+.10f)/.13f));
            float swell=1+.088f*Sin(23*t)+.15f*Sin(11*t)+.36f*S((t-2.97f)/.38f);
            float width=.69f*swell;
            Vector3 centre=Z*(tail+.5f*span);
            Put(Jet,centre,Z,D(-t*4.1f),width,span,White,power);
            for(int i=0;i<3;i++)
                Put(Spiral,centre,Z,D(i*Tau/3-t*11.9f),width*(1.45f+.14f*Sin(t*13+i)),span,
                    i==0?Aqua:White,power*(i==0?.8f:.54f));
            if(tail>.001f)
            {
                Haze(Halo,Z*tail,1.3f,Aqua,power);
                for(int j=0;j<10;j++)
                {
                    Vector3 r=D(j*2.4f);
                    Fleck(Spray,Z*tail+r*width*.29f,-Z+r*.39f,.49f,.84f,White,.48f*power);
                }
            }
            float surge=Out(u/.17f)*(1-S((t-Impact)/.31f));
            Haze(Halo,Z*head,1.96f,Aqua,surge);
            Ring(Ripple,head,1.21f,0,White,surge);
            for(int j=0;j<6;j++)
            {
                float k=(t*1.35f+j/6f)%1;
                float size=(.83f+.48f*k+.11f*Sin(t*16+j))*swell;
                Ring(Ripple,tail+span*k,size,0,j%3==0?White:Aqua,power*.56f*Sin(k*PI));
            }
            for(int j=0;j<(detail==0?43:95);j++)
            {
                float phase=(u*(1.45f+1.72f*R(j+1500))+R(j+440))%1;
                float a=j*2.4f+t*3.41f;
                float d=(.22f+.39f*R(j+391))*swell;
                Vector3 p=D(a)*d+Z*(tail+span*phase);
                float w=.072f+R(j+621)*.23f;
                float fade=power*Sin(phase*PI);
                float h=Min(span*.28f,.38f+R(j+79)*1.52f);
                Fleck(Streak,p,Z+D(a+1.57f)*.093f,w,h,j%2==0?Ice:Aqua,fade*.86f);
                if(detail>0 && j%2==0)
                    Fleck(Drop,p+D(a)*.15f,Z,.051f,h*.19f,White,fade);
            }
            for(int i=0;i<14;i++)
            {
                float k=(t*2.07f+i/14f)%1;
                Vector3 p=Z*(tail+span*k)+D(i*2.4f)*width*.45f;
                Haze(Mist,p,width*1.39f,Aqua,power*Sin(k*PI)*.29f);
                Haze(Halo,p,width*2.87f,Blue,power*.14f);
            }
        }
        void Strike(float t)
        {
            float elapsed=t-Impact;
            if(elapsed<0) return;
            Vector3 hit=Z*length;
            float linger=1-S((t-Release)/.42f);
            float slam=1-S(elapsed/.55f);
            float finish=S((t-3.11f)/.32f)*(1-S((t-Release)/.55f));
            float size=1+.29f*slam+.33f*finish;
            Haze(Halo,hit,4.52f*size,Blue,linger*.72f);
            Haze(Halo,hit,2.33f*size,Ice,linger*.91f);
            for(int k=0;k<6;k++)
            {
                float age=elapsed-k*.483f;
                if(age<0 || age>.74f) continue;
                float f=Out(age/.74f);
                float r=(k==0 || k==5?6.43f:4.31f)*f;
                Ring(Ripple,length-.14f*f,r,0,Aqua,(1-S(age/.74f))*.92f);
                Ring(Ripple,length-.32f*f,r*.81f,0,Ice,(1-S(age/.61f))*.61f);
            }
            for(int i=0;i<32;i++)
            {
                float k=(elapsed*2.2f+R(i+605))%1;
                Vector3 v=(D(i*2.4f)+Z*(R(i+689)-.92f)).normalized;
                float h=(.83f+R(i+927)*1.5f)*size*Out(elapsed/.16f);
                Fleck(Streak,hit+v*h*(.3f+.62f*k),v,.14f,h*.69f,Ice,Sin(PI*k)*linger);
            }
            // Outward sheets peel away from the stagnation point and turn back toward the nozzle.
            int fans=detail==0?10:19;
            for(int j=0;j<fans;j++)
            {
                float k=(elapsed*(1.67f+R(j+600)*.74f)+R(j+32))%1;
                float angle=j*2.4f+.19f*Sin(j+t*8);
                Vector3 dir=(D(angle)-Z*(.06f+.68f*R(j+840))).normalized;
                float h=(1.34f+R(j+998)*1.41f)*(.56f+.59f*k)*size*Out(elapsed/.23f);
                if(h>.001f)
                    Put(Spray,hit+dir*h*.46f,dir,D(angle+PI*.5f),h*.62f,h,White,Sin(PI*k)*linger*.72f);
            }
            for(int j=0;j<(detail==0?21:43);j++)
            {
                float k=(t*(.89f+.43f*R(j+1670))+R(j+848))%1;
                Vector3 p=hit+(D(j*2.4f)-Z*R(j+711))*k*1.61f*size+down*(k*k*.51f);
                Haze(Mist,p,(.78f+1.56f*k)*size,White,Sin(PI*k)*Out(elapsed/.38f)*linger*.26f);
            }
            int step=detail==2?1:detail==1?2:3;
            for(int i=0;i<1040;i+=step)
            {
                int n=3200+i*13;
                bool first=i<160, last=i>=868;
                float birth=first?Impact+R(n)*.071f:last?Release-.08f+R(n)*.098f:Impact+R(n)*(Release-Impact);
                float age=t-birth,life=.31f+.84f*R(n+1);
                if(age<0 || age>=life) continue;
                float k=age/life;
                Vector3 radial=D(i*2.4f+R(n+5));
                Vector3 v=(radial*(1.45f+5.4f*R(n+2))-Z*(.17f+5.08f*R(n+3)))*(first || last?1.44f:1);
                Vector3 p=hit+v*age*(1-.38f*k)+down*(4.91f*age*age);
                Vector3 velocity=v*(1-.76f*k)+down*(9.82f*age);
                float w=.046f+.087f*R(n+4);
                float alpha=(1-S((k-.49f)/.51f))*(1-S((t-4.38f)/.42f));
                Fleck(Drop,p,velocity,w,w*(1+2.64f*(1-k)*(1-k)),White,alpha);
                if(i%4==0 && k<.5f)
                    Fleck(Streak,p-velocity*.064f,velocity,.17f,velocity.magnitude*.19f,Ice,(1-k*2)*alpha);
            }
        }
        public void Sample(float t)
        {
            if(t<=0 || t>=Duration) return;
            Source(t);
            Column(t);
            Strike(t);
        }
    }
}
