namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public interface ISceneInteractDebugPoint
{
	Vector? GetLocation();

	int GetEntityId();

	string BuildLockWeightDebugText(Vector charLoc);
}
