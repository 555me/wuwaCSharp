using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabMachineClawState;

public class DgmClawResetState : DgmClawBaseMoveState
{
	private float ResetTime;

	private readonly FVectorDouble OriginalPosition;

	private float RightMoveSpeed;

	private float UpMoveSpeed;

	public DgmClawResetState(SceneItemDollGrabMachineComponent owner, AActor clawActor, AActor clawRootActor, FTransformDouble ownerActorTransform)
		: base(owner, clawActor, clawRootActor, ownerActorTransform)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		StateInternal = EDollGrabMachineClawState.Reset;
		NextStateMap.Add(EDollGrabMachineClawState.Idle, null);
		OriginalPosition = ClawRootActor.D_K2_GetActorLocation();
	}

	public override void Enter()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ClawRootActor.D_K2_GetActorLocation();
		double num = OriginalPosition.X - val.X;
		double num2 = OriginalPosition.Y - val.Y;
		ResetTime = DollGrabModel.Instance.DollGrabMachineGlobalConfig.钩爪复位时间 * 1000f;
		RightMoveSpeed = (float)num / ResetTime;
		UpMoveSpeed = (float)num2 / ResetTime;
	}

	public override void Update(float deltaTime)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		base.Update(deltaTime);
		float num = RightMoveSpeed * deltaTime;
		float num2 = UpMoveSpeed * deltaTime;
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		FVectorDouble val = ClawRootActor.D_K2_GetActorLocation();
		commonTempVector.FromUeVector(ref val);
		Vector commonTempVector2 = MathUtils.Instance.CommonTempVector;
		commonTempVector2.X += (double)num;
		Vector commonTempVector3 = MathUtils.Instance.CommonTempVector;
		commonTempVector3.Y += (double)num2;
		ResetTime -= deltaTime;
		if (ResetTime <= 0f || (MathUtils.Instance.IsNearlyZero((double)num, (double?)null) && MathUtils.Instance.IsNearlyZero((double)num2, (double?)null)))
		{
			ClawRootActor.D_K2_SetActorLocation(OriginalPosition, false, ref WorldGlobal.SweepHitResult, true);
			End();
			Owner.ChangeClawState(EDollGrabMachineClawState.Idle);
		}
		else
		{
			ClawRootActor.D_K2_SetActorLocation(MathUtils.Instance.CommonTempVector.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, true);
		}
	}
}
