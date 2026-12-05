using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateDisableCollision : AiStateMachineState
{
	private int DisableCollisionHandle;

	public AiStateMachineStateDisableCollision(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state)
		: base(stateMachineNode, state)
	{
	}

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		DisableCollisionHandle = Node.ActorComponent.DisableCollision("状态机隐藏碰撞");
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		Node.ActorComponent.EnableCollision(DisableCollisionHandle);
		DisableCollisionHandle = 0;
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
