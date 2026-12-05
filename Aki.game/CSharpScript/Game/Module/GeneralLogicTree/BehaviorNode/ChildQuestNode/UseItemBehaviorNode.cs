using Aki.Protocol;
using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class UseItemBehaviorNode : ChildQuestNodeBase
{
	private UseItemProgress? Progress;

	public UseItemBehaviorNode(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode config)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((config is IChildQuestBtNode) ? config : null);
		if (val == null)
		{
			return false;
		}
		if (!base.OnCreate(config))
		{
			return false;
		}
		if ((int)val.Condition.Type != 14)
		{
			return false;
		}
		TrackTextRuleInner = ENodeTrackTextRule.Progress;
		return true;
	}

	protected override bool OnUpdateProgress(ChildQuestNodeProgress progress)
	{
		if (progress.UseItem == null)
		{
			return false;
		}
		Progress = progress.UseItem;
		return true;
	}

	public override string GetProgress()
	{
		UseItemProgress? progress = Progress;
		return ((progress != null) ? progress.Count.ToString() : null) ?? "0";
	}
}
