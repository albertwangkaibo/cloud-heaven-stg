# 西行停云驿～Cloud Heaven 标题画面重制记录
2026-12-02。唯一正式名称为《西行停云驿～Cloud Heaven》，不带“东方”前缀；“東方縉雲異聞”仅存于原始素材来源与历史归档，不作为玩家可见标题。

## 实际画面
用户提供ChatGPT Image 2026年12月2日 12_03_39.png，1448×1086，完整4:3。复制为Assets/Art/Title/MoonlitJinyun.png，未截角色或替换脸。主图用全幅；宽屏两边以同图高斯柔化/延展做暗色过渡。
中文Logo用Ma Shan Zheng（马善政）书法字体，西行月白、停云驿淡金，错落布置右上；英文～Cloud Heaven用Cormorant Garamond Medium Italic，深紫边、朱红“山月”题记、下方“西行至此，云亦忘归。”。右上字体已经实机调整以避开灵梦眼睛/脸部；少量帽结处重叠为前景构图。
字体为Google Fonts仓库实际下载，SIL OFL1.1许可随Assets/Shared/TitleFonts，原字形查表及TMP运行HasCharacters均核实西行停云驿五字；UI没有用图片假装可编辑文字。
TextMeshPro3.0.7使用本机Unity官方缓存，TMP Essentials资源包已按原始GUID展开并导入，SDF材质/atlas及原字体随工程。中文普通标签用原Noto OFL的TMP font fallback；没有购买字体或调用付费服务。

## 分层与动态
MoonRainTitle独立ScreenSpaceOverlay Canvas，Classic640x480为主体，宽屏延展在主体之外。背景、渐变墨色、Logo、文字菜单、Rain、PaintedMist、MoonMote、DriftingAmulet、BoundaryLight、署名与弹窗互不烧录。
3层轻雾从用户画面云纹提取并羽化；45条低透明度雨丝、14月光粒子、5张低透明御札，缓慢漂移/旋转，结界/月光轻微呼吸。所有高频对象提前创建，标题运行时只改Transform与alpha。用户禁止的是廉价几何主画面；这里雨丝/柔光只是独立低强度效果，人物和背景仍是用户画作。
Logo约1.7秒淡入，菜单按0.085秒依次淡入。选中高亮、右移7内部像素、御札指示与音效；没有可见按钮矩形背景。未选中降亮保持可读。标题使用用户Foxtail曲，音效沿用已有授权UI音效。

## 菜单实际功能
- Story Start：六面主线。
- Extra Start：现有独立Extra，已实现可进入。
- Practice Start：七关选择；选角中可进入既有60–90秒短挑战，未删除课程演示。
- Spell Practice：已有符卡练习。
- Replay：明确未解锁，点击显示开发中说明，不伪装可录放。
- Result：真实最高分和各关Clear标记；制作与素材从此页可打开。
- Music Room：既有8配置/7录音鉴赏保留。
- Option：现有音量与难度设置保留。
- Quit：二次确认；构建调用Application.Quit。编辑器里只提示，不退出Unity和丢弃现场。
↑↓/W/S选择、Z/Enter确认、X/Esc返回。鼠标悬停和左键可选/确认。选角也增加左右切机体、Z开始、X返回。

## 名称与存档
PlayerSettings.productName精确为西行停云驿～Cloud Heaven；玩家HUD、暂停/结算/Credits/MusicRoom和Result记录页名称已统一。Editor窗口通过只在编辑器内安装的标题回调显示正式名；Unity2022接口内部，以反射注册，失败时不影响游戏。构建原生窗口由productName决定。
不更改CloudHeaven类名、Resources路径、素材GUID和JinyunSTG目录。旧Title页面作为停用回退保留，运行使用新Canvas；测试/自动化构建脚本交付前移出Assets。
本机旧产品名下的CloudHeaven.*存档合并至新产品名：最高分取较大、关卡Clear取并集，设置沿用旧值；迁移原始记录位于开发记录/正式名称存档迁移.json。迁移只涉及本游戏已知注册表键，未改其他应用设置。

## 验证与边界
标题集成26项通过，包括TMP字形、九菜单、锁定Replay、淡入、分层漂移、Result/音乐/Option/退出确认、Practice实际战斗/Boss、主线/Extra/符练衔接。三分辨率实际渲染尺寸640×480、1280×960、1920×1080均通过；ScreenCapture截图随目录。
实际键鼠操作：Down→Extra，Z打开选角，X回标题；鼠标打开MusicRoom，X关闭，编辑器窗口名字目视核实。自动流程不是人工清关成绩，独立exe未构建；Quit在编辑器安全分支验证，构建退出没有实测。
原七关24阶段、二符减压、HP、碰撞与七首配乐保留。没有为了标题画面重写战斗系统。
