using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract.Point;

namespace Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;

public abstract class SceneInteractSearchStrategy
{
	public abstract int Priority { get; }

	public abstract ISceneInteractPoint? SelectBest(IReadOnlyList<ISceneInteractPoint> points, ISceneInteractSearchParams searchParams);

	public virtual bool CheckInteractStateBlocked(ISceneInteractPoint point, ISceneInteractSearchParams searchParams)
	{
		return false;
	}

	public virtual void Dispose()
	{
	}
}
