using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;

public class RedDotRoguelikeSkillCanUnlock : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RoguelikeCurrencyUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.RoguelikeDataUpdate, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.RoguelikeTalentLevelUp, OnRoguelikeTalentLevelUp);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeCurrencyUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.RoguelikeDataUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.RoguelikeTalentLevelUp, OnRoguelikeTalentLevelUp);
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override bool OnCheck(int uId = 0)
	{
		ActivityRogueController.Instance.RefreshActivityRedDot();
		return RoguelikeModel.Instance.CheckHasCanUnlockSkill();
	}

	private void OnRoguelikeTalentLevelUp(int _)
	{
		EventCheck();
	}
}
