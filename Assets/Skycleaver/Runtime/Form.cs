using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Skycleaver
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
                Pipe(P(0,0,-.76f),P(0,0,0),.063f,.071f,0);
                for(int i=0;i<10;i++)Pipe(P(0,0,-.74f+.072f*i),P(0,0,-.71f+.072f*i),.069f,.069f,i%3==0?5:2);
                Oval(P(0,0,-.77f),P(.107f,.105f,.16f),4);
                for(int j=-1;j<=1;j+=2){
                    Gem(P(0,0,-.07f),P(j*.52f,0,.18f),.098f,3,6);
                    Gem(P(j*.35f,0,.04f),P(j*.21f,0,.21f),.049f,4,6);
                    for(int i=-1;i<=1;i+=2){
                        var a=P(0,i*.049f,0);var b=P(j*.108f,0,0);
                        var c=P(0,i*.029f,2.38f);var d=P(j*.085f,0,2.38f);
                        Q(a,b,c,d,j==1?4:7);T(c,d,P(0,0,2.83f),6);
                    }
                    Gem(P(j*.108f,0,0),P(j*.086f,0,2.41f),.019f,6,7);
                }
                Oval(P(0,0,0),P(.134f,.11f,.211f),5);
            }else if(part==1){
                Q(P(-1,-.45f,0),P(1,-.45f,0),P(-1,.45f,0),P(1,.45f,0),1);
                for(int j=0;j<vertices.Count;j++){
                    var v=vertices[j];v.u=v.p.x*.5f+.5f;v.v=v.p.y/.9f+.5f;vertices[j]=v;
                }
            }else if(part==2){
                Pipe(P(0,0,0),P(0,0,2.91f),.144f,.116f,0,12);
                Pipe(P(0,0,2.84f),P(0,0,3.01f),.126f,.087f,4);
                for(int j=0;j<3;j++)Pipe(P(0,0,.21f*j),P(0,0,.21f*j+.058f),.149f,.149f,5);
            }else{
                Gem(P(.27f,0,-.51f),P(-.13f,.07f,.69f),.387f,1,5);
            }
        }
    }
}
