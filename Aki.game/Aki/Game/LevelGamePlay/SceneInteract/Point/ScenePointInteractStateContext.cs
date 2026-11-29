using System;

namespace Aki.Game.LevelGamePlay.SceneInteract.Point;

public class ScenePointInteractStateContext
{
	public Func<ISceneInteractPoint, bool>? CheckBlocked;

	public EntityHandle? CurrentRoleEntityHandle;

	public bool IsBestInteractPoint;

	public bool HasBestInteractPoint;

	public bool IsContextValid;

	public bool IsFocusedInteractPoint;

	public bool IsFocusedInteractPointLegal;

	public bool IsInteracting;

	public bool IsCameraContextValid;

	public Vector PlayerLocation;

	public Vector CameraLocation;

	public Vector CameraForward;
}
