using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.QuickTimeAction;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/EQtaCondition_EventName.EQtaCondition_EventName")]
public enum EQtaCondition_EventName : byte
{
	角色死亡,
	当前技能结束,
	相机模式变更,
	EQtaCondition_MAX
}
