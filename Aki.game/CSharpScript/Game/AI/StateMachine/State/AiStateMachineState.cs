using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineState
{
	public AiStateMachineBase? Node;

	public readonly CombatStateMachineDefine.Fsm.State? StateData;

	public AiStateMachineState(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state)
	{
		Node = stateMachineNode;
		StateData = state;
	}

	public bool Init()
	{
		return OnInit(StateData);
	}

	protected virtual bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		return true;
	}

	public virtual void OnEnter(AiStateMachineBase? lastState = null, long? contextId = null)
	{
	}

	public virtual void OnExit(AiStateMachineBase? nextState = null, long? contextId = null)
	{
	}

	public virtual void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
	}

	public virtual void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
	}

	public virtual void OnExecuted(long? contextId = null)
	{
	}

	public virtual void Tick(float deltaSeconds, long? contextId = null)
	{
		OnTick(deltaSeconds, contextId);
	}

	protected virtual void OnTick(float deltaSeconds, long? contextId = null)
	{
	}

	public void Clear()
	{
		OnClear();
		Node = null;
	}

	protected virtual void OnClear()
	{
	}

	public virtual void ToString(StringBuilder outBuilder, int depth = 0)
	{
	}
}
