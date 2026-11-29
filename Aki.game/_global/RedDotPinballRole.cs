using CSharpScript.Game.Common.Event;

public class RedDotPinballRole : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshPinballRoleRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshPinballRoleRedDot, EventCheckWithUid);
	}

	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.RedDotPinballRoleFunction;
	}

	protected override bool OnCheck(int uId = 0)
	{
		return false;
	}
}
