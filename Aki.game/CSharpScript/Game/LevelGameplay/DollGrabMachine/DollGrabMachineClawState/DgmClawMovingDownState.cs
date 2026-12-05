using System;
using AkiClient.Game.Aki.GamePlay.DollGrab;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabMachineClawState;

public class DgmClawMovingDownState : DgmClawBaseMoveState
{
	private float DownMaxDistance;

	private float CurrentDownDistance;

	private float ChainScaleRatio;

	private readonly AActor? ClawChainActor;

	private float MoveSpeed;

	private int ClawMoveEventHandle = -1;

	public DgmClawMovingDownState(SceneItemDollGrabMachineComponent owner, AActor clawActor, AActor clawRootActor, AActor clawChainActor, FTransformDouble ownerActorTransform)
		: base(owner, clawActor, clawRootActor, ownerActorTransform)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ClawChainActor = clawChainActor;
		StateInternal = EDollGrabMachineClawState.MovingDown;
		NextStateMap.Add(EDollGrabMachineClawState.Grabbing, null);
	}

	public override void Enter()
	{
		if (!IsFirstEnter && DollGrabModel.Instance.DollGrabMachineGlobalConfig != null)
		{
			IsFirstEnter = true;
			BP_DollGrabMachineGlobalConfig_C dollGrabMachineGlobalConfig = DollGrabModel.Instance.DollGrabMachineGlobalConfig;
			MoveSpeed = dollGrabMachineGlobalConfig.钩爪下探速度;
			ChainScaleRatio = dollGrabMachineGlobalConfig.钩爪锁链缩放比例;
			DownMaxDistance = dollGrabMachineGlobalConfig.钩爪下探距离限制 * 100f;
		}
		Owner.StartClawTriggerOverlap();
		CurrentDownDistance = 0f;
	}

	public override void Update(float delta)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (ClawMoveEventHandle < 0)
		{
			ClawMoveEventHandle = AudioSystem.Instance.PostEvent("play_nteract_crane_game_crane_up_down", ClawRootActor, (Nullable)null);
		}
		float num = MoveSpeed * delta / 10f;
		CurrentDownDistance += num;
		if (CurrentDownDistance >= DownMaxDistance)
		{
			num -= CurrentDownDistance - DownMaxDistance;
		}
		MathUtils.Instance.CommonTempVector.Set(0.0, 0.0, (double)(0f - num));
		float num2 = num / ChainScaleRatio;
		FVectorDouble val = ClawChainActor.D_GetActorScale3D();
		val.Z += num2;
		ClawChainActor.D_SetActorScale3D(val);
		FHitResult val2 = null;
		ClawActor.K2_AddActorWorldOffset(MathUtils.Instance.CommonTempVector.ToUeVectorOld(), false, ref val2, false);
		if (CurrentDownDistance >= DownMaxDistance)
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
