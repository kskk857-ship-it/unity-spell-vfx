熔狱喷泉 · Caldera
Unity 6000.6.10f1 | Built-in Render Pipeline | Shuriken

一、放置
使用 Assets > Import Package > Custom Package 导入 Caldera-BuiltIn.unitypackage 全部资源，或将 ZIP 中的 Assets 合入工程，保留 .meta。任选一种方式即可。Caldera 不依赖其他特效包、第三方插件、后处理或场景灯光。
将 Assets/Caldera/Caldera.prefab 放在地面中心，局部 Y 轴向上。地面在 Y=0 时可放置在 (0,0.01,0)。作为地面技能，建议以世界坐标实例化。若挂到移动物体下，整个熔池及伤害范围都会跟随。
根节点等比缩放会同步改变画面与灼烧区域。选中实例后，场景 Gizmos 的橙色环表示判定边界。法阵尖角、火星和飞溅可超出边界。底面为局部 XZ 平面，熔岩按预设抛物线回落，不采样地形或进行物理碰撞。坡面上可手动让局部 Y 轴对准地面法线。
进入 Play 会自动播放。选中根节点使用播放面板，可重播、暂停、拖动时间轴及分阶段预览。时序由随包脚本编排，单独播放子粒子系统看不到完整效果。固定预览机位可放在相对 (3,7.5,-13)，看向 (0,2.55,0)，相机垂直视场角约 39°。深色场景和线性色彩空间下层次较清楚。

二、灼烧判定
每个敌人的根对象仅挂一次 CalderaBurnTarget。默认用该对象的世界坐标判定。若角色原点偏高，指定 Feet 为脚下的 Transform。无需 Collider、Rigidbody 或指定 Tag。
选择 CalderaEffect 的 Enemy Layers，包含敌人受击组件所在的 GameObject 图层。默认所有图层中已挂接并启用 CalderaBurnTarget 的对象均会受影响。不要给友方挂接该组件，或将友方图层排除。多个独立熔池分别结算。
默认在特效时间 2.0 秒发生首次落地，直至 6.0 秒前每 0.5 秒判定一次，共 8 次。每次 Damage Per Tick 默认 8 点。每次重新检查敌人的脚点，判定区为局部半径 3.2、Y 在 -0.35 到 1.8 之间的圆柱。离开则不再受伤，重新进入后从下一次判定恢复。多个碰撞体不会导致重复结算。喷射阶段和残烟阶段没有伤害。
Use Local Health 默认开启，自动扣除组件里的 Health，最低为 0。默认 100 点生命在全程灼烧后剩 36 点。On Burn(float) 传递本次配置的伤害量，On Depleted 在生命降至 0 时触发一次，不自动销毁对象。使用对象池时复活需自行重置 Health。
已有战斗系统时关闭 Use Local Health，将 On Burn 的动态 float 参数绑定到项目已有的扣血方法。此时组件只转交伤害，不管理生命与死亡。可在代码中使用 target.onBurn.AddListener(TakeFireDamage)，注意在解绑时调用 RemoveListener。仅需视觉时，关闭特效根节点的 Burn Enabled。
Loop 每轮重新结算。Seek(seconds) 只跳转并暂停，不补发伤害，Resume() 后从下一个判定点继续。重播会重新触发伤害。Speed 和 Unscaled Time 同时影响动画和灼烧时钟。若帧跨度越过多个判定点，将使用本帧目标位置逐次结算。视觉预览时请关闭 Burn Enabled 以免影响场景中的敌人。

三、参数与资源
根脚本 Caldera.CalderaEffect 提供 Play、Pause、Resume、Seek、Stop 和 ContainsPoint(worldPoint)。时长 7.2 秒。Quality 调整飞溅、余烬、尾流及烟雾密度，伤害与画质无关。Intensity 只改变画面。Disable On Finish 可在播放结束时停用根对象，默认保留空实例以便复用。
九层 Shuriken 由 SetParticles 驱动。Crust 为熔岩地表，Sigil 为火印，Wave 为冲击波与范围环，Flame 为火舌，Flow 为岩浆尾流，Bomb 为熔岩块，Halo 为辉光，Smoke 为烟团，Ember 为余烬。点状粒子用 Billboard，地面及火流使用运行时生成的平面和交叉面片。贴图按数据采样，应保留随包导入设置。内置管线专用 Shader 使用 UnityCG.cginc。
保留默认路径时，可选用 Tools > Caldera > Create Native Prefab Copy 在本机 Unity 内重新生成默认 Prefab 副本，不覆盖原件。
运行时代码已用 6000.6.10 UnityEngine 参考程序集做编译检查。画面预览由同一套时序代码和贴图离线渲染，加入轻微辉光和机位移动。未在指定 Unity 编辑器中实测导入、Shader 编译或运行帧率。
