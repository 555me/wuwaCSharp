using System;
using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionTaskFinish : AiStateMachineCondition
{
	public AiStateMachineConditionTaskFinish(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool RegisterEvents()
	{
		if (base.RegisterEvents())
		{
			AiStateMachineBase currentLeafNode = Node.CurrentLeafNode;
			if (currentLeafNode != null && !EventSystem.Instance.HasWithTarget((object)currentLeafNode, EEventName.OnStateTaskFinished, (Delegate)new Action<bool>(OnStateTaskFinished)))
			{
				EventSystem.Instance.AddWithTarget((object)currentLeafNode, EEventName.OnStateTaskFinished, (Delegate)new Action<bool>(OnStateTaskFinished));
				return true;
			}
		}
		return false;
	}

	protected override bool UnregisterEvents()
	{
		if (base.UnregisterEvents())
		{
			AiStateMachineBase currentLeafNode = Node.CurrentLeafNode;
			if (currentLeafNode != null && EventSystem.Instance.HasWithTarget((object)currentLeafNode, EEventName.OnStateTaskFinished, (Delegate)new Action<bool>(OnStateTaskFinished)))
			{
				EventSystem.Instance.RemoveWithTarget((object)currentLeafNode, EEventName.OnStateTaskFinished, (Delegate)new Action<bool>(OnStateTaskFinished));
				return true;
			}
		}
		return false;
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		HasTaskFinishCondition = true;
		return true;
	}

	protected override void OnClear()
	{
		HasTaskFinishCondition = false;
	}

	protected override void OnEnter()
	{
		ResultSelf = Node.CurrentLeafNode.TaskFinished;
	}

	protected override void OnTick()
	{
		ResultSelf = Node.CurrentLeafNode.TaskFinished;
	}

	private void OnStateTaskFinished(bool taskFinished)
	{
		ResultSelf = Node.CurrentLeafNode.TaskFinished;
		AiStateMachineBase? node = Node;
		if (node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Activated)
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.TickStateMachine(Result, "AiStateMachineConditionTaskFinish", Node.Name);
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		outBuilder.Append("节点任务完成\n");
	}
}
