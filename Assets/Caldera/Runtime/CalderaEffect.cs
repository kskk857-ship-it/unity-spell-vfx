using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Caldera
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Effects/Caldera")]
    public sealed class CalderaEffect : MonoBehaviour
    {
        public const float Duration = Choreography.Duration;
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
        [Header("Ground burn")]
        public bool burnEnabled=true;
        public LayerMask enemyLayers=~0;
        [Min(0)] public float damagePerTick=8;
        public const float BurnRadius=Choreography.Radius;
        public const float TickInterval=.5f;
        public const float BurnEnd=Choreography.BurnEnd;
        readonly List<CalderaBurnTarget> candidates=new List<CalderaBurnTarget>(32);
        int revision;
        public Quality quality = Quality.High;
        public float TimeSeconds { get; private set; }
        public bool IsPlaying { get; private set; }
        Mesh flat, crossed;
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
            var m = new Mesh { name=cross?"Caldera Cross":"Caldera Plane", hideFlags=HideFlags.DontSave };
            m.vertices=v;
            m.uv=uv;
            m.colors32=colors;
            m.triangles=cross ? new[]{0,2,1,1,2,3,4,6,5,5,6,7} : new[]{0,2,1,1,2,3};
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
                bool billboard = layer>=5 && layer<=7;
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
            public void Draw(CalderaEffect fx)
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
                Debug.LogError("Use the full Caldera prefab with all nine layers.",this);
                return false;
            }
            for(int i=0;i<n;i++)
                if(!layers[i] || !materials[i] || !layers[i].GetComponent<ParticleSystemRenderer>())
                {
                    Debug.LogError("Missing Caldera layer or material: "+Choreography.Layers[i],this);
                    return false;
                }
            flat=MakeCard(false);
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
                bool billboard=i>=5 && i<=7;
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
                if(!billboard) r.mesh=i<3?flat:crossed;
                r.alignment=billboard?ParticleSystemRenderSpace.View:ParticleSystemRenderSpace.Local;
                r.maxParticleSize=4;
                r.sortMode=i==3 || i==4 || i==5 || i==7 ? ParticleSystemSortMode.Distance : ParticleSystemSortMode.None;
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
        // Test the same local XZ disk used for the molten ground texture.
        public bool ContainsPoint(Vector3 worldPoint)
        {
            Vector3 p=transform.InverseTransformPoint(worldPoint);
            return p.y>=-.35f && p.y<=1.8f && p.x*p.x+p.z*p.z<=BurnRadius*BurnRadius;
        }

        void Tick(int current)
        {
            if(!burnEnabled || damagePerTick<=0) return;
            // Death callbacks may remove or spawn targets during iteration.
            CalderaBurnTarget.Snapshot(candidates);
            foreach(var target in candidates)
            {
                if(!target || !target.isActiveAndEnabled) continue;
                if((enemyLayers.value & (1<<target.gameObject.layer))==0) continue;
                if(ContainsPoint(target.Point)) target.Receive(damagePerTick);
                if(!IsPlaying || revision!=current) break;
            }
            candidates.Clear();
        }

        void Update()
        {
            if(!IsPlaying) return;
            float remaining=(unscaledTime?Time.unscaledDeltaTime:Time.deltaTime)*Mathf.Clamp(speed,0,4);
            int current=revision;
            while(remaining>0)
            {
                float from=TimeSeconds;
                float to=Mathf.Min(Duration,from+remaining);
                TimeSeconds=to;
                for(float tick=ImpactTime;tick<BurnEnd;tick+=TickInterval)
                {
                    if(from<tick && tick<=to)
                    {
                        Tick(current);
                        if(!IsPlaying || revision!=current) return;
                    }
                }
                if(to<Duration) break;
                if(!loop)
                {
                    Stop();
                    if(disableOnFinish) gameObject.SetActive(false);
                    return;
                }
                remaining-=Duration-from;
                TimeSeconds=0;
            }
            writer.Draw(this);
        }

        void OnDrawGizmosSelected()
        {
            var before=Gizmos.matrix;
            var color=Gizmos.color;
            Gizmos.matrix=transform.localToWorldMatrix;
            Gizmos.color=new Color(1,.39f,.05f,.86f);
            Vector3 last=Vector3.right*BurnRadius;
            for(int i=1;i<=64;i++)
            {
                float a=i*Mathf.PI/32;
                Vector3 next=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*BurnRadius;
                Gizmos.DrawLine(last,next);
                last=next;
            }
            Gizmos.matrix=before;
            Gizmos.color=color;
        }
    }
}
