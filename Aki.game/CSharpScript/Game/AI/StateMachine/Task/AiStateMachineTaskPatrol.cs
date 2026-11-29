using System;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Utils.CombatStateMachine;
using UnrealEngine;

namespace CSharpScript.Game.AI.StateMachine.Task;

public class AiStateMachineTaskPatrol(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Task state) : AiStateMachineTask(stateMachineNode, state)
{
	private AiPatrolController? PatrolLogic;

	private AiPatrolConfig? PatrolConfig;

	private Entity? Entity;

	private BaseMoveComponent? MoveComp;

	private BaseUnifiedStateComponent? StateComp;

	private CharacterPatrolComponent? PatrolComp;

	private CharacterActorComponent? ActorComp;

	private AiController? AiController;

	public int MoveState;

	public bool OpenDebugMode;

	public int SplineIndex = -1;

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Task state)
	{
		MoveState = state.TaskPatrol.MoveState;
		OpenDebugMode = state.TaskPatrol.OpenDebugMode;
		SplineIndex = state.TaskPatrol.SplineIndex;
		return true;
	}

	public override void OnEnter(long? contextId = null)
	{
		AiController = Node.AiComponent.AiController;
		if (AiController == null)
		{
			Finish();
			return;
		}
		PatrolLogic = AiController.AiPatrol;
		PatrolConfig = PatrolLogic?.GetConfig();
		if (PatrolConfig == null)
		{
			Finish();
			return;
		}
		Entity = ((EntityComponent)AiController.CharAiDesignComp).Entity;
		MoveComp = Entity.GetComponent<BaseMoveComponent>();
		StateComp = Entity.GetComponent<BaseUnifiedStateComponent>();
		PatrolComp = Entity.GetComponent<CharacterPatrolComponent>();
		ActorComp = AiController.CharActorComp;
		if (PatrolComp == null)
		{
			Finish();
		}
		else if (SplineIndex >= 0 && !PatrolLogic.SwitchPatrolSplineByIndex(SplineIndex))
		{
			Finish();
		}
		else
		{
			BeginPatrol();
		}
	}

	public override void OnExit(long? contextId = null)
	{
		if (!Node.TaskFinished)
		{
			if (PatrolComp != null && PatrolConfig != null)
			{
				PatrolComp.PausePatrol(PatrolConfig.SplineEntityId, "AiStateMachineTaskPatrol");
			}
			PatrolFinish();
			Finish();
		}
		if (MoveComp != null)
		{
			MoveComp.StopMoveNew("AiStateMachineTaskPatrol.OnExit");
			MoveComp.IsSpecialMove = false;
		}
	}

	private void Finish()
	{
		Node.TaskFinished = true;
	}

	private void InitPatrolInfo()
	{
		PatrolLogic.GeneratePatrol(initSubPoints: true);
		PatrolLogic.StartPatrol(useLastIndex: true, CallOutside);
		PatrolLogic.ResetBaseInfoByMainPoint(MoveComp, StateComp, MoveState);
	}

	private void CallOutside()
	{
		if (GlobalData.BpEventManager != null)
		{
			PatrolPoint patrolPoint = PatrolLogic?.PatrolPoint;
			if (patrolPoint != null && patrolPoint.IsMain)
			{
				GlobalData.BpEventManager.AI巡逻达到样条点.Broadcast(ActorComp.Actor, PatrolLogic.PatrolIndex);
			}
		}
	}

	private void MoveToPatrolPoint()
	{
		PatrolPoint curPoint = PatrolLogic?.PatrolPoint;
		if (curPoint == null)
		{
			return;
		}
		if (PatrolComp.HasPatrolRecord(PatrolConfig.SplineEntityId))
		{
			PatrolComp.ResumePatrol(PatrolConfig.SplineEntityId, "AiStateMachineTaskPatrol");
			return;
		}
		Action<int> onArrivePointHandle = (int _) =>
		{
			int lastPointRawIndex = PatrolComp.GetLastPointRawIndex();
			if (lastPointRawIndex != -1)
			{
				PatrolLogic.SetPatrolIndex(lastPointRawIndex);
			}
			if (curPoint.IsMain)
			{
				CallOutside();
			}
		};
		Action<ELevelEventState> onPatrolEndHandle = (ELevelEventState result) =>
		{
			if (result == ELevelEventState.Success)
			{
				PatrolFinish();
			}
			Finish();
		};
		PatrolParamsImpl config = new PatrolParamsImpl
		{
			DebugMode = OpenDebugMode,
			StartMode = EPatrolStartMode.NearestPoint,
			ReturnFalseWhenNavigationFailed = false,
			OnArrivePointHandle = onArrivePointHandle,
			OnPatrolEndHandle = onPatrolEndHandle
		};
		PatrolComp.StartPatrol(PatrolConfig.SplineEntityId, config);
	}

	private void PatrolFinish()
	{
		CallOutside();
		PatrolLogic?.PatrolFinish();
	}

	private void BeginPatrol()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (PatrolConfig.ContainZ && MoveComp != null)
		{
			ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)5,
				Context = "[AiStateMachineTaskPatrol.BeginPatrol]"
			});
		}
		InitPatrolInfo();
		if (PatrolLogic?.PatrolPoint == null)
		{
			Finish();
			return;
		}
		MoveToPatrolPoint();
		if (AiController.AiPatrol.StartWithInversePath.HasValue)
		{
			AiController.AiPatrol.StartWithInversePath = null;
		}
	}
}
