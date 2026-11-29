using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.QuickTimeAction;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/EQtaConditionType.EQtaConditionType")]
public enum EQtaConditionType : byte
{
	检查输入,
	检查Tag,
	事件变化,
	EQtaConditionType_MAX
}
