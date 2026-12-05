using System;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public interface ISceneInteractSearchParams
{
	Vector CameraLocation { get; set; }

	Vector CameraForward { get; set; }

	Vector CurrentRoleLocation { get; set; }

	EntityHandle? CurrentRoleEntityHandle { get; set; }

	Func<ISceneInteractPoint, bool> IsInteractingPoint { get; set; }
}
