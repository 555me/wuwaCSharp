using System;
using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionCheckState : AiStateMachineCondition
{
	private string? TargetNodeName;

	private int? TargetNodeUuid;

	private AiStateMachineBase? TargetNode;

	public AiStateMachineConditionCheckState(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool RegisterEvents()
	{
		if (base.RegisterEvents())
		{
			AiStateMachineBase targetNode = GetTargetNode();
			if (targetNode != null && !EventSystem.Instance.HasWithTarget((object)targetNode, EEventName.OnStateActivated, (Delegate)new Action<bool>(OnStateActivated)))
			{
				EventSystem.Instance.AddWithTarget((object)targetNode, EEventName.OnStateActivated, (Delegate)new Action<bool>(OnStateActivated));
				return true;
			}
		}
		return false;
	}

	protected override bool UnregisterEvents()
	{
		if (base.UnregisterEvents())
		{
			AiStateMachineBase targetNode = GetTargetNode();
			if (targetNode != null && EventSystem.Instance.HasWithTarget((object)targetNode, EEventName.OnStateActivated, (Delegate)new Action<bool>(OnStateActivated)))
			{
				EventSystem.Instance.RemoveWithTarget((object)targetNode, EEventName.OnStateActivated, (Delegate)new Action<bool>(OnStateActivated));
				return true;
			}
		}
		return false;
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		if (condition.CondCheckState != null)
		{
			TargetNodeUuid = condition.CondCheckState.TargetState;
		}
		else if (condition.CondCheckStateByName != null)
		{
			TargetNodeName = condition.CondCheckStateByName.TargetStateName;
		}
		return true;
	}

	private AiStateMachineBase? GetTargetNode()
	{
		AiStateMachineBase result = null;
		if (TargetNodeUuid.HasValue)
		{
			result = ((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.GetNodeByUuid(TargetNodeUuid.Value);
		}
		else if (TargetNodeName != null)
		{
			result = ((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.GetNodeByName(TargetNodeName);
		}
		return result;
	}

	protected override void OnTick()
	{
		if (TargetNode == null)
		{
			TargetNode = GetTargetNode();
		}
		ResultSelf = ((StateMachineCommon<AiStateMachineGroup, string>)(object)TargetNode)?.Activated ?? false;
	}

	private void OnStateActivated(bool value)
	{
		ResultSelf = value;
		AiStateMachineBase? node = Node;
		if (node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Activated)
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.TickStateMachine(Result, "AiStateMachineConditionCheckState", Node.Name);
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		if (TargetNode == null)
		{
			StringBuilder stringBuilder = outBuilder;
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(17, 1, stringBuilder);
			handler.AppendLiteral("检查节点状态 [");
			handler.AppendFormatted(TargetNodeName);
			handler.AppendLiteral("] 目标节点不存在");
			stringBuilder2.Append(ref handler);
		}
		else
		{
			StringBuilder stringBuilder = outBuilder;
			StringBuilder stringBuilder3 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder);
			handler.AppendLiteral("检查节点状态 [");
			handler.AppendFormatted(TargetNode.Name);
			handler.AppendLiteral("]\n");
			stringBuilder3.Append(ref handler);
		}
	}
}
