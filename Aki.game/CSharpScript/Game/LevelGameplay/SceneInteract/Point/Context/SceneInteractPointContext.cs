namespace CSharpScript.Game.LevelGamePlay.SceneInteract.Point.Context;

public abstract class SceneInteractPointContext
{
	public abstract ESceneInteractType GetInteractType();

	public abstract ESceneInteractPointType GetInteractPointType();

	public virtual bool IsValid()
	{
		return true;
	}

	public virtual void Dispose()
	{
	}
}
