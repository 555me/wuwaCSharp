using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class CheckEntityStateNode(int nodeId) : ChildQuestNodeBase(nodeId)
{
	private EntityStateProgress? Progress;

	private readonly List<int> InnerCorrelativeEntities = new List<int>();

	protected override List<int> CorrelativeEntities => InnerCorrelativeEntities;

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		IQuestCondition condition = val.Condition;
		ICheckEntityStateQuestCondition val2 = (ICheckEntityStateQuestCondition)(object)((condition is ICheckEntityStateQuestCondition) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		InnerCorrelativeEntities.Clear();
		if (val2.Conditions != null)
		{
			InnerCorrelativeEntities.EnsureCapacity(val2.Conditions.Count);
			foreach (IEntityStateCondition condition2 in val2.Conditions)
			{
				InnerCorrelativeEntities.Add(condition2.EntityId);
			}
		}
		TrackTextRuleInner = ENodeTrackTextRule.Progress;
		return true;
	}

	protected override bool OnUpdateProgress(ChildQuestNodeProgress progress)
	{
		if (progress.EntityStateList == null)
		{
			return false;
		}
		Progress = progress.EntityStateList;
		return true;
	}

	public override string GetProgress()
	{
		EntityStateProgress? progress = Progress;
		return ((progress == null) ? null : progress.EntityId?.Count.ToString()) ?? "0";
	}

	public override string GetProgressMax()
	{
		return InnerCorrelativeEntities.Count.ToString();
	}
}
