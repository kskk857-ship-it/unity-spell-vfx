using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Strata
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Effects/Strata")]
    public sealed class StrataEffect : MonoBehaviour
    {
        public const float Duration = Choreography.Duration;
        public const float LaunchTime = Choreography.Launch;
        public const float ImpactTime = Choreography.Impact;
        public enum Quality { Low, Medium, High }

        [SerializeField] ParticleSystem[] layers = null;
        [SerializeField] Material[] materials = null;
        public bool playOnEnable = true;
        public bool loop;
        public bool disableOnFinish;
        public bool unscaledTime;
        [Range(.05f,4)] public float speed = 1;
        [Range(0,1)] public float intensity = 1;
        [Tooltip("指定胸口等命中点。爆裂后不再跟随。")]
        public Transform target;
        [Tooltip("没有目标时使用的局部坐标。")]
        public Vector3 fallbackPoint = new Vector3(0,1.2f,7.5f);
        public event System.Action<Vector3> Impact;
        public Quality quality = Quality.High;
        public float TimeSeconds { get; private set; }
        public bool IsPlaying { get; private set; }
        Mesh flat, crossed, heart;
        Mesh[] rocks;
        ParticleSystemRenderer[] renderers;
        int revision;
        Writer writer;

        // XY billboards use Unity's own camera alignment. For the other layers
        // local Z is the long axis. Crossed cards preserve the edge-on silhouette.
        static Mesh MakeCard(bool cross)
        {
            int n = cross ? 8 : 4;
            var v = new Vector3[n];
            var uv = new Vector2[n];
            var colors = new Color32[n];
            for (int i=0;i<n;i++)
            {
                float x = (i&1)-.5f, z = ((i>>1)&1)-.5f;
                v[i] = i<4 ? new Vector3(x,0,z) : new Vector3(0,x,z);
                uv[i] = new Vector2(x+.5f,z+.5f);
                colors[i] = new Color32(255,255,255,255);
            }
            var m = new Mesh { name=cross?"Strata Cross":"Strata Plane", hideFlags=HideFlags.DontSave };
            m.vertices=v;
            m.uv=uv;
            m.colors32=colors;
            m.triangles=cross ? new[]{0,2,1,1,2,3,4,6,5,5,6,7} : new[]{0,2,1,1,2,3};
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        static Mesh MakeStone(List<StoneSet.Face> faces, int id)
        {
            int count=faces.Count*3;
            var vertices=new Vector3[count];
            var uv=new Vector2[count];
            var triangles=new int[count];
            int index=0;
            foreach(var face in faces)
            {
                Vector3 n=Vector3.Cross(face.b-face.a,face.c-face.a).normalized;
                // Store the per-face mineral band in the UV tile number. Particle
                // COLOR remains free for the Shuriken energy envelope.
                float tile=4*Mathf.RoundToInt(100*face.edge);
                for(int k=0;k<3;k++,index++)
                {
                    var v=k==0?face.a:k==1?face.b:face.c;
                    Vector2 plane=Mathf.Abs(n.x)>.65f ? new Vector2(v.z,v.y) :
                        Mathf.Abs(n.y)>.65f ? new Vector2(v.x,v.z) : new Vector2(v.x,v.y);
                    vertices[index]=v;
                    triangles[index]=index;
                    uv[index]=plane*.86f+new Vector2(1.5f+tile,.5f);
                }
            }
            Mesh mesh=new Mesh { name="Strata Stone "+id, hideFlags=HideFlags.DontSave };
            mesh.vertices=vertices;
            mesh.uv=uv;
            mesh.triangles=triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        sealed class Writer : Choreography
        {
            readonly ParticleSystem.Particle[][] buffers = new ParticleSystem.Particle[Layers.Length][];
            readonly int[] counts = new int[Layers.Length];
            public Writer()
            {
                for(int i=0;i<Layers.Length;i++) buffers[i]=new ParticleSystem.Particle[Capacity[i]];
            }
            protected override void Put(int layer,Vector3 p,Vector3 f,Vector3 u,float w,float h,Color c,float a,int mesh=0)
            {
                if(brightness<=0 || a<=0 || w<=0 || h<=0) return;
                bool billboard = layer==6 || layer==7;
                var part = new ParticleSystem.Particle();
                part.position=p;
                if(layer==0) part.SetMeshIndex(mesh);
                part.startSize3D=billboard?new Vector3(w,h,1):new Vector3(w,w,h);
                if(!billboard) part.rotation3D=Quaternion.LookRotation(f,u).eulerAngles;
                part.startLifetime=part.remainingLifetime=8;
                c.a=Mathf.Clamp01(a*brightness);
                part.startColor=c;
                part.randomSeed=(uint)(counts[layer]+1);
                buffers[layer][counts[layer]++]=part;
            }
            public void Draw(StrataEffect fx)
            {
                detail=(int)fx.quality;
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
                Debug.LogError("Use the full Strata prefab with all nine layers.",this);
                return false;
            }
            for(int i=0;i<n;i++)
                if(!layers[i] || !materials[i] || !layers[i].GetComponent<ParticleSystemRenderer>())
                {
                    Debug.LogError("Missing Strata layer or material: "+Choreography.Layers[i],this);
                    return false;
                }
            renderers=new ParticleSystemRenderer[n];
            var geometry=StoneSet.Build();
            rocks=new Mesh[StoneSet.Count];
            for(int i=0;i<rocks.Length;i++) rocks[i]=MakeStone(geometry[i],i);
            heart=MakeStone(geometry[rocks.Length],rocks.Length);
            flat=MakeCard(false);
            crossed=MakeCard(true);
            var streams=new List<ParticleSystemVertexStream> {
                ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV };
            var solidStreams=new List<ParticleSystemVertexStream>(streams);
            solidStreams.Insert(1,ParticleSystemVertexStream.Normal);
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
                var r=renderers[i]=ps.GetComponent<ParticleSystemRenderer>();
                r.enabled=true;
                r.sharedMaterial=materials[i];
                r.shadowCastingMode=ShadowCastingMode.Off;
                r.receiveShadows=false;
                r.enableGPUInstancing=false;
                r.applyActiveColorSpace=false;
                r.renderMode=billboard?ParticleSystemRenderMode.Billboard:ParticleSystemRenderMode.Mesh;
                if(i==0)
                {
                    r.SetMeshes(rocks,rocks.Length);
                    ps.AllocateMeshIndexAttribute();
                }
                else if(!billboard) r.mesh=i==1?heart:i<=4?flat:crossed;
                r.alignment=billboard?ParticleSystemRenderSpace.View:ParticleSystemRenderSpace.Local;
                r.maxParticleSize=4;
                r.sortMode=i==6 ? ParticleSystemSortMode.Distance : ParticleSystemSortMode.None;
                r.SetActiveVertexStreams(i<2?solidStreams:streams);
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
            if(rocks!=null) foreach(var rock in rocks) if(rock) Destroy(rock);
            if(heart) Destroy(heart);
            if(flat) Destroy(flat);
            if(crossed) Destroy(crossed);
        }
        void Aim(bool force=false)
        {
            Vector3 destination=target?transform.InverseTransformPoint(target.position):fallbackPoint;
            if(!force && destination==writer.goal) return;
            writer.goal=destination;
            var bounds=new Bounds(destination*.5f,new Vector3(Mathf.Abs(destination.x)+40,
                Mathf.Abs(destination.y)+40,Mathf.Abs(destination.z)+40));
            foreach(var r in renderers) r.localBounds=bounds;
        }
        public void Play() { Seek(0); Resume(); }
        public void Resume() { IsPlaying=writer!=null && isActiveAndEnabled && TimeSeconds<Duration; }
        public void Pause() { IsPlaying=false; }
        public void Seek(float seconds)
        {
            if(!Application.isPlaying || !isActiveAndEnabled || !Prepare()) return;
            IsPlaying=false;
            revision++;
            Aim(true);
            TimeSeconds=Mathf.Clamp(seconds,0,Duration);
            writer.Draw(this);
        }
        public void Stop()
        {
            IsPlaying=false;
            revision++;
            TimeSeconds=0;
            if(writer!=null) foreach(var ps in layers) if(ps) ps.Clear(false);
        }
        void LateUpdate()
        {
            if(!IsPlaying) return;
            float previous=TimeSeconds;
            if(previous<ImpactTime) Aim();
            TimeSeconds+=(unscaledTime?Time.unscaledDeltaTime:Time.deltaTime)*Mathf.Clamp(speed,.05f,4f);
            if(previous<ImpactTime && TimeSeconds>=ImpactTime)
            {
                int stamp=revision;
                writer.Draw(this);
                Impact?.Invoke(transform.TransformPoint(writer.goal));
                if(stamp!=revision || !IsPlaying) return;
                if(TimeSeconds<Duration) return;
            }
            if(TimeSeconds>=Duration)
            {
                if(!loop)
                {
                    Stop();
                    if(disableOnFinish) gameObject.SetActive(false);
                    return;
                }
                TimeSeconds%=Duration;
                Aim();
            }
            writer.Draw(this);
        }
    }
}
