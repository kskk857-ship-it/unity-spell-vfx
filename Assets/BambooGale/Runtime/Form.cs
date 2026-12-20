using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace BambooGale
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
                for(int i=0;i<8;i++){
                    float z=i*.125f;
                    Pipe(P(0,0,z),P(0,0,z+.128f),.103f-z*.052f,.09f-z*.052f,i%3==0?2:1);
                    Pipe(P(0,0,z),P(0,0,z+.007f),.123f-z*.05f,.108f-z*.05f,4);
                }
            }else if(part==1){
                Gem(P(0,0,0),P(.036f,0,1),.118f,3,5);
                Gem(P(.074f,0,.21f),P(.035f,0,1),.023f,4,6);
            }else if(part==2){
                for(int i=0;i<10;i++){
                    float u=i/10f,v=u+.1f;
                    Q(P(u-.5f,0,-u*u),P(u-.5f,0,-u*u-.12f*Sin(u*PI)),P(v-.5f,0,-v*v),P(v-.5f,0,-v*v-.12f*Sin(v*PI)),6);
                }
            }else{
                Pipe(P(0,0,0),P(0,0,1),.025f,.008f,2);
                for(int j=0;j<8;j++){
                    float z=.15f+j*.096f;
                    Gem(P(0,0,z),P((j%2==0?1:-1)*.48f,-.24f,z+.41f),.076f,j%3+1,j%3+3);
                }
            }
        }
    }
}
