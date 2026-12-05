using Aki.Protocol;
using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class GetItemBehaviorNode : ChildQuestNodeBase
{
	private GetItemProgress? Progress;

	private int ItemMaxCount;

	public GetItemBehaviorNode(int nodeId)
		: base(nodeId)
	{
	}

	protected bool OnCreate(IChildQuestBtNode config)
	{
		if (!base.OnCreate((IBtNode)(object)config))
		{
			return false;
		}
		IQuestCondition condition = config.Condition;
		IGetItemQuestCondition val = (IGetItemQuestCondition)(object)((condition is IGetItemQuestCondition) ? condition : null);
		if (val == null)
		{
			return false;
		}
		ItemMaxCount = val.Items.Count;
		TrackTextRuleInner = ENodeTrackTextRule.Progress;
		return true;
	}

	protected override bool OnUpdateProgress(ChildQuestNodeProgress progress)
	{
		Progress = progress.GetItem;
		return true;
	}

	public override string GetProgress()
	{
		return ItemMaxCount.ToString();
	}

	public override string GetProgressMax()
	{
		GetItemProgress? progress = Progress;
		return ((progress == null) ? null : progress.Info?.Count.ToString()) ?? "0";
	}
}
