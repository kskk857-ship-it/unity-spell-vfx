岚旋 · 驭风   /   ZEPHYR
Unity 6000.6.10f1   ·   Built-in Render Pipeline   ·   Shuriken

导入与播放
1. 导入 Zephyr-BuiltIn.unitypackage 内的全部资源。也可只使用 ZIP 备份，将解压出的 Assets 与项目中的 Assets 合并。两者选其一。
2. 将 Assets/Zephyr/Zephyr.prefab 拖到场景中，根节点放在地面，保持竖直。绕 Y 轴旋转根节点以设置方向，蓝色 +Z 轴指向龙卷风的前进方向。建议保持等比缩放。按默认尺寸请预留约 9 米高度，侧面留出 5 米空间。
3. 进入 Play 模式即可播放。选中根节点，可在 Inspector 中暂停、重播、拖动时间轴，或用召唤、起旋、推进、消散四个按钮跳转。勾选 Loop 可从原施法点反复召唤。
4. 由 ZephyrEffect 在播放时为十层 Particle System 生成网格、写入粒子并同步材质。编辑模式单独点击子粒子系统的 Simulate 无法预览整套效果。

默认节奏
0.00–1.04 秒    六芒风阵张开，薄雾贴地回旋，风眼聚光。
1.04–1.85 秒    风柱上升、张开，开始缓慢离开召唤阵。原地法阵独立渐隐。
1.85–6.91 秒    风壁起伏，风丝沿螺旋上升，碎石和青金叶片从周边被卷入。部分地面尘雾留在身后。
6.91–8.40 秒    底部脱离地面，顶部扩散，风丝与尘雾逐渐消隐。7.84 秒时到达行程终点。

调节
Travel Distance  默认沿本地 +Z 移动 6.6 个单位。移动区间 6.8 秒，首尾各缓动 0.69 秒，中段约 1.08 单位/秒。距离改为 3.3 可将推进速度减半，保留原来的风壁旋转和升腾节奏。设为 0 可在原地施放。
Speed            播放倍率，会一起改变前进、旋转、生成与消散速度。Unscaled Time 使用不受 timeScale 影响的时间。
Intensity        整体强度，范围 0 至 1。默认 1。
Quality          Low、Medium、High 三档保留完整的双层风壁和法阵，改变卷尘、风丝、碎屑与光点的密度。
Disable On Finish    单次播放结束后停用实例，便于对象池复用。Play On Enable 默认开启。

代码接入
将 Zephyr.ZephyrEffect 类型的 fxPrefab 指向预制体，groundPoint 为地面世界坐标，yaw 为水平偏航角。

    var fx = Instantiate(fxPrefab, groundPoint, Quaternion.Euler(0f, yaw, 0f));
    fx.travelDistance = 6.6f;
    fx.Play();

脚本提供 Play()、Pause()、Resume()、Stop()、Seek(float seconds) 和 IsPlaying、TimeSeconds。Seek 跳转后会暂停。fx.CentreWorld 返回风眼在地面的投影位置，供外部技能判定使用。根节点留在召唤点，风柱在本地空间移动。若游戏自身要控制路径，可将 Travel Distance 设为 0 并由游戏控制根节点，此时所有图层都随根节点移动。
默认按本地 Y=0 水平地面模拟。碎石、叶片属于视觉粒子。未内置地形采样、吸附场景物体、伤害、音效或相机逻辑。

技术与验证
运行时使用内置管线的透明 Shader、十组贴图和材质，双层曲面风壁与弧形风丝采用 Shuriken Mesh 渲染，脚本管理网格并在实例销毁时释放。无需 URP、HDRP、VFX Graph 或后处理插件。
Editor 文件夹提供预览控制和可选的 Tools > Zephyr > Create Native Prefab Copy 菜单，在默认目录下可用当前编辑器重新序列化一个副本。
离线视频使用同一套轨迹、曲面、贴图与风壁着色公式，并加入背景地面、轻微 Bloom、色调映射及拍摄镜头。Prefab 不修改项目和相机设置。运行代码已通过 6000.6.10 引用程序集编译检查，未在 Unity 编辑器中实测导入、Shader 编译或最终画面。
