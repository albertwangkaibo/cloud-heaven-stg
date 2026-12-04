# 2026-12-02 标题美术与字体
用户新AI插画：ChatGPT Image 2026年12月2日 12_03_39.png，完整4:3主背景，宽屏柔化延展/雾层派生，原件保留。未将外部作者图用于AI训练或编辑。
Ma Shan Zheng字体：Google Fonts ofl/mashanzheng；Cormorant Garamond：Google Fonts ofl/cormorantgaramond，二者OFL。实际字体/许可/原始URL哈希见TITLE_FONT_RECORDS.json。Noto原OFL继续适用。TMP Essentials为Unity官方包导入，保留其许可/ReadMe和GUID。
字体字形未改为“东方”前缀，当前正式名西行停云驿～Cloud Heaven；详细图层与编辑TITLE_REDESIGN.md。

# 2026-12-02 当前配乐更新
当前全部BGM来自用户提供的九首录音；七位Boss使用七首不同曲目：灯璃/豚乙女《幻想のサテライト》，青筠/Dark PHOENiX《竹取飛翔》，黛泠/CROW'SCLAW《Over The Lake, Over The Rainbow》，丹霞/彩音 ～xi-on～《Ancient Temple》，云翎/Demetori《Mysterious Mountain》，缙华/IOSYS（minami）《Eternal Fantasia》，渝川/Senya《色は匂へど散りぬるを》。标题Foxtail、校园道中3L，道中可与Boss共曲。两首新增MP3由用户提供并明确确认已授权。旧素材站BGM已退出Assets，详MUSIC_MANIFEST.md。

# 素材当前优先清单
本轮三包均由用户提供并明确要求导入：
- Jinyun_Boss_Portraits_V3：36张独立512透明六表情，Assets/Art/Portraits/Bosses/V3；Qingjun源ID映射Qingyun既有ID。
- Jinyun_Boss_Battle_Animations：五Boss标准128四格、青筠额外吹笛；Assets/Art/Sprites/Bosses/BattleRedraw，7FPS/Point/无损。黛泠缺新稿，保持原角色V2精灵。
- Jinyun_EnemySprites_Clean：四妖精96四格、灯璃128四格，分别7.69/8.33FPS；Assets/Art/Sprites/CleanEnemies。换色共用翼动画如原README明确标注。
三包原README/manifest已实际读取，原包完整放桌面西行停云驿/原始素材/。原包标unity_tested=false不被篡改，项目实测结果另列。GIF仅预览，运行PNG；没有执行原包程序。
来源均标用户提供AI图，未擅称外部作者手绘或官方原作图。36差分与五战斗造型比较见CHARACTER_QUALITY.md。全部输入文件和活动PNG哈希见ASSET_HASHES.json。

背景：校园、寺外、湖面从用户AI图20_01_37中纯背景区域裁切并调暗/缩放；山顶/江境复用已有许可山景候选。没有将整板作为人物贴图。
弹幕/图集：Ryann Thierry MKII、Void dancer，旧许可沿用；字体Noto OFL；原始外部许可见Documentation/LICENSE_SNAPSHOTS和ASSET_MANIFEST_HISTORY.md。
未新增购买、未抓取音乐平台、未把外部作者立绘送AI模型训练。つくね式、masano候选无变化，本轮未下载或混用。五首用户MP3许可仍依据用户确认，详见MUSIC_MANIFEST.md。
# 白云竹海战场新增素材 · 2026-12-04

| 文件 | 来源与项目内用途 |
| --- | --- |
| `Assets/STG/Resources/STG/Remake/BambooLeaf.png`、`BambooBud.png` | 用内置 OpenAI ImageGen 生成无输入参考图的独立透明图集，经分格裁切、边缘修整和缩放。分别用于「千竹回廊」主题弹和应答弹。 |
| `Assets/STG/Resources/STG/Remake/BambooSpark.png`、`BambooFoliage.png` | 同图集剩余两格，分别接入白云竹海普通敌机和重型／道中守的击破效果。 |
| `Assets/STG/Resources/STG/Audio/Combat/*.wav` | 十段项目原创程序合成声，44.1 kHz 单声道 PCM。合成源为 `Verification/generate_bamboo_audio.py`，无采样。 |

图集提示词使用“透明背景、等距 2×2、手绘墨边与暖色纸纹、上指青竹叶、上指象牙芯短芽、细金星芒、三片青金竹叶”。生成文件在本机 ImageGen 记录 `01a24091-2bc4-74b0-bd6e-913f563bd3c9`。本节新增素材按项目内原创生成素材登记并随工程使用，没有第三方原画、音频采样或另附第三方素材许可。反编译仓库的 CC0 声明单独记录于 [TH06 参考](TH06_REFERENCE.md)。

生成输出与 OpenAI 之间的权属按服务使用条款的 Content 章节处理。[OpenAI Terms of Use](https://openai.com/policies/terms-of-use/#content)


## 2026-12-04 黛泠战斗帧与弹型

DailingBattle.png 由内置 OpenAI ImageGen 使用工程内黛泠 V3 中性立绘作为身份参考，生成 4 列 3 行透明图集。保留月牙、双发带、蓝紫湖纹裙和金柄镜，裁成 12 个 128×128 统一战斗单元并用点采样导入。替换正式悬浮、施法、受击和败退动画的帧引用。生成记录 exec-6607b6ce-4f7d-49ec-961f-edaf868783be.png。

BronzeCoin、JadeArrow、DewDrop 与 EmberSeed 是内置 OpenAI ImageGen 生成的 2×2 独立透明像素图集。裁切原始透明通道并以 40 像素高作运行贴图，不使用附图里的示意图作为贴图。生成记录 exec-5feef02a-9dab-4e9c-a924-d78fee58cf4a.png。

上述图集用于本工程。生成输出的权属记录见 [OpenAI 服务条款](https://openai.com/policies/terms-of-use/#content)。两首 MP3 的随游戏分发许可按用户确认另见 [音乐清单](MUSIC_MANIFEST.md)。

## 战斗实装 · 自机与道中敌机

- 灵梦与魔理沙的 `Assets/Art/Sprites/Players` 旧图集路径内替换为新像素姿势，并复用其导入设置和本地文件 ID。两种悬停、侧倾、施法与受击动作用到项目现有角色立绘作视觉参考。
- `Assets/Art/Sprites/CleanEnemies` 新增 `CourierCrane.png`、`MistJelly.png`、`HearthWisp.png`，来源是独立生成的三行透明图集。
- 本轮重新合成 ReimuShot、MarisaShot、Graze、Pickup 和 TimeWarning。PowerUp 和 HeavyDown 来自 Kenney。原始文件名、许可和改动见 [研究与实装记录](COMBAT_POLISH.md)。
