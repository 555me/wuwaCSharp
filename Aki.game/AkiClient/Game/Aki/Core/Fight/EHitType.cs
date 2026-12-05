using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EHitType.EHitType")]
public enum EHitType : byte
{
	对自己,
	对友方,
	对敌方,
	对队伍,
	对小队,
	EHitType_MAX
}
