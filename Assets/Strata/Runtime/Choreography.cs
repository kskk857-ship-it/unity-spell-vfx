using UnityEngine;
using static UnityEngine.Mathf;

namespace Strata
{
    // All positions are local to the casting origin. No camera or physics dependency.
    internal abstract class Choreography
    {
        public static readonly string[] Layers = { "Basalt","Heart","Glyph","Rift","Wave","Trail","Dust","Halo","Spark" };
        public static readonly int[] Capacity = { 384,2,6,8,24,320,180,160,1024 };
        const int Basalt=0,Heart=1,Glyph=2,Rift=3,Wave=4,Trail=5,Dust=6,Halo=7,Spark=8;
        static readonly Vector3 Y=Vector3.up,O=Vector3.zero,Z=Vector3.forward;
        static readonly Color Gold=new Color(1,.61f,.19f), Amber=new Color(1,.32f,.035f),
            Pearl=new Color(1,.92f,.64f), White=Color.white;
        const float Tau=2*PI, Size=1.27f;
        public const float Duration=5.4f, Launch=2.62f, Impact=3.31f;
        public Vector3 goal=new Vector3(0,1.2f,7.5f);
        public float brightness=1;
        public int detail=2;
        protected abstract void Put(int layer,Vector3 p,Vector3 f,Vector3 u,float w,float h,Color c,float a,int mesh=0);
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
        static Vector3 Rot(Vector3 p,float a,float b)
        {
            float h=p.y*Cos(b)-p.z*Sin(b), z=p.y*Sin(b)+p.z*Cos(b);
            return new Vector3(p.x*Cos(a)+z*Sin(a),h,z*Cos(a)-p.x*Sin(a));
        }
        void Ring(int id,Vector3 p,float s,float spin,Color c,float a)
        {
            if(a>.002f && s>.001f) Put(id,p,D(spin),Y,s,s,c,a);
        }
        void Card(int id,Vector3 p,float s,Color c,float a)
        {
            if(a>.002f && s>.001f) Put(id,p,Z,Y,s,s,c,a);
        }
        void Line(Vector3 tip,Vector3 tail,float w,Color c,float a)
        {
            Vector3 v=tip-tail;
            if(v.sqrMagnitude>.00001f && a>.003f)
                Put(Trail,(tip+tail)*.5f,v.normalized,Face(v.normalized),w,v.magnitude,c,a);
        }
        static float Flight(float t) { return Clamp01((t-Launch)/(Impact-Launch)); }
        Vector3 Direction()
        {
            Vector3 d=goal-Y*1.9f;
            return d.sqrMagnitude>.00001f?d.normalized:Z;
        }
        public Vector3 Centre(float t)
        {
            float v=Flight(t);
            float start=.37f+1.53f*Out((t-.59f)/1.55f)+.052f*Sin(7*t);
            Vector3 origin=Y*start-Direction()*(.39f*S((t-2.23f)/.39f));
            float k=.28f*v+.72f*v*v;
            return origin*(1-k)+goal*k+Y*(2.38f*k*(1-k));
        }
        // Analytic free fall, two lossy rebounds, then a short sliding stop.
        static Vector3 Toss(Vector3 start,Vector3 v,float t,float rest,out float spin)
        {
            float h=Max(0,start.y-rest), speed=v.y;
            float impact=Sqrt(speed*speed+44*h);
            float landing=(speed+impact)/22;
            float slide=Min(t,landing), q=t-landing;
            float y=h+speed*t-11*t*t;
            spin=slide;
            if(q>0)
            {
                float b=impact*.29f;
                y=b*q-11*q*q;
                slide+=.38f*q/(1+q*1.77f);
                spin+=q/(1+q*3);
                if(q>b/11)
                {
                    q-=b/11;
                    y=b*.27f*q-11*q*q;
                }
            }
            return start-Y*start.y+(v-Y*v.y)*slide+Y*(rest+Max(0,y));
        }

        void Boulder(float t,Vector3 centre,float yaw,float pitch)
        {
            float q=t-Impact, locked=S((t-1.72f)/.41f);
            float energy=.12f+.73f*locked+.15f*Sin(16*t)*locked;
            float core=Out((t-.82f)/1.13f)*(1-S(q/.12f));
            if(core>.001f) Put(Heart,centre,Rot(Z,yaw,pitch),Rot(Y,yaw,pitch),core*.94f,core*.94f,White,1);
            for(int i=0;i<StoneSet.Count;i++)
            {
                int n=i*23+411;
                float birth=R(n)*.27f;
                float roll=S((t-birth)/.88f);
                float lift=S((t-.58f-R(n+1)*.74f)/.78f);
                float rockSize=Size*Out((t-birth)/.39f)*(.62f+.38f*lift);
                if(rockSize<.001f) continue;
                float theta=i*2.39996f+.15f*R(n+2)+roll*.36f+lift*.87f;
                float radius=(2.53f+1.64f*R(n+3))*(1-.39f*roll);
                Vector3 foot=D(theta)*radius;
                Vector3 normal=Rot(StoneSet.Directions[i],yaw,pitch);
                float sep=1+.075f*(1-locked)+.024f*Sin(t*9)*(1-Flight(t));
                Vector3 seat=centre+normal*(Size*StoneSet.Pivot*sep);
                float hop=Abs(Sin(PI*roll*3))*.12f;
                Vector3 p=(foot+Y*(.25f*rockSize+hop))*(1-lift)+seat*lift+Y*(.57f*Sin(PI*lift));
                float a=yaw+(i%6+roll*3+lift*2)*(1-lift),b=pitch+(i%7*.21f+roll*4.7f+lift)*(1-lift);
                if(q<0)
                {
                    if(lift<.99f && t>birth)
                    {
                        Card(Dust,foot+Y*.18f,1.31f,White,.4f*Sin(PI*roll)+.35f*Sin(PI*lift));
                        if(lift>0) Line(p,foot,.21f,Gold,.66f*Sin(PI*lift));
                    }
                }
                else
                {
                    Vector3 v=normal*(2.48f+R(n+6)*3.96f)+Y*(1.74f+R(n+7)*3.71f)+Direction()*1.45f;
                    p=Toss(seat,v,q,.242f,out float spin);
                    a+=spin*(R(n+8)-.5f)*21;
                    b+=spin*(R(n+9)-.5f)*24;
                    rockSize*=1-.43f*S(q/.43f);
                    rockSize*=1-S((q-1.19f-R(n+10)*.32f)/.54f);
                    if(q<.58f) Line(p,seat,.27f,Gold,1-S(q/.57f));
                }
                if(rockSize>.001f) Put(Basalt,p,Rot(Z,a,b),Rot(Y,a,b),rockSize,rockSize,White,
                    q<0?energy:.035f+.96f*(1-S(q/.69f)),i);
            }
        }

        public void Sample(float t)
        {
            if(t<=0 || t>=Duration) return;
            float q=t-Impact, v=Flight(t), pre=1-S((t-Launch)/.74f);
            Vector3 ball=Centre(t);
            float spin=Min(t,Impact)*1.29f+v*2.47f;
            float tilt=Min(t,Impact)*.67f-v*5.12f;
            float create=Out(t/.64f), ready=S((t-1.43f)/.72f);
            Ring(Rift,Y*.018f,8*create,.23f,White,create*pre*.84f);
            Ring(Glyph,Y*.03f,6.22f*Out((t-.21f)/.91f),.38f*t,White,create*pre*.79f);
            Ring(Wave,Y*.044f,10*Out(t/.87f),0,Gold,1-S(t/.89f));
            Ring(Wave,Y*.05f,7.4f*(1-S((t-.91f)/1.12f)),0,Pearl,create*.71f);
            Boulder(t,ball,spin,tilt);
            if(t<Impact)
            {
                float boost=S((t-2.23f)/.39f);
                Card(Halo,ball,4.32f,Amber,.34f*ready);
                Card(Halo,ball-Y*.71f,3.33f,Gold,.37f*boost);
                for(int j=0;j<3;j++)
                {
                    float angle=j*Tau/3+spin;
                    Vector3 up=(D(angle)+Y*.62f).normalized;
                    float width=3.65f+.11f*Sin(t*8+j);
                    Put(Wave,ball,D(angle+PI*.5f),up,width,width,j==0?Gold:Amber,ready*(1-S(v*5))*.51f);
                }
                for(int j=0;j<22;j++)
                {
                    Vector3 r=D(j*2.4f);
                    Vector3 pt=r*(1.21f+R(j)*.25f);
                    Line(pt+Y*(.32f+R(j+92)*1.76f),pt,.12f,Gold,.59f*ready*(1-S(v*6)));
                }
                if(v>0)
                {
                    for(int i=0;i<34;i++)
                    {
                        Vector3 d=Rot(D(i*2.4f),spin,i*.53f)*(.62f+R(i)*.59f);
                        Line(ball+d,Centre(Max(Launch,t-.14f-.28f*R(i+78)))+d,.29f, i%3==0?Pearl:Gold,.91f);
                    }
                    Vector3 dir=Direction();
                    float size=3.7f+3.33f*Out(v);
                    Put(Wave,Centre(Launch),Vector3.Cross(Face(dir),dir).normalized,dir,size,size,Gold,1-S(v));
                    for(int i=0;i<18;i++)
                    {
                        float age=(t*2+i/18f)%1;
                        Card(Dust,Centre(Max(Launch,t-age*.38f))+D(i*2.4f)*.85f,1.67f,White,Sin(PI*age)*.51f);
                    }
                }
            }
            Vector3 ground=goal-Y*goal.y;
            if(q>=0)
            {
                float shock=Out(q/.74f), flash=1-Out(q/.62f);
                Card(Halo,goal,10.6f,Gold,flash);
                Card(Halo,goal,4.51f,Pearl,1-S(q/.58f));
                Ring(Rift,ground+Y*.024f,10.35f*Out(q/.39f),1.2f,White,1-S((q-.91f)/1.15f));
                Ring(Wave,ground+Y*.048f,12.81f*shock,0,Gold,1-S(q/.92f));
                Ring(Wave,goal,9.25f*shock,0,Pearl,1-S(q/.57f));
                for(int i=0;i<52;i++)
                {
                    Vector3 r=D(i*2.4f);
                    float u=R(i+32);
                    Vector3 p=ground+r*((1.87f+u*2.57f)*Out(q/.92f))+Y*(.25f+q*(.42f+R(i+99)));
                    Card(Dust,p,(1.47f+u*1.62f)*shock,White,(1-S((q-.15f)/1.53f))*.64f);
                    Vector3 axis=(r+Y*(R(i+311)*2.5f-.46f)).normalized;
                    Line(goal+axis*(2.8f+u*3.58f)*shock,goal,.218f+u*.38f,i%2==0?Gold:Pearl,1-S(q/.58f));
                }
            }

            int step=detail==0?3:detail==1?2:1;
            for(int i=0;i<900;i+=step)
            {
                int n=6500+i*11;
                bool rock=i<190,after=q>=0;
                float size=(rock?.13f+.39f*R(n+4):.037f+.097f*R(n+4));
                Vector3 p,axis;
                float strength;
                if(after)
                {
                    float age=q-R(n)*.134f,life=.75f+R(n+1)*1.26f;
                    if(age<0 || age>=life) continue;
                    Vector3 velocity=D(i*2.4f)*(1+7*R(n+2))+Y*(9.11f*R(n+3)-1.5f);
                    p=Toss(goal,velocity,age,size*.19f,out float travel);
                    axis=velocity-Y*22*age;
                    strength=1-S((age/life-.52f)/.48f);
                    if(!rock && axis.y<0 && p.y<.1f) continue;
                }
                else
                {
                    float u=(t*(.42f+.28f*R(n))+R(n+1))%1;
                    Vector3 r=D(i*2.4f+u*2.23f);
                    p=(r*(1.21f+(1-u)*2.86f)+Y*(.08f+u*u*(1.47f+R(n+2)*2.14f)));
                    strength=Sin(u*PI)*create*(1-S((t-2.44f)/.69f));
                    axis=Y-r;
                    size*=rock?.64f:.83f;
                }
                if(strength<.003f) continue;
                if(rock)
                {
                    float a=t*5+i, b=t*3+i*.25f;
                    Put(Basalt,p,Rot(Z,a,b),Rot(Y,a,b),size*strength,size*strength,White,.074f,i%StoneSet.Count);
                }
                else
                {
                    Vector3 f=axis.normalized;
                    Put(Spark,p,f,Face(f),size,size*(after?1+5*(1-S(q/.61f)):1.69f),i%3==0?Pearl:Gold,strength);
                }
            }
        }
    }
}
