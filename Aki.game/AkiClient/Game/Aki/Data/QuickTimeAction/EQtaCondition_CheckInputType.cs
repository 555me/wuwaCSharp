using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.QuickTimeAction;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/EQtaCondition_CheckInputType.EQtaCondition_CheckInputType")]
public enum EQtaCondition_CheckInputType : byte
{
	按下按键,
	抬起按键,
	已按键,
	没按键,
	EQtaCondition_MAX
}
