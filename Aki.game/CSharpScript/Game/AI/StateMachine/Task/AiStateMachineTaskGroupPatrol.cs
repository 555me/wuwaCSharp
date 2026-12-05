using CSharpScript.Game.Module.MonsterGroup;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Task;

public class AiStateMachineTaskGroupPatrol : AiStateMachineTask
{
	public AiStateMachineTaskGroupPatrol(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Task state)
		: base(stateMachineNode, state)
	{
	}

	public override void OnEnter(long? contextId = null)
	{
		MonsterPatrolInfo monsterInfoByEntityId = MonsterGroupPatrolModel.Instance.GetMonsterInfoByEntityId(((ObjectBase)Node.Entity).Id);
		if (monsterInfoByEntityId != null)
		{
			monsterInfoByEntityId.GroupPatrolState = EGroupPatrolState.Ready;
		}
	}

	public override void OnExit(long? contextId = null)
	{
		MonsterPatrolInfo monsterInfoByEntityId = MonsterGroupPatrolModel.Instance.GetMonsterInfoByEntityId(((ObjectBase)Node.Entity).Id);
		if (monsterInfoByEntityId != null)
		{
			monsterInfoByEntityId.Group?.PausePatrol();
			monsterInfoByEntityId.GroupPatrolState = EGroupPatrolState.None;
		}
	}

	protected override void OnTick(float delta, long? contextId = null)
	{
		if (MonsterGroupPatrolModel.Instance.GetMonsterInfoByEntityId(((ObjectBase)Node.Entity).Id) == null)
		{
			Node.TaskFinished = true;
		}
	}
}
