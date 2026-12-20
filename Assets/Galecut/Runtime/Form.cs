using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Galecut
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
        Vector3 Edge(float a,int band)
        {
            float d=Sin(a*PI),x=2*a-1;
            float[] w={0,.08f,.22f,.49f,.71f,.87f,1,1.7f};
            return P(x*1.16f,.05f*d*Sin(w[band]*PI),.42f-.96f*x*x-.48f*d*w[band]);
        }
        public Form()
        {
            int[] bands={7,6,5,3,2,4,0};
            for(int i=0;i<44;i++) for(int j=0;j<7;j++)
            {
                float a=i/44f,b=(i+1)/44f;
                Q(Edge(a,j),Edge(a,j+1),Edge(b,j),Edge(b,j+1),bands[j]);
            }
        }
    }
}
