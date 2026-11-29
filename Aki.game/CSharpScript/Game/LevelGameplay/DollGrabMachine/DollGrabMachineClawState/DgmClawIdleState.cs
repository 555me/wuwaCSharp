using System;
using AkiClient.Game.Aki.GamePlay.DollGrab;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabMachineClawState;

public class DgmClawIdleState : DgmClawBaseMoveState
{
	private float MoveSpeed;

	private float RightMaxDistance;

	private float RightMinDistance;

	private float ForwardMaxDistance;

	private float ForwardMinDistance;

	private int ClawMoveEventHandle = -1;

	public DgmClawIdleState(SceneItemDollGrabMachineComponent owner, AActor clawActor, AActor clawRootActor, FTransformDouble ownerActorTransform)
		: base(owner, clawActor, clawRootActor, ownerActorTransform)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		NextStateMap.Add(EDollGrabMachineClawState.Release, () => Owner.IsMachineActive);
		NextStateMap.Add(EDollGrabMachineClawState.Reset, () => !Owner.IsMachineActive);
	}

	public override void Enter()
	{
		if (!IsFirstEnter && DollGrabModel.Instance.DollGrabMachineGlobalConfig != null)
		{
			IsFirstEnter = true;
			BP_DollGrabMachineGlobalConfig_C dollGrabMachineGlobalConfig = DollGrabModel.Instance.DollGrabMachineGlobalConfig;
			MoveSpeed = dollGrabMachineGlobalConfig.钩爪移动速度;
			RightMaxDistance = dollGrabMachineGlobalConfig.钩爪X轴移动距离限制 * 100f * 0.5f + dollGrabMachineGlobalConfig.钩爪X轴起始偏移 * 100f;
			RightMinDistance = dollGrabMachineGlobalConfig.钩爪X轴移动距离限制 * 100f * -0.5f + dollGrabMachineGlobalConfig.钩爪X轴起始偏移 * 100f;
			ForwardMaxDistance = dollGrabMachineGlobalConfig.钩爪Y轴移动距离限制 * 100f * 0.5f + dollGrabMachineGlobalConfig.钩爪Y轴起始偏移 * 100f;
			ForwardMinDistance = dollGrabMachineGlobalConfig.钩爪Y轴移动距离限制 * 100f * -0.5f + dollGrabMachineGlobalConfig.钩爪Y轴起始偏移 * 100f;
		}
	}

	public override void Update(float delta)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		DollGrabMachineClawDirection clawMoveDirection = Owner.ClawMoveDirection;
		float num = clawMoveDirection.X * MoveSpeed * delta / 10f;
		float num2 = clawMoveDirection.Y * MoveSpeed * delta / 10f;
		if (MathUtils.Instance.IsNearlyZero((double)num, (double?)null) && MathUtils.Instance.IsNearlyZero((double)num2, (double?)null))
		{
			if (ClawMoveEventHandle > 0)
			{
				AudioSystem.Instance.ExecuteAction(ClawMoveEventHandle, (EAudioActionType)0, (Nullable)null);
				ClawMoveEventHandle = -1;
			}
			return;
		}
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		FVectorDouble val = ClawRootActor.D_K2_GetActorLocation();
		commonTempVector.FromUeVector(ref val);
		Vector commonTempVector2 = MathUtils.Instance.CommonTempVector2;
		MathUtils.Instance.InverseTransformPosition(OwnerLocation, OwnerRotation, OwnerScale, MathUtils.Instance.CommonTempVector, commonTempVector2);
		commonTempVector2.X += (double)num;
		commonTempVector2.Y += (double)num2;
		if (ClawMoveEventHandle < 0)
		{
			ClawMoveEventHandle = AudioSystem.Instance.PostEvent("play_nteract_crane_game_crane_move", ClawRootActor, (Nullable)null);
		}
		commonTempVector2.X = MathUtils.Instance.Clamp(commonTempVector2.X, (double)RightMinDistance, (double)RightMaxDistance);
		commonTempVector2.Y = MathUtils.Instance.Clamp(commonTempVector2.Y, (double)ForwardMinDistance, (double)ForwardMaxDistance);
		FHitResult val2 = null;
		ClawRootActor.D_K2_SetActorRelativeLocation(commonTempVector2.ToUeVector(false), false, ref val2, false);
	}

	public override void Pause()
	{
		if (ClawMoveEventHandle > 0)
		{
			AudioSystem.Instance.ExecuteAction(ClawMoveEventHandle, (EAudioActionType)0, (Nullable)null);
			ClawMoveEventHandle = -1;
		}
	}

	public override void Exit()
	{
		if (ClawMoveEventHandle > 0)
		{
			AudioSystem.Instance.ExecuteAction(ClawMoveEventHandle, (EAudioActionType)0, (Nullable)null);
			ClawMoveEventHandle = -1;
		}
	}
}
