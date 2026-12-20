using UnityEngine;
using static UnityEngine.Mathf;

namespace JadeTide
{
    internal abstract class Choreography
    {
        public static readonly string[] Layers={"Glyph","Halo","Haze","Wake","Filament","Ring","Core","Fleck","Accent","Crest","Shard"};
        public static readonly int[] Capacity={4,56,288,176,108,10,4,610,54,8,138};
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
        public const float Launch=2.91f, Flight=0.84f, Interval=0f, Duration=6f;
        static readonly Color Main=new Color(.03f,.81f,.96f),High=new Color(.74f,1,.94f);
        Vector3 Spine(float t){
            float v=(t-2.51f)*3.04f-1.68f;
            float r=(2.51f+.54f*Sin(3*t))*Out((t-.33f)/.77f)*(1-S((t-3f)/.79f));
            float y=(.18f+1.61f*(t-.34f)+.43f*Sin(5*t))*Out((t-.28f)/.64f);
            return goals[0]+D(v)*r+Y*(y*(1-S((t-2.99f)/.81f)));
        }
        public void Sample(float t){
            if(t<=0||t>=Duration)return;
            var p=goals[0];float q=t-3.75f,a=Life(t,.55f,3.85f,1.54f);
            Seal(p,t,4.2f,a);
            Scatter(p,t,3.88f,5.12f,a,224,-3.3f);
            Wave(p,t-.57f,4.27f);
            float head=Life(t-.39f,.69f,3.18f,.22f);
            var h=Spine(t);
            var f=Unit(Spine(t+.014f)-Spine(t-.014f));
            var x=Unit(Vector3.Cross(Up(f),f));var y=Vector3.Cross(f,x);
            Body(h,f,y,head*1.12f,head*1.12f);
            Card(Halo,h,2.46f,Main,.68f*head);
            for(int m=-1;m<=1;m+=2){
                var last=h+f*1.01f*head+x*(m*.26f*head);
                for(int j=1;j<=27;j++){
                    float u=j/27f;
                    var next=h+(f*(1.03f-1.92f*u)+x*(m*(.26f+1.49f*u))+y*(.32f*Sin(u*8+t*4)-.27f)*u)*head;
                    Line(Filament,last+(last-next)*.26f,next+(next-last)*.26f,.156f,High,head);last=next;
                }
            }
            for(int i=0;i<44;i++){
                float b=t-.039f*i;
                float g=Life(b-.41f,.38f,3.17f,.2f)*(1-S((t-3.79f)/.56f));
                if(g<=0)continue;
                var prev=Spine(b);var next=Spine(b-.039f);
                var v=Unit(prev-next);
                var right=Unit(Vector3.Cross(Up(v),v));
                float k=(1-.82f*S((i-13)/32f))*g;
                Part(Accent,(prev+next)*.5f,v,Up(v),k,Max(.14f,(prev-next).magnitude*1.34f),g);
                if(i==7 || i==24)for(int m=-1;m<=1;m+=2){
                    var axis=Unit(right*m-Y*.86f+v*(i==7?.56f:-.67f));
                    Part(Crest,prev,axis,Up(axis),k,k*1.28f);
                }
                if(i%2==0)Card(Mist,next,.92f,Main,.33f*g);
                if(i%5==0)Card(Halo,prev,1.83f,Main,.59f*g);
            }
            if(q>0){
                for(int i=0;i<117;i+=3-detail){
                    var d=D(i*2.4f);var v=d*(1.41f+3.93f*R(i))+Y*(1.29f+5.61f*R(i+3));
                    var b=p+v*q-Y*(4.61f*q*q);
                    if(b.y>p.y)Part(Shard,b,Unit(v),Up(Unit(v)),.19f,.34f,1-S(q/1.48f));
                }
                Flood(p,q,6.62f);Pulse(p+Y*.41f,Y,q,2.13f,42);
            }
        }
    }
}
