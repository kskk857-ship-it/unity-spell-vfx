using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Morphia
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
        public Form(){
            for(int i=0;i<46;i++){
                float a=TauAngle(i),b=TauAngle(i+1);
                var x=Petal(a);var y=Petal(b);
                T(P(0,0,0),x*.8f,y*.8f,2+(i/5)%4);
                Q(x*.8f,y*.8f,x*.93f,y*.93f,i%3==0?6:1);
                Q(x*.93f,y*.93f,x,y,5);
                if(i%4==0)Gem(P(0,0,0),x,.013f,1,6);
            }
        }
        static float TauAngle(int i){return 2.58f-i*.103f;}
        static Vector3 Petal(float a){
            float r=(.53f+.48f*Abs(Sin(a*1.38f)))*(.77f+.22f*Sin(a));
            return P(r*(.64f+.59f*Cos(a)),r*Sin(a),.066f*Sin(3*a));
        }
    }
}
