using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Rillburst
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Effects/Rillburst")]
    public sealed class RillburstEffect : MonoBehaviour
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
        public const int ShotCount=Choreography.Shots;
        public const float LaunchTime=Choreography.Launch;
        public const float ShotInterval=Choreography.Interval;
        public const float FlightTime=Choreography.Flight;
        [Tooltip("瞄准敌人的胸口或其他命中点。")]
        public Transform target;
        [Tooltip("未绑定目标时，使用相对于施法点的局部坐标。")]
        public Vector3 fallbackPoint=new Vector3(0,0,8);
        public event System.Action<int,Vector3> Impact;
        public Quality quality = Quality.High;
        public float TimeSeconds { get; private set; }
        public bool IsPlaying { get; private set; }
        Mesh flat, crossed, orb;
        ParticleSystemRenderer[] renderers;
        MaterialPropertyBlock clock;
        static readonly int Phase=Shader.PropertyToID("_Phase");
        Vector3 lastAim;
        float extent;
        bool tracking;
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
            var m = new Mesh { name=cross?"Rillburst Cross":"Rillburst Plane", hideFlags=HideFlags.DontSave };
            m.vertices=v;
            m.uv=uv;
            m.colors32=colors;
            m.triangles=cross ? new[]{0,2,1,1,2,3,4,6,5,5,6,7} : new[]{0,2,1,1,2,3};
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        // A separate vertex row on each side of the seam keeps the flow map continuous.
        static Mesh MakeOrb()
        {
            const int cols=24,rows=16;
            const float taper=.31f;
            var vertices=new Vector3[(cols+1)*(rows+1)];
            var normals=new Vector3[vertices.Length];
            var uv=new Vector2[vertices.Length];
            var colors=new Color32[vertices.Length];
            var triangles=new int[cols*(rows-1)*6];
            int k=0;
            for(int j=0;j<=rows;j++)
            {
                float y=(float)j/rows, phi=(y-.5f)*Mathf.PI;
                float z=Mathf.Sin(phi), r=(j==0 || j==rows)?0:Mathf.Cos(phi);
                for(int i=0;i<=cols;i++)
                {
                    int index=j*(cols+1)+i;
                    float theta=2*Mathf.PI*(i%cols)/cols;
                    float a=Mathf.Cos(theta)*r,b=Mathf.Sin(theta)*r;
                    vertices[index]=new Vector3(a*(1+taper*z),b*(1+taper*z),z)*.5f;
                    normals[index]=new Vector3(a,b,z+taper*(2*z*z-1)).normalized;
                    colors[index]=new Color32(255,255,255,255);
                    uv[index]=new Vector2((float)i/cols,y);
                    if(i==cols || j==rows)continue;
                    if(j>0)
                    {
                        triangles[k++]=index;
                        triangles[k++]=index+1;
                        triangles[k++]=index+cols+1;
                    }
                    if(j<rows-1)
                    {
                        triangles[k++]=index+cols+1;
                        triangles[k++]=index+1;
                        triangles[k++]=index+cols+2;
                    }
                }
            }
            var m=new Mesh { name="Projectile",hideFlags=HideFlags.DontSave };
            m.vertices=vertices;
            m.normals=normals;
            m.colors32=colors;
            m.uv=uv;
            m.triangles=triangles;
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
                bool billboard = layer==1 || layer==2;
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
            public void Draw(RillburstEffect fx)
            {
                detail=(int)fx.quality;
                brightness=fx.intensity;
                Sample(fx.TimeSeconds);
                fx.clock.SetFloat(Phase,fx.TimeSeconds);
                fx.renderers[6].SetPropertyBlock(fx.clock);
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
                Debug.LogError("Use the full Rillburst prefab with all eight layers.",this);
                return false;
            }
            for(int i=0;i<n;i++)
                if(!layers[i] || !materials[i] || !layers[i].GetComponent<ParticleSystemRenderer>())
                {
                    Debug.LogError("Missing Rillburst layer or material: "+Choreography.Layers[i],this);
                    return false;
                }
            renderers=new ParticleSystemRenderer[n];
            clock=new MaterialPropertyBlock();
            orb=MakeOrb();
            flat=MakeCard(false);
            crossed=MakeCard(true);
            var streams=new List<ParticleSystemVertexStream> {
                ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV };
            var shaded=new List<ParticleSystemVertexStream>(streams);
            shaded.Insert(1,ParticleSystemVertexStream.Normal);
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
                bool billboard=i==1 || i==2;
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
                if(!billboard)
                    r.mesh=i==6?orb:(i==3 || i==4 || i==7)?crossed:flat;
                r.alignment=billboard?ParticleSystemRenderSpace.View:ParticleSystemRenderSpace.Local;
                r.maxParticleSize=4;
                r.sortMode=(i==2 || i==6) ? ParticleSystemSortMode.Distance : ParticleSystemSortMode.None;
                r.SetActiveVertexStreams(i==6?shaded:streams);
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
            if(orb) Destroy(orb);
            if(flat) Destroy(flat);
            if(crossed) Destroy(crossed);
        }
        void ResetAim()
        {
            tracking=false;
            lastAim=fallbackPoint;
        }
        void Track(float previous)
        {
            if(target)
            {
                lastAim=transform.InverseTransformPoint(target.position);
                tracking=true;
            }
            else if(!tracking) lastAim=fallbackPoint;
            writer.aim=lastAim;
            for(int j=0;j<ShotCount;j++)
            {
                float at=LaunchTime+ShotInterval*j+FlightTime;
                if(previous<at) writer.goals[j]=lastAim;
            }
            // Keep older impact particles visible if the target crosses the caster.
            if(lastAim.sqrMagnitude>extent*extent)
            {
                extent=lastAim.magnitude+4;
                var area=new Bounds(Vector3.zero,Vector3.one*(2*extent+10));
                foreach(var renderer in renderers) renderer.localBounds=area;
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
                for(int j=0;j<ShotCount;j++)
                {
                    float at=LaunchTime+ShotInterval*j+FlightTime;
                    if(previous>=at || TimeSeconds<at) continue;
                    Impact?.Invoke(j+1,transform.TransformPoint(writer.goals[j]));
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
