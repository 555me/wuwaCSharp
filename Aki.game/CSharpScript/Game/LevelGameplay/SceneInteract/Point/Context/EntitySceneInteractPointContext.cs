namespace CSharpScript.Game.LevelGamePlay.SceneInteract.Point.Context;

public abstract class EntitySceneInteractPointContext : BindingSceneInteractPointContext
{
	public EntitySceneInteractPointContext(EntityHandle entityHandle)
	{
		EntityBindingSlot = new EntityBinding(entityHandle);
	}

	public override EntityHandle GetEntityHandle()
	{
		return EntityBindingSlot.Handle;
	}
}
