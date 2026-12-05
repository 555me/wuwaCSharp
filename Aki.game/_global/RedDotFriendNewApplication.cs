using System;
using CSharpScript.Game.Common.Event;

public class RedDotFriendNewApplication : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FunctionFriend;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RefreshFriendApplicationRedDot, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.UpdateFriendViewShow, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RefreshFriendApplicationRedDot, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.UpdateFriendViewShow, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return FriendModel.Instance.HasNewFriendApplication();
	}
}
