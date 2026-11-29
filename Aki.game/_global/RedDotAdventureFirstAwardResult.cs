using CSharpScript.Game.Common.Event;

public class RedDotAdventureFirstAwardResult : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RedDotSilentFirstAwardResult, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RedDotSilentFirstAwardResult, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return AdventureGuideController.Instance.CheckCanGetFirstAwardById(uId);
	}
}
