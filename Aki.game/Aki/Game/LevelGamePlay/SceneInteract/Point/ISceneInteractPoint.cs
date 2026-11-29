using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;

namespace Aki.Game.LevelGamePlay.SceneInteract.Point;

public interface ISceneInteractPoint
{
	void Init();

	void Clear();

	ESceneInteractSearchStrategyType? GetPointStrategyType();

	Vector? GetLocation();

	ESceneInteractType GetInteractType();

	bool ShouldCreateView();
}
