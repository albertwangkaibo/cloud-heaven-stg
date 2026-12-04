# 2026-12-04 新增 Boss 曲

用户明确确认两段录音均已取得随游戏分发许可。原始 MP3 完整复制；此项按用户确认登记。

| 作者 | 曲名 | 使用位置 | 曲目 ID |
| --- | --- | --- | --- |
| IOSYS | Gorgeous Guardian | 黛泠 Boss、音乐鉴赏 | Guardian |
| IRON ATTACK! | Magic Masquerade (インスト) | 缙华 Boss、音乐鉴赏 | Masquerade |

原先的湖曲继续用于黛湖与 Extra 道中，Eternal Fantasia 继续用于通关与结算。现有 11 份不同录音，12 条曲目配置。

- `IOSYS - Gorgeous Guardian.mp3` → `GorgeousGuardianUser.mp3`，SHA-256 `fce49d0bf40dafb4f1e728f8e1294bf0e62dd39c8b0a3ce3eddd8764d1010ad5`。
- `Iron Attack! - Magic Masquerade (インスト).mp3` → `MagicMasqueradeUser.mp3`，SHA-256 `8958a139ed73d6b911f1152c7b3802634dba9f64dc4858d7eda1df3ba0da75df`。

# 2026-12-02 音乐清单记录
全部活动 BGM 来自用户提供的九首 MP3。前五首按此前游戏及源码随附许可确认使用；其余四首按用户明确“有授权/已授权”的确认加入游戏。授权记录依据用户消息，不冒称已独立审阅授权文件或作者公开通用许可。

## 当前场景与 Boss 映射
|场景|配置 ID|音乐|
|---|---|---|
|标题、序章回落|Title|Foxtail-Grass Studio — 日陰と帽子と風鈴と|
|校园道中|Campus|3L — タイニーリトル・アジアンタム|
|灯璃 Boss|Satellite|豚乙女 — 幻想のサテライト|
|竹海道中 / 青筠 Boss|Bamboo|Dark PHOENiX — 竹取飛翔|
|黛湖道中、Extra 道中|Lake|CROW'SCLAW — Over The Lake, Over The Rainbow|
|古寺道中 / 丹霞 Boss|Temple|彩音 ～xi-on～ — 東方妖々夢 ～ Ancient Temple|
|狮子峰道中 / 云翎 Boss、终面道中|Mountain|Demetori — 妖怪の山 ～ Mysterious Mountain|
|通关 / 结算|Staff / Ending|IOSYS / minami — Eternal Fantasia|
|渝川 Boss|Iroha|Senya — 色は匂へど散りぬるを|

七位 Boss 使用七首不同录音；道中允许与 Boss 共用。10 条配置引用 9 份录音，Staff / Ending 共用录音。灯璃原 Temple、渝川原 Lake 已改为新增两首，其他五位 Boss 的曲目保持原配置。关卡资源 Assets/STG/Data/Stages 与 CampaignInput.json 的 bossMusic 已同步。

## 本轮新增录音
用户于 2026-12-02 提供并明确说明这两首“已授权”，要求加入游戏且 Boss 曲目不可重复。
- 豚乙女 - 幻想のサテライト.mp3 → SatelliteUser.mp3，灯璃 Boss；Unity 导入长度 231.236 秒 / 44100 Hz / 双声道；SHA256 `f1f407d9c5fb1280779fb715fa49b640e325aaaa88fb156996921476f64f3cc1`。
- Senya - 色は匂へど散りぬるを (幻想万華鏡 春雪異変の章 OP主題歌).mp3 → IrohaUser.mp3，渝川 Boss；Unity 导入长度 218.854 秒 / 44100 Hz / 双声道；SHA256 `fd7ba2bb38d917dc8af90227a35a3db22d9546cfd5f50088cd94ade384096c53`。
作者/艺人按用户提供文件名记录，未推断未标注的编曲、社团和授权范围。Music Room 自动列出新增曲目及授权说明。

## 导入与验证
用户 MP3 完整复制，无重编码，源/目标 SHA256 一致；Unity Streaming 导入，循环 0 → 曲尾，沿用双源淡入淡出、DSP 时间轴与音量存档。资源位于 Resources 内，不依赖 Downloads 或联网播放。未宣称无缝循环、逐小节精调或真人通关试听已完成。
Unity 2022.3.62f3c1 编译通过，10 条曲目可由运行时 Resources.Load<AudioClip> 加载，七位 Boss 的实际音频 SHA256 均不同。验证输出 Verification/BossMusicValidation.txt；Cloud Heaven 菜单“验证七位Boss音乐不重复”可重新检查。
旧资源站 BGM 已退出当前曲库；历史来源/许可保留在 MUSIC_MANIFEST_HISTORY_20261201.md。此前七首哈希沿用 AUDIO_HASHES.json / AUDIO_ADDITIONS_20261202.json，本轮新增两首见 AUDIO_BOSS_UNIQUE_20261202.json。修改前配置备份位于工程父目录 Music_BossDistinct_Backup_20261202.zip。

## 公开源码分发记录

2026-12-05，用户分别确认原有九首录音以及 IOSYS《Gorgeous Guardian》、IRON ATTACK!《Magic Masquerade (インスト)》共十一首原始 MP3 均可随公开 Unity 源码分发。此记录依据用户确认。
