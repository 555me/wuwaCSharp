namespace Aki.Game.LevelGamePlay.SceneInteract.Point;

public interface ISceneInteractDebugPoint
{
	Vector? GetLocation();

	int GetEntityId();

	string BuildLockWeightDebugText(Vector charLoc);
}
