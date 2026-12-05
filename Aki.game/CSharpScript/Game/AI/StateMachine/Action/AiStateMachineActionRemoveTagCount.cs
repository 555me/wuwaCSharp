using System.Collections.Generic;
using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineActionRemoveTagCount : AiStateMachineAction
{
	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyList<ETagChannel> RemoveChannels = new _003C_003Ez__ReadOnlyArray<ETagChannel>(new ETagChannel[2]
	{
		ETagChannel.Common,
		ETagChannel.Anim
	});

	public int? TagId;

	public int? Count;

	public AiStateMachineActionRemoveTagCount(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action)
		: base(stateMachineNode, action)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Action action)
	{
		TagId = action.ActionRemoveTagCount?.TagId;
		Count = action.ActionRemoveTagCount?.Count;
		return true;
	}

	public override void DoAction(long? contextId = null)
	{
		BaseTagComponent tagComponent = Node.TagComponent;
		if (tagComponent == null || !((EntityComponent)tagComponent).Valid || !TagId.HasValue || !Count.HasValue)
		{
			return;
		}
		if (Count == -1)
		{
			foreach (ETagChannel removeChannel in RemoveChannels)
			{
				tagComponent.TagContainer.RemoveExactTag(removeChannel, TagId.Value);
			}
			return;
		}
		if (!(Count > 0))
		{
			return;
		}
		foreach (ETagChannel removeChannel2 in RemoveChannels)
		{
			tagComponent.TagContainer.UpdateExactTag(removeChannel2, TagId.Value, -Count.Value);
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
