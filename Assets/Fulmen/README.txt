紫霄 · 雷域   /   FULMEN
Unity 6000.6.10f1   ·   Built-in Render Pipeline   ·   Shuriken

使用方法
1. 导入 Fulmen-BuiltIn.unitypackage 全部资源。若用备用 ZIP，解压后将 Assets 与工程中的同名目录合并。两者选其一。
2. 将 Assets/Fulmen/Fulmen.prefab 拖到施法区域的地面中心。保持根节点竖直、等比缩放。默认半径 4.4，云层离地约 6–8 个本地单位。播放中根节点应留在施法原点。
3. 可直接进入 Play 模式。空场景下，雷会依次劈向阵内不同位置，终击落在正中。选中根节点，用 Inspector 中的时间轴或聚云、首击、连雷、终雷按钮查看。独立播放子粒子系统无法预览整套效果。
4. 雷击包含局部快速闪光。Intensity 可调低发光及粒子透明度，默认 1。Loop 会从头重复召唤。

指定敌人与自动选敌
Target    优先使用此 Transform，可拖入敌人的胸口或躯干节点。只要它在区域内，四次落雷都会对准它。选择胸口时，会追加一段接地电弧。
Enemy Layers    可选。Target 为空、被禁用或越界时，在勾选图层内查找有效 3D Collider，包括 Trigger。请只勾选敌人碰撞体所在层。默认 Nothing，不会自动扫描。人形角色可使用胸部碰撞体，脚本瞄准其世界包围盒中心。
Radius    控制法阵和选敌范围，2–7 个本地单位。按 XZ 平面距离判定，命中节点或碰撞体中心须位于本地 Y=-0.5 至 5.25 之间。低于地面时落点校正到 Y=0。
自动选敌使用场景默认 3D 物理世界，一次最多查询 64 个碰撞体，优先选较近且区别于上一击的敌人。角色有多个碰撞体时，建议统一挂到同一 Rigidbody 下。预警开始后追踪选中目标，失效才改选。没有有效目标时使用阵内预设落点。
命中后电痕与剩余电光固定在施法区域的局部空间，不再跟随敌人。地面按本地 Y=0 平面计算，未适配斜坡、场景遮挡选敌或多层地形。

时序与控制
整段 6.8 秒。开始时法阵展开，带有紫色内闪的云团聚拢。落雷前约 0.71 秒出现目标预警圈。命中时间为 1.66、2.78、3.69、5.13 秒，第四次由三道主雷汇聚，随后云层和阵纹消散。每次命中只产生一次回调。
Speed 统一调整播放速度。Unscaled Time 可在游戏暂停时预览。Quality 有 Low、Medium、High 三档，调整云团、细分叉、雨丝与火花密度。Play On Enable 默认开启。Disable On Finish 适合对象池复用。
脚本支持 Play()、Pause()、Resume()、Stop()、Seek(float seconds)。Seek 会暂停并按当前目标重建画面，不触发命中事件。通过 TimeSeconds 和 IsPlaying 可读取当前状态。

接入游戏逻辑
fxPrefab 为 Fulmen.FulmenEffect 类型，castCenter 是施法区域中心的地面世界坐标。示意代码如下。

    var fx = Instantiate(fxPrefab, castCenter, Quaternion.identity);
    fx.target = chestTransform;
    fx.radius = 4.4f;
    fx.Strike += HandleStrike;
    fx.Play();

回调签名为 void HandleStrike(int number, Transform victim, Vector3 worldPoint)。number 为 1–4，worldPoint 为实际命中世界坐标。手动指定时 victim 为指定节点，自动选敌时为关联刚体节点或碰撞体节点，预设落点时为 null。对象池复用时请在回收前解除订阅，防止重复处理。Prefab 只负责画面与命中通知，不包含敌人模型、伤害结算、音效及镜头控制。

工程说明
包含十层 Shuriken 粒子、十套材质与贴图、两份 Built-in Shader。保留 Art、Runtime 和 Prefab。需要 Unity 自带的 Particle System 与 3D Physics 模块，无外部插件、URP、HDRP 或后处理依赖。Editor 目录提供播放检查工具。使用默认目录时也可通过 Tools > Fulmen > Create Native Prefab Copy 在本机生成原生序列化副本。
已对运行脚本进行 Unity 6000.6.10 引用程序集编译检查，以模拟目标测试命中时序，检查粒子容量和资源引用。尚未在 Unity 编辑器内实测导入、物理查询、Shader 编译或画面。演示视频使用相同的轨迹、贴图和云层着色公式离线渲染，另有拍摄镜头、地面、轻微 Bloom 和色调映射。Prefab 不会修改相机和项目设置。
