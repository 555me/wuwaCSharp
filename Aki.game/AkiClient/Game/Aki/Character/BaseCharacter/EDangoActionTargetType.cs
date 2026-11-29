using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EDangoActionTargetType.EDangoActionTargetType")]
public enum EDangoActionTargetType : byte
{
	自身团子,
	自身与堆叠上方团子,
	EDangoActionTargetType_MAX
}
