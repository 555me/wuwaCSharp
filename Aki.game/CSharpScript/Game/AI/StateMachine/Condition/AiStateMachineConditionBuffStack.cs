using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionBuffStack : AiStateMachineCondition
{
	public long BuffId;

	public int MinStack;

	public int MaxStack;

	public AiStateMachineConditionBuffStack(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		BuffId = condition.CondBuffStack.BuffId;
		MinStack = condition.CondBuffStack.MinStack;
		MaxStack = condition.CondBuffStack.MaxStack;
		return true;
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(34, 3, outBuilder);
		handler.AppendLiteral("有检查Buff层数 [BuffId:");
		handler.AppendFormatted(BuffId);
		handler.AppendLiteral("] [Min:");
		handler.AppendFormatted(MinStack);
		handler.AppendLiteral("] [Max:");
		handler.AppendFormatted(MaxStack);
		handler.AppendLiteral("]\n");
		outBuilder.Append(ref handler);
	}
}
