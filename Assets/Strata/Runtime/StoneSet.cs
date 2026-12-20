using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace Strata
{
    // Intersect bisector planes on a sphere to get a convex cell around each seed.
    // Each piece is centred on its own pivot. Natural rotation puts it back in place.
    internal static class StoneSet
    {
        public const int Count=48;
        public const float Pivot=.738f;
        public static readonly Vector3[] Directions=Seeds();
        public struct Face
        {
            public Vector3 a,b,c;
            public float edge;
            public Face(Vector3 x,Vector3 y,Vector3 z,float e) { a=x;b=y;c=z;edge=e; }
        }
        static Vector3[] Seeds()
        {
            var result=new Vector3[Count];
            for(int i=0;i<Count;i++)
            {
                float y=1-(i+.5f)*2/Count;
                float r=Sqrt(1-y*y), a=i*2.399963f;
                result[i]=(new Vector3(r*Cos(a),y,r*Sin(a))+
                    new Vector3(.107f*Sin(i*5.1f),.122f*Cos(i*8.12f),.085f*Sin(i*7.3f))).normalized;
            }
            return result;
        }
        static void Add(List<Face> list,Vector3 a,Vector3 b,Vector3 c,float e)
        {
            if(Dot(Cross(b-a,c-a),a)<0) list.Add(new Face(a,c,b,e));
            else list.Add(new Face(a,b,c,e));
        }
        static void Strip(List<Face> list,Vector3 a,Vector3 b,Vector3 c,Vector3 d,float e)
        {
            Add(list,a,b,c,e);
            Add(list,c,b,d,e);
        }
        public static List<Face>[] Build()
        {
            var result=new List<Face>[Count+1];
            var heart=result[Count]=new List<Face>(300);
            for(int i=0;i<Count;i++)
            {
                var stone=result[i]=new List<Face>(64);
                var d=Directions[i];
                var x=Cross(up,d).normalized;
                var y=Cross(d,x);
                var corners=new List<Vector3>(8);
                for(int j=0;j<Count;j++)
                {
                    if(i==j || Dot(Directions[j],d)<.38f) continue;
                    for(int k=j+1;k<Count;k++)
                    {
                        if(i==k || Dot(Directions[k],d)<.38f) continue;
                        var p=Cross(Directions[j]-d,Directions[k]-d).normalized;
                        if(Dot(p,d)<0) p=-p;
                        float h=Dot(d,p);
                        if(h<.76f) continue;
                        bool outside=false;
                        for(int l=0;l<Count;l++)
                            if(Dot(p,Directions[l])>h+.00001f) { outside=true; break; }
                        if(!outside) corners.Add(p);
                    }
                }
                corners.Sort((a,b)=>Atan2(Dot(a,y),Dot(a,x)).CompareTo(Atan2(Dot(b,y),Dot(b,x))));
                int n=corners.Count;
                var cap=new Vector3[n];
                var edge=new Vector3[n];
                var rim=new Vector3[n];
                var baseRing=new Vector3[n];
                var foot=new Vector3[n];
                Vector3 origin=d*Pivot;
                for(int j=0;j<n;j++)
                {
                    Vector3 v=corners[j];
                    float irregular=Sin(i*17+j*4.77f);
                    float height=.997f+.038f*irregular;
                    cap[j]=(v*.82f+d*.18f).normalized*height-origin;
                    edge[j]=(v*.938f+d*.062f).normalized*(height-.064f)-origin;
                    rim[j]=(v*.945f+d*.055f).normalized*(height-.126f)-origin;
                    baseRing[j]=(v*.89f+d*.11f).normalized*(.59f+.044f*irregular)-origin;
                    foot[j]=(v*.7f+d*.3f).normalized*.525f-origin;
                }
                for(int j=0;j<n;j++)
                {
                    int k=(j+1)%n;
                    Add(heart,d,corners[j],corners[k],1);
                    Add(stone,d*(1.052f+.034f*Sin(i*5))-origin,cap[j],cap[k],0);
                    Strip(stone,cap[j],cap[k],edge[j],edge[k],.09f);
                    Strip(stone,edge[j],edge[k],rim[j],rim[k],.89f);
                    Strip(stone,rim[j],rim[k],baseRing[j],baseRing[k],.16f);
                    Strip(stone,baseRing[j],baseRing[k],foot[j],foot[k],.56f);
                    Add(stone,d*.46f-origin,foot[j],foot[k],.24f);
                }
            }
            return result;
        }
    }
}
