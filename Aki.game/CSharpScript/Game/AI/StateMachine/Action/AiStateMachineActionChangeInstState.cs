using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineActionChangeInstState(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action) : AiStateMachineAction(stateMachineNode, action)
{
	public int TagId;

	public string TagName = "";

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Action action)
	{
		TagId = action.ActionInstChangeStateTag.TagId;
		TagName = GameplayTagUtils.GetNameByTagId(TagId);
		return true;
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
