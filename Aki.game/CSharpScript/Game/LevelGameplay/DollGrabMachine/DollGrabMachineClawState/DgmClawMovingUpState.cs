using System;
using AkiClient.Game.Aki.GamePlay.DollGrab;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabMachineClawState;

public class DgmClawMovingUpState : DgmClawBaseMoveState
{
	private readonly AActor? ClawChainActor;

	private float ChainScaleRatio;

	private float UpMaxDistance;

	private float CurrentUpDistance;

	private float MoveSpeed;

	private int ClawMoveEventHandle = -1;

	public DgmClawMovingUpState(SceneItemDollGrabMachineComponent owner, AActor clawActor, AActor clawRootActor, AActor clawChainActor, FTransformDouble ownerActorTransform)
		: base(owner, clawActor, clawRootActor, ownerActorTransform)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		StateInternal = EDollGrabMachineClawState.MovingUp;
		ClawChainActor = clawChainActor;
		NextStateMap.Add(EDollGrabMachineClawState.Idle, () => Owner.IsMachineActive);
		NextStateMap.Add(EDollGrabMachineClawState.Reset, () => !Owner.IsMachineActive);
	}

	public override void Enter()
	{
		if (!IsFirstEnter && DollGrabModel.Instance.DollGrabMachineGlobalConfig != null)
		{
			IsFirstEnter = true;
			BP_DollGrabMachineGlobalConfig_C dollGrabMachineGlobalConfig = DollGrabModel.Instance.DollGrabMachineGlobalConfig;
			MoveSpeed = dollGrabMachineGlobalConfig.钩爪上升速度;
			ChainScaleRatio = dollGrabMachineGlobalConfig.钩爪锁链缩放比例;
			UpMaxDistance = dollGrabMachineGlobalConfig.钩爪下探距离限制 * 100f;
		}
		CurrentUpDistance = 0f;
	}

	public override void Update(float delta)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (ClawMoveEventHandle < 0)
		{
			ClawMoveEventHandle = AudioSystem.Instance.PostEvent("play_nteract_crane_game_crane_up_down", ClawRootActor, (Nullable)null);
		}
		float num = MoveSpeed * delta / 10f;
		CurrentUpDistance += num;
		bool flag = CurrentUpDistance >= UpMaxDistance;
		if (flag)
		{
			num -= CurrentUpDistance - UpMaxDistance;
		}
		MathUtils.Instance.CommonTempVector.Set(0.0, 0.0, (double)num);
		float num2 = num / ChainScaleRatio;
		FVectorDouble val = ClawChainActor.D_GetActorScale3D();
		val.Z -= num2;
		ClawChainActor.D_SetActorScale3D(val);
		FHitResult val2 = null;
		ClawActor.K2_AddActorWorldOffset(MathUtils.Instance.CommonTempVector.ToUeVectorOld(), false, ref val2, false);
		if (flag)
		{
			End();
		}
	}

	public override void Pause()
	{
		if (ClawMoveEventHandle > 0)
		{
			AudioSystem.Instance.ExecuteAction(ClawMoveEventHandle, (EAudioActionType)0, (Nullable)null);
			ClawMoveEventHandle = -1;
		}
	}

	public override void Resume()
	{
		if (ClawMoveEventHandle < 0)
		{
			ClawMoveEventHandle = AudioSystem.Instance.PostEvent("play_nteract_crane_game_crane_up_down", ClawRootActor, (Nullable)null);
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
