using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineAction : IAiStateMachineResource
{
	public AiStateMachineBase? Node;

	private readonly CombatStateMachineDefine.Fsm.Action? ActionData;

	private bool Cleared;

	public AiStateMachineAction(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action)
	{
		Node = stateMachineNode;
		ActionData = action;
		if (AiStateMachineGroup.ShouldCollectAsResourceHolder(this, OnClear, typeof(AiStateMachineAction)))
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.RegisterResourceHolder(this);
		}
	}

	public virtual void ReleaseResource()
	{
		Clear();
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
		if (!Cleared)
		{
			Cleared = true;
			OnClear();
			Node = null;
		}
	}

	protected virtual void OnClear()
	{
	}

	public virtual void ToString(StringBuilder outBuilder, int depth = 0)
	{
	}
}
