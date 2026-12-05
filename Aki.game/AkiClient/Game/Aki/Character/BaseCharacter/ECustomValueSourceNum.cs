using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ECustomValueSourceNum.ECustomValueSourceNum")]
public enum ECustomValueSourceNum : byte
{
	固定值,
	表达式,
	ECustomValueSourceNum_MAX
}
