using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Prismata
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
        static Vector3 Edge(int i,float r,float h){
            float v=PI*i/4;
            return P(.65f*Cos(v)*r,Sin(v)*r,h);
        }
        public Form(){
            for(int i=0;i<8;i++){
                var a=Edge(i,1,0);var b=Edge(i+1,1,0);
                T(a,b,P(0,0,.084f),i%3);
                Q(a,b,Edge(i,1.09f,.04f),Edge(i+1,1.09f,.04f),i%2==0?6:4);
                Q(Edge(i,.886f,.034f),Edge(i+1,.886f,.034f),Edge(i,.92f,.034f),Edge(i+1,.92f,.034f),3);
                Gem(a,Edge(i,i%2==0?1.38f:1.16f,0),.091f,4,7);
                Gem(a,b,.046f,5,7);
            }
            Gem(P(0,-.46f,.12f),P(0,.46f,.12f),.15f,2,7);
        }
    }
}
