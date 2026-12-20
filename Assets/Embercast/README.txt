火球术 · 烬星  /  Embercast
Unity 6000.6.10f1   ·   Built-in Render Pipeline   ·   Shuriken

法阵在手前竖向展开，火星沿阵纹向内收束。火球成形时法阵收缩，弹体旋转着加速飞出，留下一截尾焰和余烬。命中后小范围爆燃，火星和烟雾消散。
默认时长 2.20 秒。0.78 秒发射，飞行 0.49 秒，1.27 秒命中。每次施法通知一次命中。

快速预览
1. 导入 Embercast-BuiltIn.unitypackage 中的全部文件。若使用备份 ZIP，请将 Assets 合并至项目根目录。两者选其一。
2. 把 Assets/Embercast/Embercast.prefab 拖至手掌或法杖前方。建议放在离地 1.3 米处，保持等比缩放。蓝色 +Z 轴为默认方向。
3. 将敌人的胸口或其他命中节点拖入 Target。留空时朝本地 Fallback Point (0, 0, 8) 发射。
4. 进入 Play 模式。选中实例根节点，可在 Inspector 中重播、暂停和拖动时间轴。循环预览可勾选 Loop。根脚本按绝对时间写入粒子，单独点击子节点的 Simulate 不会播放完整法术。

接入
fxPrefab 是 Embercast.EmbercastEffect 类型的 Prefab 引用，muzzle 为发射位置，enemyChest 为目标节点。

    var fx = Instantiate(fxPrefab, muzzle.position, muzzle.rotation);
    fx.target = enemyChest;
    fx.Impact += OnImpact;
    fx.Play();

命中回调签名为 void OnImpact(int shotNumber, Vector3 worldPoint)。序号从 1 开始，坐标为世界坐标。若一帧跨过多个命中点，正常播放时按顺序通知。外部战斗系统自行处理伤害、受击与音效。对象池回收时请清理自己的事件订阅。
目标位置在命中前持续更新，命中后各自的尾迹和爆点锁在施法根节点局部空间。若目标销毁，当前轮使用最后记录的位置。请保持根节点静止，建议在施法瞬间按手部姿态生成独立实例，避免整条弹道随角色移动。采用固定飞行时长，距离越远速度越快。未进行物理碰撞、穿墙检测和地形采样。
Play() 从头播放，Pause() 暂停，Resume() 继续，Stop() 清空。Seek(float seconds) 按当前目标重建并暂停，不派发命中事件。TimeSeconds 与 IsPlaying 可查询当前状态。
Speed 改变整套节奏，Intensity 改变视觉强度，Quality 控制外围粒子密度并保留完整发射次数。Play On Enable 默认开启，Unscaled Time 可用于暂停时预览，Disable On Finish 可用于对象池。

资源
八层 Shuriken、八套材质和贴图、两份 Built-in Shader。核心弹体是由脚本生成的动态着色三维网格。材质直接引用本包 Shader，不需要 URP、HDRP、VFX Graph 或额外后处理。Editor 目录附带预览控件，默认目录下可使用 Tools > Embercast > Create Native Prefab Copy 生成本机序列化副本。
演示视频使用相同的轨迹、贴图和弹体着色公式离线渲染，另有拍摄镜头、地面、轻微 Bloom 和色调映射。Prefab 不改动项目或相机。已使用 Unity 6000.6.10 引用程序集检查运行脚本，未在 Unity 编辑器实测导入或画面。
