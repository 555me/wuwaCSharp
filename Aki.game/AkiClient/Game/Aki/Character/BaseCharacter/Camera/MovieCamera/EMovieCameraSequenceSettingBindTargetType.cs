using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera.MovieCamera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/EMovieCameraSequenceSettingBindTargetType.EMovieCameraSequenceSettingBindTargetType")]
public enum EMovieCameraSequenceSettingBindTargetType : byte
{
	绑定到目标身上,
	根据目标位置放置到世界,
	放置到世界,
	EMovieCameraSequenceSettingBindTargetType_MAX
}
