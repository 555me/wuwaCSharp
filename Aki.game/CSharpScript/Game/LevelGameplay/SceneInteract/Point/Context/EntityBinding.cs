using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract.Point.Context;

public class EntityBinding
{
	public readonly EntityHandle Handle;

	public EntityBinding(EntityHandle Handle)
	{
		this.Handle = Handle;
	}

	public bool IsValid()
	{
		if (!Handle.Valid)
		{
			return false;
		}
		WorldEntity entity = Handle.Entity;
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		if (component != null && component.GetRemoveState())
		{
			return false;
		}
		BaseActorComponent component2 = ((Entity)entity).GetComponent<BaseActorComponent>();
		if (component2 == null)
		{
			return false;
		}
		AActor? owner = component2.Owner;
		return ((owner != null) ? new bool?(((UnrealObject)owner).IsValid()) : ((bool?)null)) == true;
	}
}
