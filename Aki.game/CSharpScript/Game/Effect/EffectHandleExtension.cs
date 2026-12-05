using System;
using UnrealEngine;

namespace CSharpScript.Game.Effect;

public static class EffectHandleExtension
{
	public static bool IsValid(this OneOf<KuroEffectActorHandle, AActor> self)
	{
		if (self.IsT1)
		{
			return self.AsT1.IsValid();
		}
		if (self.IsT2)
		{
			return ((UnrealObject)self.AsT2).IsValid();
		}
		return false;
	}

	public static void SetActorHiddenInGame(this OneOf<KuroEffectActorHandle, AActor> self, bool hiddenInGame)
	{
		if (self.IsT1)
		{
			self.AsT1.SetActorHiddenInGame(hiddenInGame);
		}
		else if (self.IsT2)
		{
			self.AsT2.SetActorHiddenInGame(hiddenInGame);
		}
	}

	public static void K2_AttachToActor(this OneOf<KuroEffectActorHandle, AActor> self, AActor? parent, in Nullable socketName, EAttachmentRule locationRule, EAttachmentRule rotationRule, EAttachmentRule scaleRule, bool bWeldSimulatedBodies)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.K2_AttachToActor(parent, socketName ?? FName.NAME_None, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies);
		}
		else if (self.IsT2)
		{
			self.AsT2.K2_AttachToActor(parent, socketName ?? FName.NAME_None, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies, true);
		}
	}

	public static void K2_AttachToComponent(this OneOf<KuroEffectActorHandle, AActor> self, USceneComponent? parent, Nullable socketName, EAttachmentRule locationRule, EAttachmentRule rotationRule, EAttachmentRule scaleRule, bool bWeldSimulatedBodies)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.K2_AttachToComponent(parent, socketName ?? FName.NAME_None, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies);
		}
		else if (self.IsT2)
		{
			self.AsT2.K2_AttachToComponent(parent, socketName ?? FName.NAME_None, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies, true);
		}
	}

	public static FVectorDouble GetActorLocation(this OneOf<KuroEffectActorHandle, AActor> self)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			return self.AsT1.GetActorLocation();
		}
		if (self.IsT2)
		{
			return self.AsT2.D_K2_GetActorLocation();
		}
		return default;
	}

	public static FVectorDouble D_K2_GetActorLocation(this OneOf<KuroEffectActorHandle, AActor> self)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			return self.AsT1.D_K2_GetActorLocation();
		}
		if (self.IsT2)
		{
			return self.AsT2.D_K2_GetActorLocation();
		}
		return default;
	}

	public static FRotator K2_GetActorRotation(this OneOf<KuroEffectActorHandle, AActor> self)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			return self.AsT1.K2_GetActorRotation();
		}
		if (self.IsT2)
		{
			return self.AsT2.K2_GetActorRotation();
		}
		return default;
	}

	public static FVectorDouble D_GetActorScale3D(this OneOf<KuroEffectActorHandle, AActor> self)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			return self.AsT1.D_GetActorScale3D();
		}
		if (self.IsT2)
		{
			return self.AsT2.D_GetActorScale3D();
		}
		return default;
	}

	public static bool D_K2_SetActorLocation(this OneOf<KuroEffectActorHandle, AActor> self, in FVectorDouble location, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			return self.AsT1.D_K2_SetActorLocation(in location, bSweep, ref sweepHitResult, bTeleport);
		}
		if (self.IsT2)
		{
			return self.AsT2.D_K2_SetActorLocation(location, bSweep, ref sweepHitResult, bTeleport);
		}
		return false;
	}

	public static bool K2_SetActorRotation(this OneOf<KuroEffectActorHandle, AActor> self, in FRotator rotation, bool bTeleportPhysics)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			return self.AsT1.K2_SetActorRotation(in rotation, bTeleportPhysics);
		}
		if (self.IsT2)
		{
			return self.AsT2.K2_SetActorRotation(rotation, bTeleportPhysics);
		}
		return false;
	}

	public static void D_SetActorScale3D(this OneOf<KuroEffectActorHandle, AActor> self, in FVectorDouble scale)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.D_SetActorScale3D(in scale);
		}
		else if (self.IsT2)
		{
			self.AsT2.D_SetActorScale3D(scale);
		}
	}

	public static bool D_K2_SetActorLocationAndRotation(this OneOf<KuroEffectActorHandle, AActor> self, in FVectorDouble location, in FRotator rotation, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			return self.AsT1.D_K2_SetActorLocationAndRotation(in location, in rotation, bSweep: false, ref sweepHitResult, bTeleport: true);
		}
		if (self.IsT2)
		{
			return self.AsT2.D_K2_SetActorLocationAndRotation(location, rotation, false, ref sweepHitResult, true);
		}
		return false;
	}

	public static void D_K2_AddActorWorldOffset(this OneOf<KuroEffectActorHandle, AActor> self, in FVectorDouble deltaLocation, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.D_K2_AddActorWorldOffset(in deltaLocation, bSweep, ref sweepHitResult, bTeleport);
		}
		else if (self.IsT2)
		{
			self.AsT2.D_K2_AddActorWorldOffset(deltaLocation, bSweep, ref sweepHitResult, bTeleport);
		}
	}

	public static bool D_K2_SetActorTransform(this OneOf<KuroEffectActorHandle, AActor> self, in FTransformDouble transform, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		if (self.IsT1)
		{
			return self.AsT1.D_K2_SetActorTransform(in transform, bSweep, ref sweepHitResult, bTeleport);
		}
		if (self.IsT2)
		{
			return self.AsT2.D_K2_SetActorTransform(ref transform, bSweep, ref sweepHitResult, bTeleport);
		}
		return false;
	}

	public static void D_K2_SetActorRelativeLocation(this OneOf<KuroEffectActorHandle, AActor> self, in FVectorDouble relativeLocation, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.D_K2_SetActorRelativeLocation(in relativeLocation, bSweep, ref sweepHitResult, bTeleport);
		}
		else if (self.IsT2)
		{
			self.AsT2.D_K2_SetActorRelativeLocation(relativeLocation, bSweep, ref sweepHitResult, bTeleport);
		}
	}

	public static void K2_SetActorRelativeRotation(this OneOf<KuroEffectActorHandle, AActor> self, in FRotator relativeRotation, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.K2_SetActorRelativeRotation(in relativeRotation, bSweep, ref sweepHitResult, bTeleport);
		}
		else if (self.IsT2)
		{
			self.AsT2.K2_SetActorRelativeRotation(relativeRotation, bSweep, ref sweepHitResult, bTeleport);
		}
	}

	public static void D_K2_SetActorRelativeTransform(this OneOf<KuroEffectActorHandle, AActor> self, in FTransformDouble relativeTransform, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		if (self.IsT1)
		{
			self.AsT1.D_K2_SetActorRelativeTransform(in relativeTransform, bSweep, ref sweepHitResult, bTeleport);
		}
		else if (self.IsT2)
		{
			self.AsT2.D_K2_SetActorRelativeTransform(ref relativeTransform, bSweep, ref sweepHitResult, bTeleport);
		}
	}

	public static void K2_AddActorLocalTransform(this OneOf<KuroEffectActorHandle, AActor> self, in FTransform transform, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport)
	{
		if (self.IsT1)
		{
			self.AsT1.K2_AddActorLocalTransform(in transform, bSweep, ref sweepHitResult, bTeleport);
		}
		else if (self.IsT2)
		{
			self.AsT2.K2_AddActorLocalTransform(ref transform, bSweep, ref sweepHitResult, bTeleport);
		}
	}
}
