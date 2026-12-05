using CSharpScript.Game.Common.Event;

public class RedDotFlySkinChildTab : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FlySkinTab;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<EFlySkinType>(EEventName.RefreshFlySkinChildTabRed, OnRefreshFlySkinChildTabRed);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<EFlySkinType>(EEventName.RefreshFlySkinChildTabRed, OnRefreshFlySkinChildTabRed);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return FlySkinModel.Instance.CheckFlySkinHasRedDotBySkinType((EFlySkinType)uId);
	}

	private void OnRefreshFlySkinChildTabRed(EFlySkinType skinType)
	{
		EventCheckWithUid((int)skinType);
	}
}
