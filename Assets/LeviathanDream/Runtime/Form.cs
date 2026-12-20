using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace LeviathanDream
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
        static readonly float[] station={-3.67f,-3.08f,-2.47f,-1.87f,-1.09f,-.36f,.4f,1.12f,1.83f,2.55f,3.13f,3.49f,3.67f};
        static readonly float[] beam={.157f,.219f,.39f,.58f,.88f,1.07f,1.13f,1.16f,1.03f,.83f,.61f,.36f,.03f};
        static readonly float[] height={.21f,.34f,.51f,.72f,.93f,1.11f,1.21f,1.13f,.98f,.78f,.56f,.32f,.036f};
        static Vector3 Hull(int j,float a,float r=1){
            float z=station[j];
            return P(beam[j]*Cos(a)*r,height[j]*Sin(a)*r+.074f*Cos(z)-.16f*Sin(z*.58f),z);
        }
        static Vector3 Blade(float u,float v){
            float s=Sin(u*PI);
            return P(v*(.13f*(1-u)+.35f*s)+.24f*u*u,.19f*s*(1-v*v),u);
        }
        public Form(int part){
            if(part==0){
                for(int j=0;j<12;j++)for(int i=0;i<28;i++){
                    float a=PI*i/14,b=PI*(i+1)/14;
                    int tone=(i>=15&&i<=26)?(j>3?5:3):i<14?1:2;
                    if(i>=4 && i<10)tone=2;
                    Q(Hull(j,a),Hull(j,b),Hull(j+1,a),Hull(j+1,b),tone);
                    if(j>=4&&i>=15&&i<28)Pipe(Hull(j,a,1.008f),Hull(j+1,a,1.008f),.014f,.012f,3,4);
                    if(i==15||i==27)Pipe(Hull(j,a,1.012f),Hull(j+1,a,1.012f),.029f,.031f,6,4);
                    if(i<14 && j>0){
                        var point=Hull(j,a+.12f*Sin(i+j),1.024f);
                        float w=(i+j)%4==0?.058f:.026f;
                        Oval(point,P(w,w,w),i%3==0?7:5,4);
                    }
                }
                for(int m=-1;m<=1;m+=2){
                    Oval(P(m*1.068f,-.102f,1.55f),P(.128f,.13f,.201f),0);
                    Oval(P(m*1.154f,-.092f,1.55f),P(.067f,.073f,.107f),6);
                    for(int j=7;j<12;j++){
                        float v=m>0?.065f:PI-.065f;
                        Pipe(Hull(j,v,1.017f),Hull(j+1,v,1.017f),.033f,.017f,0);
                    }
                }
                T(P(0,.97f,-.85f),P(0,1.54f,-1.94f),P(0,.68f,-2.07f),3);
                Gem(P(0,.98f,-.86f),P(0,1.56f,-1.95f),.066f,2,5);
            }else if(part==1){
                for(int i=0;i<18;i++)for(int j=0;j<6;j++){
                    float u=i/18f,v=(i+1)/18f,x=j/3f-1,z=(j+1)/3f-1;
                    Q(Blade(u,x),Blade(v,x),Blade(u,z),Blade(v,z),j==0||j==5?6:2+j%3);
                }
            }else if(part==2){
                Pipe(P(0,0,0),P(0,0,.69f),.185f,.176f,2);
                for(int m=-1;m<=1;m+=2){
                    for(int i=0;i<18;i++){
                        float a=i/18f,b=(i+1)/18f;
                        var x=P(m*1.98f*a,.41f*a*a,.54f+.88f*a*a);
                        var y=P(m*1.98f*b,.41f*b*b,.54f+.88f*b*b);
                        var l=P(x.x,x.y+.12f*Sin(PI*a),1.05f+.34f*Sin(PI*a)+.37f*a);
                        var r=P(y.x,y.y+.12f*Sin(PI*b),1.05f+.34f*Sin(PI*b)+.37f*b);
                        Q(x,y,l,r,2+i/8);
                        Pipe(x,y,.035f,.032f,5,4); Pipe(l,r,.023f,.023f,6,4);
                    }
                }
            }else{
                Gem(P(0,0,-.42f),P(0,0,.51f),.153f,3,6);
                T(P(0,0,-.32f),P(0,.25f,-.63f),P(0,-.25f,-.63f),6);
                T(P(0,0,.09f),P(.24f,0,-.23f),P(-.24f,0,-.23f),4);
            }
        }
    }
}
