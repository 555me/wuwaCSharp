using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionQuestRewardClaimed : ActivityConditionProgressBase
{
	private int[] QuestIds = Array.Empty<int>();

	private int TargetCount;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		QuestIds = p.GetIntList("QuestId").ToArray();
		TargetCount = p.GetInt("Count", QuestIds.Length);
		return true;
	}

	public override int GetCurrent()
	{
		int num = 0;
		SolarSchoolQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData;
		int[] questIds = QuestIds;
		foreach (int questId in questIds)
		{
			SolarSchoolSingleQuestData? questData2 = questData.GetQuestData(questId);
			if (questData2 != null && questData2.ProgressRewarded)
			{
				num++;
			}
		}
		return num;
	}

	public override int GetTarget()
	{
		return TargetCount;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestRewardClaimed, OnQuestRewardClaimed);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestRewardClaimed, OnQuestRewardClaimed);
	}

	protected override void OnClear()
	{
		QuestIds = Array.Empty<int>();
		TargetCount = 0;
	}

	private void OnQuestRewardClaimed(int questId)
	{
		if (Array.IndexOf(QuestIds, questId) >= 0)
		{
			FinishExecute();
		}
	}
}
