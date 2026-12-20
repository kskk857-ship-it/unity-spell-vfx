using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Cinderlotus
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
        static Vector3 Petal(float u,float v){
            float w=Sin(PI*u)*.37f;
            return P(w*v,.38f*u*u-.14f*Sin(PI*u)+.125f*v*v*Sin(PI*u),u);
        }
        public Form(){
            for(int i=0;i<18;i++)for(int j=0;j<6;j++){
                float u=i/18f,v=(i+1)/18f,x=j/3f-1,z=x+.33333f;
                Q(Petal(u,x),Petal(u,z),Petal(v,x),Petal(v,z),j==0||j==5?5+i/13:1+i/6);
                if(j==3)Q(Petal(u,-.046f),Petal(u,.046f),Petal(v,-.046f),Petal(v,.046f),5);
            }
        }
    }
}
