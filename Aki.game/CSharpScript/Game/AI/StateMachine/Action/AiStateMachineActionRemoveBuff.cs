using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineActionRemoveBuff : AiStateMachineAction
{
	public long? BuffId;

	public AiStateMachineActionRemoveBuff(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action)
		: base(stateMachineNode, action)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Action action)
	{
		BuffId = action.ActionRemoveBuff.BuffId;
		return true;
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
