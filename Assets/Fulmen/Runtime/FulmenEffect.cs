using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Fulmen
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Effects/Fulmen")]
    public sealed class FulmenEffect : MonoBehaviour
    {
        public const float Duration = Choreography.Duration;
        public enum Quality { Low, Medium, High }

        [SerializeField] ParticleSystem[] layers = null;
        [SerializeField] Material[] materials = null;
        public bool playOnEnable = true;
        public bool loop;
        public bool disableOnFinish;
        public bool unscaledTime;
        [Range(.05f,4)] public float speed = 1;
        [Range(0,1)] public float intensity = 1;
        [Tooltip("固定施法区域的半径，以本地单位计。")]
        [Range(2f,7f)] public float radius = 4.4f;
        [Tooltip("优先瞄准阵内这个节点，如敌人胸口。")]
        public Transform target;
        [Tooltip("没有有效指定目标时，在这些图层的 3D 碰撞体中寻找目标。默认关闭。")]
        public LayerMask enemyLayers;
        public event System.Action<int,Transform,Vector3> Strike;
        public Quality quality = Quality.High;
        public float TimeSeconds { get; private set; }
        public bool IsPlaying { get; private set; }
        Mesh flat, crossed;
        readonly Transform[] victims=new Transform[4];
        readonly Collider[] tracked=new Collider[4];
        readonly Collider[] nearby=new Collider[64];
        readonly float[] nextScan=new float[4];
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
            var m = new Mesh { name=cross?"Fulmen Cross":"Fulmen Plane", hideFlags=HideFlags.DontSave };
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
                if(brightness<=0 || a<=0 || w<=0 || h<=0) return;
                bool billboard = layer==3 || layer==5;
                var part = new ParticleSystem.Particle();
                part.position=p;
                part.startSize3D=billboard?new Vector3(w,h,1):new Vector3(w,w,h);
                if(!billboard) part.rotation3D=Quaternion.LookRotation(f,u).eulerAngles;
                part.startLifetime=part.remainingLifetime=Duration+1;
                c.a=Mathf.Clamp01(a*brightness);
                part.startColor=c;
                part.randomSeed=(uint)(counts[layer]+1);
                buffers[layer][counts[layer]++]=part;
            }
            public void Draw(FulmenEffect fx)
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
                Debug.LogError("Use the full Fulmen prefab with all ten layers.",this);
                return false;
            }
            for(int i=0;i<n;i++)
                if(!layers[i] || !materials[i] || !layers[i].GetComponent<ParticleSystemRenderer>())
                {
                    Debug.LogError("Missing Fulmen layer or material: "+Choreography.Layers[i],this);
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
                main.startLifetime=Duration+1;
                main.startSpeed=0;
                main.startSize3D=true;
                bool billboard=i==3 || i==5;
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
                if(!billboard)
                    r.mesh=(i==4 || i==6 || i==7 || i==9)?crossed:flat;
                r.alignment=billboard?ParticleSystemRenderSpace.View:ParticleSystemRenderSpace.Local;
                r.maxParticleSize=4;
                r.sortMode=i==3 ? ParticleSystemSortMode.Distance : ParticleSystemSortMode.None;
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
        // The local floor is y=0. Keep the channel below the cloud deck.
        bool InRange(Vector3 world,out Vector3 local)
        {
            local=transform.InverseTransformPoint(world);
            if(local.y<-.5f || local.y>5.25f) return false;
            local.y=Mathf.Max(0,local.y);
            return local.x*local.x+local.z*local.z<=writer.radius*writer.radius;
        }

        static Transform Owner(Collider c)
        {
            var rb=c.attachedRigidbody;
            return rb?rb.transform:c.transform;
        }

        bool Valid(Collider c,out Vector3 p)
        {
            p=Vector3.zero;
            return c && c.enabled && c.gameObject.activeInHierarchy &&
                (enemyLayers.value & (1<<c.gameObject.layer))!=0 && InRange(c.bounds.center,out p);
        }

        Collider FindEnemy(int j)
        {
            Vector3 scale=transform.lossyScale;
            var extents=new Vector3(writer.radius*Mathf.Abs(scale.x),3*Mathf.Abs(scale.y),
                writer.radius*Mathf.Abs(scale.z));
            int n=Physics.OverlapBoxNonAlloc(transform.TransformPoint(Vector3.up*2.38f),extents,nearby,
                transform.rotation,enemyLayers.value,QueryTriggerInteraction.Collide);
            Collider choice=null;
            float best=float.MaxValue;
            for(int k=0;k<n;k++)
            {
                var c=nearby[k];
                nearby[k]=null;
                if(!Valid(c,out var p)) continue;
                float score=p.x*p.x+p.z*p.z;
                if(j>0 && Owner(c)==victims[j-1]) score+=writer.radius*writer.radius+1;
                if(score<best) { choice=c; best=score; }
            }
            return choice;
        }
        void Aim(int j,bool impact)
        {
            if(target && target.gameObject.activeInHierarchy && InRange(target.position,out var pos))
            {
                victims[j]=target;
                tracked[j]=null;
                writer.goals[j]=pos;
                return;
            }
            Collider candidate=tracked[j];
            if(!Valid(candidate,out pos) && enemyLayers.value!=0 && (impact || TimeSeconds>=nextScan[j]))
            {
                tracked[j]=candidate=FindEnemy(j);
                nextScan[j]=TimeSeconds+.1f;
            }
            if(Valid(candidate,out pos))
            {
                victims[j]=Owner(candidate);
                writer.goals[j]=pos;
            }
            else
            {
                victims[j]=null;
                writer.goals[j]=Choreography.DefaultPoint(j,writer.radius);
            }
        }

        void ResetAim()
        {
            for(int j=0;j<victims.Length;j++)
            {
                victims[j]=null;
                tracked[j]=null;
                nextScan[j]=0;
            }
        }

        void Track(float previous)
        {
            writer.radius=Mathf.Clamp(radius,2,7);
            for(int j=0;j<Choreography.Hits.Length;j++)
            {
                float at=Choreography.Hits[j];
                if(previous<at && TimeSeconds>=at-.71f) Aim(j,TimeSeconds>=at);
            }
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
            ResetAim();
            Track(-1);
            writer.Draw(this);
        }
        public void Stop()
        {
            revision++;
            IsPlaying=false;
            TimeSeconds=0;
            ResetAim();
            if(writer!=null) foreach(var ps in layers) if(ps) ps.Clear(false);
        }
        void LateUpdate()
        {
            if(!IsPlaying) return;
            float remaining=(unscaledTime?Time.unscaledDeltaTime:Time.deltaTime)*Mathf.Clamp(speed,.05f,4f);
            do
            {
                float previous=TimeSeconds;
                float next=previous+remaining;
                TimeSeconds=Mathf.Min(next,Duration);
                Track(previous);
                writer.Draw(this);
                int stamp=revision;
                for(int j=0;j<Choreography.Hits.Length;j++)
                {
                    float at=Choreography.Hits[j];
                    if(previous>=at || TimeSeconds<at) continue;
                    Strike?.Invoke(j+1,victims[j],transform.TransformPoint(writer.goals[j]));
                    if(stamp!=revision || !IsPlaying) return;
                }
                if(TimeSeconds<Duration) return;
                if(!loop)
                {
                    IsPlaying=false;
                    if(disableOnFinish) gameObject.SetActive(false);
                    return;
                }
                ResetAim();
                remaining=next-Duration;
                TimeSeconds=0;
            } while(remaining>0);
        }
    }
}
