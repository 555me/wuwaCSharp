using System;
using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineActionSendGameplayEvent : AiStateMachineAction
{
	private int? TagId;

	public AiStateMachineActionSendGameplayEvent(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action)
		: base(stateMachineNode, action)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Action action)
	{
		TagId = action.ActionSendGameplayEvent?.TagId;
		return true;
	}

	public override void DoAction(long? contextId = null)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(TagId.GetValueOrDefault());
		if (gameplayTagById.HasValue)
		{
			Node?.AbilityComponent?.SendGameplayEventToActor(gameplayTagById.Value);
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
