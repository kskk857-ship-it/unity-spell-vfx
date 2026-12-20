万剑穿心 · Heartfall
Unity 6000.6.10f1  /  Built-in Render Pipeline  /  Shuriken

导入与预览
1. 用 Assets > Import Package > Custom Package 导入整个 unitypackage。或从 ZIP 将 Assets/Heartfall 连同 .meta 文件放入工程。两者任选一种。
2. 将 Assets/Heartfall/Heartfall.prefab 拖入场景，根节点对准目标胸口，Y 轴朝上。默认地阵位于根节点下方 1.1 米，可将根节点置于 (0, 1.12, 0)，让地阵略高于地面。仅用等比缩放。
3. 进入 Play 模式自动播放一次。选中场景实例的根节点可重播、暂停、拖动时间轴或跳到指定阶段。勾选 Loop 适合连续预览。时序由 HeartfallEffect 控制，单独播放子节点的 Particle Effect 面板无法预览整套效果。
4. 可用深色背景和透视相机，垂直视场角约 37°，相机相对根节点位于 (4, 9, -19)，看向根节点上方 2.5 米。线性色彩空间效果较佳。无需额外相机、灯光、后处理或第三方插件。
5. 如果想由本机编辑器重新序列化一份，可在非播放模式下使用 Tools > Heartfall > Create Native Prefab Copy。保留默认资源目录。该菜单只生成使用默认参数的新副本，不覆盖现有 Prefab。

节奏与接入
默认时长 4.8 秒。高画质三层共 126 柄飞剑，另加一柄主剑。约 1.37 秒开始发射，3.24 秒主剑命中。各时间以 Speed = 1 计。
挂到角色上时，地阵也会跟随根节点位移和旋转。若希望锁定地点，直接在世界坐标实例化。默认播放结束后清空粒子并保留对象，适合复用。勾选 Disable On Finish 可在结束时停用整个特效根对象。
在外部脚本中引用 Heartfall.HeartfallEffect 类型。对激活实例调用 Play() 重新开始，Seek(2.29f) 定格，Resume() 继续，Stop() 清空。常量 ImpactTime 仅标识视觉命中时间。没有伤害、音效、镜头震动或全屏滤镜。
Quality 控制剑数、拖尾、碎片和聚能细节。Intensity 控制全局可见度。Ground Offset 控制地阵和火星地平面。Unscaled Time 可忽略游戏时间缩放。

素材与实现
九个子节点是 Shuriken 粒子系统，七层 Mesh 粒子与两层 Billboard。运行时生成共享平面和交叉面片，通过 SetParticles 写入位置、角度、尺寸与色彩。保留 Runtime 脚本和根节点引用。Editor 文件夹仅用于编辑器。
Art 目录中的贴图为发光数据，关闭 sRGB 和 Alpha Is Transparency。剑身使用 Alpha 覆盖度，其他纹理以黑色为无光区域。Shader 使用 UnityCG.cginc，保留深度测试，不写入深度。每个材质可独立调节 Emission。默认不依赖 Bloom。
预览 MP4 以同一运动代码、贴图和离线渲染器生成，带轻微辉光和移动机位。实际显示取决于场景曝光、遮挡和色彩空间。已用 6000.6.10 运行时参考程序集做编译检查，未在目标 Unity 编辑器内导入或实机测试。
