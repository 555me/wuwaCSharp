using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionCheckInstState(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index) : AiStateMachineCondition(transition, condition, index)
{
	public string TagName = "";

	public int TagId;

	private ITagTask? Handle;

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		TagId = condition.CondInstStateChange.TagId;
		TagName = GameplayTagUtils.GetNameByTagId(TagId);
		if (Node.IsAnyStateNode)
		{
			RegisterTagListener();
		}
		UpdateResult();
		return true;
	}

	private void RegisterTagListener()
	{
		if (Handle == null)
		{
			Handle = Node.TagComponent.ListenForTagAddOrRemove(TagId, OnTagChange);
		}
	}

	private void UnregisterTagListener()
	{
		if (Handle != null)
		{
			Handle.EndTask();
			Handle = null;
		}
	}

	private void UpdateResult()
	{
		ResultSelf = Node.TagComponent.HasTag(TagId);
	}

	protected override void OnEnter()
	{
		if (!Node.IsAnyStateNode)
		{
			RegisterTagListener();
		}
		UpdateResult();
	}

	protected override void OnExit()
	{
		if (!Node.IsAnyStateNode)
		{
			UnregisterTagListener();
		}
	}

	private void OnTagChange(int tagId, bool tagExists)
	{
		ResultSelf = tagExists;
		AiStateMachineBase? node = Node;
		if (node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Activated)
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.TickStateMachine(Result, "AiStateMachineConditionCheckInstState", Node.Name);
		}
	}

	protected override void OnClear()
	{
		UnregisterTagListener();
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, outBuilder);
		handler.AppendLiteral("Tag[");
		handler.AppendFormatted(TagName);
		handler.AppendLiteral("]\n");
		outBuilder.Append(ref handler);
	}
}
