using System;
using CSharpScript.Game.Common.Event;

public class RedDotAchievement : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RefreshAchievementRedPoint, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RefreshAchievementRedPoint, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return AchievementModel.Instance.GetAchievementRedPointState();
	}
}
