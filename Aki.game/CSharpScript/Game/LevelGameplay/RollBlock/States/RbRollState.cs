using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Gameplay.RollBlock;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.RollBlock.States;

public class RbRollState(RbBlockComponent owner) : RbBaseMoveState(owner)
{
	public RbRollMovement? Info;

	private Vector? CurMoveDir = Vector.Create();

	private float RollingTimer;

	private Vector RotationCenter = Vector.Create();

	private Vector RotationAxis = Vector.Create();

	private float BlockRollTime;

	private Nullable OriginTrans;

	public BP_RollBlockGameplaySetting_C? GameplaySetting;

	public override bool NeedUpdateInternal => true;

	public override void Enter(OneOf<RbBlockIdlePbState, RbJumpMovement, RbRollMovement> info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (!RollBlockDefind.isRbBlockRollState(info))
		{
			Log.Instance.Error((ELogModule)307, (ELogAuthor)32, "RbIdleState Enter without MovingState info", default(ReadOnlySpan<(string, object)>));
			return;
		}
		StateName = ERollBlockMoveState.Roll;
		Info = info.AsT3;
		Owner.AvailableInputDirs = new List<RbGridDirection>();
		RbRollMovement? info2 = Info;
		Nullable val = ((info2 != null) ? new Nullable(info2.Direction) : ((Nullable)null));
		if (val.HasValue)
		{
			CurMoveDir = Owner.PbDirToVector(val.Value);
		}
		RollingTimer = 0f;
		OriginTrans = Owner.Transform;
		GameplaySetting = RollBlockController.Instance.GameplaySetting;
		RotationAxis = Vector.Create((IVector)(object)CurMoveDir);
		RotationAxis.CrossProductEqual(Vector.Create(0.0, 0.0, 1.0));
		RotationCenter = Owner.CalculateRotationCenter(50f, CurMoveDir);
		IsFinishedInternal = false;
		BlockRollTime = (Owner.IsMainController ? GameplaySetting.BlockRollTime : GameplaySetting.VisionBlockRollTime);
	}

	public override void Update(float delta)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (!(RollingTimer >= BlockRollTime) && Info != null && CurMoveDir != null && OriginTrans.HasValue && GameplaySetting != null && Owner != null)
		{
			RollingTimer += delta / (float)TimeUtil.Instance.InverseMillisecond;
			float alpha = MathUtils.Instance.Clamp(RollingTimer / BlockRollTime, 0f, 1f);
			FTransformDouble actorTransform = CalcNewTransform(alpha);
			Owner.SetActorTransform(actorTransform);
			if (RollingTimer >= BlockRollTime)
			{
				OnBlockRollFinish(((EntityComponent)Owner).Entity);
			}
		}
	}

	private FTransformDouble CalcNewTransform(float alpha)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble value = OriginTrans.Value;
		Vector val = Vector.Create((IVector)(object)value.GetLocation());
		value = OriginTrans.Value;
		FQuat rotation = value.GetRotation();
		FVector val2 = RotationAxis.ToUeVectorOld();
		FQuat val3 = new FQuat(ref val2, -(float)Math.PI / 2f * alpha);
		Vector val4 = Vector.Create();
		val.Subtraction(RotationCenter, val4);
		val2 = val4.ToUeVectorOld();
		FVector val5 = val3.RotateVector(ref val2);
		FVector val6 = RotationCenter.ToUeVectorOld();
		FVector val7 = (ref val5) + (ref val6);
		FQuat val8 = (ref val3) * (ref rotation);
		FRotator val9 = val8.Rotator();
		FVectorDouble val10 = new FVectorDouble(ref val7);
		value = OriginTrans.Value;
		val2 = value.GetScale3D();
		return new FTransformDouble(ref val9, ref val10, ref val2);
	}

	private void OnBlockRollFinish(Entity entity)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble actorTransform = CalcNewTransform(1f);
		Owner.SetActorTransform(actorTransform);
		if (RollBlockController.Instance.IsCurrentIncId(Owner.IncId.Value))
		{
			NotifyServerMovementFinish();
		}
		IsFinishedInternal = true;
	}
}
