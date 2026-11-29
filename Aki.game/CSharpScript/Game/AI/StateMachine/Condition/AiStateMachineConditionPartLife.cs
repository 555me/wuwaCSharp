using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionPartLife : AiStateMachineCondition
{
	public AiStateMachineConditionPartLife(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		return true;
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		outBuilder.Append("[部位血量]");
	}
}
