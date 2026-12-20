namespace Aki.Game.LevelGamePlay.SceneInteract.Point;

public interface IEntityPartInteractPoint : IEntitySceneInteractPoint, ISceneInteractPoint, IScenePointInteractState
{
	int GetOptionInstanceId();

	string GetUiStyle();

	EEntityPartPointViewState GetViewState();

	bool IsAvailable();
}
