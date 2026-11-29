using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public interface IPhotoCameraHost
{
	ACameraActor? CameraActor { get; }

	CameraModelInstance? CameraModel { get; }

	TsBaseCharacter? Character { get; }

	PhotoCameraType? DefaultMode { get; }

	PhotoCameraType? CurrentMode { get; }

	BP_PhotoCameraConfig_C? CurrentConfig { get; }

	VirtualPhotoCamera VirtualCamera { get; }

	PhotoCameraLensState? PendingLens { get; }

	PhotoCameraEntryPose? InheritedEntryPose { get; }

	Vector? PendingInheritWorldLocation { get; }

	bool IsDebugEnable { get; }

	T? GetComponent<T>(EPhotoCameraComponent id) where T : PhotoCameraComponentBase;

	UniTask<bool> SwitchMode(PhotoCameraType target, string? templateDaPath = null);

	void NotifyTiltRollChanged(float roll);

	void SetInheritedEntryPose(PhotoCameraEntryPose pose);
}
