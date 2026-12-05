using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public abstract class SceneInteractSearchStrategy
{
	public abstract int Priority { get; }

	public abstract ISceneInteractPoint? SelectBest(IReadOnlyList<ISceneInteractPoint> points, ISceneInteractSearchParams searchParams);

	public virtual void Dispose()
	{
	}
}
