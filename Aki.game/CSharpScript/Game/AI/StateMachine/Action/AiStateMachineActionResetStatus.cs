using System.Text;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineActionResetStatus : AiStateMachineAction
{
	public AiStateMachineActionResetStatus(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action)
		: base(stateMachineNode, action)
	{
	}

	public override void DoAction(long? contextId = null)
	{
		if (Node.AiController != null)
		{
			CombatMessageModel.Instance.AnyHateChange = true;
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
