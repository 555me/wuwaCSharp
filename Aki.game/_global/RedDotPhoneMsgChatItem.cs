using System;
using CSharpScript.Game.Common.Event;

public class RedDotPhoneMsgChatItem : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnPhoneMsgSetAsRead, EventCheckWithUid);
		EventSystem.Instance.Add(EEventName.OnPhoneMsgPanelOpen, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnPhoneMsgSetAsRead, EventCheckWithUid);
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgPanelOpen, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return !PhoneMsgModel.Instance.IsShortMsgRead(uId);
	}
}
