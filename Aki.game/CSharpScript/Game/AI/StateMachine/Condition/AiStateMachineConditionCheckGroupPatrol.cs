using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MonsterGroup;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionCheckGroupPatrol : AiStateMachineCondition
{
	public AiStateMachineConditionCheckGroupPatrol(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool RegisterEvents()
	{
		if (base.RegisterEvents() && Node.Entity != null && !EventSystem.Instance.Has<int>(EEventName.OnGeneratedMonsterPatrolGroup, OnGeneratedMonsterPatrolGroup))
		{
			EventSystem.Instance.Add<int>(EEventName.OnGeneratedMonsterPatrolGroup, OnGeneratedMonsterPatrolGroup);
			return true;
		}
		return false;
	}

	protected override bool UnregisterEvents()
	{
		if (base.UnregisterEvents() && Node.Entity != null && EventSystem.Instance.Has<int>(EEventName.OnGeneratedMonsterPatrolGroup, OnGeneratedMonsterPatrolGroup))
		{
			EventSystem.Instance.Remove<int>(EEventName.OnGeneratedMonsterPatrolGroup, OnGeneratedMonsterPatrolGroup);
			return true;
		}
		return false;
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		if (Node.IsAnyStateNode)
		{
			RegisterEvents();
		}
		return true;
	}

	protected override void OnEnter()
	{
		if (!Node.IsAnyStateNode)
		{
			RegisterEvents();
		}
	}

	protected override void OnExit()
	{
		if (!Node.IsAnyStateNode)
		{
			UnregisterEvents();
		}
	}

	protected override void OnClear()
	{
		UnregisterEvents();
	}

	protected override void OnTick()
	{
		MonsterPatrolInfo monsterInfoByEntityId = MonsterGroupPatrolModel.Instance.GetMonsterInfoByEntityId(((ObjectBase)Node.Entity).Id);
		ResultSelf = monsterInfoByEntityId != null;
	}

	private void OnGeneratedMonsterPatrolGroup(int groupEntityId)
	{
		if (Node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Activated)
		{
			MonsterPatrolInfo monsterInfoByEntityId = MonsterGroupPatrolModel.Instance.GetMonsterInfoByEntityId(((ObjectBase)Node.Entity).Id);
			if (monsterInfoByEntityId != null != ResultSelf)
			{
				ResultSelf = monsterInfoByEntityId != null;
				((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.TickStateMachine(Result, "AiStateMachineConditionCheckGroupPatrol", Node.Name);
			}
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		outBuilder.Append("可以集群巡逻\n");
	}
}
