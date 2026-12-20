using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Dawnlance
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
        public Form()
        {
            Gem(P(0,0,-1.62f),P(0,0,.74f),.057f,4,7);
            Gem(P(0,0,.22f),P(0,0,1.51f),.16f,5,7);
            Gem(P(0,0,-1.82f),P(0,0,-1.22f),.094f,2,6);
            for(int i=0;i<4;i++)
            {
                float a=i*PI*.5f;
                Gem(P(0,0,.37f),R(a,.41f,.207f),.083f,2,6);
                Gem(R(a,.395f,.22f),R(a,.27f,.64f),.037f,4,7);
                Gem(P(0,0,.53f),R(a,.172f,.24f),.066f,3,7);
                for(int k=0;k<4;k++)
                    Gem(R(a,.08f,.24f-.08f*k),R(a,.4f-k*.083f,-.19f-.151f*k),.042f,4,6);
            }
            for(int k=0;k<48;k++)
            {
                float a=k*PI/24,b=(k+1)*PI/24;
                Gem(R(a,.083f,.23f-.031f*k),R(b,.083f,.197f-.031f*k),.016f,3,6);
            }
        }
    }
}
