using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateAiSenseEnable : AiStateMachineState
{
	public int ConfigId;

	public AiStateMachineStateAiSenseEnable(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state)
		: base(stateMachineNode, state)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		ConfigId = state.BindAiSenseEnable.ConfigId;
		return true;
	}

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		Node.AiController.AiPerception?.SetAiSenseEnable(ConfigId, enable: true);
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		Node.AiController.AiPerception?.SetAiSenseEnable(ConfigId, enable: false);
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
