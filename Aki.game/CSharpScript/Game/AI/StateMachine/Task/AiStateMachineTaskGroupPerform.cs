using CSharpScript.Game.Module.MonsterGroup;
using CSharpScript.Game.NewWorld.Character.Monster.Controller;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Task;

public class AiStateMachineTaskGroupPerform : AiStateMachineTask
{
	public AiStateMachineTaskGroupPerform(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Task state)
		: base(stateMachineNode, state)
	{
	}

	public override void OnEnter(long? contextId = null)
	{
		MonsterEcologyInfo monsterInfoByEntityId = MonsterGroupEcologyController.Instance.GetMonsterInfoByEntityId(((ObjectBase)Node.Entity).Id);
		if (monsterInfoByEntityId != null)
		{
			monsterInfoByEntityId.GroupEcologyState = EGroupEcologyState.Ready;
		}
	}

	public override void OnExit(long? contextId = null)
	{
		MonsterEcologyInfo monsterInfoByEntityId = MonsterGroupEcologyController.Instance.GetMonsterInfoByEntityId(((ObjectBase)Node.Entity).Id);
		if (monsterInfoByEntityId != null)
		{
			monsterInfoByEntityId.GroupEcologyState = EGroupEcologyState.None;
		}
	}

	protected override void OnTick(float delta, long? contextId = null)
	{
		if (!MonsterGroupEcologyController.Instance.CheckEntityInMonsterGroup(((ObjectBase)Node.Entity).Id))
		{
			Node.TaskFinished = true;
		}
	}
}
