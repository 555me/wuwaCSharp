using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EHitActorType.EHitActorType")]
public enum EHitActorType : byte
{
	全部,
	Character,
	子弹,
	场景物件,
	障碍物,
	EHitActorType_MAX
}
