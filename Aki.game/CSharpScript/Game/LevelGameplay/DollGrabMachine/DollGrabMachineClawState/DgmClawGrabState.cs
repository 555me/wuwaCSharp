using System;
using AkiClient.Game.Aki.GamePlay.DollGrab;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabMachineClawState;

public class DgmClawGrabState : DgmClawBaseMoveState
{
	private AKuroLevelSequenceActor? SeqActor;

	private float MoveSpeed;

	private float RightMaxDistance;

	private float RightMinDistance;

	private float ForwardMaxDistance;

	private float ForwardMinDistance;

	private DollGrabModel? Model;

	private bool CanMoveClaw;

	private int ClawMoveEventHandle = -1;

	public DgmClawGrabState(SceneItemDollGrabMachineComponent owner, AActor clawActor, AActor clawRootActor, FTransformDouble ownerActorTransform)
		: base(owner, clawActor, clawRootActor, ownerActorTransform)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		StateInternal = EDollGrabMachineClawState.Grabbing;
		NextStateMap.Add(EDollGrabMachineClawState.MovingUp, () => Owner.LastClawState == EDollGrabMachineClawState.MovingDown);
		NextStateMap.Add(EDollGrabMachineClawState.Idle, () => Owner.LastClawState == EDollGrabMachineClawState.Release && (Owner.IsMachineActive || Owner.IsMachinePause));
		NextStateMap.Add(EDollGrabMachineClawState.Reset, () => Owner.LastClawState == EDollGrabMachineClawState.Release && !Owner.IsMachineActive && !Owner.IsMachinePause);
	}

	public override void Enter()
	{
		if (!IsFirstEnter)
		{
			IsFirstEnter = true;
			SeqActor = Owner.ClawAnimSeqActor;
			Model = DollGrabModel.Instance;
			BP_DollGrabMachineGlobalConfig_C dollGrabMachineGlobalConfig = Model.DollGrabMachineGlobalConfig;
			if (dollGrabMachineGlobalConfig != null)
			{
				MoveSpeed = dollGrabMachineGlobalConfig.钩爪移动速度;
				RightMaxDistance = dollGrabMachineGlobalConfig.钩爪X轴移动距离限制 * 100f * 0.5f + dollGrabMachineGlobalConfig.钩爪X轴起始偏移 * 100f;
				RightMinDistance = dollGrabMachineGlobalConfig.钩爪X轴移动距离限制 * 100f * -0.5f + dollGrabMachineGlobalConfig.钩爪X轴起始偏移 * 100f;
				ForwardMaxDistance = dollGrabMachineGlobalConfig.钩爪Y轴移动距离限制 * 100f * 0.5f + dollGrabMachineGlobalConfig.钩爪Y轴起始偏移 * 100f;
				ForwardMinDistance = dollGrabMachineGlobalConfig.钩爪Y轴移动距离限制 * 100f * -0.5f + dollGrabMachineGlobalConfig.钩爪Y轴起始偏移 * 100f;
			}
		}
		if (SeqActor != null && ((ALevelSequenceActor)SeqActor).SequencePlayer != null)
		{
			((UMovieSceneSequencePlayer)((ALevelSequenceActor)SeqActor).SequencePlayer).OnFinished.Add((Action)OnSequenceFinished);
			((UMovieSceneSequencePlayer)((ALevelSequenceActor)SeqActor).SequencePlayer).PlayReverse();
		}
		CanMoveClaw = Model.ClawReleaseStateCanMoveTimeLeave <= 0f;
	}

	public override void Update(float delta)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		if (Model.ClawReleaseStateCanMoveTimeLeave > 0f)
		{
			Model.ClawReleaseStateCanMoveTimeLeave -= delta;
			if (Model.ClawReleaseStateCanMoveTimeLeave <= 0f)
			{
				CanMoveClaw = true;
			}
		}
		if (Owner.LastClawState != EDollGrabMachineClawState.Release || !CanMoveClaw)
		{
			return;
		}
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
		ClawRootActor.D_K2_SetActorRelativeLocation(commonTempVector2.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, false);
	}

	public override void Exit()
	{
		if (SeqActor != null && ((ALevelSequenceActor)SeqActor).SequencePlayer != null)
		{
			((UMovieSceneSequencePlayer)((ALevelSequenceActor)SeqActor).SequencePlayer).OnFinished.Remove((Action)OnSequenceFinished);
		}
		if (ClawMoveEventHandle > 0)
		{
			AudioSystem.Instance.ExecuteAction(ClawMoveEventHandle, (EAudioActionType)0, (Nullable)null);
			ClawMoveEventHandle = -1;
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

	private void OnSequenceFinished()
	{
		Owner.CheckTouchGetItemInClawTrigger();
		End();
		if (Owner.IsMachineActive || Owner.IsMachinePause)
		{
			Owner.ChangeClawState(EDollGrabMachineClawState.Idle);
		}
	}
}
