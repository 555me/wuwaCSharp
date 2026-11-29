using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateBuff : AiStateMachineState
{
	public long? BuffId;

	public AiStateMachineStateBuff(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state)
		: base(stateMachineNode, state)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		BuffId = state.BindBuff.BuffId;
		return true;
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
