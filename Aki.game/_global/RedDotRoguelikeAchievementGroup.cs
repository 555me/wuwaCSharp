using CSharpScript.Game.Common.Event;

public class RedDotRoguelikeAchievementGroup : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnAchievementGroupDataNotify, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnAchievementGroupDataNotify, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return AchievementModel.Instance.GetAchievementGroupData(uId)?.SmallItemRedPoint() ?? false;
	}
}
