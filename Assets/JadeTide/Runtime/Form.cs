using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace JadeTide
{
    // UV columns select material bands in the painted atlas.
    internal sealed class Form
    {
        public struct Vertex
        {
            public Vector3 p;
            public float u,v;
            public Vertex(Vector3 p,int tone) {
                this.p=p;
                u=(tone+.5f+.34f*Sin(p.x*6+p.y*3+p.z*9))/8;
                v=.5f+.46f*Sin(p.z*2.74f+p.y*.7f);
            }
        }
        public readonly List<Vertex> vertices=new List<Vertex>();
        static Vector3 P(float x,float y,float z){return new Vector3(x,y,z);}
        static Vector3 R(float a,float r,float z){return P(r*Cos(a),r*Sin(a),z);}
        void T(Vector3 a,Vector3 b,Vector3 c,int k)
        {
            vertices.Add(new Vertex(a,k));
            vertices.Add(new Vertex(b,k));
            vertices.Add(new Vertex(c,k));
        }
        void Q(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int k)
        {
            T(a,b,c,k);T(c,b,d,k);
        }
        void Gem(Vector3 a,Vector3 b,float w,int dark,int light)
        {
            Vector3 v=(b-a).normalized;
            var x=Vector3.Cross(Abs(v.y)<.94f?Vector3.up:Vector3.right,v).normalized;
            var y=Vector3.Cross(v,x);
            for(int i=0;i<5;i++)
            {
                Vector3 m=a+(b-a)*.29f;
                float theta=i*1.25663706f;
                var u=m+w*(x*Cos(theta)+y*Sin(theta));
                var z=m+w*(x*Cos(theta+1.25663706f)+y*Sin(theta+1.25663706f));
                T(a,u,z,i%2==0?light:dark);
                T(b,u,z,i%2==0?dark:light);
            }
        }
        static Vector3 Ellipse(Vector3 c,Vector3 s,float a,float b){
            return c+P(s.x*Cos(a)*Cos(b),s.y*Sin(b),s.z*Sin(a)*Cos(b));
        }
        void Oval(Vector3 c,Vector3 size,int tone,int n=12){
            for(int i=0;i<n;i++)for(int j=0;j<n/2;j++){
                float a=i*2*PI/n,b=(j*2f/n-.5f)*PI,h=2*PI/n;
                Q(Ellipse(c,size,a,b),Ellipse(c,size,a+h,b),Ellipse(c,size,a,b+h),Ellipse(c,size,a+h,b+h),tone+(j*4>=n && tone<7?1:0));
            }
        }
        void Pipe(Vector3 a,Vector3 b,float r,float s,int tone,int n=9){
            var z=(b-a).normalized;
            var x=Vector3.Cross(Abs(z.y)>.94f?Vector3.right:Vector3.up,z).normalized;
            var y=Vector3.Cross(z,x);
            for(int i=0;i<n;i++){
                float v=PI*2*i/n,w=PI*2*(i+1)/n;
                var d=x*Cos(v)+y*Sin(v);var e=x*Cos(w)+y*Sin(w);
                Q(a+d*r,a+e*r,b+d*s,b+e*s,tone+(i<n/3&&tone<7?1:0));
            }
        }
        public Form(int part){
            if(part==0){
                Oval(P(0,.03f,-.05f),P(.52f,.47f,.65f),2,16);
                Oval(P(0,.02f,.51f),P(.34f,.21f,.68f),3);
                Oval(P(0,-.29f,.48f),P(.31f,.105f,.59f),2);
                Oval(P(0,-.17f,.54f),P(.28f,.04f,.55f),0);
                for(int m=-1;m<=1;m+=2){
                    Oval(P(m*.341f,.18f,.332f),P(.153f,.135f,.177f),0);
                    Oval(P(m*.4f,.178f,.378f),P(.105f,.094f,.13f),6);
                    Oval(P(m*.493f,.179f,.417f),P(.023f,.084f,.036f),0);
                    Oval(P(m*.203f,.16f,.975f),P(.08f,.063f,.088f),0);
                    Gem(P(m*.14f,.29f,.46f),P(m*.71f,.48f,-.38f),.122f,4,7);
                    Gem(P(m*.31f,.17f,.22f),P(m*.77f,.23f,-.91f),.15f,2,5);
                    var a=P(m*.24f,.3f,-.21f);var b=P(m*.43f,.85f,-.68f);
                    Pipe(a,b,.097f,.061f,6);Pipe(b,P(m*.57f,1.09f,-1.21f),.068f,0,6);
                    Pipe(b,P(m*.36f,1.21f,-.81f),.044f,0,6);
                    Pipe((a+b)*.5f,P(m*.73f,.91f,-.42f),.054f,0,6);
                    for(int j=0;j<5;j++){
                        float z=.38f+j*.14f;
                        Pipe(P(m*.219f,-.078f,z),P(m*.221f,-.232f,z+.018f),.045f,0,7);
                        Gem(P(m*.32f,-j*.079f,.16f),P(m*(.8f-j*.058f),-.17f-j*.121f,-.73f),.128f,1,4);
                    }
                }
                Gem(P(0,-.33f,.71f),P(0,-.78f,.14f),.143f,3,6);
            }else if(part==1){
                for(int i=0;i<12;i++){
                    float a=i*PI/6,b=a+PI/6;
                    int k=i>=7&&i<=10?5:i%2+1;
                    Q(R(a,.384f,-.61f),R(b,.384f,-.61f),R(a,.358f,.61f),R(b,.358f,.61f),k);
                    T(R(a,.39f,.31f),R(b,.39f,.31f),R((a+b)*.5f,.419f,-.69f),i>=7&&i<=10?6:3);
                }
                Gem(P(0,.29f,.28f),P(0,.756f,-.97f),.081f,4,6);
                for(int m=-1;m<=1;m+=2)Gem(P(m*.19f,.25f,.18f),P(m*.49f,.59f,-1.12f),.064f,1,4);
            }else if(part==2){
                Pipe(P(0,0,0),P(0,.17f,.5f),.159f,.123f,2);
                Pipe(P(0,.17f,.5f),P(0,0,1),.13f,.093f,3);
                for(int i=-1;i<=1;i++){
                    Pipe(P(0,0,.96f),P(i*.21f,-.09f,1.16f),.063f,.039f,4);
                    Pipe(P(i*.21f,-.09f,1.16f),P(i*.26f,-.29f,1.21f),.046f,0,6);
                }
            }else Gem(P(0,0,-.5f),P(0,0,.5f),.24f,3,6);
        }
    }
}
