using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace DharmaLotus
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
        static Vector3 Bloom(float u,float v){
            float m=Sin(PI*u);
            return P(.278f*v*m,.38f*u*u-.117f*m+.123f*v*v*m,u);
        }
        void Finger(float x,float start,float len,float s,float spread){
            Vector3 prev=P(x,.016f,start);
            for(int j=0;j<5;j++){
                float u=(j+1)*.2f;
                var b=P(x+spread*u,.027f*Sin(u*PI)-.18f*u*u,start+len*u);
                float r=s*(1-.25f*u);
                Pipe(prev,b,s*(1-.25f*(u-.2f)),r,j<3?3:4,12);
                if(j==1 || j==3 || j==4)Oval(b,P(r,r*.98f,r*.85f),j<4?3:4);
                prev=b;
            }
            Oval(prev+P(0,s*.69f,-.039f),P(s*.51f,s*.11f,s*.76f),5);
        }
        public Form(int part){
            if(part==0){
                Oval(P(0,0,0),P(.95f,.327f,1.14f),3,22);
                Oval(P(-.04f,0,.48f),P(1.02f,.3f,.54f),3,18);
                Pipe(P(0,0,-1.87f),P(0,0,-.36f),.58f,.71f,3,18);
                for(int j=0;j<5;j++)Pipe(P(0,0,-1.81f+.13f*j),P(0,0,-1.69f+.13f*j),.729f,.729f,j%2==0?5:2,20);
                Oval(P(0,0,-1.81f),P(.64f,.65f,.18f),4);
                Finger(-.72f,.54f,1.78f,.222f,-.26f);
                Finger(-.24f,.61f,1.99f,.23f,-.089f);
                Finger(.23f,.59f,1.82f,.216f,.113f);
                Finger(.67f,.51f,1.42f,.182f,.307f);
                var b=P(-1.33f,-.047f,.005f);var tip=P(-1.69f,-.116f,.63f);
                Pipe(P(-.39f,0,-.59f),b,.36f,.236f,3);Oval(b,P(.24f,.23f,.25f),3);
                Pipe(b,tip,.237f,.179f,3);Oval(tip,P(.18f,.18f,.19f),4);
                for(int i=0;i<12;i++){
                    float v=i*PI/6;
                    Gem(P(0,.345f,0),P(Cos(v)*.56f,.29f,Sin(v)*.56f),.076f,5,7);
                }
            }else if(part==1){
                for(int i=0;i<12;i++)for(int j=0;j<4;j++){
                    float u=i/12f,v=(i+1)/12f,x=j*.5f-1;
                    Q(Bloom(u,x),Bloom(u,x+.5f),Bloom(v,x),Bloom(v,x+.5f),j==0||j==3?4+i/8:1+i/4);
                }
            }else if(part==2)Oval(P(0,0,0),P(.51f,.51f,.51f),4,8);
            else Gem(P(0,0,-.5f),P(0,0,.5f),.31f,3,6);
        }
    }
}
