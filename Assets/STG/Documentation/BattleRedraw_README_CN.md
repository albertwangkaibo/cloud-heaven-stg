# 東方縉雲異聞 · Boss 战斗像素动画重绘包

## 实际内容
- 青筠、丹霞、云翎、缙华、渝川：各一套独立生成的四帧悬浮战斗动画。
- 青筠另有可选吹笛施法动作，造型与待机存在少量差异，建议试用后决定是否接入。
- 每套标准动画包含4张128×128透明PNG、512×128横向帧表、循环GIF。
- HighRes目录包含相同动作的256×256版本及1024×256帧表，并非额外的独立动作。
- 三面黛泠的独立生成失败，本包不含黛泠，不应用错配角色或低清设定板替代。
- 图像为AI生成像素风素材，已修复生成时的错误网格切片、统一帧位置与尺寸、清理边缘小碎片；最近邻缩放。所有GIF均有真实的四种生成姿势，而非单张图片平移。
- 渝川战斗造型持折扇，立绘持盖碗茶；可视作战斗用道具与剧情道具的区别。缙华战斗造型发色比V3立绘偏浅。其余细节也可能与立绘有差异。
- 未在实际Unity工程中运行测试。

## Unity导入
1. 复制五个角色目录到 Assets/Art/Sprites/Bosses/，保留旧资源作为回退。
2. 使用标准 *_Hover_4x1.png。Texture Type=Sprite (2D and UI)，Sprite Mode=Multiple，Filter Mode=Point，Compression=None，关闭Mip Maps。
3. Sprite Editor > Slice > Grid By Cell Size，128×128，Padding=0，Offset=0，Center Pivot。256px版本另行按256×256切片，不要同时绑定两套。
4. 从左到右建立四帧动画，Loop Time开启，约7 FPS。
5. 在现有Prefab的子视觉对象上设置SpriteRenderer和Animator，不改变Boss逻辑、碰撞器、弹幕发射点、对象池或难度。
6. GIF仅供预览，游戏播放PNG Sprite动画。
7. 检查实际显示比例、透明边缘和帧间一致性；确认符卡、对话和结算不受影响。
8. 更新AI美术记录。不要把未完成的黛泠标记为完成。
Unity官方切片说明：https://docs.unity3d.com/cn/2023.2/Manual/sprite-automatic-slicing.html
