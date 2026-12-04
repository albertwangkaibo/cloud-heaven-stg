# Continue 续关系统

正式模式使用有限Credit，配置集中在`Assets/STG/Data/ContinueRules.asset`。默认Easy/Normal/Hard/Lunatic各3 Credit；Extra和练习/短挑战为0。一次新游戏初始化，关卡衔接不补Credit。现有`lives`表示含当前自机的总生命，配置恢复3表示当前自机+2备用；Bomb3、Power200（2.00），分数清零。

## 状态与时钟
`Stage/Boss → 最后一命且决死窗口结束 → Continue → Reviving → 原Stage/Boss`。不允许续关或用尽Credit时直接Game Over。No为Game Over，练习仍用原结算后重试入口。Continue菜单为屏幕暗化、月白衬线标题、旧金线及文字光标，方向选择、Z确认、X/ESC放弃；默认Yes。进入至少0.4秒且Z/Enter已松开后才允许确认，防止持续射击误接受。

Continue/Reviving期间`Step`立即返回，正式FixedUpdate不推进：普通弹、激光、道中/符卡/子发射器、碰撞、敌我移动、Bomb生命周期均冻结，Time.timeScale=0，同时暂停MusicDirector DSP。界面只以unscaled time计入0.85秒复活过渡。

接受时消耗一次Credit，`continueCount++ / usedContinue=true`，取消当前Bomb并清危险敌友弹及两种激光；原StageWorld事件游标、敌人/道中守、Boss HP、符卡剩余时间、内部段、子时钟原对象保留。不调用Begin、EnterStage或StartPhase，不重播内容/对白。不永久停止发射器。复活点(0,-3.7)，模拟时钟上的3秒保护从战斗恢复后开始消耗。

## 成绩与结局
使用续关会取消当前收符资格；已取得的符卡数作本局历史保留，不重发奖励。正常最高分只接收未续关且非练习/短挑战/开发模式的成绩。原历史Best/CampaignClear不删除、不重新解释为已认证1CC。

新记录键：`CloudHeaven.OneCreditClear`和`CloudHeaven.ContinueClear`，逐关续关通过另存`ContinueStageClear.<id>`；未续逐关原Clear键保留。结算区分“一程无续／续关归途”，结局对白的进度条也标注无续/续关；保留原剧情正文，不声称新增了完整分支剧情。关卡奖励以本局HashSet标记，每关只可发一次，Continue不清此标记。

Replay仍未实现、明确锁定，本轮不保存任何录像，尤其不保存无法保证正确回放的续关录像。

## 测试与边界
`Verification/ContinueStage/ContinueChecks.txt`覆盖30项：最后一命/决死、道中/Boss冻结、恢复、Credit耗尽、Extra、练习、No、旧存档；`RecordChecks.txt`覆盖续关分数隔离、1CC标记、防重复奖励和决死Bomb。测试使用原存档只读比较，不清存档。

当前菜单是有限Credit式本作规则，并非宣称逐值复刻TH06/07/08/10。没有新增倒计时选项；按住Z的松开门槛优先于鼠标，当前Continue使用键盘。新游戏默认恢复满P，不新增F道具与碎片系统。未完成人类通关/真人续关体验验收，开发者可通过F6最后一命测试重现。
