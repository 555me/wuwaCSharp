using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateDisableActor : AiStateMachineState
{
	private int DisableActorHandle;

	public AiStateMachineStateDisableActor(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state)
		: base(stateMachineNode, state)
	{
	}

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		DisableActorHandle = Node.ActorComponent.DisableActor("状态机隐藏");
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		Node.ActorComponent.EnableActor(DisableActorHandle);
		DisableActorHandle = 0;
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
