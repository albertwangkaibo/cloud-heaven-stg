# UI 与月路美术接入

生成素材 MoonRoad.png 由本次 OpenAI ImageGen 开发阶段生成，2026-12-03，提示为月下山路、竹影与重庆山间驿站。无第三方图片输入。文件在 Resources/STG/Remake，运行时本地加载。用于第一关与选人背景。既有角色与音乐来源继续查阅 ASSET_MANIFEST.md 和 MUSIC_MANIFEST.md。

SixJourneys.png 同由本次 ImageGen 生成，六格依次为竹海、黛湖、山寺、狮峰、九峰、嘉陵夜村。Unity 使用 Sprite 切片接入六关，不在游戏运行时请求图像服务。原始图保存在本地生成目录，正式图已复制进工程。

## 新选人全身立绘 · 2026-12-03

ReimuStanding.png 与 MarisaStanding.png 使用本次 ImageGen 生成。灵梦沿用现有项目独立半身稿作为身份参考，魔理沙沿用项目旧形象并以新灵梦稿统一画风。两图均为 1024×1536 RGBA，本地抽样确认存在透明区域及不透明角色核心。参考原图的来源记录继续保留于既有素材清单。

新图用于 CharacterProfile.selectionPortrait。该字段为空的旧角色继续使用其原 portrait。选人用静态全身立绘，对话及战斗表现仍由原角色资源配置负责。生成图的帽、发饰、鞋与道具已在 Unity 选人页实际查看。未为新站姿绘制独立眨眼差分。
