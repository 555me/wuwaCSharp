using CSharpScript.Game.Common.Event;

public class RedDotAdventureFirstAwardCategory : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RedDotSilentFirstAwardCategory, OnRedDotSilentFirstAwardCategory);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RedDotSilentFirstAwardCategory, OnRedDotSilentFirstAwardCategory);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return AdventureGuideController.Instance.CheckCanGetFirstAwardByTypeId(uId);
	}

	private void OnRedDotSilentFirstAwardCategory(int _)
	{
		EventCheck();
	}
}
