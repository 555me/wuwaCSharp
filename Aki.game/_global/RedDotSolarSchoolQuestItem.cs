using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SolarSchool;

public class RedDotSolarSchoolQuestItem : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.RedDotSolarSchoolQuest;
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestUnlocked, OnQuestChanged);
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestUnlockRedDotChanged, OnQuestChanged);
		EventSystem.Instance.Add(EEventName.SolarSchoolTimeChanged, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestUnlocked, OnQuestChanged);
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestUnlockRedDotChanged, OnQuestChanged);
		EventSystem.Instance.Remove(EEventName.SolarSchoolTimeChanged, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolSingleQuestData questData = instance.QuestData.GetQuestData(uId);
		if (instance.IsInGamePlay && questData != null)
		{
			return questData.ShouldShowQuestUnlockRedDot;
		}
		return false;
	}

	private void OnQuestChanged(int questId)
	{
		EventCheckWithUid(questId);
	}
}
