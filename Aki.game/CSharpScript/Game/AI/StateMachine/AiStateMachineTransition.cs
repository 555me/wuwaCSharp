using System.Collections.Generic;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.AI.StateMachine.Condition;
using CSharpScript.Game.Utils.CombatStateMachine;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.AI.StateMachine;

public class AiStateMachineTransition
{
	public AiStateMachineBase? Node;

	public int From;

	public int To;

	public CombatStateMachineDefine.Fsm.ETransitionPredictionType? TransitionPredictionType;

	public int Weight;

	public List<CombatStateMachineDefine.Fsm.Condition>? ConditionDatas;

	public AiStateMachineCondition? Condition;

	public List<AiStateMachineCondition>? Conditions;

	public bool HasTaskFinishCondition;

	public AiStateMachineTransition(AiStateMachineBase node, CombatStateMachineDefine.Fsm.Transition transition)
	{
		Node = node;
		From = ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Owner.GetNodeData(transition.From)?.Uuid ?? 0;
		To = ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Owner.GetNodeData(transition.To)?.Uuid ?? 0;
		TransitionPredictionType = transition.TransitionPredictionType;
		Weight = transition.Weight;
		ConditionDatas = transition.Conditions;
		Condition = AiStateMachineModel.Instance.AiStateMachineFactory.CreateCondition(this, transition.Conditions[0], 0);
		HasTaskFinishCondition = Condition.HasTaskFinishCondition;
	}

	public void Enter()
	{
		Condition.Enter();
	}

	public void Exit()
	{
		Condition.Exit();
	}

	public void Tick()
	{
		Condition.Tick();
	}

	public bool CheckPredictionCondition()
	{
		if ((TransitionPredictionType == CombatStateMachineDefine.Fsm.ETransitionPredictionType.Autonomous && Node.ActorComponent.IsAutonomousProxy) || TransitionPredictionType == CombatStateMachineDefine.Fsm.ETransitionPredictionType.Simulated)
		{
			return Condition.Result;
		}
		return false;
	}

	public bool CanPrediction()
	{
		if (TransitionPredictionType != CombatStateMachineDefine.Fsm.ETransitionPredictionType.Autonomous || !Node.ActorComponent.IsAutonomousProxy)
		{
			return TransitionPredictionType == CombatStateMachineDefine.Fsm.ETransitionPredictionType.Simulated;
		}
		return true;
	}

	public bool GetResult()
	{
		return Condition.Result;
	}

	public void HandleServerDebugInfo(RepeatedField<bool> conditions)
	{
		Condition.HandleServerDebugInfo(conditions);
	}

	public void Clear()
	{
		Condition.Clear();
		Node = null;
		ConditionDatas = null;
		Condition = null;
		Conditions = null;
	}
}
