using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ETargetPriority.ETargetPriority")]
public enum ETargetPriority : byte
{
	主控优先,
	距离优先,
	随机,
	ETargetPriority_MAX
}
