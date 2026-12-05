using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class MonsterCreatorBehaviorNode(int nodeId) : ChildQuestNodeBase(nodeId)
{
	private int KilledCount;

	private int TotalCount;

	private readonly List<int> InnerCorrelativeEntities = new List<int>();

	private bool ShowMonsterMergedHpBar;

	private string? TidMonsterGroupName;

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
		IMonsterCreatorQuestCondition val2 = (IMonsterCreatorQuestCondition)(object)((condition is IMonsterCreatorQuestCondition) ? condition : null);
		if (val2 == null || val2.MonsterCreatorEntityIds == null)
		{
			return false;
		}
		TrackTextRuleInner = ENodeTrackTextRule.Progress;
		InnerCorrelativeEntities.Clear();
		InnerCorrelativeEntities.AddRange(val2.MonsterCreatorEntityIds);
		ShowMonsterMergedHpBar = val2.ShowMonsterMergedHpBar == true;
		TidMonsterGroupName = val2.TidMonsterGroupName;
		KilledCount = 0;
		return true;
	}

	protected override bool OnUpdateProgress(ChildQuestNodeProgress progress)
	{
		if (progress.MonsterCreator == null)
		{
			return false;
		}
		KilledCount = 0;
		TotalCount = progress.MonsterCreator.TotalNum;
		foreach (MonsterCreatorProgressSlot slot in progress.MonsterCreator.Slots)
		{
			KilledCount += slot.KillMonIds.Count;
			EventSystem.Instance.Emit(EEventName.GeneralLogicTreeEntityKilled, NodeId, (IReadOnlyList<int>)slot.KillMonIds);
		}
		return true;
	}

	public override string GetProgress()
	{
		return KilledCount.ToString();
	}

	public override string GetProgressMax()
	{
		return TotalCount.ToString();
	}

	public bool GetShowMonsterMergedHpBar()
	{
		return ShowMonsterMergedHpBar;
	}

	public string? GetTidMonsterGroupName()
	{
		return TidMonsterGroupName;
	}

	public List<int> GetTest()
	{
		return InnerCorrelativeEntities;
	}
}
