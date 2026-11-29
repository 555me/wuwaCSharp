using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ECaughtDirectionType.ECaughtDirectionType")]
public enum ECaughtDirectionType : byte
{
	CaughtDirection,
	BoxDirection,
	SpeedDirection,
	None,
	ECaughtDirectionType_MAX
}
