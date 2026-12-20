using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Lycoris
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
        Vector3 Leaf(float u,float j){
            float w=Sin(PI*u)*(.147f+.052f*Sin(20*u))+.018f;
            return P(j*w,.32f*Sin(PI*u)+.087f*Sin(7*u)-.067f*Abs(j)*Sin(u*PI),u);
        }
        public Form(){
            for(int i=0;i<15;i++)for(int j=-1;j<=0;j++){
                float u=i/15f,v=(i+1)/15f;
                Q(Leaf(u,j),Leaf(v,j),Leaf(u,j+1),Leaf(v,j+1),j+3+i/6);
                if(j==0)Q(Leaf(u,1),Leaf(v,1),Leaf(u,1.095f),Leaf(v,1.095f),6);
            }
        }
    }
}
