# 弹幕素材来源与授权清单

本项目是非官方东方Project二次创作。2026-12-02晚至12-03凌晨实际检索、下载、解压与接入；未运行下载包中的任何可执行文件或快捷链接。

|来源|作者|页面明确条款|文件及本轮用途|署名|
|---|---|---|---|---|
|https://void-dancer.itch.io/danmaku-sprite|Void dancer|依东方Project同人创作规范免费使用，可编辑，要求署名；不是CC0|本轮重新下载Danmaku.rar（2,770,415字节），解出Shot_01.png/Shot_02.png。按slices.json的矩形裁12种、按alpha边界裁去空白；接入Resources/STG/Danmaku|游戏Credits及此表标注Void dancer|
|https://wenrexa.itch.io/laser2020|Wenrexa|页面标CC0，允许免费与商业项目|实际下载Sprites - Lasers Bullets #1 [66]v2.5.zip，解出66幅PNG。本轮保留作候选，正式激光使用Void dancer窄条，不混用其偏科幻的光效|CC0不强制，本清单保留作者|
|https://ryann1908.itch.io/mkii-shot-sheet|Ryann Thierry|个人/非商业免费；商业需联系|项目此前已下载MKII Shot Sheet，Assets/Art/Bullets旧裁切仍保留，作为旧版回退；本轮Boss注册表使用新Void dancer裁切|游戏Credits保留Ryann Thierry|

检索了用户指定itch.io免费Touhou列表；CC0 bullet-hell列表和OpenGameArt主页在web工具返回不可访问。没有使用搜索引擎来源不明的预览图、原作拆包或付费缩略图。未要求用户另行下载，因为本轮两包均已成功取得。

原包、完整PNG、抓取网页与脚本保存在工程父目录 开发记录/DanmakuSources；Unity包内只放运行切片与网页许可记录，避免冗余。runtime不依赖远程URL；各资源哈希见SOURCE_HASHES.json。图集透明背景已原生存在，不用色键抠除实体像素；小图Point过滤、无mipmap、无损压缩；视觉尺寸与注册表实体半径独立。

未声称上述作者使用东方官方素材；许可依据作者发布页，角色/原作另遵东方同人规范。未把程序调试线、胶囊轮廓或UI几何画法当作下载美术资源。
## 2026-12-04 注册补充

竹叶 `BambooLeaf` 和金芽 `BambooBud` 使用项目生成的本地透明贴图，来源与图集处理见 [素材清单](ASSET_MANIFEST.md)。竹叶显示尺寸为 0.17×0.34，胶囊半径 0.044、轴半长 0.055。金芽显示尺寸为 0.17×0.24，圆判定半径 0.045。两个弹型随速度转向，光晕不计碰撞。


## 新注册弹型

方孔铜钱使用半径 0.039 的圆判定，外缘旋转只改变画面。玉楔箭使用半径 0.029、轴半长 0.050 的胶囊。露滴用半径 0.034、轴半长 0.043 的胶囊。炉种用半径 0.055 的圆核心，火尾仅用于读方向。来源见 [素材清单](ASSET_MANIFEST.md)。
