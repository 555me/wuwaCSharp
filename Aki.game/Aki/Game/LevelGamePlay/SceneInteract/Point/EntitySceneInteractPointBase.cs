using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteract.Point;

public abstract class EntitySceneInteractPointBase : IEntitySceneInteractPoint, ISceneInteractPoint
{
	private Vector? Location;

	private Vector? WorldOffset;

	public virtual ESceneInteractSearchStrategyType? GetPointStrategyType()
	{
		return null;
	}

	public virtual ESceneInteractType GetInteractType()
	{
		return ESceneInteractType.None;
	}

	public virtual bool ShouldCreateView()
	{
		return true;
	}

	public virtual void Init()
	{
	}

	public virtual void Clear()
	{
	}

	public abstract EntityHandle GetEntityHandle();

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
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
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
		Vector offsetLocation = GetOffsetLocation();
		if (offsetLocation != null)
		{
			if (WorldOffset == null)
			{
				WorldOffset = Vector.Create();
			}
			Vector? worldOffset = WorldOffset;
			FTransformDouble actorTransform = baseActorComponent.ActorTransform;
			FVectorDouble val = offsetLocation.ToUeVector(false);
			FVectorDouble val2 = actorTransform.TransformVector(ref val);
			worldOffset.FromUeVector(ref val2);
			Location.AdditionEqual(WorldOffset);
		}
		return Location;
	}

	public int GetEntityId()
	{
		return GetEntityHandle()?.Id ?? (-1);
	}

	protected virtual Vector? GetOffsetLocation()
	{
		return null;
	}
}
