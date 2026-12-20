using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Frostspike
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
            for(int j=0;j<6;j++)
            {
                float a=j*PI/3,b=(j+1)*PI/3;
                var u=R(a,.162f,-.36f+.044f*Sin(j*8));
                var v=R(b,.162f,-.36f+.044f*Sin((j+1)%6*8));
                var x=R(a+.11f,.097f,.061f+.08f*Sin(j*4));
                var y=R(b+.11f,.097f,.061f+.08f*Sin((j+1)%6*4));
                T(u,v,P(0,0,-.52f),3+j%4);
                T(u,v,x,1+j%4); T(x,v,y,2+(j+1)%5);
                T(x,y,P(0,0,.65f),3+j%5);
                Gem(u,R(a+.06f,.009f,.622f),.009f,5,7);
                if(j%2==0) Gem(u,R(a,.22f,-.57f),.046f,2,6);
            }
        }
    }
}
