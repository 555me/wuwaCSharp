using UnrealEngine;

public static class BasePlatformController
{
	public static BasePlatform? GetBasePlatformByBasedMovementInfo(FBasedMovementInfo basedMovement)
	{
		UPrimitiveComponent movementBase = basedMovement.MovementBase;
		object obj;
		if (movementBase == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)movementBase).GetOwner();
			obj = ((owner != null) ? owner.GetAttachRootParentActor() : null);
		}
		AActor val = (AActor)obj;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			return GetBasePlatformByEntity(ActorUtils.GetEntityByActor(val, showLog: false));
		}
		return null;
	}

	public static BasePlatform? GetBasePlatformByEntity(EntityHandle? entityHandle)
	{
		if (entityHandle == null || !entityHandle.Valid)
		{
			return null;
		}
		BaseActorComponent component = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>();
		if (component.OwnedBasePlatform != null)
		{
			return component.OwnedBasePlatform;
		}
		BasePlatform basePlatform = null;
		if (((Entity)entityHandle.Entity).GetComponent<SceneItemActorComponent>() != null)
		{
			basePlatform = new SceneItemBasePlatform(entityHandle);
		}
		else if (((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>() != null)
		{
			basePlatform = new CharacterBasePlatform(entityHandle);
		}
		else if (((Entity)entityHandle.Entity).GetComponent<VehicleActorComponent>() != null)
		{
			basePlatform = new VehicleBasePlatform(entityHandle);
		}
		component.OwnedBasePlatform = basePlatform;
		return basePlatform;
	}
}
