using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Ascendant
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
        Vector3 Ball(int i,int j){
            float b=(j/12f-.5f)*PI;
            return R((i+.38f*(j%2))*PI/10+.077f*Sin((i%20)*11+j),Cos(b),Sin(b))*(1+.085f*Cos((i%20)*47+j*17));
        }
        public Form(){
            for(int i=0;i<20;i++)for(int j=0;j<12;j++){
                var a=Ball(i,j);var b=Ball(i+1,j);var c=Ball(i,j+1);var d=Ball(i+1,j+1);
                Q(a,b,c,d,5);
                var mid=(a+b+c+d)*.25f;float s=.81f+.054f*Sin(i+j),h=1.07f+.079f*Cos(i*j+2);
                Q((a*s+mid*(1-s))*h,(b*s+mid*(1-s))*h,(c*s+mid*(1-s))*h,(d*s+mid*(1-s))*h,(i+j*j)%4);
            }
        }
    }
}
