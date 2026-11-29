using System.Text;
using CSharpScript.Game.NewWorld.Character.Monster.Controller;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionCheckGroupPerform : AiStateMachineCondition
{
	public AiStateMachineConditionCheckGroupPerform(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		return true;
	}

	protected override void OnTick()
	{
		ResultSelf = MonsterGroupEcologyController.Instance.CheckEntityInMonsterGroup(((ObjectBase)Node.Entity).Id);
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		outBuilder.Append("可以集群表演\n");
	}
}
