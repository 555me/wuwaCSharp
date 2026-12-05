namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public interface ISceneInteractPoint
{
	void Init();

	void Clear();

	ESceneInteractSearchStrategyType? GetPointStrategyType();

	Vector? GetLocation();

	ESceneInteractType GetInteractType();
}
