using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineActionAddTagCount : AiStateMachineAction
{
	public int? TagId;

	public int? Count;

	public AiStateMachineActionAddTagCount(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action)
		: base(stateMachineNode, action)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Action action)
	{
		TagId = action.ActionAddTagCount?.TagId;
		Count = action.ActionAddTagCount?.Count;
		return true;
	}

	public override void DoAction(long? contextId = null)
	{
		BaseTagComponent tagComponent = Node.TagComponent;
		if (tagComponent != null && ((EntityComponent)tagComponent).Valid && TagId.HasValue && Count.HasValue && !(Count <= 0))
		{
			tagComponent.TagContainer.UpdateExactTag(ETagChannel.Common, TagId.Value, Count.Value);
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
