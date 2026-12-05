using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionLeaveFight : AiStateMachineCondition
{
	public AiStateMachineConditionLeaveFight(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		outBuilder.Append("离开战斗\n");
	}
}
