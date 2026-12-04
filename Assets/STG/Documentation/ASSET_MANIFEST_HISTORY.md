# 2026-12-01 人物替换更新（以下优先于历史记录）
当前灵梦/魔理沙/青筠的选择、剧情、符卡切入与战斗均绑定用户提供AI图片。旧code farmer挥打动作与p-lux SD立绘保留归档，已退出当前自机显示。普通妖精改为用户图灯璃缩略浮动。当前可玩角色不使用几何人物占位。
93份新PNG与94个导入映射；一份Dengli切入同时承担中性角色键，故数量不同。所有变化可在CharacterProfile配置中审查。详细处理/动作复用限制见AI_ART_RECORD.md。

本轮实际重访五个用户指定来源：
- https://booth.pm/zh-cn/items/9210074 ：Dokuko，页面许可自由使用、建议署名；Illustration_博麗神主.zip 15.2MB，点击下载重定向登录，未下载包体/未导入。页面不代替未读包内条款；源码原资源分发仍需确认。
- https://booth.pm/ja/items/7638636 、 https://booth.pm/ja/items/7941417 ：页面准免费游戏，但禁修改、再分发、AI训练；下载需登录。未改绘、未导入。
- https://touhou.masano.net/ ：核查素材页和使用规定；禁止再分发、描摹和商业用途，未明确本项目源码交付，继续候选。
- https://code-farmer.itch.io/touhou-pixe-characters ：重读许可；原hmg.rar已实际下载解压，提供站走攻防施法四向。允许改编、不可转售。没有把RPG攻击动画称作STG飞行。
本轮未绕过登录、验证码或付费；原图AI资源来自用户文件，不是从外部作者图训练生成。

# ASSET MANIFEST — 实际导入与候选
2026-12-01。运行资源目录统一Assets/Art；ArtCatalog序列化引用连接运行对象池；Danmaku.spriteatlas含弹丸与道具。无需把新图放Resources重复加载。像素Point、无损，512pxSD立绘Bilinear，中心Pivot。

|素材|作者/来源|实际处理|许可和源码提交判断|
|---|---|---|---|
|MKII Shot Sheet v1.0|Ryann Thierry https://ryann1908.itch.io/mkii-shot-sheet |实际下载8.1MB包；按作者矩形数据解析，不执行Lua；10类×6色，裁切空边对齐|个人/非商业项目可用，无Jam限定；当前课程项目整合源图提交；商用需联系。公开素材再分发未获专门许可，不把图库单独发布|
|Danmaku.rar|Void dancer https://void-dancer.itch.io/danmaku-sprite |实际下载，激光及道具贴图|按东方同人规则免费用、可编辑、要求署名；不提取原作|
|旧像素动作来源归档（本轮已退出当前角色运行绑定）|code farmer https://code-farmer.itch.io/touhou-pixe-characters |原始hmg.rar，Idle/Walk/Attack四方向裁切、透明；32PPU，动画clip与Visual prefab|作者明确可再编辑，按东方条款使用、不可转售；非Jam专属|
|旧SD立绘归档（本轮退出活动UI）|Ryogo https://p-lux.net/material_tohosd.php |实际下载tohosd.zip，按512格取灵梦、魔理沙、大妖精；不改色|官网明确同人游戏可用，按原作范围；整合项目使用，保留来源，不把整套图当独立素材发布|
|Touhou Mini Pack|Majstek https://reale-ly.itch.io/touhou-mini-pack |实际下载预览，未选为最终画风|页面允许所有非商用项目，要求Majstek署名，并非只准Jam；本次候选，未接运行|
|竹林/山景|MOMONGA / karsiori，前轮CREDITS|复制到Assets/Art/Backgrounds，保留像素与调色|原作者许可与署名原记录继续适用|
|青筠新半身立绘/飞行小人|用户提供AI生成图19_36_05|轮廓去底、表情框裁切；替换旧几何像素稿|按用户提供并要求使用；具体记录AI_ART_RECORD.md|

## 未导入候选与原因
- つくね式灵梦/魔理沙 https://booth.pm/ja/items/7638636 ：明确免费游戏可用，但禁止改色拼贴与再分发，禁AI学习；下载重定向登录，未绕过。精确文件名博麗霊夢.zip、霧雨魔理沙.zip，用户登录下载后放homework/期末考查_STG/待授权原始素材/。先读包内条款，尤其源码原资源分发，才可接入。不得将图片送图像生成/编辑模型。
- 合集 https://booth.pm/ja/items/7941417 ：无需为两名角色下载全套。
- masano https://touhou.masano.net/ ：当前许可主要列视频/图标，未明确游戏，且禁再分发；仅候选。
- wataokiba https://wataokiba.net/ ：允许自作游戏，禁止素材本身再分发。角色风格与青筠设定匹配度不足，本次未硬套；未把包内原图加入源码。
- ranuki https://ranuking.ko-me.com/ ：允许免费游戏但禁止改造、再分发、自动AI编辑；旧下载站关闭，原图/差分未获得。未导入。
- Glasshail https://pixeldoddy.itch.io/glasshail ：付费，未购买。
- CURSED OFFERINGS https://cursed-offerings.itch.io/bullet-hell ：完整包付费，免费sample与当前统一画风不合，未购买。

本轮人物与六ID表情更新见文首和AI_ART_RECORD.md；完整半身不冒称全部表情已绘制。未使用其他同人游戏抽取图。ASSET_HASHES.json记录导入PNG的SHA256；下载压缩包仅在任务中间目录，不执行任何其内程序。

字体：Noto Sans CJK SC Regular，notofonts/noto-cjk，SIL OFL1.1；原始文件与许可随项目，替换了前版本机Microsoft YaHei字体。https://github.com/notofonts/noto-cjk
