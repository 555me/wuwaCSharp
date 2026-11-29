using System;
using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionCheckPositionState : AiStateMachineCondition
{
	private ECharPositionState PositionState;

	public AiStateMachineConditionCheckPositionState(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool RegisterEvents()
	{
		if (base.RegisterEvents() && Node.Entity != null && !EventSystem.Instance.HasWithTarget((object)Node.Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnCharPositionStateChanged)))
		{
			EventSystem.Instance.AddWithTarget((object)Node.Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnCharPositionStateChanged));
			return true;
		}
		return false;
	}

	protected override bool UnregisterEvents()
	{
		if (base.UnregisterEvents() && Node.Entity != null && EventSystem.Instance.HasWithTarget((object)Node.Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnCharPositionStateChanged)))
		{
			EventSystem.Instance.RemoveWithTarget((object)Node.Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnCharPositionStateChanged));
			return true;
		}
		return false;
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		PositionState = (ECharPositionState)condition.CondCheckPositionState.PositionState;
		return true;
	}

	protected override void OnTick()
	{
		ResultSelf = Node.UnifiedStateComponent.PositionState == PositionState;
	}

	private void OnCharPositionStateChanged(ECharPositionState oldState, ECharPositionState newState)
	{
		ResultSelf = Node.UnifiedStateComponent.PositionState == PositionState;
		AiStateMachineBase? node = Node;
		if (node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Activated)
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.TickStateMachine(Result, "AiStateMachineConditionCheckPositionState", Node.Name);
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		outBuilder.Append("有仇恨\n");
	}
}
