using UnrealEngine;

public class PhotoTargetCandidate
{
	private readonly EntityHandle? Entity;

	private readonly AActor? Actor;

	private PhotoTargetCandidate(EntityHandle? entity, AActor? actor)
	{
		Entity = entity;
		Actor = actor;
	}

	public Vector? GetPosition()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (Entity != null)
		{
			WorldEntity? entity = Entity.Entity;
			return ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null)?.ActorLocationProxy;
		}
		if (Actor != null)
		{
			FVectorDouble val = Actor.D_K2_GetActorLocation();
			return Vector.Create(val.X, val.Y, val.Z);
		}
		return null;
	}

	public int? GetPbDataId()
	{
		return Entity?.PbDataId;
	}

	public AActor? GetActor()
	{
		if (Entity != null)
		{
			WorldEntity? entity = Entity.Entity;
			return ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null)?.Owner;
		}
		return Actor;
	}

	public static PhotoTargetCandidate CreateFromEntity(EntityHandle handle)
	{
		return new PhotoTargetCandidate(handle, null);
	}

	public static PhotoTargetCandidate CreateFromActor(AActor actor)
	{
		return new PhotoTargetCandidate(null, actor);
	}
}
