using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction.ActionImplement;

public class EntityJumpFixTimeAction : EntityMoveAction
{
	private float CurrentJumpTime;

	private float SignOffsetRate;

	private readonly Vector StartLocation = Vector.Create();

	private readonly Vector TempVector = Vector.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	protected override void OnExecuteAction()
	{
		BaseActorComponent moveActorComp = GetMoveActorComp();
		if (moveActorComp == null)
		{
			FinishExecute();
			return;
		}
		IJumpConfig jumpConfig = Config as IJumpConfig;
		CurrentJumpTime = 0f;
		StartLocation.DeepCopy(moveActorComp.ActorLocationProxy);
		float num = (float)(TargetLocation.Z - StartLocation.Z);
		if (num >= 0f)
		{
			SignOffsetRate = MathCommon.Clamp(num / jumpConfig.MaxRiseHeightEdge, 0f, 1f);
		}
		else
		{
			SignOffsetRate = MathCommon.Clamp(num / jumpConfig.MaxFallHeightEdge, -1f, 0f);
		}
	}

	protected override void OnInterruptAction()
	{
	}

	public override void TickAction(float delta)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent moveActorComp = GetMoveActorComp();
		if (moveActorComp == null)
		{
			FinishExecute();
			return;
		}
		IJumpConfig jumpConfig = Config as IJumpConfig;
		CurrentJumpTime += delta;
		if (CurrentJumpTime >= jumpConfig.JumpTime)
		{
			moveActorComp.SetActorLocationAndRotation(TargetLocation.ToUeVector(false), TargetRotator.ToUeRotator(), "EntityJumpFixTimeAction");
			if (moveActorComp is CharacterActorComponent characterActorComponent)
			{
				characterActorComponent.SetInputRotator((IRotator)(object)TempRotator);
			}
			FinishExecute();
			return;
		}
		float num = MathCommon.Clamp(CurrentJumpTime / jumpConfig.JumpTime, 0f, 1f);
		Vector.Lerp(StartLocation, TargetLocation, (double)num, TempVector);
		float powerCurveValue = GetPowerCurveValue(num, 2f);
		float num2 = 0f;
		num2 = ((!(SignOffsetRate > 0f)) ? jumpConfig.MoveFallCurve.GetFloatValue(num) : jumpConfig.MoveRiseCurve.GetFloatValue(num));
		float num3 = Math.Abs(SignOffsetRate);
		float num4 = (powerCurveValue * (1f - num3) + num2 * num3) * jumpConfig.MoveBaseHeightOffset;
		Vector tempVector = TempVector;
		tempVector.Z += (double)num4;
		Rotator actorRotationProxy = moveActorComp.ActorRotationProxy;
		if (!actorRotationProxy.Equals2((IRotator)(object)TargetRotator, 0.0001f))
		{
			TempRotator.DeepCopy(TargetRotator);
			MathUtils.Instance.RotatorInterpConstantTo(actorRotationProxy, TempRotator, delta * 0.001f, jumpConfig.RotateSpeed, TempRotator);
			moveActorComp.SetActorLocationAndRotation(TempVector.ToUeVector(false), TempRotator.ToUeRotator(), "EntityJumpFixTimeAction");
			if (moveActorComp is CharacterActorComponent characterActorComponent2)
			{
				characterActorComponent2.SetInputRotator((IRotator)(object)TempRotator);
			}
		}
		else
		{
			moveActorComp.SetActorLocation(TempVector.ToUeVector(false), "EntityJumpFixTimeAction", sweep: false);
		}
	}

	private float GetPowerCurveValue(float key, float pow)
	{
		return 1f - (float)Math.Pow(Math.Abs(2f * key - 1f), pow);
	}
}
