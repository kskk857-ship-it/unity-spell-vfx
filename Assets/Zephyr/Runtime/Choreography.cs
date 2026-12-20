using UnityEngine;
using static UnityEngine.Mathf;

namespace Zephyr
{
    // All trajectories and the two flow surfaces are sampled from the same clock.
    internal abstract class Choreography
    {
        public static readonly string[] Layers = {"Sigil","Surge","Cloud","Vortex","Veil","Wake","Halo","Shale","Mote","Feather"};
        public static readonly int[] Capacity = {4,10,128,1,1,96,16,192,480,96};
        const int Sigil=0,Surge=1,Cloud=2,Vortex=3,Veil=4,Wake=5,Halo=6,Shale=7,Mote=8,Feather=9;
        public const int Columns=48, Rows=40, ArcSegments=44;
        public const float Duration=8.4f;
        const float Tau=2*PI;
        static readonly Vector3 Y=Vector3.up, Z=Vector3.forward, O=Vector3.zero;
        static readonly Color White=Color.white, Ice=new Color(.74f,1,1), Mint=new Color(.22f,1,.81f),
            Sky=new Color(.23f,.65f,1), Sun=new Color(1,.81f,.38f);
        public int detail=2;
        public float distance=6.6f, brightness=1;
        protected abstract void Put(int layer,Vector3 p,Vector3 f,Vector3 u,float w,float h,Color c,float a);
        static float R(int n)
        {
            uint x=unchecked((uint)n*747796405u+2891336453u);
            x=unchecked(((x>>((int)(x>>28)+4))^x)*277803737u);
            return ((x>>22)^x)/4294967296f;
        }
        static float S(float x) { x=Clamp01(x); return x*x*(3-2*x); }
        static float Out(float x) { x=1-Clamp01(x);return 1-x*x*x; }
        static Vector3 D(float a) { return new Vector3(Cos(a),0,Sin(a)); }
        public static float Progress(float t)
        {
            const float ramp=.69f, total=6.8f;
            float s=Clamp01((t-1.04f)/total)*total;
            float d=s<ramp?s*s/(2*ramp):s>total-ramp?total-ramp-(total-s)*(total-s)/(2*ramp):s-ramp*.5f;
            return d/(total-ramp);
        }

        float time,growth,fade,opening,height,width;
        Vector3 foot;
        Vector3 Bend(float v)
        {
            float s=v*v;
            return new Vector3(v*(.59f*Sin(5*v-time*2.37f)+.19f*Sin(11*v-time*3.54f)),height*v+opening*1.35f,
                v*.39f*Sin(6*v-time*2.55f)-s*1.12f*Min(1,distance*.24f)*S((time-1.12f)/1.02f));
        }
        float Radius(float v)
        {
            return width*(.20f+.96f*v+1.66f*v*v*v+.09f*Sin(11*v-3.54f*time)*v+.21f*(1-S(v*9)));
        }
        // Reuse sin/cos of the column angles across both surfaces and all rows.
        static readonly Vector3[] Circle=MakeCircle();
        static Vector3[] MakeCircle()
        {
            var ring=new Vector3[Columns];
            for(int i=0;i<Columns;i++) ring[i]=D(Tau*i/Columns);
            return ring;
        }
        static float SumSin(Vector3 a,Vector3 b) { return a.z*b.x+a.x*b.z; }
        static float SumCos(Vector3 a,Vector3 b) { return a.x*b.x-a.z*b.z; }
        // Duplicate the angular seam to make the cylindrical UVs continuous.
        public void Surface(Vector3[] vertices,int shell)
        {
            int index=0;
            for(int j=0;j<=Rows;j++)
            {
                float v=(float)j/Rows;
                Vector3 p=Bend(v);
                float r=Radius(v)*(shell==0?1:1.285f);
                float turn=v*9.4f+time*(shell==0?4.63f:3.83f);
                Vector3 pair=D(-2*turn), triple=D(-3*turn+v*6);
                Vector3 fine=D(-5*turn+time), lift=D(-3*turn+v*8);
                for(int i=0;i<=Columns;i++)
                {
                    Vector3 a=Circle[i%Columns], b=Circle[i*2%Columns];
                    Vector3 c=Circle[i*3%Columns], d=Circle[i*5%Columns];
                    float k=r*(1+.089f*SumSin(b,pair)+.057f*SumSin(c,triple)+.03f*SumCos(d,fine));
                    vertices[index++]=p+a*k+Y*(v*.145f*SumSin(c,lift));
                }
            }
        }
        public static Vector3 Ribbon(float u,float v)
        {
            float t=u-.5f;
            return D(t*3.74f)*(1+.31f*t+.17f*(v-.5f))+Y*(.61f*t+.39f*(v-.5f)+.041f*Sin(8*t));
        }
        void Flat(int id,Vector3 p,float angle,float size,Color c,float a)
        {
            if(a>.002f && size>.001f) Put(id,p,D(angle),Y,size,size,c,a);
        }
        void Puff(int id,Vector3 p,float size,Color c,float a)
        {
            if(a>.002f && size>.001f) Put(id,p,Z,Y,size,size,c,a);
        }
        public void Sample(float t)
        {
            time=t;
            foot=Z*(distance*Progress(t));
            growth=S((t-.37f)/1.48f);
            opening=S((t-6.95f)/1.4f);
            fade=1-S((t-6.91f)/1.33f);
            height=.32f+6.83f*growth+.38f*opening;
            width=(.52f+.48f*growth)*(1+.38f*opening);
            if(t<=0 || t>=Duration) return;
            float birth=Out(t/.84f);
            float energy=S((t-.39f)/.83f)*fade;
            float basePower=birth*(1-S((t-6.81f)/1.11f));
            Flat(Sigil,Y*.026f,.45f*t,6.72f*birth,White,birth*(1-S((t-1.54f)/1.3f)));
            Flat(Surge,Y*.042f,2*t,8.36f*Out(t/1.43f),Ice,birth*(1-S(t/1.53f)));
            Flat(Surge,foot+Y*.051f,3.6f*t,5.56f*birth,Mint,basePower*.76f);
            Flat(Surge,foot+Y*.058f,1.3f*t,3.3f*birth,Ice,basePower*.91f);
            for(int i=0;i<3;i++)
            {
                float k=(.76f*t+i/3f)%1;
                Flat(Surge,foot+Y*(.064f+.12f*k),i+2*t,2+4*k,Ice,Sin(PI*k)*basePower*.3f);
            }
            Puff(Halo,foot+Y*.32f,4.21f,Mint,basePower*.57f);
            Puff(Halo,foot+Y*.18f,1.82f,Ice,basePower*.86f);
            if(energy>.001f)
            {
                Put(Vortex,foot,Z,Y,1,1,White,energy);
                Put(Veil,foot,Z,Y,1,1,White,energy);
                Puff(Halo,foot+Bend(.45f),5.47f,Sky,energy*.22f);
                Puff(Halo,foot+Bend(.82f),7.27f,Mint,energy*.21f);
            }
            int step=detail==0?3:detail==1?2:1;
            // Arc meshes are tapered on the texture and curled in object space.
            for(int i=0;i<68;i++)
            {
                int n=109+i*9;
                if(i>27 && i%step!=0) continue;
                bool ground=i<15;
                float a=(t*(.42f+.33f*R(n))+R(n+1))%1;
                float theta=i*2.4f+t*(3.6f+R(n+2)*2.78f);
                float v=.06f+.86f*a;
                float radius=ground?.56f+(1-a)*(1.54f+R(n+3)) : Radius(v)*(1.04f+.52f*R(n+4))+.18f;
                float thickness=ground?.13f+.48f*a : (.44f+.81f*R(n+5))*(.47f+v);
                float alpha=Sin(a*PI)*(ground?basePower:energy)*(.31f+.68f*R(n+6));
                Vector3 p=ground?foot+Y*(.13f+a*.66f):foot+Bend(v);
                Color col=i%9==0?Sun:i%3==0?Mint:i%4==0?Sky:Ice;
                if(alpha>.002f) Put(Wake,p,D(theta+PI*.5f),Y,radius,thickness,col,alpha);
            }
            for(int i=0;i<112;i+=step)
            {
                int n=320+i*9;
                float age=(R(n)+t*(.53f+.41f*R(n+1)))%1;
                float a=i*2.4f+t*(2.3f+R(n+3)*1.68f);
                bool low=i<64;
                float v=.65f+.36f*age;
                float r=low?(.84f+1.73f*R(n+4))*(1-age*.61f) : Radius(v)*(.69f+.53f*R(n+4));
                Vector3 p=low?Z*(distance*Progress(t-age*(.81f+1.18f*R(n+6))))+Y*(.02f+age*.66f):foot+Bend(v);
                float size=(.82f+.57f*R(n+5)+.54f*age)*(low?1:1.56f);
                Puff(Cloud,p+D(a)*r,size,low?new Color(.57f,.79f,.88f):new Color(.52f,.84f,1),
                    (low?basePower:energy)*Sin(age*PI)*(low?.69f:.38f));
            }
            for(int i=0;i<630;i+=step)
            {
                int n=3700+i*11;
                bool stone=i<146, leaf=i>=146 && i<212;
                float age=(R(n)+t*(.28f+R(n+1)*.47f))%1;
                float v=age*age*(stone?.08f+.59f*R(n+2):1);
                float drift=1-S(age/.69f);
                float a=i*2.4f+t*(3.68f+1.83f*R(n+3))+age*1.07f;
                float radius=Radius(v)*(1.04f+.47f*R(n+4))+(.57f+2.55f*R(n+5))*drift+.21f+age*.46f;
                Vector3 p=foot+Bend(v)+D(a)*radius+Y*(.082f+.21f*age);
                float power=birth*fade*Sin(PI*age);
                if(power<.004f) continue;
                float size=stone?.055f+.169f*R(n+6):leaf?.13f+.15f*R(n+6):.023f+.058f*R(n+6);
                Vector3 f=(D(a+PI*.5f)+Y*(.06f+.53f*age)).normalized;
                if(stone)
                {
                    Put(Shale,p,D(t*8+i),Y,size,size*1.16f,White,power);
                }
                else if(leaf)
                {
                    float roll=t*7+i;
                    Put(Feather,p,f,Y*Cos(roll)+D(a)*Sin(roll),size,size*1.83f,i%4==0?Sun:Mint,power);
                }
                else Put(Mote,p,f,Y,size,size*(1.31f+3.28f*R(n+7)),i%3==0?Sun:Ice,power);
            }
        }
    }
}
