using UnityEngine;
using static UnityEngine.Mathf;

namespace AstralDirge
{
    internal abstract class Choreography
    {
        public static readonly string[] Layers={"Glyph","Halo","Haze","Wake","Filament","Ring","Core","Fleck","Accent","Crest","Shard"};
        public static readonly int[] Capacity={16,320,96,184,536,62,4,360,159,84,268};
        const int Focus=0,Halo=1,Mist=2,Wake=3,Filament=4,Ring=5,Core=6,Fleck=7,Accent=8,Crest=9,Shard=10;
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
        void Part(int id, Vector3 p, Vector3 f, Vector3 up, float w,float h,float a=1){
            if(w>.001f && h>.001f && a>.002f)
                Put(id,p,f,up,w,h,White,a);
        }
        void Flood(Vector3 p,float q,float r){
            if(q<=0||q>2.15f)return;
            Wave(p,q,r);
            for(int j=0;j<152;j+=3-detail){
                float m=q-.23f*R(j+19);if(m<0)continue;
                float a=1-S(m/1.88f);
                var d=D(j*2.4f);
                float y=(2.04f+3.12f*R(j+11))*m-3.69f*m*m;
                var b=p+d*(r*(.41f+.59f*R(j+92))*Out(m/1.42f))+Y*Max(.09f,y);
                Card(Mist,b,1.29f+.98f*m,Main,a*.39f);
                if(y>0){
                    Line(Wake,b-d*.66f-Y*.74f,b+d*.42f,.82f,High,a*.53f);
                    Speck(b,d+Y*(2-4*m),.13f,.37f,White,a);
                }
            }
        }
        public const int Shots=1;
        public const float Launch=5.74f, Flight=1.39f, Interval=0f, Duration=9f;
        static readonly Color Main=new Color(.18f,.49f,1),High=new Color(1,.77f,.39f);
        public void Sample(float t){
            if(t<=0||t>=Duration)return;
            var p=goals[0];float q=t-7.13f;
            float a=Life(t,1.43f,5.12f,.44f);
            if(t<5.58f){
                for(int i=0;i<311;i+=3-detail){
                    var pos=p+X*(R(i)*24-12)+Y*(R(i+381)*11)+Z*(R(i+970)*8);
                    float bright=.61f+.39f*Sin(i+t*4);
                    Speck(pos,Y,.063f,.071f+R(i)*.176f,i%4==0?High:White,a*bright);
                    if(i%11==0)Card(Halo,pos,.58f,Main,a*bright);
                }
                Seal(p,t,5.46f,a*.58f);
                for(int i=0;i<12;i++){
                    float angle=i*Tau/12+t*.26f;
                    var axis=D(angle);
                    var hub=p+axis*6.94f+Y*(6.8f+1.11f*Sin(angle*3+t));
                    float g=Out((t-.71f-.132f*i)/.89f)*a;
                    var f=Unit(-axis-Y*.92f);
                    Disc(Focus,hub,f,-.71f*t+i,3.53f*g,White,g);
                    Disc(Ring,hub,f,t,4.09f*g,i%2==0?Main:High,g);
                    Card(Halo,hub,3.68f,Main,g);
                    if(i>0)Line(Filament,hub,p+D(angle-Tau/12)*6.94f+Y*(6.8f+1.11f*Sin((angle-Tau/12)*3+t)),.079f,Main,g);
                    var b=p+Z*4.37f+X*((i%4-1.5f)*5.54f)+Y*(3.39f+i/4*2.84f);
                    Vector3 prev=b;
                    for(int j=0;j<6;j++){
                        float glow=Out((t-.066f*i-.109f*j)/.39f)*a;
                        var pt=b+X*(j*.74f-1.85f)+Y*(R(212*i+j)*2.25f-1.13f);
                        if(j>0)Line(Filament,prev,pt,.069f,White,.76f*glow);
                        Card(Halo,pt,.91f,Main,glow);
                        Part(Crest,pt,Z,Y,.25f,.24f,glow);
                        prev=pt;
                    }
                }
                for(int i=0;i<324;i+=3-detail){
                    float age=t-2.29f-2.51f*R(i+411);
                    float u=age/(.42f+.51f*R(i));
                    if(u<=0||u>=1.22f)continue;
                    var b=p+D(i*2.4f)*R(i+44)*5.31f;
                    var start=b+Y*10.58f+X*(2.46f+R(i+1)*5.72f)+Z*(5*R(i+13)-2.5f);
                    var head=start+(b-start)*Min(1,u);
                    var f=Unit(b-start);
                    float g=Life(u,.23f,1,.22f)*a;
                    var tint=i%4==0?High:Main;
                    Part(Accent,head,f,Up(f),.26f*g,.47f*g);
                    Line(Filament,head-f*(2.28f+R(i)*2.31f),head,.18f,tint,g);
                    Line(Wake,head-f*2.86f,head,.49f,tint,g);
                    Card(Halo,head,1.14f,tint,g);
                    if(u>=1)Disc(Ring,b+Y*.081f,Y,t,2.4f*(u-1)*4,High,g);
                }
            }
            if(t<5.89f)return;
            float v=Clamp01((t-5.89f)/1.24f);
            var sun=p+Y*(10.03f-9.43f*v*v);
            float s=Life(t-5.89f,.69f,1.23f,.19f);
            Body(sun,Y,D(t),s*2.09f,s*2.09f);
            Card(Halo,sun,10.3f,Main,s);Card(Halo,sun,7.92f,High,s);
            for(int i=0;i<157;i++){
                var d=RandomDir(i*5);
                var tip=sun+d*(2.09f+.31f*Sin(i+9*t))*s;
                Line(Filament,tip,tip+d*s*(.62f+R(i)*1.51f),.146f,i%2==0?High:Main,s);
                Line(Wake,tip,tip+Y*(v*v*4.32f),.46f,High,s*.59f);
            }
            if(q>0){
                var c=p+Y*1.24f;
                Wave(p,q,10.4f);Pulse(c,Y,q,3.83f,42);
                Card(Halo,c,21.67f,White,1-S(q/.54f));
                for(int i=0;i<253;i+=3-detail){
                    float r=Out(q/(1.04f+.88f*R(i)));
                    var d=RandomDir(111+i);d.y=Abs(d.y);
                    var pos=c+d*(r*(6.52f+R(i+1)*6.73f));
                    float g=1-S(q/1.78f);
                    Line(Filament,pos-d*(1-r)*8.34f,pos,.198f,i%3==0?High:Main,g);
                    Part(Shard,pos,d,Up(d),.16f*g,.42f*g);
                    if(i%4==0)Card(Halo,pos,1.13f,Main,g);
                }
                for(int j=0;j<5;j++)Disc(Ring,c,Unit(Y+D(j)*.21f),t,25*Out(q/(.85f+j*.21f)),j%2==0?High:Main,1-S(q/1.67f));
            }
        }
    }
}
