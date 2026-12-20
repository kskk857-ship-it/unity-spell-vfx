花叶轮舞  /  Floracut
Unity 6000.6.10f1 · Built-in Render Pipeline · Particle System (Shuriken)

快速使用
用 Assets > Import Package > Custom Package 导入 Floracut-BuiltIn.unitypackage 全部内容。也可以将 ZIP 里的 Assets 合并到项目根目录，保留所有 .meta 文件。两种方式任选其一。与 Heartfall 完全独立，可以同时导入。
将 Assets/Floracut/Floracut.prefab 放在目标躯干中央，Y 轴朝上。地面为 Y=0 时，建议根节点 Y=1.12，Ground Offset=-1.1，让花阵略高于地面。默认外圈半径约 3.5 米，可整体等比缩放。作为角色子节点时会随目标一起移动，避免挂到会大幅倾斜或翻滚的骨骼。需要法阵固定在地面时，直接在世界坐标生成。
进入 Play 模式自动播放，选中场景里的根节点可暂停、拖动时间轴和跳转阶段。Loop 用于反复预览。根节点脚本控制九层 Shuriken，单独播放子节点无法预览整套编排。
建议使用深色背景。预览机位相对特效约为 (2, 4.6, -9.5)，看向特效根节点，垂直视场角约 37°。预览视频使用相同运动代码与纹理离线渲染，含移动机位和轻微辉光。游戏内可直接使用现有相机，无需安装后处理。

时序与战斗接入
速度 1 时全长 4.8 秒。花阵铺开后，5 枚叶刃和 5 枚花瓣刃反向环绕，交替切入目标。第一次切割在 1.39 秒，随后间隔 0.151 秒。3.24 秒收束成花，花瓣抛落。
根节点组件类型为 Floracut.FloracutEffect。可调用 Play()、Pause()、Resume()、Seek(秒数) 和 Stop()。Seek 会暂停并定位，不补发事件。向前自然播放时才发出下列事件。
• Cut(int index) 传递 0–9 的序号。偶数为叶刃，奇数为花瓣刃。
• Bloom() 在 3.24 秒触发一次终击。
低帧率下会依时间顺序派发本帧经过的各个事件。Loop 每轮重发。没有内置的生命值、敌人查找或伤害判定。根据项目规则接入受击特效或战斗逻辑。示例代码可放入自己的 MonoBehaviour 中。

    [UnityEngine.SerializeField] Floracut.FloracutEffect fx;

    void OnEnable()
    {
        fx.Cut += OnCut;
        fx.Bloom += OnBloom;
    }

    void OnDisable()
    {
        fx.Cut -= OnCut;
        fx.Bloom -= OnBloom;
    }

    void OnCut(int index) { UnityEngine.Debug.Log("第 " + (index + 1) + " 刀"); }
    void OnBloom() { UnityEngine.Debug.Log("花开终击"); }

性能与制作
Quality 调整轨迹和碎片数量。Intensity 调整整体可见度。Speed 修改速度。Unscaled Time 可使特效忽略游戏慢动作。默认播放结束后清空粒子，勾选 Disable On Finish 可在结束时停用根对象以便复用。
叶刃和花瓣刃使用运行时生成的弯曲网格。弧光和阵纹使用平面网格，碎光和拖线使用交叉面片，光晕与星芒使用 Billboard。材质为 Built-in Shader，保留深度测试。贴图作为数据采样，请保留随附的导入设置。Editor 目录负责预览面板和可选菜单。默认路径下可使用 Tools > Floracut > Create Native Prefab Copy 在本机重新生成副本，不会覆盖原件。
已使用 6000.6.10 参考程序集检查运行时代码编译。未在目标 Unity 编辑器中进行实际导入、着色器编译或实机帧率测试。
