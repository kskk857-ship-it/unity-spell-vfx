using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Floracut
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Effects/Floracut")]
    public sealed class FloracutEffect : MonoBehaviour
    {
        public const float Duration = Choreography.Duration;
        public const float ImpactTime = Choreography.Impact;
        public const float FirstCutTime = Choreography.FirstCutTime;
        public const float CutInterval = Choreography.CutInterval;
        public const int CutCount = Choreography.CutCount;
        // Zero-based alternating leaf and petal hits. Seeking never emits events.
        public event System.Action<int> Cut;
        public event System.Action Bloom;
        int revision;
        public enum Quality { Low, Medium, High }

        [SerializeField] ParticleSystem[] layers = null;
        [SerializeField] Material[] materials = null;
        public bool playOnEnable = true;
        public bool loop;
        public bool disableOnFinish;
        public bool unscaledTime;
        [Range(.05f,4)] public float speed = 1;
        [Range(0,1)] public float intensity = 1;
        [Tooltip("Local height of the ground seal relative to the hit point.")]
        public float groundOffset = -1.1f;
        public Quality quality = Quality.High;
        public float TimeSeconds { get; private set; }
        public bool IsPlaying { get; private set; }
        Mesh flat, crossed, blade, arc;
        Writer writer;

        // XY billboards use Unity's own camera alignment. For the other layers
        // local Z is the long axis. Crossed cards preserve the edge-on silhouette.
        static Mesh MakeCard(bool cross,bool crop=false)
        {
            int n = cross ? 8 : 4;
            var v = new Vector3[n];
            var uv = new Vector2[n];
            var colors = new Color32[n];
            for (int i=0;i<n;i++)
            {
                float x = (i&1)-.5f, z = ((i>>1)&1)-.5f;
                if(crop && x<0) x=-.06f;
                v[i] = i<4 ? new Vector3(x,0,z) : new Vector3(0,x,z);
                uv[i] = new Vector2(x+.5f,z+.5f);
                colors[i] = new Color32(255,255,255,255);
            }
            var m = new Mesh { name=cross?"Floracut Cross":"Floracut Plane", hideFlags=HideFlags.DontSave };
            m.vertices=v;
            m.uv=uv;
            m.colors32=colors;
            m.triangles=cross ? new[]{0,2,1,1,2,3,4,6,5,5,6,7} : new[]{0,2,1,1,2,3};
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        // Cupped geometry preserves a curved edge as the blade rolls.
        static Mesh MakeBlade()
        {
            const int n=8;
            var v=new Vector3[(n+1)*(n+1)];
            var uv=new Vector2[v.Length];
            var colors=new Color32[v.Length];
            var tris=new int[n*n*6];
            for(int row=0;row<=n;row++)
            for(int col=0;col<=n;col++)
            {
                int k=row*(n+1)+col;
                float x=(float)col/n-.5f,z=(float)row/n-.5f;
                v[k]=new Vector3(x,.53f*x*x+.34f*z*z+.24f*x*z-.041f,z);
                uv[k]=new Vector2(x+.5f,z+.5f);
                colors[k]=new Color32(255,255,255,255);
                if(row==n || col==n) continue;
                int a=(row*n+col)*6;
                tris[a]=k; tris[a+1]=k+n+1; tris[a+2]=k+1;
                tris[a+3]=k+1; tris[a+4]=k+n+1; tris[a+5]=k+n+2;
            }
            var m=new Mesh { name="Floracut Blade", hideFlags=HideFlags.DontSave };
            m.vertices=v;
            m.uv=uv;
            m.colors32=colors;
            m.triangles=tris;
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        sealed class Writer : Choreography
        {
            readonly ParticleSystem.Particle[][] buffers = new ParticleSystem.Particle[Layers.Length][];
            readonly int[] counts = new int[Layers.Length];
            public Writer()
            {
                for(int i=0;i<Layers.Length;i++) buffers[i]=new ParticleSystem.Particle[Capacity[i]];
            }
            protected override void Put(int layer,Vector3 p,Vector3 f,Vector3 u,float w,float h,Color c,float a)
            {
                if(a<=0 || w<=0 || h<=0) return;
                bool billboard = layer==6 || layer==7;
                var part = new ParticleSystem.Particle();
                part.position=p;
                part.startSize3D=billboard?new Vector3(w,h,1):new Vector3(w,w,h);
                if(!billboard) part.rotation3D=Quaternion.LookRotation(f,u).eulerAngles;
                part.startLifetime=part.remainingLifetime=8;
                c.a=Mathf.Clamp01(a*brightness);
                part.startColor=c;
                part.randomSeed=(uint)(counts[layer]+1);
                buffers[layer][counts[layer]++]=part;
            }
            public void Draw(FloracutEffect fx)
            {
                detail=(int)fx.quality;
                floor=fx.groundOffset;
                brightness=fx.intensity;
                Sample(fx.TimeSeconds);
                for(int i=0;i<Layers.Length;i++)
                {
                    fx.layers[i].SetParticles(buffers[i],counts[i]);
                    counts[i]=0;
                }
            }
        }

        bool Prepare()
        {
            if(writer!=null) return true;
            int n=Choreography.Layers.Length;
            if(layers==null || layers.Length!=n || materials==null || materials.Length!=n)
            {
                Debug.LogError("Use the full Floracut prefab with all nine layers.",this);
                return false;
            }
            for(int i=0;i<n;i++)
                if(!layers[i] || !materials[i] || !layers[i].GetComponent<ParticleSystemRenderer>())
                {
                    Debug.LogError("Missing Floracut layer or material: "+Choreography.Layers[i],this);
                    return false;
                }
            flat=MakeCard(false);
            blade=MakeBlade();
            arc=MakeCard(false,true);
            crossed=MakeCard(true);
            var streams=new List<ParticleSystemVertexStream> {
                ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV };
            for(int i=0;i<n;i++)
            {
                var ps=layers[i];
                ps.Stop(false,ParticleSystemStopBehavior.StopEmittingAndClear);
                var main=ps.main;
                main.loop=false;
                main.playOnAwake=false;
                main.duration=Duration;
                main.startLifetime=8;
                main.startSpeed=0;
                main.startSize3D=true;
                bool billboard=i==6 || i==7;
                main.startRotation3D=!billboard;
                main.maxParticles=Choreography.Capacity[i];
                main.gravityModifier=0;
                main.simulationSpace=ParticleSystemSimulationSpace.Local;
                main.scalingMode=ParticleSystemScalingMode.Hierarchy;
                main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;
                main.stopAction=ParticleSystemStopAction.None;
                var emission=ps.emission;
                emission.enabled=false;
                var shape=ps.shape;
                shape.enabled=false;
                var r=ps.GetComponent<ParticleSystemRenderer>();
                r.enabled=true;
                r.sharedMaterial=materials[i];
                r.shadowCastingMode=ShadowCastingMode.Off;
                r.receiveShadows=false;
                r.enableGPUInstancing=false;
                r.applyActiveColorSpace=false;
                r.renderMode=billboard?ParticleSystemRenderMode.Billboard:ParticleSystemRenderMode.Mesh;
                if(!billboard) r.mesh=i==2?arc:i<2?flat:(i==4 || i==5)?blade:crossed;
                r.alignment=billboard?ParticleSystemRenderSpace.View:ParticleSystemRenderSpace.Local;
                r.maxParticleSize=4;
                r.sortMode=i==4 || i==5 ? ParticleSystemSortMode.Distance : ParticleSystemSortMode.None;
                r.SetActiveVertexStreams(streams);
                r.localBounds=new Bounds(Vector3.zero,Vector3.one*48);
                // Freeze the simulation clock. All transforms are sampled at an absolute time.
                ps.Play(false);
                ps.Pause(false);
            }
            writer=new Writer();
            return true;
        }

        void OnEnable()
        {
            if(writer!=null) foreach(var ps in layers)
            {
                ps.Play(false);
                ps.Pause(false);
            }
            if(playOnEnable) Play();
        }
        void OnDisable() { Stop(); }
        void OnDestroy()
        {
            if(flat) Destroy(flat);
            if(arc) Destroy(arc);
            if(blade) Destroy(blade);
            if(crossed) Destroy(crossed);
        }
        public void Play() { Seek(0); Resume(); }
        public void Resume() { IsPlaying=writer!=null && isActiveAndEnabled && TimeSeconds<Duration; }
        public void Pause() { IsPlaying=false; }
        public void Seek(float seconds)
        {
            if(!Application.isPlaying || !isActiveAndEnabled || !Prepare()) return;
            revision++;
            IsPlaying=false;
            TimeSeconds=Mathf.Clamp(seconds,0,Duration);
            writer.Draw(this);
        }
        public void Stop()
        {
            revision++;
            IsPlaying=false;
            TimeSeconds=0;
            if(writer!=null) foreach(var ps in layers) if(ps) ps.Clear(false);
        }
        void Update()
        {
            if(!IsPlaying) return;
            float delta=(unscaledTime?Time.unscaledDeltaTime:Time.deltaTime)*Mathf.Clamp(speed,0,4);
            int current=revision;
            while(delta>0)
            {
                float from=TimeSeconds;
                float to=Mathf.Min(Duration,from+delta);
                TimeSeconds=to;
                for(int i=0;i<CutCount;i++)
                {
                    float hit=Choreography.CutTime(i);
                    if(from<hit && hit<=to)
                    {
                        Cut?.Invoke(i);
                        if(!IsPlaying || current!=revision) return;
                    }
                }
                if(from<ImpactTime && ImpactTime<=to)
                {
                    Bloom?.Invoke();
                    if(!IsPlaying || current!=revision) return;
                }
                if(to<Duration) break;
                if(!loop)
                {
                    Stop();
                    if(disableOnFinish) gameObject.SetActive(false);
                    return;
                }
                delta-=Duration-from;
                TimeSeconds=0;
            }
            writer.Draw(this);
        }
    }
}
