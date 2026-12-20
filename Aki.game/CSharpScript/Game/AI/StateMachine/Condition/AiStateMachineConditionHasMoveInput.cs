using System;
using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionHasMoveInput : AiStateMachineCondition
{
	public AiStateMachineConditionHasMoveInput(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool RegisterEvents()
	{
		if (base.RegisterEvents() && Node != null && Node.Entity != null)
		{
			bool result = false;
			if (!EventSystem.Instance.HasWithTarget((object)Node.Entity, EEventName.OnInputMoveChanged, (Delegate)new Action<bool, bool>(OnInputMoveChanged)))
			{
				EventSystem.Instance.AddWithTarget((object)Node.Entity, EEventName.OnInputMoveChanged, (Delegate)new Action<bool, bool>(OnInputMoveChanged));
				result = true;
			}
			if (!EventSystem.Instance.HasWithTarget((object)Node.Entity, EEventName.OnFloatingMoveInputChanged, (Delegate)new Action<bool, bool>(OnFloatingMoveInputChanged)))
			{
				EventSystem.Instance.AddWithTarget((object)Node.Entity, EEventName.OnFloatingMoveInputChanged, (Delegate)new Action<bool, bool>(OnFloatingMoveInputChanged));
				result = true;
			}
			return result;
		}
		return false;
	}

	protected override bool UnregisterEvents()
	{
		if (base.UnregisterEvents() && Node != null && Node.Entity != null)
		{
			bool result = false;
			if (EventSystem.Instance.HasWithTarget((object)Node.Entity, EEventName.OnInputMoveChanged, (Delegate)new Action<bool, bool>(OnInputMoveChanged)))
			{
				EventSystem.Instance.RemoveWithTarget((object)Node.Entity, EEventName.OnInputMoveChanged, (Delegate)new Action<bool, bool>(OnInputMoveChanged));
				result = true;
			}
			if (EventSystem.Instance.HasWithTarget((object)Node.Entity, EEventName.OnFloatingMoveInputChanged, (Delegate)new Action<bool, bool>(OnFloatingMoveInputChanged)))
			{
				EventSystem.Instance.RemoveWithTarget((object)Node.Entity, EEventName.OnFloatingMoveInputChanged, (Delegate)new Action<bool, bool>(OnFloatingMoveInputChanged));
				result = true;
			}
			return result;
		}
		return false;
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		if (Node.IsAnyStateNode)
		{
			RegisterEvents();
		}
		return true;
	}

	protected override void OnEnter()
	{
		if (!Node.IsAnyStateNode)
		{
			RegisterEvents();
		}
	}

	protected override void OnExit()
	{
		if (!Node.IsAnyStateNode)
		{
			UnregisterEvents();
		}
	}

	protected override void OnClear()
	{
		UnregisterEvents();
	}

	protected override void OnTick()
	{
		ResultSelf = Node.MoveComponent.HasMoveInput || (Node.FloatingComponent?.HasFloatingMoveInput ?? false);
	}

	private void OnInputMoveChanged(bool hadInputMove, bool hasInputMove)
	{
		ResultSelf = Node.MoveComponent.HasMoveInput || (Node.FloatingComponent?.HasFloatingMoveInput ?? false);
		AiStateMachineBase? node = Node;
		if (node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Activated)
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.TickStateMachine(Result, "AiStateMachineConditionHasMoveInput", Node.Name);
		}
	}

	private void OnFloatingMoveInputChanged(bool hadFloatingMoveInput, bool hasFloatingMoveInput)
	{
		ResultSelf = Node.MoveComponent.HasMoveInput || (Node.FloatingComponent?.HasFloatingMoveInput ?? false);
		AiStateMachineBase? node = Node;
		if (node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Activated)
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.TickStateMachine(Result, "AiStateMachineConditionHasFloatingMoveInput", Node.Name);
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		outBuilder.Append("有移动输入\n");
	}
}
