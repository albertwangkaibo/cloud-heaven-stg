# 東方縉雲異聞 · Boss 表情立绘 V3

包含青筠、黛泠、丹霞、云翎、缙华、渝川六名原创Boss。
每人六张独立512×512透明PNG：neutral（普通）、happy（高兴）、angry（生气）、surprised（惊讶）、smug（得意）、defeated（战败）。
每人另有一张1536×1024三列两行总表，按512×512切片。
所有表情来自本轮各角色独立生成的六格原图，而非人物介绍板裁切。整理仅切片、微量透明通道清理，无插值放大。
部分新造型与早先V2草稿有所不同；同一角色应整套替换，不要混用不同版本。
各差分构图大体一致，但不是共享精确分层底图，切换时仍需检查头部细微位置变化。
本包是剧情立绘，不含战斗动画，尚未在Unity实际运行验证。

## Unity / Codex
1. 将六个角色目录放入 Assets/Art/Portraits/Bosses/。
2. 优先使用独立PNG；立绘使用 Sprite (2D and UI)，Sprite Mode Single，Alpha Is Transparency 开启；需要显示柔和手绘边缘时使用 Bilinear，不要套用像素精灵的Point Filter。
3. 统一 RectTransform 尺寸、锚点、Pivot，保持原比例，按表情ID切换Sprite。不要使用每张图的内容边界改变显示尺寸。
4. 如使用总表，Grid By Cell Size 512×512，Offset/Padding均0，统一Pivot。
5. 更新角色选择、Boss登场对话、战后对话和符卡切入的角色资源配置，不改变战斗碰撞体。
6. 检查透明边缘、表情对应及对话切换是否抖动。所有美术为AI生成资源，记录来源并保留东方Project非官方同人标注。
官方同人规范：https://touhou-project.news/guideline/
Unity切片参考：https://docs.unity.com/en-us/engine/6000.0/manual/unity2d/sprite/use-editor
