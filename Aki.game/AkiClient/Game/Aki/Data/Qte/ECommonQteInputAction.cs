using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Qte;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Qte/ECommonQteInputAction.ECommonQteInputAction")]
public enum ECommonQteInputAction : byte
{
	无,
	跳跃,
	攀爬,
	走跑切换,
	攻击,
	闪避,
	技能1,
	幻象1,
	大招,
	幻象2,
	切换角色1,
	切换角色2,
	切换角色3,
	锁定目标,
	瞄准,
	通用交互,
	向前移动,
	向后移动,
	向左移动,
	向右移动,
	QTE选项1,
	QTE选项2,
	QTE选项3,
	QTE选项4,
	QTE方向上,
	QTE方向下,
	QTE方向左,
	QTE方向右,
	QTE分体选项1_左,
	QTE分体选项2_右,
	QTE_R2攻击,
	交互动态漫_向上拖动,
	交互动态漫_转动,
	交互动态漫_点击,
	交互动态漫_长按,
	QTE_空格A,
	交互动态漫_向下拖动,
	载具漂移,
	载具子弹跳,
	载具退场技和下车,
	载具探索工具,
	载具氮气,
	ECommonQteInputAction_MAX
}
