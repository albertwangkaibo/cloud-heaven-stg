# 弹种注册表

实际资源：Assets/STG/Data/Danmaku/Registry.asset。来源全部为Void dancer / Shot_01.png；尺寸为世界单位，透明外缘不计碰撞。

|ID|弹型|视觉宽×高|判定形状|核心半径|胶囊半长|旋转|混合|动画|默认运动|
|---|---|---|---|---|---|---|---|---|---|
|SmallOrb|小玉|0.2 × 0.24|Circle|0.045|0|Velocity|Alpha|静态PNG（支持帧数组）|Linear（机制可覆盖）|
|MediumOrb|中玉|0.2 × 0.24|Circle|0.045|0|Velocity|Alpha|静态PNG（支持帧数组）|Linear（机制可覆盖）|
|LargeOrb|大玉|0.58 × 0.58|Circle|0.18|0|Velocity|Alpha|静态PNG（支持帧数组）|Linear（机制可覆盖）|
|Rice|米弹|0.2 × 0.24|Capsule|0.045|0.045|Velocity|Alpha|静态PNG（支持帧数组）|Linear（机制可覆盖）|
|Scale|鳞弹|0.2 × 0.24|Circle|0.045|0|Velocity|Alpha|静态PNG（支持帧数组）|Linear（机制可覆盖）|
|Needle|针弹|0.12 × 0.36|Capsule|0.027|0.045|Velocity|Alpha|静态PNG（支持帧数组）|Linear（机制可覆盖）|
|Amulet|札弹|0.2 × 0.24|Capsule|0.045|0.045|Velocity|Alpha|静态PNG（支持帧数组）|Linear（机制可覆盖）|
|Star|星弹|0.2 × 0.24|Circle|0.045|0|Spin|Alpha|静态PNG（支持帧数组）|Linear（机制可覆盖）|
|Butterfly|蝶弹|0.32 × 0.26|Circle|0.045|0|Velocity|Alpha|静态PNG（支持帧数组）|Linear（机制可覆盖）|
|Flame|火焰弹|0.21 × 0.3|Circle|0.045|0|Velocity|Alpha|静态PNG（支持帧数组）|Linear（机制可覆盖）|
|Ice|冰晶弹|0.2 × 0.24|Capsule|0.045|0.045|Velocity|Alpha|静态PNG（支持帧数组）|Linear（机制可覆盖）|
|Laser|激光|0.12 × 2|Segment|0.05|0|Velocity|Alpha|静态PNG（支持帧数组）|Linear（机制可覆盖）|

激光的Segment半径0.05对应有效宽0.1；预警线宽0.025但预警无伤害。米/针/札/晶体用胶囊扫掠；大小玉/星/蝶用圆实体核。当前正式混合均Alpha，不用过量加色模糊遮挡实体。
完整切片矩形与源文件路径见Assets/STG/Documentation/DanmakuSources/slices.json。
