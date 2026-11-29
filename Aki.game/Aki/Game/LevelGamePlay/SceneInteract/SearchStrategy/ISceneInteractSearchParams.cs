using System;
using Aki.Game.LevelGamePlay.SceneInteract.Point;

namespace Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;

public interface ISceneInteractSearchParams
{
	Vector CameraLocation { get; set; }

	Vector CameraForward { get; set; }

	Vector CurrentRoleLocation { get; set; }

	EntityHandle? CurrentRoleEntityHandle { get; set; }

	Func<ISceneInteractPoint, bool> IsInteractingPoint { get; set; }
}
