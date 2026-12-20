using UnityEngine;
using static UnityEngine.Mathf;

namespace BambooGale
{
    internal abstract class Choreography
    {
        public static readonly string[] Layers={"Glyph","Halo","Haze","Wake","Filament","Ring","Core","Fleck","Accent","Crest","Shard"};
        public static readonly int[] Capacity={4,16,144,4,298,8,32,218,219,56,112};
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
        public const int Shots=4;
        public const float Launch=2.31f, Flight=0.35f, Interval=0.176f, Duration=5f;
        static readonly Color Main=new Color(.43f,.99f,.24f), High=new Color(.94f,1,.57f);
        public void Sample(float t){
            if(t<=0||t>=Duration)return;
            var p=goals[0];var c=p+Y*1.88f;
            float a=Life(t,.57f,3.15f,1.38f);
            float k=Min(t,1.92f)+Max(0,t-2.34f);
            Seal(p,k,4.46f,a);
            for(int i=0;i<23;i++){
                float angle=i*2.4f;
                var d=D(angle);
                var root=p+d*(2.64f+R(i)*2.22f);
                float life=Life(t-.72f*R(i),.91f,2.66f-R(i)*.58f,.93f);
                var axis=Unit(Y+d*.17f+X*(.11f*Sin(2*k+i)+.28f*S((t-2.32f)/.83f)));
                float h=(2.28f+4.51f*R(i+77))*life;
                if(d.z<-.47f)h*=.29f;
                Body(root,axis,d,life,h,life);
                for(int j=0;j<4;j++){
                    var b=root+axis*h*(.42f+j*.18f);
                    var f=Unit(D(angle+2.4f*j)+Y*(.39f+.21f*Sin(k*3+j)));
                    Part(Shard,b,f,Up(f),life,life*(.69f+.63f*R(i+j)),life);
                }
                Card(Mist,root+Y*.32f,2.33f,Main,life*.39f);
            }
            for(int i=0;i<204;i+=3-detail){
                float u=(R(i+11)+k*.44f)%1;
                float v=i*2.4f+k*1.36f;
                float q=t-2.66f-(i%4)*.176f;
                var before=p+D(v)*(1.64f+2.01f*R(71+i))+Y*((1-u)*4.67f+.23f);
                var end=c+(c-before)*1.28f;
                float cut=S((q+.26f)/.52f);
                var pos=before+(end-before)*cut;
                var f=Unit(end-before);
                var dir=Unit(D(v+.98f)*(1-cut)+f*(cut*2)+Y*.27f*Sin(k*4+i));
                float life=Life(t-.27f,.66f,2.64f+(i%4)*.176f,.54f);
                Part(Accent,pos,dir,Up(dir),.39f*life,life*(.32f+R(i)*.36f+.53f*cut),life);
                if(q>-.27f && q<.46f){
                    var tail=before+(end-before)*S((q+.11f)/.52f);
                    Line(Filament,tail,pos,.183f,i%3==0?High:Main,life);
                    if(i%5==0)Part(Crest,pos,f,Up(f),.7f,.65f,life*.74f);
                }
            }
            for(int i=0;i<4;i++){
                float q=t-2.66f-.176f*i;
                if(q>0){
                    var d=Unit(X+Y*(i%2==0?.48f:-.48f)+Z*Sin(i));
                    Line(Filament,c-d*5,c+d*5,.44f,High,1-S(q/.37f));
                    if(i%2==0)Pulse(c,d,q,1.37f,i);
                }
            }
            Wave(p,t-3.16f,5.25f);
        }
    }
}
