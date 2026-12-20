using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Tidebreaker
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Effects/Tidebreaker")]
    public sealed class TidebreakerEffect : MonoBehaviour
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
        [Tooltip("Optional aim point, e.g. the enemy's chest bone.")]
        public Transform target;
        [Min(.1f),Tooltip("Local +Z distance used without a target.")]
        public float distance = 8;
        [Tooltip("Optional layers that intercept the jet. Leave empty for direct aim.")]
        public LayerMask obstructionLayers;
        public Vector3 ImpactPoint { get; private set; }
        public Collider HitCollider { get; private set; }
        public Vector3 Direction { get; private set; }
        public event System.Action<Vector3> Impact;
        public event System.Action<Vector3> Pulse;
        public const float PulseInterval=.483f;
        public const int PulseCount=6;
        public Quality quality = Quality.High;
        public float TimeSeconds { get; private set; }
        public bool IsPlaying { get; private set; }
        Mesh flat, crossed, tube, twist;
        ParticleSystemRenderer water, foam;
        MaterialPropertyBlock scroll;
        int revision;
        static readonly int FlowID=Shader.PropertyToID("_Flow");

        // Aim in the prefab's local space without taking ownership of the caster transform.
        void Aim()
        {
            Vector3 start=transform.position;
            Vector3 end=target ? target.position : transform.TransformPoint(Vector3.forward*Mathf.Max(.1f,distance));
            Vector3 offset=end-start;
            float reach=offset.magnitude;
            Direction=reach>.0001f ? offset/reach : transform.forward;
            HitCollider=null;
            if(obstructionLayers.value!=0 && reach>.001f &&
                Physics.Raycast(start,Direction,out RaycastHit hit,reach,obstructionLayers,QueryTriggerInteraction.Ignore))
            {
                end=hit.point;
                HitCollider=hit.collider;
            }
            ImpactPoint=end;
            Vector3 local=transform.InverseTransformPoint(end);
            writer.length=local.magnitude;
            Quaternion rotation=writer.length<.0001f ? Quaternion.identity :
                Quaternion.FromToRotation(Vector3.forward,local.normalized);
            writer.down=Quaternion.Inverse(transform.rotation*rotation)*Vector3.down;
            for(int i=0;i<layers.Length;i++) layers[i].transform.localRotation=rotation;
            float w=writer.length;
            var bounds=new Bounds(Vector3.forward*(w*.5f),new Vector3(38,38,w+32));
            foreach(var r in renderers) r.localBounds=bounds;
        }
        ParticleSystemRenderer[] renderers;

        void Draw()
        {
            scroll.SetFloat(FlowID,TimeSeconds*2.3f);
            water.SetPropertyBlock(scroll);
            scroll.SetFloat(FlowID,TimeSeconds*1.39f);
            foam.SetPropertyBlock(scroll);
            writer.Draw(this);
        }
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
            var m = new Mesh { name=cross?"Tidebreaker Cross":"Tidebreaker Plane", hideFlags=HideFlags.DontSave };
            m.vertices=v;
            m.uv=uv;
            m.colors32=colors;
            m.triangles=cross ? new[]{0,2,1,1,2,3,4,6,5,5,6,7} : new[]{0,2,1,1,2,3};
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        // A closed circumference for the water column and a twisted band for each foam strand.
        static Mesh Surface(bool spiral)
        {
            int sides=spiral?5:20, rows=80;
            var pos=new Vector3[(sides+1)*(rows+1)];
            var uv=new Vector2[pos.Length];
            var colors=new Color32[pos.Length];
            var indices=new int[rows*sides*6];
            int tri=0;
            for(int j=0;j<=rows;j++)
            for(int i=0;i<=sides;i++)
            {
                int k=j*(sides+1)+i;
                float u=(float)i/sides, v=(float)j/rows, x=u-.5f;
                float a=spiral ? v*10.4f+x*1.12f+.28f*Mathf.Sin(v*14) : u*2*Mathf.PI;
                float r=spiral ? .427f+.055f*Mathf.Sin(v*17)+x*.16f :
                    .48f+.038f*Mathf.Sin(a*4+v*23)+.018f*Mathf.Cos(v*49-a*3);
                pos[k]=new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),v-.5f);
                uv[k]=new Vector2(u,v);
                colors[k]=new Color32(255,255,255,255);
                if(i==sides || j==rows) continue;
                indices[tri++]=k; indices[tri++]=k+1; indices[tri++]=k+sides+1;
                indices[tri++]=k+1; indices[tri++]=k+sides+2; indices[tri++]=k+sides+1;
            }
            var mesh=new Mesh { name=spiral?"Tidebreaker Foam":"Tidebreaker Jet", hideFlags=HideFlags.DontSave };
            mesh.vertices=pos;
            mesh.uv=uv;
            mesh.colors32=colors;
            mesh.triangles=indices;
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
            public void Draw(TidebreakerEffect fx)
            {
                detail=(int)fx.quality;
                brightness=fx.intensity;
                if(length>.001f) Sample(fx.TimeSeconds);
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
                Debug.LogError("Use the full Tidebreaker prefab with all nine layers.",this);
                return false;
            }
            for(int i=0;i<n;i++)
                if(!layers[i] || !materials[i] || !layers[i].GetComponent<ParticleSystemRenderer>())
                {
                    Debug.LogError("Missing Tidebreaker layer or material: "+Choreography.Layers[i],this);
                    return false;
                }
            tube=Surface(false);
            twist=Surface(true);
            renderers=new ParticleSystemRenderer[n];
            scroll=new MaterialPropertyBlock();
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
                renderers[i]=r;
                r.enabled=true;
                r.sharedMaterial=materials[i];
                r.shadowCastingMode=ShadowCastingMode.Off;
                r.receiveShadows=false;
                r.enableGPUInstancing=false;
                r.applyActiveColorSpace=false;
                r.renderMode=billboard?ParticleSystemRenderMode.Billboard:ParticleSystemRenderMode.Mesh;
                if(!billboard) r.mesh=i<2?flat:i==2?tube:i==3?twist:crossed;
                r.alignment=billboard?ParticleSystemRenderSpace.View:ParticleSystemRenderSpace.Local;
                r.maxParticleSize=4;
                r.sortMode=i>=4 ? ParticleSystemSortMode.Distance : ParticleSystemSortMode.None;
                r.SetActiveVertexStreams(streams);
                // Freeze the simulation clock. All transforms are sampled at an absolute time.
                ps.Play(false);
                ps.Pause(false);
            }
            water=renderers[2];
            foam=renderers[3];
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
            if(tube) Destroy(tube);
            if(twist) Destroy(twist);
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
            Aim();
            Draw();
        }
        public void Stop()
        {
            revision++;
            IsPlaying=false;
            TimeSeconds=0;
            if(writer!=null) foreach(var ps in layers) if(ps) ps.Clear(false);
        }
        // Resolve aim after ordinary character motion and before emitting impact callbacks.
        void LateUpdate()
        {
            if(!IsPlaying) return;
            Aim();
            int current=revision;
            float remaining=(unscaledTime?Time.unscaledDeltaTime:Time.deltaTime)*Mathf.Clamp(speed,0,4);
            while(remaining>0)
            {
                float from=TimeSeconds;
                float to=Mathf.Min(Duration,from+remaining);
                TimeSeconds=to;
                if(writer.length>.001f)
                for(int i=0;i<PulseCount;i++)
                {
                    float at=ImpactTime+i*PulseInterval;
                    if(from>=at || at>to) continue;
                    if(i==0) Impact?.Invoke(ImpactPoint);
                    if(!IsPlaying || revision!=current) return;
                    Pulse?.Invoke(ImpactPoint);
                    if(!IsPlaying || revision!=current) return;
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
            Draw();
        }
    }
}
