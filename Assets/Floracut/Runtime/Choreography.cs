using UnityEngine;
using static UnityEngine.Mathf;

namespace Floracut
{
    // All positions are local to the point of impact. No camera or physics dependency.
    internal abstract class Choreography
    {
        public static readonly string[] Layers = { "Blossom","Vine","Crescent","Thread","Leaf","Petal","Halo","Star","Shard" };
        public static readonly int[] Capacity = { 4,4,48,512,160,240,200,160,1024 };
        const int Blossom=0, Vine=1, Crescent=2, Thread=3, Leaf=4, Petal=5, Halo=6, Star=7, Shard=8;
        static readonly Vector3 Y=Vector3.up, O=Vector3.zero, Z=Vector3.forward;
        static readonly Color Mint=new Color(.27f,1,.62f), Rose=new Color(1,.27f,.59f),
            Pearl=new Color(1,.92f,.63f), White=Color.white, Blush=new Color(1,.68f,.8f);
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

        public const float FirstCutTime=1.39f, CutInterval=.151f;
        public const int CutCount=10;
        internal static float CutTime(int index) { return FirstCutTime+CutInterval*index; }
        static float Spin(float t)
        {
            return .64f*t+3.8f*Max(0,t-.88f)+1.92f*Max(0,t-2.2f);
        }
        Vector3 Track(int i,float t)
        {
            bool pink=i%2==1;
            float dir=pink?-1:1;
            float offset=i*Tau/10;
            float birth=.18f+.055f*(i%5)+(pink?.12f:0);
            float lift=Out((t-birth)/.84f);
            float delay=t-CutTime(i);
            float reach=1-S(Abs(delay)/.32f);
            float close=S((t-2.91f)/.33f);
            float angle=offset+dir*(Spin(t)+.59f*S((delay+.19f)/.38f));
            float radius=(pink?1.98f:2.62f)+.29f*(1-lift);
            radius=radius*(1-.9f*reach)*(1-.87f*close);
            float h=(pink?2.18f:1.27f)+.39f*Sin(2*angle+offset+t);
            float y=(1-lift)*(floor+.13f)+lift*(h-1.1f);
            y=y*(1-.92f*reach)*(1-close)+Sin(offset+1)*(.34f*reach+.18f*close);
            return D(angle)*radius+Y*y;
        }
        void Blade(int i,float t)
        {
            bool pink=i%2==1;
            int id=pink?Petal:Leaf;
            float sign=pink?-1:1;
            Color c=pink?Rose:Mint;
            float birth=.18f+.055f*(i%5)+(pink?.12f:0);
            float age=t-birth;
            if(age<=0 || t>Impact+.05f) return;
            float open=Out(age/.6f);
            float hit=CutTime(i);
            float dt=t-hit;
            float slice=1-S(Abs(dt)/.34f);
            float finish=S((t-2.9f)/.34f);
            float opacity=S(age/.21f)*(1-S((t-3.17f)/.12f));
            Vector3 p=Track(i,t);
            Vector3 axis=(p-Y*p.y).normalized;
            Vector3 tan=new Vector3(-axis.z,0,axis.x)*sign;
            float tilt=S((t-.65f)/.58f);
            Vector3 f=(Y*(1-tilt)+tan*tilt+axis*(.31f-1.08f*slice-.91f*finish)).normalized;
            Vector3 normal=axis*(1.28f+.61f*Sin(t*4+i))-Y*(.34f+.54f*tilt);
            float len=(pink?1.14f:1.53f)*open*(1-.34f*finish);
            Put(id,p,f,normal.normalized,len*(pink?.71f:.58f),len,White,opacity);
            Glow(p,len*1.16f,c,opacity*.31f);
            if(age<.7f)
            {
                float flash=Sin(age/.7f*PI);
                Card(Star,p+f*len*.39f,1.6f,1.6f,White,flash*.84f);
                Ray(p+Y*1.2f,Y*floor+axis*2.68f,.4f,c,.74f*flash);
                Glow(Y*floor+axis*2.68f,1.4f,c,.73f*flash);
            }
            float orbit=S((t-.7f)/.52f)*(1-finish);
            if(orbit>0)
            {
                float r=(p-Y*p.y).magnitude;
                float size=r*2.36f;
                Put(Crescent,Y*p.y,axis,Y*sign,size,size,c,orbit*(1-slice)*.77f);
                if(detail>0 && i%3==0) Put(Crescent,Y*p.y,axis,Y*sign,size*.94f,size*.94f,White,orbit*(1-slice)*.32f);
            }
            if(detail>0 && t>1.04f)
            {
                Vector3 prev=p;
                for(int j=1;j<=9;j++)
                {
                    Vector3 next=Track(i,t-j*.017f);
                    Vector3 d=prev-next;
                    Ray(prev+d*.23f,next-d*.23f,.24f*(1-j*.065f),c,
                        (.27f+slice*.69f+finish*.55f)*(1-j*.1f)*opacity);
                    prev=next;
                }
            }
            if(dt>=0 && dt<.31f)
            {
                Vector3 pos=Track(i,hit);
                Vector3 r=(pos-Y*pos.y).normalized;
                Vector3 cut=(new Vector3(-r.z,0,r.x)+Y*(.71f*sign)).normalized;
                float flash=1-S(dt/.27f);
                float width=1+Out(dt/.21f)*1.23f;
                Ray(pos+cut*width,pos-cut*width,.55f,c,flash);
                Ray(pos-cut*width,pos+cut*width,.26f,White,flash);
                Glow(pos,1.53f,c,flash*.8f);
                Card(Star,pos,2,2,Blush,flash);
                Vector3 slashUp=new Vector3(-r.z*cut.y,-(r.x*cut.z-r.z*cut.x),r.x*cut.y).normalized;
                float arc=.5f+dt*3.8f;
                Vector3 head=r*Cos(arc)-cut*Sin(arc);
                Put(Crescent,pos-r*1.77f,head,slashUp,4.19f,4.19f,c,flash);
                Put(Crescent,pos-r*1.77f,head,slashUp,4.13f,4.13f,White,flash*.73f);
                Card(Star,pos,3.5f,.65f,White,flash*.7f);
            }
        }
        public void Sample(float t)
        {
            if(t<=0 || t>=Duration) return;
            float q=t-Impact, fade=1-S((q-.08f)/.86f);
            Vector3 ground=Y*floor;
            float cast=Out(t/.71f), charge=S((t-2.73f)/.5f);
            float power=(1-charge*.34f)*fade*(1-.56f*S((t-.79f)/.65f));
            Ring(Blossom,ground,6.32f*cast,.22f*t+.38f*charge,cast*power,White);
            Ring(Vine,ground+Y*.015f,7.3f*Out((t-.12f)/.72f),-.16f*t-.25f*charge,S(t/.46f)*power,White);
            Glow(ground,5.8f,Rose,.26f*cast*fade);
            Glow(ground,2.1f,Mint,cast*power*.59f);
            if(t<1.23f)
            for(int i=0;i<3;i++) Ring(Crescent,ground+Y*.012f,9*Out(t/1.15f),i*Tau/3+2.8f*t,1-S(t/1.2f),Mint);
            for(int i=0;i<CutCount;i++) Blade(i,t);
            float gather=charge*(1-S(q/.37f));
            Glow(O,2.8f,Rose,gather);
            Card(Star,O,4,.56f,White,gather);
            if(q>0)
            {
                float burst=Out(q/.56f), flash=1-S(q/.61f);
                Ring(Blossom,ground+Y*.04f,9.1f*burst,-q,flash,White);
                Glow(O,5.5f,Blush,flash*.54f);
                Card(Star,O,8,8,White,flash*.79f);
                Card(Star,O,11,.72f,Blush,flash);
                for(int i=0;i<6;i++)
                {
                    Vector3 r=D(i*Tau/6+q*2);
                    float s=9.8f*burst;
                    Put(Crescent,Y*(.6f*burst),r,(Y+r*(i%2==0?.46f:-.46f)).normalized,s,s,i%2==0?Rose:Mint,flash);
                }
                // A flower opens from the last cut, then breaks up into loose petals.
                for(int i=0;i<18;i++)
                {
                    bool inner=i>=10;
                    float angle=i*Tau/(inner?8:10)+q;
                    Vector3 r=D(angle);
                    float k=Out(q/.46f);
                    Vector3 f=(r+Y*(inner?1.2f:.38f)).normalized;
                    float h=k*(inner?1.73f:2.22f);
                    Vector3 p=ground+f*h*.65f+Y*(.55f*k);
                    Put(inner?Petal:Leaf,p,f,Y,h*(inner?.89f:.53f),h,inner?Blush:White,1-S((q-.23f)/.53f));
                }
            }
            int step=detail==2?1:detail==1?2:3;
            for(int j=0;j<180;j+=step)
            {
                int n=4200+j*11;
                bool burst=j>=90;
                float birth=burst?Impact+.15f*R(n):.13f+R(n)*2.9f;
                float age=t-birth, life=burst?1.5f:.68f+R(n+1)*1.27f;
                if(age<0 || age>=life) continue;
                float u=age/life;
                float angle=R(n+2)*Tau+(burst?-1:1)*age*(1.06f+R(n+3)*1.14f);
                Vector3 r=D(angle);
                float radius=burst?Out(u)*(1+3.13f*R(n+4)):1.17f+1.94f*R(n+4);
                float y=burst?age*(1.4f+4.9f*R(n+5))-3.62f*age*age:floor+u*(1.6f+R(n+5)*2.58f);
                if(y<floor) continue;
                Vector3 p=r*radius+Y*y;
                float roll=age*7+j;
                Vector3 f=(D(angle+PI*.5f)+Y*Sin(roll)).normalized;
                Vector3 normal=r*Cos(roll)+Y*Sin(roll);
                float size=(.105f+.286f*R(n+7))*(burst?1.2f:1);
                Put(j%4==0?Leaf:Petal,p,f,normal,size*.84f,size,White,
                    S(age/.16f)*(1-S((u-.57f)/.43f))*(1-S((q-1)/.54f)));
            }
            for(int j=0;j<720;j+=step)
            {
                int n=8000+j*7;
                bool dust=j<240, fin=j>=480;
                float birth=dust?R(n)*3.1f:fin?Impact+.08f*R(n):CutTime(j%10);
                float age=t-birth, life=dust?.46f+.82f*R(n+1):fin?.61f+R(n+1)*.74f:.27f+.28f*R(n+1);
                if(age<0 || age>=life) continue;
                float u=age/life;
                Vector3 r=D(R(n+2)*Tau);
                Vector3 speed=r*(1+R(n+3)*5)+Y*(R(n+4)*6-1.45f);
                Vector3 p=dust?ground+r*(.42f+R(n+5)*2.85f)+Y*age*2.12f:
                    speed*age*(1-.55f*u)-Y*age*age*1.66f;
                if(!dust && !fin) p+=Track(j%10,birth);
                if(p.y<floor) continue;
                Vector3 f=dust?Y:speed.normalized;
                float size=.062f+R(n+6)*.11f;
                Put(Shard,p,f,Face(f),size*1.41f,size*(dust?1:1+5*(1-u)*(1-u)),j%3==0?Pearl:j%3==1?Rose:Mint,
                    (dust?S(u*4):1)*(1-S(u))*(1-S((q-1)/.55f)));
            }
        }
    }
}
