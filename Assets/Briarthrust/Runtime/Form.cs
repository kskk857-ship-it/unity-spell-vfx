using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Briarthrust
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
        Vector3 Stem(float v,float angle)
        {
            float r=.118f*(1-v*v*v)+.002f;
            return P(.149f*Sin(v*8)*v,.157f*Sin(v*6)*v,v)+R(angle+v*5,r,0);
        }
        public Form()
        {
            int[] band={1,2,3,4,2,1,3,5};
            for(int i=0;i<22;i++)
            {
                float v=i/22f,t=(i+1)/22f;
                for(int j=0;j<8;j++)
                {
                    float a=j*PI/4,b=(j+1)*PI/4;
                    Q(Stem(v,a),Stem(v,b),Stem(t,a),Stem(t,b),band[j]);
                }
                float h=i*2.4f;
                if(i%2==1 && i<20)
                {
                    var p=Stem(v,h);
                    var q=p+R(h+v*5,.199f,.14f);
                    Gem(p-R(h+v*5,.07f,.064f),q,.059f,2,5);
                    Gem(q-(q-p)*.32f,q,.019f,5,7);
                }
                if(i%4==0 && i<17)
                {
                    var p=Stem(v,h);
                    float a=h+v*5;
                    var tip=p+R(a,.41f,.177f);
                    var vein=(p+tip)*.5f+Vector3.forward*.044f;
                    T(p,vein,p+R(a-.58f,.214f,.064f),3);
                    T(p,vein,p+R(a+.58f,.214f,.064f),5);
                    T(tip,vein,p+R(a-.58f,.214f,.064f),5);
                    T(tip,vein,p+R(a+.58f,.214f,.064f),4);
                    Gem(p,tip,.018f,5,6);
                }
            }
            Gem(Stem(.88f,0),P(.21f,-.033f,1.074f),.053f,4,7);
        }
    }
}
