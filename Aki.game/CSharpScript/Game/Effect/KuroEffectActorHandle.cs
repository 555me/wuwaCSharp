using UnrealEngine;

namespace CSharpScript.Game.Effect;

public class KuroEffectActorHandle(int id)
{
	public bool IsValid()
	{
		return UKuroEffectSystemHandleHelperLibrary.ActorHandle_IsValid(id);
	}

	public void SetActorHiddenInGame(bool hiddenInGame)
	{
		UKuroEffectSystemHandleHelperLibrary.ActorHandle_SetActorHiddenInGame(id, hiddenInGame);
	}

	public void K2_AttachToActor(AActor? parent, FName socketName, EAttachmentRule locationRule, EAttachmentRule rotationRule, EAttachmentRule scaleRule, bool bWeldSimulatedBodies)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UKuroEffectSystemHandleHelperLibrary.ActorHandle_K2_AttachToActor(id, parent, ref socketName, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies);
	}

	public void K2_AttachToComponent(USceneComponent? parent, FName socketName, EAttachmentRule locationRule, EAttachmentRule rotationRule, EAttachmentRule scaleRule, bool bWeldSimulatedBodies)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UKuroEffectSystemHandleHelperLibrary.ActorHandle_K2_AttachToComponent(id, parent, ref socketName, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies);
	}

	public FVectorDouble GetActorLocation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return UKuroEffectSystemHandleHelperLibrary.ActorHandle_GetActorLocation(id);
	}

	public FVectorDouble D_K2_GetActorLocation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return UKuroEffectSystemHandleHelperLibrary.ActorHandle_D_K2_GetActorLocation(id);
	}

	public FRotator K2_GetActorRotation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return UKuroEffectSystemHandleHelperLibrary.ActorHandle_K2_GetActorRotation(id);
	}

	public FVectorDouble D_GetActorScale3D()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return UKuroEffectSystemHandleHelperLibrary.ActorHandle_D_GetActorScale3D(id);
	}

	public bool D_K2_SetActorLocation(in FVectorDouble location, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		sweepHitResult = new FHitResult();
		return UKuroEffectSystemHandleHelperLibrary.ActorHandle_D_K2_SetActorLocation(id, ref location, bSweep, ref sweepHitResult, bTeleport);
	}

	public bool K2_SetActorRotation(in FRotator rotation, bool bTeleportPhysics)
	{
		return UKuroEffectSystemHandleHelperLibrary.ActorHandle_K2_SetActorRotation(id, ref rotation, bTeleportPhysics);
	}

	public void D_SetActorScale3D(in FVectorDouble scale)
	{
		UKuroEffectSystemHandleHelperLibrary.ActorHandle_D_SetActorScale3D(id, ref scale);
	}

	public bool D_K2_SetActorLocationAndRotation(in FVectorDouble location, in FRotator rotation, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		return UKuroEffectSystemHandleHelperLibrary.ActorHandle_D_K2_SetActorLocationAndRotation(id, ref location, ref rotation, bSweep, ref sweepHitResult, bTeleport);
	}

	public void D_K2_AddActorWorldOffset(in FVectorDouble deltaLocation, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		UKuroEffectSystemHandleHelperLibrary.ActorHandle_D_K2_AddActorWorldOffset(id, ref deltaLocation, bSweep, ref sweepHitResult, bTeleport);
	}

	public bool D_K2_SetActorTransform(in FTransformDouble transform, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		return UKuroEffectSystemHandleHelperLibrary.ActorHandle_D_K2_SetActorTransform(id, ref transform, bSweep, ref sweepHitResult, bTeleport);
	}

	public void D_K2_SetActorRelativeLocation(in FVectorDouble relativeLocation, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		UKuroEffectSystemHandleHelperLibrary.ActorHandle_D_K2_SetActorRelativeLocation(id, ref relativeLocation, bSweep, ref sweepHitResult, bTeleport);
	}

	public void K2_SetActorRelativeRotation(in FRotator relativeRotation, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		UKuroEffectSystemHandleHelperLibrary.ActorHandle_K2_SetActorRelativeRotation(id, ref relativeRotation, bSweep, ref sweepHitResult, bTeleport);
	}

	public void D_K2_SetActorRelativeTransform(in FTransformDouble relativeTransform, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		UKuroEffectSystemHandleHelperLibrary.ActorHandle_D_K2_SetActorRelativeTransform(id, ref relativeTransform, bSweep, ref sweepHitResult, bTeleport);
	}

	public void K2_AddActorLocalTransform(in FTransform transform, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		UKuroEffectSystemHandleHelperLibrary.ActorHandle_K2_AddActorLocalTransform(id, ref transform, bSweep, ref sweepHitResult, bTeleport);
	}
}
