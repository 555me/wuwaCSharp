using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EAnsRotateDetectionType.EAnsRotateDetectionType")]
public enum EAnsRotateDetectionType : byte
{
	持续旋转,
	单次旋转,
	动态单次旋转,
	EAnsRotateDetectionType_MAX
}
