using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.NewWorld.Player.Define;

namespace Aki.Game.LevelGamePlay.SceneInteract.View;

public interface ISceneInteractPointViewProvider
{
	void UpdateBestPoint(ISceneInteractPoint point, EPlayerInteractType playerInteractType);

	void ClearBestPoint();
}
