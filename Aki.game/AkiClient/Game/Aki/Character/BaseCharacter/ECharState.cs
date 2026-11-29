using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ECharState.ECharState")]
public enum ECharState : byte
{
	其他,
	站立,
	行走,
	行走停止,
	跑步,
	跑步停止,
	冲刺,
	冲刺停止,
	闪避,
	弹反,
	落地翻滚,
	击倒,
	轻击,
	重击,
	正常攀爬,
	快速攀爬,
	滑翔,
	击飞,
	加速游泳,
	正常游泳,
	摇荡,
	被抓取,
	滑坡,
	特殊飞行,
	进入攀爬,
	退出攀爬,
	普通滑雪,
	受击倒地起身,
	翱翔,
	ECharState_MAX
}
