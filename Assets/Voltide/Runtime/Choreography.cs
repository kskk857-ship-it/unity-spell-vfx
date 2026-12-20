using UnityEngine;
using static UnityEngine.Mathf;

namespace Voltide
{
    internal abstract class Choreography
    {
        public static readonly string[] Layers={"Glyph","Halo","Haze","Wake","Filament","Ring","Core","Fleck"};
        public static readonly int[] Capacity={12,192,288,384,1408,72,216,640};
        const int Focus=0,Halo=1,Mist=2,Wake=3,Filament=4,Ring=5,Core=6,Fleck=7;
        static readonly Vector3 O=Vector3.zero,Y=Vector3.up,Z=Vector3.forward;
        static readonly Color White=Color.white;
        public int detail=2;
        public float brightness=1;
        public Vector3 aim=O;
        public readonly Vector3[] goals=new Vector3[Shots];
        protected Choreography(){for(int j=0;j<Shots;j++) goals[j]=aim;}
        protected abstract void Put(int layer,Vector3 p,Vector3 f,Vector3 u,float w,float h,Color c,float a);
        static float R(int n)
        {
            uint x=unchecked((uint)n*747796405u+2891336453u);
            x=unchecked(((x>>((int)(x>>28)+4))^x)*277803737u);
            return ((x>>22)^x)/4294967296f;
        }
        static float S(float x) { x=Clamp01(x);return x*x*(3-2*x); }
        static float Out(float x) { x=1-Clamp01(x);return 1-x*x*x; }
        static Vector3 Unit(Vector3 v){ return v.sqrMagnitude<.0001f?Z:v.normalized; }
        static Vector3 Up(Vector3 f) {return Abs(f.y)>.97f?Z:Y;}
        static Vector3 Side(Vector3 f,float a)
        {
            Vector3 b=Vector3.Cross(Up(f),f).normalized;
            return b*Cos(a)+Vector3.Cross(f,b)*Sin(a);
        }
        static Vector3 RandomDir(int n)
        {
            float y=2*R(n)-1, r=Sqrt(Max(0,1-y*y)), a=R(n+1)*6.283185f;
            return new Vector3(Cos(a)*r,y,Sin(a)*r);
        }
        void Card(int id,Vector3 p,float size,Color tint,float a)
        {
            if(a>.003f && size>.001f) Put(id,p,Z,Y,size,size,tint,a);
        }
        void Disc(int id,Vector3 p,Vector3 axis,float spin,float size,Color tint,float a)
        {
            if(a>.003f && size>.001f) Put(id,p,Side(axis,spin),axis,size,size,tint,a);
        }
        void Line(int id,Vector3 tail,Vector3 head,float width,Color tint,float a)
        {
            Vector3 d=head-tail;
            if(a<=.003f || width<=.001f || d.sqrMagnitude<.00001f)return;
            var f=d.normalized;
            Put(id,(head+tail)*.5f,f,Up(f),width,d.magnitude,tint,a);
        }
        void Speck(Vector3 p,Vector3 dir,float width,float length,Color tint,float a)
        {
            if(a<=.003f || width<.0001f)return;
            var f=Unit(dir);
            Put(Fleck,p,f,Up(f),width,length,tint,a);
        }

        void Body(Vector3 p,Vector3 f,Vector3 up,float w,float h,float a=1)
        {
            if(w>.002f && h>.002f && a>.002f) Put(Core,p,f,up,w,h,White,a);
        }
        void Pulse(Vector3 p,Vector3 f,float q,float size,int seed)
        {
            if(q<0 || q>.81f)return;
            float k=1-S(q/.39f);
            Card(Halo,p,3.33f*size,Main,k*.81f);
            Card(Halo,p,1.17f*size,High,k);
            Disc(Ring,p,f,seed,2.64f*Out(q/.39f)*size,High,k*.79f);
            for(int i=0;i<67;i+=3-detail)
            {
                int n=2513+seed*973+i*17;
                float t=q-.051f*R(n),life=.28f+.46f*R(n+1);
                if(t<=0 || t>=life)continue;
                Vector3 v=(RandomDir(n+2)*(1.41f+3.73f*R(n+4))-f*.57f+Y*.71f)*size;
                Vector3 pos=p+v*t-Y*(t*t*3.8f);
                float a=1-S(t/life);
                if(i<15)
                {
                    Line(Filament,p,pos,.134f*size,High,1-S(t/.26f));
                    Card(Mist,p+v*.131f*Out(t/.36f),(.41f+t*.81f)*size,Main,Sin(PI*t/life)*.55f);
                }
                Speck(pos,v-Y*7.6f*t,(.023f+.054f*R(n+7))*size,(.068f+.185f*a)*size,i%2==0?Main:High,a);
            }
        }
        const float Tau=6.2831853f;
        static readonly Vector3 X=Vector3.right;
        static Vector3 D(float a){return X*Cos(a)+Z*Sin(a);}
        static float Life(float t,float rise,float end,float tail){return Out(t/rise)*(1-S((t-end)/tail));}
        void Seal(Vector3 p,float t,float radius,float life,float spin=1)
        {
            float r=Out(t/.66f)*radius;
            Disc(Focus,p+Y*.034f,Y,t*.36f*spin,r*2,White,life*.78f);
            Disc(Ring,p+Y*.042f,Y,0,r*2.3f,High,life*.5f);
            Card(Halo,p,r*2,Main,.48f*life);
            for(int j=0;j<12;j++){
                float a=Tau*j/12-t*.71f;
                var b=p+D(a)*r*.96f+Y*.07f;
                Line(Filament,b,b+D(a)*.16f,.083f,High,life);
                if(j%3==0)Card(Halo,b,.65f,Main,life);
            }
        }
        void Scatter(Vector3 p,float t,float radius,float height,float strength,int amount, float swirl)
        {
            for(int i=0;i<amount;i+=3-detail)
            {
                int id=350+i*13;
                float u=(R(id)+t*(.27f+R(id+4)*.46f))%1, a=i*2.4f+swirl*u;
                float r=(.3f+.7f*R(id+1))*radius;
                Vector3 d=D(a),b=p+d*r+Y*(height*u);
                var v=Y*height+D(a+PI*.5f)*(swirl*r);
                float s=Sin(PI*u)*strength;
                Speck(b,v,.023f+R(id+2)*.061f,.045f+.17f*R(id+3),i%3==0?High:Main,s);
                if(i%11==0)Card(Halo,b,.33f,Main,s*.69f);
            }
        }
        void Wave(Vector3 p,float q,float r)
        {
            if(q<=0||q>=1.17f)return;
            float a=1-S(q/1.17f);
            Disc(Ring,p+Y*.096f,Y,0,r*2.4f*Out(q/.79f),High,a);
            Disc(Ring,p+Y*.106f,Y,0,r*2.22f*Out(q/1.1f),Main,a);
            for(int j=0;j<61;j+=3-detail){
                var d=D(2.4f*j);
                var pos=p+Y*(.14f+q*R(j)*.69f)+d*(r*(.46f+.54f*R(j+3))*Out(q/.83f));
                Card(Mist,pos,.31f+q*1.83f,Main,a*.44f);
                Speck(pos,d,.062f,.17f+.7f*a,High,a);
            }
        }
        public const int Shots=4;
        public const float Launch=0.62f, Flight=0.55f, Interval=0.52f, Duration=4f;
        static readonly Color Main=new Color(.073f,.54f,1),High=new Color(.51f,1,1);
        public void Sample(float t){
            if(t<=0||t>=Duration)return;
            var p=goals[0];var c=p+Y*2.01f;
            float a=Life(t,.89f,2.81f,.77f),r=2.08f*Life(t-.26f,1.07f,2.55f,.27f);
            Seal(p,t,3.37f,a);Scatter(p,t,2.68f,3.89f,a,167,2.76f);
            Body(c,Y,D(t),r,r,.22f);
            for(int i=0;i<11;i++){
                var d=Unit(D(t*.72f+i*.57f)+Y*Sin(t+i));
                Disc(Ring,c,d,t,2.43f*r,Main,.71f*a);
            }
            for(int i=0;i<97;i++){
                var d=Unit(RandomDir(i)+D(t+i)*.31f);
                Card(Mist,c+d*r,.63f,Main,.43f*a);
                Speck(c+d*r,Side(d,t),.059f,.15f,High,a);
            }
            for(int j=0;j<4;j++){
                float q=t-1.17f-.52f*j;
                float k=Life(q+.12f,.14f,.26f,.36f);
                if(k<=0)continue;
                for(int b=0;b<9;b++){
                    var d=RandomDir(b*38+7*j);var last=c;
                    for(int i=1;i<=19;i++){
                        var next=c+d*(r*i/19)+RandomDir((int)(t*21)*487+b*137+i)*.209f;
                        Line(Filament,last,next,.164f,White,k);
                        last=next;
                    }
                    Card(Halo,last,1.31f,High,k);
                }
                Card(Halo,c,4.3f,High,k);Disc(Ring,p,Y,0,7*Out(q/.41f),Main,k);
            }
            Pulse(c,Y,t-2.86f,2.63f,3);Wave(p,t-2.86f,4.91f);
        }
    }
}
