using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Zephyr
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Effects/Zephyr")]
    public sealed class ZephyrEffect : MonoBehaviour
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
        [Tooltip("风柱沿本地 +Z 的移动距离。设为 0 时保持原地旋转。")]
        [Min(0)] public float travelDistance = 6.6f;
        public Vector3 CentreWorld => transform.TransformPoint(Vector3.forward *
            (Mathf.Max(0,travelDistance)*Choreography.Progress(TimeSeconds)));
        public Quality quality = Quality.High;
        public float TimeSeconds { get; private set; }
        public bool IsPlaying { get; private set; }
        Mesh flat, crossed, ribbon;
        readonly Mesh[] flow = new Mesh[2];
        readonly Vector3[] points = new Vector3[(Choreography.Rows+1)*(Choreography.Columns+1)];
        ParticleSystemRenderer[] renderers;
        MaterialPropertyBlock clock;
        static readonly int Phase = Shader.PropertyToID("_Phase");
        float previousDistance = -1;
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
            var m = new Mesh { name=cross?"Zephyr Cross":"Zephyr Plane", hideFlags=HideFlags.DontSave };
            m.vertices=v;
            m.uv=uv;
            m.colors32=colors;
            m.triangles=cross ? new[]{0,2,1,1,2,3,4,6,5,5,6,7} : new[]{0,2,1,1,2,3};
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        static Mesh MakeGrid(bool arc)
        {
            int w=arc?Choreography.ArcSegments:Choreography.Columns;
            int h=arc?1:Choreography.Rows;
            var positions=new Vector3[(w+1)*(h+1)];
            var uv=new Vector2[positions.Length];
            var colors=new Color32[positions.Length];
            var indices=new int[w*h*6];
            int k=0;
            for(int j=0;j<=h;j++) for(int i=0;i<=w;i++)
            {
                int idx=j*(w+1)+i;
                float x=(float)i/w, y=(float)j/h;
                uv[idx]=new Vector2(x,y);
                colors[idx]=new Color32(255,255,255,255);
                positions[idx]=arc?Choreography.Ribbon(x,y):new Vector3(x,y,0);
                if(i==w || j==h) continue;
                indices[k++]=idx;
                indices[k++]=idx+w+1;
                indices[k++]=idx+1;
                indices[k++]=idx+1;
                indices[k++]=idx+w+1;
                indices[k++]=idx+w+2;
            }
            var mesh=new Mesh { name=arc?"Zephyr Arc":"Zephyr Flow",hideFlags=HideFlags.DontSave };
            if(!arc) mesh.MarkDynamic();
            mesh.vertices=positions;
            mesh.colors32=colors;
            mesh.uv=uv;
            mesh.triangles=indices;
            mesh.bounds=new Bounds(arc?Vector3.zero:Vector3.up*4,
                arc?Vector3.one*3:new Vector3(16,12,16));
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
                if(brightness<=0 || a<=0 || w<=0 || h<=0) return;
                bool billboard = layer==2 || layer==6;
                var part = new ParticleSystem.Particle();
                part.position=p;
                part.startSize3D=billboard?new Vector3(w,h,1):layer==5?new Vector3(w,h,w):new Vector3(w,w,h);
                if(!billboard) part.rotation3D=Quaternion.LookRotation(f,u).eulerAngles;
                part.startLifetime=part.remainingLifetime=Duration+1;
                c.a=Mathf.Clamp01(a*brightness);
                part.startColor=c;
                part.randomSeed=(uint)(counts[layer]+1);
                buffers[layer][counts[layer]++]=part;
            }
            public void Draw(ZephyrEffect fx)
            {
                detail=(int)fx.quality;
                brightness=fx.intensity;
                distance=Mathf.Max(0,fx.travelDistance);
                Sample(fx.TimeSeconds);
                if(fx.previousDistance!=distance)
                {
                    var area=new Bounds(Vector3.forward*(distance*.5f)+Vector3.up*4,
                        new Vector3(26,20,26+distance));
                    foreach(var renderer in fx.renderers) renderer.localBounds=area;
                    fx.previousDistance=distance;
                }
                if(counts[3]>0)
                {
                    fx.clock.SetFloat(Phase,fx.TimeSeconds);
                    for(int shell=0;shell<2;shell++)
                    {
                        Surface(fx.points,shell);
                        fx.flow[shell].SetVertices(fx.points,0,fx.points.Length,MeshUpdateFlags.DontRecalculateBounds);
                        fx.renderers[3+shell].SetPropertyBlock(fx.clock);
                    }
                }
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
                Debug.LogError("Use the full Zephyr prefab with all ten layers.",this);
                return false;
            }
            for(int i=0;i<n;i++)
                if(!layers[i] || !materials[i] || !layers[i].GetComponent<ParticleSystemRenderer>())
                {
                    Debug.LogError("Missing Zephyr layer or material: "+Choreography.Layers[i],this);
                    return false;
                }
            renderers=new ParticleSystemRenderer[n];
            clock=new MaterialPropertyBlock();
            ribbon=MakeGrid(true);
            for(int i=0;i<2;i++) flow[i]=MakeGrid(false);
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
                bool billboard=i==2 || i==6;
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
                    r.mesh=(i==3 || i==4)?flow[i-3]:i==5?ribbon:(i==7 || i==8)?crossed:flat;
                r.alignment=billboard?ParticleSystemRenderSpace.View:ParticleSystemRenderSpace.Local;
                r.maxParticleSize=4;
                r.sortMode=(i==2 || i==7) ? ParticleSystemSortMode.Distance : ParticleSystemSortMode.None;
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
            foreach(var mesh in flow) if(mesh) Destroy(mesh);
            if(ribbon) Destroy(ribbon);
            if(flat) Destroy(flat);
            if(crossed) Destroy(crossed);
        }
        public void Play() { Seek(0); Resume(); }
        public void Resume() { IsPlaying=writer!=null && isActiveAndEnabled && TimeSeconds<Duration; }
        public void Pause() { IsPlaying=false; }
        public void Seek(float seconds)
        {
            if(!Application.isPlaying || !isActiveAndEnabled || !Prepare()) return;
            IsPlaying=false;
            TimeSeconds=Mathf.Clamp(seconds,0,Duration);
            writer.Draw(this);
        }
        public void Stop()
        {
            IsPlaying=false;
            TimeSeconds=0;
            if(writer!=null) foreach(var ps in layers) if(ps) ps.Clear(false);
        }
        void LateUpdate()
        {
            if(!IsPlaying) return;
            TimeSeconds+=(unscaledTime?Time.unscaledDeltaTime:Time.deltaTime)*Mathf.Clamp(speed,.05f,4f);
            if(TimeSeconds>=Duration)
            {
                if(loop) TimeSeconds%=Duration;
                else
                {
                    IsPlaying=false;
                    TimeSeconds=Duration;
                    writer.Draw(this);
                    if(disableOnFinish) gameObject.SetActive(false);
                    return;
                }
            }
            writer.Draw(this);
        }
    }
}
