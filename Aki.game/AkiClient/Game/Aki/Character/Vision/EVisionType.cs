using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Vision;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/Vision/EVisionType.EVisionType")]
public enum EVisionType : byte
{
	召唤,
	变身,
	探索,
	操控,
	驻场,
	BossRush,
	新探索,
	黑潮化身技,
	EVisionType_MAX
}
