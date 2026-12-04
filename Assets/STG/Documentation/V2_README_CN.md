# 東方縉雲異聞 · 六名 Boss 人物素材补充包 V2

本包补充青筠、黛泠、丹霞、云翎、缙华、渝川。

## 资源实际状态
- 青筠：独立生成的四种半身表情（普通、得意、惊讶、生气），统一画布，可作为正式候选。
- 其余五名：从本轮生成的设定画稿中裁切、去背景的单张半身立绘，原始尺寸约200×260像素；640×768文件仅为统一画布与放大，并没有增加真实画面细节。部分衣袖或发丝在原图边缘已经被截断，边缘仍需人工检查。尚无这五人的独立高清表情差分。
- 六名角色的动画：从生成画稿提取四个不同小人姿势，统一中心、加轻微悬浮位移，分别导出真实四帧循环GIF、四张透明PNG和512×128帧表。原始小人分辨率较低，属于候选素材，不是完整的待机/施法/受击动画组。
- preview.jpg是预览，不是游戏素材。
- 所有图为AI生成或其裁切整理，没有使用原作游戏素材。未在实际Unity工程中验证。

## Unity 使用
1. 先保留可运行的旧工程，将各角色目录复制至 Assets/Art/Bosses/。
2. Portraits/neutral.png 为标准640×768透明画布；青筠的四种表情可分别绑定。
3. Animation/hover_4x1.png 为512×128 PNG，Texture Type=Sprite (2D and UI)，Sprite Mode=Multiple。
4. Sprite Editor 选择 Grid By Cell Size，128×128，Offset和Padding为0；统一中心Pivot。
5. 按从左到右的顺序建立4帧Hover动画，约7 FPS，Loop Time开启。GIF仅供预览，Unity实际使用PNG帧表。
6. 碰撞器与显示精灵分离，不要随着悬浮动画改变判定点。
7. 逐个检查透明边缘、人物比例、像素采样、表情切换，发现问题先回退。
8. 继续保留非官方同人标注及AI美术记录。东方官方二次创作规范：https://touhou-project.news/guideline/
9. Unity Sprite Editor 指南：https://docs.unity3d.com/cn/2022.3/Manual/sprite-editor-use.html
