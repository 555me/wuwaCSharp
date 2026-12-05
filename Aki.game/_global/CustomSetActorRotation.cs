using System;
using UnrealEngine;

public class CustomSetActorRotation : CustomActionBase
{
	private readonly Vector CacheVector = Vector.Create();

	private readonly Vector CacheVector2 = Vector.Create();

	private readonly Rotator CacheRotator = Rotator.Create();

	private float DeltaTime;

	private readonly CharacterActorComponent ActorComp;

	private readonly BaseActorComponent TargetActorComp;

	private readonly CharacterAnimationComponent AnimComp;

	private readonly double Angle;

	private readonly ECustomSetRotationType RotationType;

	private readonly int ModelBufferTime;

	public CustomSetActorRotation(CharacterActorComponent actorComp, BaseActorComponent targetActorComp, CharacterAnimationComponent animComp, double angle, ECustomSetRotationType rotationType, Action? callback = null, int modelBufferTime = 200)
	{
		ActorComp = actorComp;
		TargetActorComp = targetActorComp;
		AnimComp = animComp;
		Angle = angle;
		RotationType = rotationType;
		Callback = callback;
		ModelBufferTime = modelBufferTime;
	}

	protected override void OnRunAction()
	{
		if (ActorComp == null || AnimComp == null || TargetActorComp == null)
		{
			Finish(success: false);
			return;
		}
		DeltaTime = 0f;
		CacheVector2.DeepCopy(ActorComp.ActorGravityDirectProxy);
		CacheVector2.UnaryNegation(CacheVector2);
		CacheVector2.Normalize(9.99999993922529E-09);
		if (RotationType == ECustomSetRotationType.FaceToTarget)
		{
			CacheVector.DeepCopy(TargetActorComp.ActorLocationProxy);
			CacheVector.SubtractionEqual(ActorComp.ActorLocationProxy);
			if (Angle != 0.0)
			{
				CacheVector.RotateAngleAxis(Angle, CacheVector2, CacheVector);
			}
		}
		else if (RotationType == ECustomSetRotationType.TargetForward)
		{
			CacheVector.DeepCopy(TargetActorComp.ActorForwardProxy);
			if (Angle != 0.0)
			{
				CacheVector.RotateAngleAxis(Angle, CacheVector2, CacheVector);
			}
		}
	}

	protected override void OnCheckFinish(float deltaTime)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		if (IsFinish)
		{
			return;
		}
		DeltaTime += deltaTime;
		double value = GravityUtils.Instance.GetAngleOffsetInGravityForActor(ActorComp, ActorComp.ActorForwardProxy, CacheVector);
		if (DeltaTime > 1000f || CacheVector.IsNearlyZero(9.999999747378752E-05) || Math.Abs(value) < 10.0)
		{
			if (CacheVector.IsNearlyZero(9.999999747378752E-05))
			{
				CacheRotator.DeepCopy(ActorComp.ActorRotationProxy);
			}
			else
			{
				MathUtils.Instance.LookRotationUpFirst(CacheVector, CacheVector2, (object)CacheRotator);
			}
			Nullable val = AnimComp?.GetMeshTransform();
			if (val.HasValue)
			{
				ActorComp.SetActorRotation(CacheRotator.ToUeRotator(), "[CharacterCustomActionComponent]", sweep: false);
				ActorComp.ClearInput();
				AnimComp?.SetModelBuffer(val.Value, ModelBufferTime);
			}
			Finish(success: true);
		}
		else
		{
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)CacheVector), clearGravityDirect: true);
			ActorComp.SetOverrideTurnSpeed(180f);
		}
	}
}
