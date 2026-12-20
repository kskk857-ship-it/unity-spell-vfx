潮汐贯流 · Tidebreaker
Unity 6000.6.10f1  /  Built-in Render Pipeline  /  Particle System (Shuriken)

一、使用方法
在 Assets > Import Package > Custom Package 导入 Tidebreaker-BuiltIn.unitypackage 全部资源。也可解压 ZIP 并合并 Assets 目录，保留 .meta，任选其一。
把 Assets/Tidebreaker/Tidebreaker.prefab 放在施法者掌心或法杖顶端。根节点是水柱起点，保持等比缩放。把敌人胸口的 Transform 拖到根组件 Target，播放时方向和长度随当前目标变化。目标若以脚底为原点，建议在胸前建空节点作为 Target。
未指定 Target 或目标被销毁时，沿根节点本地 +Z 发射。Distance 控制这种情况下的长度，默认 8 米。指定 Target 后使用起点到目标的距离，Distance 不限制射程。水柱附着于当前瞄准线，飞沫为随动的视觉粒子，不做独立物理碰撞。
进入 Play 模式自动播放一次。选中场景中的实例，可重播、暂停、拖动时间轴，或跳转至蓄压、发射、冲击、散落阶段。请使用根节点面板，九个 Shuriken 系统由脚本统一驱动。
快速预览可将根节点置于 (0,1.5,0)，旋转归零，Target 留空。相机可放在 (11,4.7,8)，朝向 (0,1.5,4)，垂直视场角约 37°。深色背景、线性色彩空间下能看清水流纹理。无需后处理或额外灯光。

二、碰撞与命中
默认 Obstruction Layers 为 Nothing，水花出现在设定的瞄准点。若希望遇到墙体或角色表面时截断水柱，选择相应的三维碰撞体图层，并排除施法者图层。启用后每帧沿水柱中心进行一次 Physics.Raycast，忽略 Trigger，将命中端缩短至最近的碰撞点。不会自动寻找目标或产生伤害、击退。
Tidebreaker.TidebreakerEffect 组件公开了 ImpactPoint（世界坐标）、Direction（世界方向）和 HitCollider（射线命中的 Collider，未截断则为 null）。
默认片长 4.8 秒。0.72 秒发射，0.96 秒首次命中，3.53 秒水柱结束，余下时间为水雾与水滴。瞄准距离变化不改变首次命中的时间。
自然播放时触发 Impact(Vector3 point) 一次，Pulse(Vector3 point) 六次。Pulse 包含首次命中，此后间隔 0.483 秒。两者是视觉时序事件，没有碰撞体时也会触发。若用 Pulse 对接战斗系统，建议检查 HitCollider 或判断当前锁定的敌人，避免与 Impact 重复结算。
以下代码可放到已有的 MonoBehaviour 中，实例在 Inspector 内绑定。

    [UnityEngine.SerializeField] Tidebreaker.TidebreakerEffect fx;
    [UnityEngine.SerializeField] UnityEngine.Transform enemyChest;

    void OnEnable() { fx.Pulse += OnWaterPulse; }
    void OnDisable() { fx.Pulse -= OnWaterPulse; }
    public void Cast()
    {
        fx.target = enemyChest;
        fx.Play();
    }
    void OnWaterPulse(UnityEngine.Vector3 point)
    {
        UnityEngine.Debug.Log(point);
    }

Play() 从头播放，Pause() 暂停，Resume() 继续，Stop() 清空，Seek(seconds) 定格且不会补发之前的事件。Loop 每轮重播事件。Speed 控制速度，Quality 调整粒子密度，Intensity 调节可见度。对象池可打开 Disable On Finish，结束后停用实例。

三、制作细节
九层 Shuriken 包含水印法阵、波环、圆柱水芯、螺旋浪纹、飞溅水幕、流线、雾气、辉光、水滴。运行时创建网格并使用 SetParticles 更新，Jet 与 Spiral 的材质通过独立的 MaterialPropertyBlock 滚动 UV，支持多个实例同时播放。保留内置管线 Shader、全部 Runtime 脚本与导入设置，尤其是 Jet 和 Spiral 的 Repeat 纹理模式。
菜单 Tools > Tidebreaker > Create Native Prefab Copy 可选，使用默认目录内的材质在编辑器重新生成一份默认 Prefab 副本，不覆盖原件。
已用 6000.6.10 参考程序集检查运行时代码编译。MP4 使用相同的时序代码、网格公式与贴图离线渲染，含轻微辉光及移动机位。没有在目标 Unity 编辑器中实测导入、射线碰撞、Shader 编译或设备帧率。
