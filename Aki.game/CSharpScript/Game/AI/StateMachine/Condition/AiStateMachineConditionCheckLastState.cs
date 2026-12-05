using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionCheckLastState : AiStateMachineCondition
{
	private string? TargetNodeName;

	private readonly AiStateMachineBase? TargetNode;

	public AiStateMachineConditionCheckLastState(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		TargetNodeName = condition.CondCheckLastState.TargetStateName;
		return true;
	}

	protected override void OnTick()
	{
		ResultSelf = ((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.CheckLastActivatedNode(TargetNodeName);
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		if (TargetNode == null)
		{
			StringBuilder stringBuilder = outBuilder;
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder);
			handler.AppendLiteral("检查上一帧节点激活 [");
			handler.AppendFormatted(TargetNodeName);
			handler.AppendLiteral("] 目标节点不存在");
			stringBuilder2.Append(ref handler);
		}
		else
		{
			StringBuilder stringBuilder = outBuilder;
			StringBuilder stringBuilder3 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder);
			handler.AppendLiteral("检查上一帧节点激活 [");
			handler.AppendFormatted(TargetNode.Name);
			handler.AppendLiteral("]\n");
			stringBuilder3.Append(ref handler);
		}
	}
}
