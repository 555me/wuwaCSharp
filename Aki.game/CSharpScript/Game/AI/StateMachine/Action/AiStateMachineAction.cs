using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineAction
{
	public AiStateMachineBase? Node;

	private readonly CombatStateMachineDefine.Fsm.Action? ActionData;

	public AiStateMachineAction(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action)
	{
		Node = stateMachineNode;
		ActionData = action;
	}

	public virtual void DoAction(long? contextId = null)
	{
	}

	public bool Init()
	{
		return OnInit(ActionData);
	}

	protected virtual bool OnInit(CombatStateMachineDefine.Fsm.Action action)
	{
		return true;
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
