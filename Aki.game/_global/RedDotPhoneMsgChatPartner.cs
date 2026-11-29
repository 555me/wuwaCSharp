using System;
using CSharpScript.Game.Common.Event;

public class RedDotPhoneMsgChatPartner : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnPhoneMsgSetAsRead, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.OnPhoneMsgSetReceived, EventCheckWithUid);
		EventSystem.Instance.Add(EEventName.OnPhoneMsgPanelOpen, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnPhoneMsgSetAsRead, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.OnPhoneMsgSetReceived, EventCheckWithUid);
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgPanelOpen, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		bool flag = PhoneMsgModel.Instance.IsSomeOneHasUnReadMsg(uId);
		bool flag2 = PhoneMsgModel.Instance.IsSomeOneHasUnReceivedMsg(uId);
		if (flag)
		{
			return !flag2;
		}
		return false;
	}
}
