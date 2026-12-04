# 道中设计规范与架构

现行调整见 [弹幕与道中多样化](DANMAKU_VARIETY.md)。

本轮保留原引擎、七关、Boss多阶段符卡、12弹种、Bomb与统一UI。`StageDefinition.timeline`取代原每4.3秒一队的循环表；旧waves保留供短程挑战回退，正式关卡使用独立StageTimeline。

## 旧版审查
原七关道中时长64/84/88/94/100/108/102秒，编队13–23队、总敌43–99。刷怪时刻统一2+4.3n，路径0–4循环、攻击0–4每两队轮换；敌人视觉因关卡换色，实际机动/弹幕结构高度重复。每敌固定P1/Point1，每15击破补Bomb，缺少按角色价值分配和道中守。旧表完整统计见`Verification/StageBefore.json`，旧路径/攻击实现及数据已备份。

## 正式模型
`StageEnemyDefinition`分别定义身份/profile、StageRole、StagePath、四难度StageLevel与掉落；`StageEvent`定义编队、出现时间、道中守/等待退出、奖励与描述；`StageWorld`固定120Hz同时模拟敌机、发射器、子弹、预警激光和中Boss阻塞。`CloudHeaven.Stage`映射到既有32敌/1800弹/160道具池及注册表，不为每弹创建刚体。搜索复制整段StageWorld，使用同一发射、运动、碰撞与边界。

行为库12类：快穿单发、锁向狙、固定扇、曲线侧入连续弯弹、重妖精短狙/环轮替、阵型错位扇、双位置驻留子发射点、单次四向爆裂母弹、1.65秒预警激光、驻留大玉控制、无攻击奖励队、精英短组合。召唤型当前是子发射点，不是独立可击破召唤角色；不把它声称为另一个Boss。

路径Down/Across/Diagonal/Sine/SCurve/Bezier/Arc/StopExit，编队Line/V/Mirror/SemiCircle/Cross；路径只读age，没有渲染帧随机数。敌人Entry/Attack/Leaving状态可读，0.75–1秒入场停火，出生距离自机<1.2跳过；半径0.22接触，敌弹由已注册实体核心判定。没有永久追踪敌弹。

每关固定10个手工事件，各自时间/角色次序/路径/弹型不同；主题与全部事件见`STAGE_TIMELINES.md`。道中守复用当前关Boss现有战斗图，作为短暂先行遭遇，不新增剧情人物。道中守出现主时间轴暂停，敌弹及敌机自己的age继续；击破提前释放或12秒超时退场，正常Boss仅在stage clock达到时限且不再等待时进入，避免重叠。没有通用击破后无限补刷；快速击破的收益是少承受攻击、提前结束等待并获得一次掉落。

## 节奏/掉落
开场快/固定引导 → 路径/阵型变化 → 奖励缓冲 → 道中守 → 新机制 → 熟悉机制高潮 → 最后回收后接Boss。各关使用不同时间点及角色组合；最后事件寿命与Boss清场保证最终接战前有有限收束，不声称每关恰好5秒完全空场。

普通敌P1/Point1，奖励敌P3/Point4，道中守P5/Point7/Bomb1，精英高分与Point3。每敌用rewarded标记防重掉；关卡补给单次标记。沿用既有整枚残机/Bomb，没有擅自新增碎片或F点。Miss后P损失60、散4P，低火力测试必须与满火力、真实Miss后的恢复分别记录。

控制总敌≤14、总弹≤80/100与实体面积2.2，子发射点和母弹生成受出生预算约束；预警激光上限由本队角色/间隔控制。四难度分别配置数量、HP、间隔/速度，不用全局倍率同时放大。攻击越复杂就限制同屏敌数或留更大间隔，不能因道中守超时和Boss同时出现。

## 美术与开发工具
沿用现有授权背景/角色/弹图，新增两层低透明度纹理UV偏移形成浅视差，保持战斗实体高对比；当前是既有单幅背景的有限视差，非完整新画多层地景或3D轨道。击破复用星形纹理短消散和Hit短音，入场沿用飞行动作。BGM入场、标题、中Boss提示保留；没有逐拍音乐同步或新作曲。

F6道中工具：选关/事件、跳到道中守事件或Boss、R重试，固定逻辑种子、时间/事件/敌数/弹数显示，暂停单步、Power和无敌调试、最后一命Continue。跳段使用开发者练习及从开场快进，禁止写正式计分/解锁；正式验证从完整开场跑，不能只测单队。F9原符卡工具保持。

## 长期验收规则
新增关卡必须先写主题、标志编队、每队躲法、奖励、超时出口和四难度配置。全段路径搜索含旧弹交接、中Boss等待/超时、接Boss；记录失败为NEEDS_ADJUSTMENT，不把无敌资源模拟当生存证明。至少一关真实输入重放关闭Bomb/无敌，验证渲染与模型；低火力/满火力/真实Miss后输出测试单列。Continue须保留游标与守关状态，重复伤害/重入不重复奖励。每次交付运行、截图或采样动画，注明真人/硬件性能/资源缺口。

## 研究来源
- THBWiki STG术语：https://thwiki.cc/游戏攻略/STG术语（续关/1CC术语参考，本作自定义Credit值）
- Sparen设计目录：https://sparen.github.io/ph3tutorials/danmakudesign.html
- Lesson23：https://sparen.github.io/ph3tutorials/ph3u3l23.html（Stage协调敌人、音乐、道中守/Boss的分工）
- Lesson28：https://sparen.github.io/ph3tutorials/ph3u3l28.html（敌人与子发射器职责/生命周期）
- Guide A3：https://sparen.github.io/ph3tutorials/ddsga3.html（空间结构与子图案组合）
- Guide A4：https://sparen.github.io/ph3tutorials/ddsga4.html（微移/大范围走位与时间/空间密度）

已主动读取上述页面，下载主要参考页快照在父目录开发记录/StageResearch；借鉴职责分离、负空间和密度调度，不复制源码或原作素材。
