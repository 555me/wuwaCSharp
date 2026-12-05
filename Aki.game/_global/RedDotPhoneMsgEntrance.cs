using System;
using CSharpScript.Game.Common.Event;

public class RedDotPhoneMsgEntrance : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnPhoneMsgSetAsRead, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.OnPhoneMsgSetReceived, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.OnPhoneMsgAdd, EventCheckWithUid);
		EventSystem.Instance.Add(EEventName.OnPhoneHaveMsgToRemove, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnPhoneMsgPanelOpen, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnPhoneMsgSetAsRead, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.OnPhoneMsgSetReceived, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.OnPhoneMsgAdd, EventCheckWithUid);
		EventSystem.Instance.Remove(EEventName.OnPhoneHaveMsgToRemove, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgPanelOpen, (Action)EventCheck);
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override bool OnCheck(int uId = 0)
	{
		bool flag = PhoneMsgModel.Instance.IsHasPhoneMsgUnReview();
		bool flag2 = PhoneMsgModel.Instance.IsHasUnReceivedMsg();
		return flag | flag2;
	}
}
