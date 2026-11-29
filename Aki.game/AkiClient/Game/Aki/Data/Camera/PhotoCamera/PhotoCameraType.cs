using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Camera.PhotoCamera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Camera/PhotoCamera/PhotoCameraType.PhotoCameraType")]
public enum PhotoCameraType : byte
{
	Normal,
	Selfie,
	FirstPerson,
	Drone,
	PhotoCameraType_MAX
}
