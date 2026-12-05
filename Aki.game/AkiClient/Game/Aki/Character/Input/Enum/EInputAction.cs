using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Input.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/Input/Enum/EInputAction.EInputAction")]
public enum EInputAction : byte
{
	None,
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
	下降,
	移动输入按键事件,
	EInputAction_MAX
}
