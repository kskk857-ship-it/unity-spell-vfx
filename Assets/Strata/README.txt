镇岳 · 碎星   /   STRATA
Unity 6000.6.10f1   ·   Built-in Render Pipeline   ·   Shuriken

快速预览
1. 导入 Strata-BuiltIn.unitypackage 的全部资源，或将备份 ZIP 中的 Assets 合并到工程根目录。两者选其一。
2. 将 Assets/Strata/Strata.prefab 拖入场景，根节点放在施法处地面，保持竖直、等比缩放。局部 +Z 是默认发射方向。建议周围留出 5 米，前方留出 12 米。
3. 把敌人胸口的 Transform 拖入 Target。留空会打向局部坐标 (0, 1.2, 7.5)。镜头可先从斜侧方同时框住起点与终点。
4. 进入 Play 模式。选中根节点可用 Inspector 时间轴、聚石、成球、投射、炸裂按钮逐段检查。勾选 Loop 可循环。粒子由 StrataEffect 逐帧写入，编辑模式下子节点的 Simulate 按钮无法单独播放整套效果。

节奏与画面
0.00–2.13 秒    地裂、金色法阵展开，48 块岩石错开滚动、腾空，在发光岩芯外拼合。
2.13–2.62 秒    收紧石缝，悬停回拉。成球直径约 2.6 个单位。
2.62–3.31 秒    石球旋转，沿低弧线加速飞向当前目标，留下碎尘、金线与冲击环。
3.31–5.40 秒    同一批岩块向外迸裂，地表裂纹和尘浪扩散，碎石反弹、滑停并消散。

运行时接入
命名空间为 Strata。实例化后可这样指定目标并播放，fxPrefab 是 StrataEffect 类型的 Prefab 引用。

    var fx = Instantiate(fxPrefab, groundPosition, rotation);
    fx.target = enemyChest;
    fx.Impact += OnImpact;
    fx.Play();

OnImpact 的函数签名为 void OnImpact(Vector3 worldPosition)。正常播放跨过命中时间时触发，接收世界坐标。Seek(seconds) 用于无事件预览，会暂停并重新读取当前目标。继续播放用 Resume()，暂停用 Pause()，清空用 Stop()。实例默认启用即播，若只由代码触发，可先在 Prefab 上关闭 Play On Enable。对象池可开启 Disable On Finish。重新使用时请按需清理上一轮订阅。
Duration、LaunchTime、ImpactTime 是未缩放的秒数。Speed 控制整段播放速度，Unscaled Time 可在游戏暂停时预览。Intensity 控制尘、法阵与石缝发光，设为 0 隐藏全部粒子。Quality 影响周边小碎石和火星密度，保留 48 块主岩。建议多个实例同时出现时先试 Medium。
使用固定飞行时长。命中前逐帧读取目标，目标引用为空时改用 Fallback Point。命中后锁定局部爆点。播放过程中请保持根节点位置、旋转和缩放不变，以免法阵及落石随父节点移动。地面按根节点局部 Y=0 的平面计算，未采样场景地形、障碍物或碰撞体。不内置敌人模型、伤害判定、音效或镜头控制。

资源与验证
九层 Particle System，岩块与岩芯用自带不透明 Shader，其余使用透明粒子 Shader。岩块网格及平面由运行脚本生成并在实例销毁时释放。请保留 Runtime、Art 和 Prefab，Editor 文件夹提供可选预览组件与重建菜单。无需安装其他包或切换渲染管线。
若需在本机重新序列化原生粒子组件，保留默认目录并选择 Tools > Strata > Create Native Prefab Copy，将生成一个新副本。
离线预览使用相同的运动采样、网格与贴图，另有跟拍镜头、暗色背景、轻微 Bloom 和色调映射。这些相机效果不随 Prefab 导入。运行脚本已用 6000.6.10 引用程序集编译检查，未在 Unity 编辑器内实测导入、Shader 编译或最终画面。
