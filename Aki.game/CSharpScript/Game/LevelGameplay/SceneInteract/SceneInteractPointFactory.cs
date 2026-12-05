using CSharpScript.Game.LevelGamePlay.SceneInteract.Point.Context;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public abstract class SceneInteractPointFactory
{
	public abstract ISceneInteractPoint? Create(SceneInteractPointContext context);
}
public abstract class SceneInteractPointFactory<TContext> : SceneInteractPointFactory where TContext : SceneInteractPointContext
{
	public override ISceneInteractPoint? Create(SceneInteractPointContext context)
	{
		return CreateTyped((TContext)context);
	}

	protected abstract ISceneInteractPoint? CreateTyped(TContext context);
}
