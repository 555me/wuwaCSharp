using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ECaughtResultType.ECaughtResultType")]
public enum ECaughtResultType : byte
{
	Success,
	Fail,
	Ignore,
	ECaughtResultType_MAX
}
