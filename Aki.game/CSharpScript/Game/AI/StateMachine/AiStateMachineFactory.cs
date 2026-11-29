using System;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.AI.StateMachine.Action;
using CSharpScript.Game.AI.StateMachine.Condition;
using CSharpScript.Game.AI.StateMachine.State;
using CSharpScript.Game.AI.StateMachine.Task;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine;

public class AiStateMachineFactory
{
	public AiStateMachineTask? CreateTask(AiStateMachineBase node, CombatStateMachineDefine.Fsm.Task task)
	{
		AiStateMachineTask aiStateMachineTask = null;
		try
		{
			switch ((CombatStateMachineDefine.Fsm.ETaskType)task.Type)
			{
			case CombatStateMachineDefine.Fsm.ETaskType.TaskSkill:
			case CombatStateMachineDefine.Fsm.ETaskType.TaskSkillByName:
				aiStateMachineTask = new AiStateMachineTaskSkill(node, task);
				break;
			case CombatStateMachineDefine.Fsm.ETaskType.TaskLeaveFight:
				aiStateMachineTask = new AiStateMachineTaskLeaveFight(node, task);
				break;
			case CombatStateMachineDefine.Fsm.ETaskType.TaskMontage:
				aiStateMachineTask = new AiStateMachineTaskMontage(node, task);
				break;
			case CombatStateMachineDefine.Fsm.ETaskType.TaskRandomMontage:
				aiStateMachineTask = new AiStateMachineTaskRandomMontage(node, task);
				break;
			case CombatStateMachineDefine.Fsm.ETaskType.TaskMoveToTarget:
				aiStateMachineTask = new AiStateMachineTaskMoveToTarget(node, task);
				break;
			case CombatStateMachineDefine.Fsm.ETaskType.TaskPatrol:
				aiStateMachineTask = new AiStateMachineTaskPatrol(node, task);
				break;
			case CombatStateMachineDefine.Fsm.ETaskType.TaskBeHitMontage:
				aiStateMachineTask = new AiStateMachineTaskBeHitMontage(node, task);
				break;
			case CombatStateMachineDefine.Fsm.ETaskType.TaskGroupPatrol:
				aiStateMachineTask = new AiStateMachineTaskGroupPatrol(node, task);
				break;
			case CombatStateMachineDefine.Fsm.ETaskType.TaskGroupPerform:
				aiStateMachineTask = new AiStateMachineTaskGroupPerform(node, task);
				break;
			default:
				aiStateMachineTask = new AiStateMachineTask(node, task);
				break;
			}
		}
		catch (Exception ex)
		{
			string message = ex.Message;
			((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Owner.PushErrorMessage($"初始化主状态失败异常 [{node.Name}|{node.Uuid}]\nerror:{message}");
		}
		aiStateMachineTask?.Init();
		return aiStateMachineTask;
	}

	public AiStateMachineState? CreateState(AiStateMachineBase node, CombatStateMachineDefine.Fsm.State state)
	{
		AiStateMachineState aiStateMachineState = null;
		try
		{
			aiStateMachineState = (CombatStateMachineDefine.Fsm.EStateType)state.Type switch
			{
				CombatStateMachineDefine.Fsm.EStateType.BindBuff => new AiStateMachineStateBuff(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindTag => new AiStateMachineStateTag(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindPartPanelVisible => new AiStateMachineStatePartPanelVisible(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindAiHateConfig => new AiStateMachineStateAiHateConfig(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindAiSenseEnable => new AiStateMachineStateAiSenseEnable(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindCue => new AiStateMachineStateCue(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindDisableActor => new AiStateMachineStateDisableActor(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindBoneVisible => new AiStateMachineStateBoneVisible(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindMeshVisible => new AiStateMachineStateMeshVisible(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindBoneCollision => new AiStateMachineStateBoneCollision(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindDeathMontage => new AiStateMachineStateDeathMontage(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindPalsy => new AiStateMachineStatePalsy(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindCollisionChannel => new AiStateMachineStateCollisionChannel(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindDisableCollision => new AiStateMachineStateDisableCollision(node, state), 
				CombatStateMachineDefine.Fsm.EStateType.BindDeathMontageByTag => new AiStateMachineStateDeathMontageByTag(node, state), 
				_ => new AiStateMachineState(node, state), 
			};
		}
		catch (Exception ex)
		{
			string message = ex.Message;
			((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Owner.PushErrorMessage($"初始化节点绑定状态异常 [{node.Name}|{node.Uuid}]\nerror:{message}");
		}
		aiStateMachineState?.Init();
		return aiStateMachineState;
	}

	public AiStateMachineAction? CreateAction(AiStateMachineBase node, CombatStateMachineDefine.Fsm.Action action)
	{
		AiStateMachineAction aiStateMachineAction = null;
		try
		{
			aiStateMachineAction = (CombatStateMachineDefine.Fsm.EActionType)action.Type switch
			{
				CombatStateMachineDefine.Fsm.EActionType.ActionAddBuff => new AiStateMachineActionAddBuff(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionRemoveBuff => new AiStateMachineActionRemoveBuff(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionResetStatus => new AiStateMachineActionResetStatus(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionEnterFight => new AiStateMachineActionEnterFight(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionInstChangeStateTag => new AiStateMachineActionChangeInstState(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionResetPart => new AiStateMachineActionResetPart(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionCue => new AiStateMachineActionCue(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionActivateSkillGroup => new AiStateMachineActionActivateSkillGroup(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionStopMontage => new AiStateMachineActionStopMontage(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionExitHit => new AiStateMachineActionExitHit(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionSendGameplayEvent => new AiStateMachineActionSendGameplayEvent(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionSetRageFullAttribute => new AiStateMachineActionSetRageFullAttribute(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionAddTagCount => new AiStateMachineActionAddTagCount(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionRemoveTagCount => new AiStateMachineActionRemoveTagCount(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionDispatchGameEvent => new AiStateMachineActionDispatchGameEvent(node, action), 
				CombatStateMachineDefine.Fsm.EActionType.ActionCameraLockOn => new AiStateMachineActionCameraLockOn(node, action), 
				_ => new AiStateMachineAction(node, action), 
			};
		}
		catch (Exception ex)
		{
			string message = ex.Message;
			((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Owner.PushErrorMessage($"初始化节点Action失败，初始化异常，node[{node.Name}|{node.Uuid}]\nerror:{message}");
		}
		aiStateMachineAction?.Init();
		return aiStateMachineAction;
	}

	public AiStateMachineCondition CreateCondition(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index, AiStateMachineCondition? parentCondition = null)
	{
		AiStateMachineCondition aiStateMachineCondition = null;
		try
		{
			switch ((CombatStateMachineDefine.Fsm.EConditionType)condition.Type)
			{
			case CombatStateMachineDefine.Fsm.EConditionType.CondAnd:
				aiStateMachineCondition = new AiStateMachineConditionAnd(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondOr:
				aiStateMachineCondition = new AiStateMachineConditionOr(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondTrue:
				aiStateMachineCondition = new AiStateMachineConditionTrue(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondAttribute:
				aiStateMachineCondition = new AiStateMachineConditionAttribute(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondAttributeRate:
				aiStateMachineCondition = new AiStateMachineConditionAttributeRate(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondHate:
				aiStateMachineCondition = new AiStateMachineConditionHate(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondCheckState:
			case CombatStateMachineDefine.Fsm.EConditionType.CondCheckStateByName:
				aiStateMachineCondition = new AiStateMachineConditionCheckState(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondTag:
				aiStateMachineCondition = new AiStateMachineConditionTag(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondTimer:
				aiStateMachineCondition = new AiStateMachineConditionTimer(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondInstStateChange:
				aiStateMachineCondition = new AiStateMachineConditionCheckInstState(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondTaskFinish:
				aiStateMachineCondition = new AiStateMachineConditionTaskFinish(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondBuffStack:
				aiStateMachineCondition = new AiStateMachineConditionBuffStack(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondPartLife:
				aiStateMachineCondition = new AiStateMachineConditionPartLife(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondMontageTimeRemaining:
				aiStateMachineCondition = new AiStateMachineConditionMontageTimeRemaining(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondListenBeHit:
				aiStateMachineCondition = new AiStateMachineConditionListenBeHit(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondCheckPositionState:
				aiStateMachineCondition = new AiStateMachineConditionCheckPositionState(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondHasMoveInput:
				aiStateMachineCondition = new AiStateMachineConditionHasMoveInput(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondMontageTimeElapsing:
				aiStateMachineCondition = new AiStateMachineConditionMontageTimeElapsing(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondCheckGroupPatrol:
				aiStateMachineCondition = new AiStateMachineConditionCheckGroupPatrol(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondCheckGroupPerform:
				aiStateMachineCondition = new AiStateMachineConditionCheckGroupPerform(transition, condition, index);
				break;
			case CombatStateMachineDefine.Fsm.EConditionType.CondCheckLastState:
				aiStateMachineCondition = new AiStateMachineConditionCheckLastState(transition, condition, index);
				break;
			default:
				aiStateMachineCondition = new AiStateMachineCondition(transition, condition, index);
				break;
			}
		}
		catch (Exception ex)
		{
			string message = ex.Message;
			((StateMachineCommon<AiStateMachineGroup, string>)(object)transition.Node).Owner.PushErrorMessage($"初始化节点条件失败，初始化异常，node[{transition.Node.Name}|{transition.Node.Uuid}]，name[{condition.Name}]，type[{condition.Type}]\nerror:{message}");
		}
		aiStateMachineCondition?.Init(parentCondition);
		return aiStateMachineCondition;
	}
}
