using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera.MovieCamera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/EMovieCameraSwitchType.EMovieCameraSwitchType")]
public enum EMovieCameraSwitchType : byte
{
	随机切换,
	顺序切换,
	初始随机,
	EMovieCameraSwitchType_MAX
}
