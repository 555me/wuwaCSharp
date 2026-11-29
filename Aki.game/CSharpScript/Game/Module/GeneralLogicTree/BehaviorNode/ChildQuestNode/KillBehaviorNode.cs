using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class KillBehaviorNode(int nodeId) : ChildQuestNodeBase(nodeId)
{
	private KillProgress? Progress;

	private readonly List<int> InnerCorrelativeEntities = new List<int>();

	private int MaxCount;

	protected override List<int> CorrelativeEntities => InnerCorrelativeEntities;

	protected override bool OnCreate(IBtNode config)
	{
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((config is IChildQuestBtNode) ? config : null);
		if (val == null)
		{
			return false;
		}
		if (!base.OnCreate(config))
		{
			return false;
		}
		IQuestCondition condition = val.Condition;
		IKillChildQuestCondition val2 = (IKillChildQuestCondition)(object)((condition is IKillChildQuestCondition) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		TrackTextRuleInner = ENodeTrackTextRule.Progress;
		MaxCount = val2.ExistTargets.Count + val2.TargetsToAwake.Count;
		InnerCorrelativeEntities.Clear();
		InnerCorrelativeEntities.EnsureCapacity(MaxCount);
		InnerCorrelativeEntities.AddRange(val2.ExistTargets);
		InnerCorrelativeEntities.AddRange(val2.TargetsToAwake);
		return true;
	}

	protected override bool OnUpdateProgress(ChildQuestNodeProgress progress)
	{
		if (progress.Kill == null)
		{
			return false;
		}
		Progress = progress.Kill;
		EventSystem.Instance.Emit(EEventName.GeneralLogicTreeEntityKilled, NodeId, (IReadOnlyList<int>)Progress.MonId);
		return true;
	}

	public override string GetProgress()
	{
		if (IsSuccess)
		{
			return GetProgressMax();
		}
		KillProgress? progress = Progress;
		return ((progress == null) ? null : progress.MonId?.Count.ToString()) ?? "0";
	}

	public override string GetProgressMax()
	{
		if (Progress == null)
		{
			return MaxCount.ToString();
		}
		return Progress.TotalNum.ToString();
	}

	public string GetRoleTowerKillCount()
	{
		if (Progress == null)
		{
			return "0";
		}
		int num = Progress.TotalNum - Progress.CurrNum;
		return ((num > 0) ? num : 0).ToString();
	}
}
