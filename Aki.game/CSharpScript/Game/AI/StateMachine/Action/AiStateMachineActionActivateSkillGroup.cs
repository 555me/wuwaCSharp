using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineActionActivateSkillGroup : AiStateMachineAction
{
	public int ConfigId;

	public bool Activate;

	public AiStateMachineActionActivateSkillGroup(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action)
		: base(stateMachineNode, action)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Action action)
	{
		ConfigId = action.ActionActivateSkillGroup.ConfigId;
		Activate = action.ActionActivateSkillGroup.Activate;
		return true;
	}

	public override void DoAction(long? contextId = null)
	{
		Node.AiController?.AiSkill?.ActivateSkillGroup(ConfigId, Activate);
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
