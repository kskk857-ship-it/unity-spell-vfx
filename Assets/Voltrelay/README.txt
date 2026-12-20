闪电链  /  Voltrelay   ·   Unity 6000.6.10f1   ·   Built-in Render Pipeline

导入时保留 Assets/Voltrelay 整个目录及其 meta。无需安装额外包。
把 Voltrelay.prefab 拖入场景，进入 Play 模式。将根节点放在施法位置。依次指定 Target、Second Target、Third Target。未指定的位置采用预设的演示坐标。
三个默认落点的局部坐标依次为 (0, 0, 2.76)、(-1.71, 1.36, 5.18)、(1.13, -0.17, 7.66)。实际战斗中请指定三个位置，命中回调也会在默认位置触发。
每次播放 2.4 秒。施放后让根节点保持静止，使用统一缩放。落点在命中前跟随目标，随后保留在命中时的局部位置。
选中根节点，可在运行时的 Inspector 中重播、暂停、拖动时间轴。可勾选 Loop 循环，或 Disable On Finish 播完关闭。
Speed 控制播放倍率，Quality 控制粒子密度，Intensity 控制整体强度。建议使用 Linear 色彩空间。可选 HDR 和轻量 Bloom。
八个子层均使用 Shuriken，由根组件按时间写入粒子和生成网格，编辑模式下不显示。请勿单独调用子层 Play()。

脚本类型为 Voltrelay.VoltrelayEffect。支持 Play()、Pause()、Resume()、Stop() 和 Seek(秒)。
标准速度下在第 0.60、0.87、1.14 秒触发 Impact(int 序号, Vector3 世界坐标)，序号从 1 开始。Seek 不触发回调。
若需订阅事件，可关闭 Play On Enable，绑定目标和事件后调用 Play()。该资源仅负责表现，未接入寻敌、碰撞、扣血或音频逻辑。
如需由当前编辑器重新序列化副本，可选 Tools/Voltrelay/Create Native Prefab Copy。原文件会保留。

配套视频为离线渲染，沿用相同轨迹、网格、贴图。镜头、背景、光晕后期和声音仅供演示，实际颜色与亮度受场景设置影响。
