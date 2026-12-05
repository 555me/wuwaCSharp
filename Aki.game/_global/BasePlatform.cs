using System;
using Aki.Protocol;
using Google.Protobuf;
using UnrealEngine;

public class BasePlatform
{
	public EntityHandle? EntityHandle;

	public int CreatureDataId;

	public bool IsDeltaBaseSpeedNeedZ;

	public BasePlatform(EntityHandle entityHandle)
	{
		EntityHandle = entityHandle;
	}

	public virtual Nullable GetTransform()
	{
		return null;
	}

	public virtual void TransformFromRelativeSpace(FVectorDouble inPosition, FRotator inRotation, ref FVectorDouble outPosition, ref FRotator outRotation)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Nullable transform = GetTransform();
		FTransformDouble val = transform ?? new FTransformDouble();
		outPosition = UKismetMathLibrary.D_TransformLocation(ref val, inPosition);
		val = transform ?? new FTransformDouble();
		outRotation = UKismetMathLibrary.D_TransformRotation(ref val, inRotation);
	}

	public virtual void TransformToRelativeSpace(FVectorDouble inPosition, FRotator inRotation, ref FVectorDouble outPosition, ref FRotator outRotation)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Nullable transform = GetTransform();
		FTransformDouble val = transform ?? new FTransformDouble();
		outPosition = UKismetMathLibrary.D_InverseTransformLocation(ref val, inPosition);
		val = transform ?? new FTransformDouble();
		outRotation = UKismetMathLibrary.D_InverseTransformRotation(ref val, inRotation);
	}

	public virtual bool CheckLeave(Entity entity, Vector location)
	{
		return false;
	}

	public virtual void OnCharacterEnter(Entity entity, UCharacterMovementComponent characterMovement)
	{
	}

	protected void RequestEnterOrLeave(bool isEnter)
	{
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle == null || !entityHandle.Valid)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)32, "[BasePlatform.RequestEnterOrLeave] EntityHandle无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		VehiclePlatformGetOnRequest val = VehiclePlatformGetOnRequest.Create();
		long creatureDataId = EntityHandle.CreatureDataId;
		val.EntityId = creatureDataId;
		val.IsGetOn = isEnter;
		Net.Instance.Call((ERequestMessageId)21411, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
		}), 0);
	}
}
