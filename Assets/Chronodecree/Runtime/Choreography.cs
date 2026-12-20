using UnityEngine;
using static UnityEngine.Mathf;

namespace Chronodecree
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
        public const int Shots=13;
        public const float Launch=3.52f, Flight=0.86f, Interval=0.136f, Duration=8f;
        static readonly Color Main=new Color(.98f,.59f,.14f),High=new Color(1,.87f,.52f),Blue=new Color(.14f,.46f,1);
        static readonly string[] Hours={"XII","I","II","III","IV","V","VI","VII","VIII","IX","X","XI"};
        void Roman(Vector3 p,int n,float a){
            var s=Hours[n];
            for(int i=0;i<s.Length;i++){
                var b=p+X*((i-.5f*(s.Length-1))*.234f);
                if(s[i]=='I'){
                    Line(Filament,b-Y*.29f,b+Y*.29f,.183f,High,a);
                    for(int j=-1;j<=1;j+=2)Line(Filament,b+Y*(.219f*j)-X*.101f,b+Y*(.219f*j)+X*.101f,.094f,Main,a);
                }else for(int j=-1;j<=1;j+=2)
                    Line(Filament,b+Y*.282f+X*(j*.137f),b-Y*.282f-X*(s[i]=='X'?j*.137f:0),.153f,High,a);
            }
        }
        void Chain(Vector3 b,Vector3 end,float a){
            var dir=Unit(end-b);
            for(int i=0;i<11;i++){
                var p=b+(end-b)*(i/11f);
                var x=Side(dir,i%2==0?.49f:1.86f);
                var last=p+dir*.26f;
                for(int j=1;j<=8;j++){
                    var next=p+dir*(.26f*Cos(j*PI*.25f))+x*(.11f*Sin(j*PI*.25f));
                    Line(Filament,last,next,.153f,High,a);last=next;
                }
            }
        }
        public void Sample(float t){
            if(t<=0||t>=Duration)return;
            var p=goals[0];var c=p+Y*1.46f;float q=t-6.012f;
            float k=Min(t,3.27f)+Max(t-4.36f,0);
            float life=Life(t,.87f,6.01f,.25f);
            for(int i=0;i<3;i++){
                float r=(10.23f-i*2.81f)*Out((t-i*.17f)/.91f);
                Disc(Focus,p+Y*(.05f+.031f*i),Y,(i==1?-1:1)*(.33f+i*.46f)*k,r,White,life*(i==0?.82f:.61f));
            }
            for(int i=0;i<3;i++){
                var b=p+D(Tau*i/3-k*.41f)*2.18f;
                Disc(Focus,b+Y*.15f,Y,-k*2.7f,1.68f,White,life*S(t-.27f));
            }
            Disc(Ring,p+Y*.084f,Y,0,11.86f,Blue,life);
            Card(Halo,p,10.71f,Blue,life*.76f);
            for(int i=0;i<12;i++){
                float v=PI*.5f-i*Tau/12;
                var d=D(v);var b=p+d*4.42f;
                float r=Life(t-.94f-i*.069f,.5f,5.07f-i*.069f,.46f);
                var n=b+Y*(1.62f*r);
                Roman(n,i,r);
                Card(Halo,n,1.31f,Blue,r);
                Line(Filament,b,b+Y*(1.18f*r),.066f,Main,r*.68f);
                float cut=t-4.38f-i*.136f;
                if(cut>0&&cut<.47f){
                    float s=1-S(cut/.46f);
                    var x=Unit(d+Y*.41f);
                    Line(Filament,c-x*4.11f,c+x*4.11f,.37f,White,s);
                    Line(Wake,c-x*4.41f,c+x*4.41f,1.04f,Main,s);
                    Card(Halo,c,3.7f,High,s);
                    for(int j=0;j<25;j++){
                        var tip=D(v-j*.018f)*4.17f+p+Y*.28f;
                        Line(Filament,tip,tip+D(v-j*.018f-1.57f)*.21f,.246f,High,s);
                    }
                }
            }
            for(int i=0;i<6;i++){
                float s=Life(t-1.67f-i*.1f,1.03f,4.34f-i*.1f,.32f);
                if(s>0){var b=p+D(i*Tau/6+.27f)*4.23f;Chain(b,b+(c-b)*s,s);}
            }
            float turn=Clamp01((t-4.38f)/1.632f);
            var hand=D(PI*.5f-turn*Tau);
            var pivot=p+Y*1.09f;
            Line(Filament,pivot-hand*.91f,pivot+hand*4.68f,1.03f,Main,life);
            Line(Filament,pivot,pivot+hand*4.68f,.39f,White,life);
            for(int j=-1;j<=1;j+=2)Line(Filament,pivot+hand*4.3f,pivot+hand*3.46f+Vector3.Cross(hand,Y)*(.31f*j),.25f,High,life);
            Card(Halo,pivot,1.68f,High,life);
            Scatter(p,k,4.66f,4.16f,life,269,1.37f);
            for(int i=0;i<163;i+=3-detail){
                var d=D(i*2.4f);
                var b=p+d*(4.21f*R(i))+Y*(.14f+R(i+981)*3.17f*S(k-1.37f));
                if(q<0){
                    if(i<28)Body(b,Unit(d+Y*Sin(k+i)),Vector3.Cross(d,Y),.34f,.33f,life);
                }else{
                    var f=Unit(d+Y*Cos(q*9+i));
                    Body(p+d*(4.43f*R(i)+q*1.81f)+Y*(1.62f+R(i+1)*4.73f)*Out(q/.99f),f,Up(f),.44f,.62f,1-S(q/1.96f));
                }
            }
            if(q>0){
                float a=Life(q,.064f,.58f,1.05f);
                for(int i=0;i<29;i++){
                    var b=p+D(2.4f*i)*(.13f+.68f*R(i));
                    Line(Filament,b,b+Y*(10+R(i)*4),.21f+.33f*R(i+1),i%4==0?White:Main,a);
                }
                Card(Halo,c,7.58f,Main,a);
                Pulse(c,Y,q,2.27f,53);Wave(p,q,6.8f);
            }
        }
    }
}
