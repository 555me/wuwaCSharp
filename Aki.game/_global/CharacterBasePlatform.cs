using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class CharacterBasePlatform : BasePlatform
{
	public Nullable LeaveSphereCenter;

	public double LeaveSphereRadiusSq;

	protected readonly Vector CacheLocation = Vector.Create();

	public CharacterBasePlatform(EntityHandle entityHandle)
		: base(entityHandle)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		IsDeltaBaseSpeedNeedZ = false;
		BP_BasePlatform_C basePlatform = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>().Actor.BasePlatform;
		if (basePlatform != null && ((UnrealObject)basePlatform).IsValid())
		{
			LeaveSphereCenter = UKismetMathLibrary.Conv_VectorToVectorDouble(basePlatform.LeaveSphereCenter);
			LeaveSphereRadiusSq = basePlatform.LeaveSphereRadius * basePlatform.LeaveSphereRadius;
		}
	}

	public override Nullable GetTransform()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (!EntityHandle.Valid)
		{
			return null;
		}
		CharacterActorComponent component = ((Entity)EntityHandle.Entity).GetComponent<CharacterActorComponent>();
		BP_BasePlatform_C basePlatform = component.Actor.BasePlatform;
		if (basePlatform == null || !((UnrealObject)basePlatform).IsValid())
		{
			return null;
		}
		return ((USceneComponent)((ACharacter)component.Actor).Mesh).D_GetSocketTransform(((AActor)basePlatform).RootComponent.AttachSocketName, (ERelativeTransformSpace)0);
	}

	public override bool CheckLeave(Entity entity, Vector location)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle == null || !entityHandle.Valid)
		{
			return true;
		}
		FTransformDouble val = GetTransform() ?? new FTransformDouble();
		FVectorDouble val2 = UKismetMathLibrary.D_TransformLocation(ref val, LeaveSphereCenter ?? new FVectorDouble());
		CacheLocation.DeepCopy(ref val2);
		if (Vector.DistSquared(location, CacheLocation) > LeaveSphereRadiusSq)
		{
			return true;
		}
		return false;
	}
}
