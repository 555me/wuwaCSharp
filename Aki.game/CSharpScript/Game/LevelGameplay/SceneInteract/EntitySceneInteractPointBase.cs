using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public abstract class EntitySceneInteractPointBase : IEntitySceneInteractPoint, ISceneInteractPoint
{
	private Vector? Location;

	public virtual ESceneInteractSearchStrategyType? GetPointStrategyType()
	{
		return null;
	}

	public virtual ESceneInteractType GetInteractType()
	{
		return ESceneInteractType.None;
	}

	public virtual void Init()
	{
	}

	public virtual void Clear()
	{
	}

	public abstract EntityHandle GetEntityHandle();

	public int GetEntityId()
	{
		return GetEntityHandle()?.Id ?? (-1);
	}

	public virtual AActor? GetOwnerActor()
	{
		WorldEntity? entity = GetEntityHandle().Entity;
		if (entity == null)
		{
			return null;
		}
		return ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner;
	}

	public virtual Vector? GetLocation()
	{
		WorldEntity? entity = GetEntityHandle().Entity;
		BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent?.Owner == null)
		{
			return null;
		}
		if (Location == null)
		{
			Location = Vector.Create();
		}
		Location.DeepCopy(baseActorComponent.ActorLocationProxy);
		return Location;
	}
}
