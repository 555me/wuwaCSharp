using System;
using CSharpScript.Game.Common.Event;

public class RedDotChatView : RedDotBase
{
	protected override bool OnCheck(int uId = 0)
	{
		return ChatModel.Instance.HasRedDot();
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshChatRedDot, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.OnRemoveFriend, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshChatRedDot, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.OnRemoveFriend, EventCheckWithUid);
	}
}
