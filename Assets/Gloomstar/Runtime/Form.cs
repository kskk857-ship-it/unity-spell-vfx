using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Gloomstar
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
            for(int i=0;i<4;i++)
            {
                float a=i*PI*.5f;
                var tip=R(a+.66f,.68f,0);
                var heel=R(a-.24f,.23f,0);
                var edge=R(a+.1f,.44f,0);
                var root=R(a+.83f,.13f,0);
                var bite=R(a+.49f,.335f,0);
                var spine=R(a+.19f,.336f,.082f);
                T(heel,edge,spine,3);T(spine,edge,tip,5);
                T(spine,bite,tip,1);T(root,bite,spine,2);T(heel,spine,root,0);
                T(heel,root,R(a-.67f,.075f,0),3);
                Gem(edge,tip,.016f,5,7);Gem(bite,tip,.012f,4,6);
                Gem(heel,edge,.017f,3,6);
                Gem(spine,R(a+.52f,.46f,.03f),.014f,4,7);
            }
            for(int i=0;i<24;i++)
            {
                float a=i*PI/12,b=(i+1)*PI/12;
                Q(R(a,.22f,.032f),R(a,.164f,.072f),R(b,.22f,.032f),R(b,.164f,.072f),i%3==0?6:3);
                T(R(a,.165f,.072f),R(b,.165f,.072f),P(0,0,.115f),i%2+1);
            }
            Gem(P(0,0,.12f),P(0,0,.182f),.088f,6,7);
        }
    }
}
