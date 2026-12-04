# 《西行停云驿～Cloud Heaven》战斗表现与数值研究

## 设计研究

| 主题 | 阅读内容与本作取舍 |
| --- | --- |
| 核心体验 | Boghog 从玩家该往哪里移动切入关卡设计。Sparen 的 A2 用同一轨迹对照有方向的弹形与圆弹，说明观看图案与识别危险可以同时成立。本作让移动、射击与收取道具各自给出可辨识的反馈。 [Boghog · Level Design](https://shmups.wiki/library/Boghog%27s_bullet_hell_shmup_101#LEVEL_DESIGN) · [Sparen A2](https://sparen.github.io/ph3tutorials/ddsga2.html) |
| 自机手感 | TH06 的 `FireSingleBullet` 按自机和火力分配发射配置，移动表分别处理高速与低速。灵梦的中央散弹和侧翼追踪在两种速度下都可用，Shift 同时收窄正面扇角与侧翼起射位置。魔理沙继续用星弹与贯穿激光，保留不同走位收益。 [TH06 Player.cpp](https://github.com/GensokyoClub/th06/blob/master/src/Player.cpp) |
| 数学与空间 | A3 以环、扇、叠组装子图案。第 10 课区分轨迹转向与贴图旋转。本次中央扇形按固定角步长对称布置，侧翼御札按固定角速度追近目标，贴图随当前航向旋转。敌弹沿用上一轮逐符的主招与应答。 [Sparen A3](https://sparen.github.io/ph3tutorials/ddsga3.html) · [角速度与曲线激光](https://sparen.github.io/ph3tutorials/ph3u1l10.html) |
| 难度与路线 | Shmupindex 的开发索引指向 Sparen 对时域与空间密度的区分。THBWiki 的资料目录将固定弹、自机狙与组合躲法分别组织。检查本作时看整段最小净空、危险停留时间和路径速度，落到正式判定重放。 [开发索引](https://shmupindex.com/dev) · [THBWiki 资料目录](https://thwiki.cc/东方ProjectSTG基础百科) · [Boghog · Lanes](https://shmups.wiki/library/Boghog%27s_bullet_hell_shmup_101#Lanes) |
| 道中编排 | Taisei 一面脚本的 `burst_fairy` 先进入、等待、发射，再沿出场方向加速撤离。`circletoss_shoot_circle` 和 `circletoss_shoot_toss` 分担空间占领与瞄准压力。Danmokou 的教程用一次实际编队示例演示进场、延迟可伤与瞄准扇。本作给现有侧切飞使、定点控场和炉火重敌不同的轮廓，投入 12 个波次定义。 [Taisei 一面时间轴](https://raw.githubusercontent.com/taisei-project/taisei/master/src/stages/stage1/timeline.c) · [Danmokou 实例脚本](https://dmk.bagoum.com/docs/articles/tstages.html) |
| Boss 与阶段 | Taisei 的一面 `AttackInfo` 将名称、HP、时限、攻击任务和符卡背景绑定，练习模式单独挂指定攻击。Danmokou 教程展示了时间到后的任务停止与清屏。本作在真实 `Step` 中复核旧世界清理，符卡倒数进入最后 5 秒后加入提示音。 [Taisei Stage 1](https://github.com/taisei-project/taisei/blob/master/src/stages/stage1/stage1.c) · [Danmokou 阶段与关卡](https://dmk.bagoum.com/docs/articles/tstages.html) |
| 资源与计分 | TH06 道具代码把火力阈值、满火力后的道具得分与升档反馈分开。Taisei 的 `collect_item` 把自动吸取速度与生效时机分开。本作从 1.00 开局，单个 Power +0.04，4.00 封顶。Miss 扣 0.42，补掉四枚可拾取的标准 Power。续关恢复 2.00，保留原有决死窗口、残机、Bomb、得分及路线规则。 [TH06 ItemManager.cpp](https://github.com/GensokyoClub/th06/blob/master/src/ItemManager.cpp) · [Taisei item.c](https://github.com/taisei-project/taisei/blob/master/src/item.c) |
| UI 与声音 | 采用窄战场和右侧固定情报栏，用旧金直角线、朱红分档与书法驿名组织信息。选机页说明两种武器在 Shift 前后的实际行为。射击、擦弹和道具是短音，升档、重敌击破与最后 5 秒具有各自的反馈。thpatch 图像页本次网页工具未能读取，原作行为参照本地与公开 TH06 代码。 [thpatch 图像索引](https://www.thpatch.net/wiki/Th06/Images/zh-hans) · [TH06 Gui.cpp](https://github.com/GensokyoClub/th06/blob/master/src/Gui.cpp) |
| 四档难度 | Taisei 在同个入场机制中分别调等待、扇宽和速度。本作四档继续走各自的数据档，按正式模拟检查每档路线。 [Taisei 一面时间轴](https://raw.githubusercontent.com/taisei-project/taisei/master/src/stages/stage1/timeline.c) |
| 性能与完成度 | LuaSTG-Sub 的池明确区分批量更新、渲染和碰撞，Danmokou 的关卡示例把发射器挂在场景或角色生命周期内。本作复用敌弹和外观对象池，保持 120 Hz 的正式判定。本轮测得路径及对象池耗尽次数，图形帧时和真人完整通关留待专项测试。 [LuaSTG-Sub 对象池源码](https://github.com/Legacy-LuaSTG-Engine/LuaSTG-Sub/blob/master/LuaSTG/LuaSTG/GameObject/GameObjectPool.cpp) · [Danmokou 实例](https://dmk.bagoum.com/docs/articles/tstages.html) |

## 美术与声音

灵梦、魔理沙各为 64×64 像素单元。每机有四帧悬停、四帧左倾，右倾使用镜像。施法使用三张源姿势，受击与败退使用同一源姿势做轻微位移。沿用正式固定步飞行状态切换。道中加入金笺飞使、雾湖水母和铜炉灵，每种有四帧循环。既有编队的路径和弹型负责战术区分，剪影和颜色负责让玩家提早认出来。

原合成脚本重做了两机连射、擦弹和拾取，补做末五秒倒数音。Kenney 的 `powerUp4.mp3` 用于火力到达整数档，`Audio/explosionCrunch_002.ogg` 用于重敌和道中守击破。两段外部音频转成单声道 PCM、裁短并做尾部淡出。作者发布页均标明 CC0，压缩包附带原说明存于 `LICENSE_SNAPSHOTS`。 [Kenney Digital Audio](https://kenney.nl/assets/digital-audio) · [作者公开存档与 CC0](https://opengameart.org/content/63-digital-sound-effects-lasers-phasers-space-etc) · [Kenney Sci-Fi Sounds](https://kenney.nl/assets/sci-fi-sounds) · [作者公开存档与 CC0](https://opengameart.org/content/sci-fi-sounds)

ChipTone 提供了短音合成和分层的参考。效果音 Lab 的短斩击、魔王魂的系统确认音与魔法分类帮助比较清脆瞬态和长尾。Freesound 与 itch.io 用于查找及比较授权信息。正式新增外部音频均来自上列两个有明确许可证的 Kenney 包。 [ChipTone](https://sfbgames.itch.io/chiptone) · [効果音ラボ](https://soundeffect-lab.info/sound/battle/) · [魔王魂](https://maou.audio/se/) · [Freesound](https://freesound.org/) · [itch.io 弹幕音效索引](https://itch.io/game-assets/tag-bullet-hell/tag-sound-effects)


## 验证

- **路径搜索**　Unity 2022.3.62f3c1，24 个 Boss 阶段加七关道中。Easy、Normal 各三个起点，Hard、Lunatic 各一个起点，跨 2711、7907 两个种子。248 个覆盖用例均为 PATH_FOUND。全表最小净空 0.0352 世界单位，最大路径速度 1.90 单位/秒。CSV 带每例危险停留时间，轨迹逐步记录位置与输入。
- **正式生存回放**　24 个 Normal Boss 阶段和七关道中均在无敌关闭、无 Bomb 的正式逻辑下回放。观察到零中弹、零对象池耗尽和阶段清理通过。另以白云竹海连续接战三阶段，检验过渡、渲染匹配和路径起点衔接。
- **输出与资源**　两个机体分别对 17 张符卡做满火力跟随输出，两机均能进入至少一个内部变化。42 次 Normal 道中资源模拟覆盖两机、七关及低火力、满火力和一次 Miss 恢复三组条件。脚本均推进到 Boss 交接且对象池耗尽为零。针对一次 Miss 的试验中，白云竹海结束火力为灵梦 1.54、魔理沙 1.22。这项试验开启了调试保护，固定的目标选择与拾取策略偏向灵梦的追踪覆盖。
- **界面、操作与续关**　截图检查白云竹海 HUD、自机、两类友方弹和飞使。37 项整合检查、28 项道中检查、30 项续关检查通过，其中包括 75 次拾取到封顶、暂停冻结动画、Shift 真判定点和原续关流程。声音验收包括 Unity 导入、触发逻辑与素材许可核对。听感、人类通关及帧时本轮待验收。

结果与截图在 [Verification/Combat](Verification/Combat)。路径和固定步统计以正式逻辑步为单位。
