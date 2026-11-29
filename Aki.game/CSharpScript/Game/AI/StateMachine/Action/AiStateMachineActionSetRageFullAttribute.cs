using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineActionSetRageFullAttribute : AiStateMachineAction
{
	public AiStateMachineActionSetRageFullAttribute(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action)
		: base(stateMachineNode, action)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Action action)
	{
		return true;
	}

	public override void DoAction(long? contextId = null)
	{
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
