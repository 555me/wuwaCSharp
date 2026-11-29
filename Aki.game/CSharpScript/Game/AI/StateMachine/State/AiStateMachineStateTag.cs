using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateTag(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state) : AiStateMachineState(stateMachineNode, state)
{
	public int TagId;

	public string TagName = "";

	public int? TagHandle;

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		TagId = state.BindTag.TagId;
		return true;
	}

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		if (!TagHandle.HasValue)
		{
			TagHandle = Node.BuffComponent.AddTagWithReturnHandle(new _003C_003Ez__ReadOnlySingleElementList<int>(TagId));
		}
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		bool flag = false;
		if (nextState != null && nextState.BindStates != null && nextState.BindStates.Count > 0)
		{
			foreach (AiStateMachineState bindState in nextState.BindStates)
			{
				if (bindState is AiStateMachineStateTag aiStateMachineStateTag && aiStateMachineStateTag.TagId == TagId)
				{
					aiStateMachineStateTag.TagHandle = TagHandle;
					flag = true;
				}
			}
		}
		if (!TagHandle.HasValue)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.StateMachineNew, Node.Entity, "AiStateMachineStateTag移除Tag失败，TagHandle不存在", ("node", (object)Node.Name));
		}
		if (!flag && TagHandle.HasValue)
		{
			Node.BuffComponent.RemoveBuffByHandle(TagHandle.Value);
		}
		TagHandle = null;
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
