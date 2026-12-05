using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/ESequenceCameraAnsEffectiveClientType.ESequenceCameraAnsEffectiveClientType")]
public enum ESequenceCameraAnsEffectiveClientType : byte
{
	单客户端,
	全客户端,
	锁定目标客户端,
	仇恨目标客户端,
	技能目标客户端,
	ESequenceCameraAnsEffectiveClientType_MAX
}
