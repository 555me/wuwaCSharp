using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera.MovieCamera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/EMovieCameraSequenceSettingFollowTargetType.EMovieCameraSequenceSettingFollowTargetType")]
public enum EMovieCameraSequenceSettingFollowTargetType : byte
{
	俯仰跟随,
	偏航跟随,
	俯仰_偏航跟随,
	EMovieCameraSequenceSettingFollowTargetType_MAX
}
