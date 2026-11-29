using System;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

public sealed class BubbleBarrierRotationAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : BubbleBarrierAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly BubbleRotationSolver _rotationSolver = new BubbleRotationSolver();

	private FRotator _rotateStartRot;

	private FVector _rotateAxis;

	private FVector _rotateOffset;

	private double _lastTickTimestamp;

	public override bool NeedTickInternal => true;

	public override bool OnAddAbility(Entity entity)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		if (base.OnAddAbility(entity))
		{
			BubbleBarrierRotationRequest? bubbleBarrierRotationRequest = Component?.ConsumeRotationRequest();
			if (bubbleBarrierRotationRequest.HasValue)
			{
				BubbleBarrierRotationRequest valueOrDefault = bubbleBarrierRotationRequest.GetValueOrDefault();
				if (Component.RuntimeRootComponent != null)
				{
					USceneComponent runtimeRootComponent = Component.RuntimeRootComponent;
					BubbleWorld runtimeWorld = Component.RuntimeWorld;
					FTransformDouble val = runtimeRootComponent.D_K2_GetComponentToWorld();
					int coreSlot = runtimeWorld.CoreSlot;
					FVectorDouble val2 = UKismetMathLibrary.D_TransformLocation(ref val, new FVectorDouble((coreSlot >= 0) ? runtimeWorld.GetLocalX(coreSlot) : 0.0, (coreSlot >= 0) ? runtimeWorld.GetLocalY(coreSlot) : 0.0, (coreSlot >= 0) ? runtimeWorld.GetLocalZ(coreSlot) : 0.0));
					if (!_rotationSolver.Start(val2.X, val2.Y, val2.Z, valueOrDefault.Origin.X + valueOrDefault.Direction.X * valueOrDefault.HitT, valueOrDefault.Origin.Y + valueOrDefault.Direction.Y * valueOrDefault.HitT, valueOrDefault.Origin.Z + valueOrDefault.Direction.Z * valueOrDefault.HitT, valueOrDefault.Direction.X, valueOrDefault.Direction.Y, valueOrDefault.Direction.Z, Component.RuntimeRotateAngle, Component.RuntimeRotateDurationMs, Component.RuntimeBubbleConfig?.RotateCurve))
					{
						return false;
					}
					_rotateAxis = new FVector((float)_rotationSolver.AxisX, (float)_rotationSolver.AxisY, (float)_rotationSolver.AxisZ);
					FVectorDouble val3 = runtimeRootComponent.D_K2_GetComponentLocation();
					_rotateOffset = new FVector((float)(val3.X - val2.X), (float)(val3.Y - val2.Y), (float)(val3.Z - val2.Z));
					_rotateStartRot = runtimeRootComponent.K2_GetComponentRotation();
					return true;
				}
			}
		}
		return false;
	}

	public override void OnActivated(Entity entity)
	{
		Component.RuntimeState = BubbleBarrierDefine.EBubbleBarrierState.Rotating;
		_lastTickTimestamp = TimerSystem.GameplayTimeInstance.Now;
		if (Component.RuntimeRotateDurationMs == 0f)
		{
			OnTick(entity, 0f);
		}
		else
		{
			SetConstantTickRequested(entity, requested: true);
		}
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		USceneComponent val = Component?.RuntimeRootComponent;
		if (val == null)
		{
			Component?.RemoveRuntimeAbility(Type);
			return;
		}
		double now = TimerSystem.GameplayTimeInstance.Now;
		float deltaMs = (float)Math.Max(now - _lastTickTimestamp, 0.0);
		_lastTickTimestamp = now;
		float num = _rotationSolver.Tick(deltaMs);
		FRotator val2 = UKismetMathLibrary.RotatorFromAxisAndAngle(_rotateAxis, num);
		FRotator val3 = UKismetMathLibrary.ComposeRotators(_rotateStartRot, val2);
		FVector val4 = UKismetMathLibrary.RotateAngleAxis(_rotateOffset, num, _rotateAxis);
		FVectorDouble val5 = new FVectorDouble(_rotationSolver.PivotX + (double)val4.X, _rotationSolver.PivotY + (double)val4.Y, _rotationSolver.PivotZ + (double)val4.Z);
		val.D_K2_SetWorldLocationAndRotation(val5, val3, false, ref WorldGlobal.SweepHitResult, false);
		if (_rotationSolver.IsFinished)
		{
			Component.RuntimeState = BubbleBarrierDefine.EBubbleBarrierState.Static;
			Component.RemoveRuntimeAbility(Type);
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		SetConstantTickRequested(entity, requested: false);
		_lastTickTimestamp = 0.0;
	}
}
