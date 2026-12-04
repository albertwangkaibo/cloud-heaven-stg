# 東方縉雲異聞：清晰像素敌机素材

- 竹叶妖精：本轮独立生成，四帧振翅。
- 灯火妖精、黛湖妖精、山风妖精：竹叶妖精的明确换色变体，共用原始振翅动作。
- 灯璃：本轮独立生成的四帧悬浮动作。
- 未完成其他六名 Boss 的独立重绘；不包含旧设定板裁切素材或错配的自机图。
- 每个目录含4张透明PNG、1张等格PNG帧表、1个四帧GIF。
- 普通妖精：96×96/帧；灯璃：128×128/帧。
- 原始素材为AI生成像素风图像；整理时去除离散噪点、统一裁切与缩放，使用最近邻采样，未声称是逐像素手工绘制。
- GIF 已验证帧数及画布，尚未在实际Unity工程运行验证。

## Unity导入
1. 复制各敌人文件夹至 Assets/Art/Sprites/Enemies/ 或 Bosses/。
2. PNG帧表设 Texture Type: Sprite (2D and UI)、Sprite Mode: Multiple、Filter Mode: Point、Compression: None。
3. Sprite Editor > Slice > Grid By Cell Size：妖精96×96，灯璃128×128；Offset与Padding均0；统一Center Pivot。
4. 依帧序建立Animation Clip，妖精约7.7 FPS、灯璃约8.3 FPS，Loop Time开启。
5. 保持现有Collider2D和弹幕发射点，不依精灵外边界自动重设判定。
6. 颜色变体可以关联不同敌人行为与弹幕；GIF用于预览，Unity实际使用PNG。
7. 保留AI生成记录与东方同人标注，实际运行检查透明边缘、缩放、位置和动画。
Unity官方切片说明：https://docs.unity3d.com/cn/2023.2/Manual/sprite-automatic-slicing.html
