namespace Aki.Game.LevelGamePlay.SceneInteract.Point;

public interface IScenePointInteractState
{
	void SetInteractState(ScenePointInteractStateContext context);

	int GetInteractStateTag();
}
