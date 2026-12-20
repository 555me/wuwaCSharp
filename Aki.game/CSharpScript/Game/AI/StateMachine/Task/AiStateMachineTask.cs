using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Task;

public class AiStateMachineTask : IAiStateMachineResource
{
	public AiStateMachineBase? Node;

	private CombatStateMachineDefine.Fsm.Task? StateData;

	public bool CanBeInterrupt;

	private bool Cleared;

	public virtual bool IsAsyncTask { get; set; }

	public CombatStateMachineDefine.Fsm.ETaskType Type => (CombatStateMachineDefine.Fsm.ETaskType)StateData.Type;

	public AiStateMachineTask(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Task state)
	{
		Node = stateMachineNode;
		StateData = state;
		CanBeInterrupt = state.CanBeInterrupt;
		if (AiStateMachineGroup.ShouldCollectAsResourceHolder(this, OnClear, typeof(AiStateMachineTask)))
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.RegisterResourceHolder(this);
		}
	}

	public virtual void ReleaseResource()
	{
		Clear();
	}

	public bool Init()
	{
		return OnInit(StateData);
	}

	protected virtual bool OnInit(CombatStateMachineDefine.Fsm.Task task)
	{
		return true;
	}

	public virtual void OnEnter(long? contextId = null)
	{
	}

	public virtual void OnExit(long? contextId = null)
	{
	}

	public virtual void OnActivate(long? contextId = null)
	{
	}

	public virtual void OnDeactivate(long? contextId = null)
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
		if (!Cleared)
		{
			Cleared = true;
			OnClear();
			Node = null;
			StateData = null;
		}
	}

	protected virtual void OnClear()
	{
	}

	public virtual void ToString(StringBuilder outBuilder, int depth = 0)
	{
	}
}
