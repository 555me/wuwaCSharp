using CSharpScript.Game.Common.Event;

public class BeginnerCarnivalTaskTabRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshBeginnerCarnivalTask, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshBeginnerCarnivalTask, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return BeginnerCarnivalController.Instance.GetBeginnerCarnivalData()?.GetTabRedDotShow(uId) ?? false;
	}
}
