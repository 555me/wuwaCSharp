using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MailBind;

public class RedDotFunctionKuroStreet : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattleViewMenu;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnMailBindInfoNotify, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnMailBindInfoResponse, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnMailBindResponse, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnMailBindRewardResponse, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.RefreshMailBindRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnMailBindInfoNotify, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnMailBindInfoResponse, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnMailBindResponse, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnMailBindRewardResponse, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.RefreshMailBindRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		MailBindModel instance = MailBindModel.Instance;
		if (ChannelController.Instance.CheckKuroStreetOpen())
		{
			return instance.CheckMailBindRedDot();
		}
		return false;
	}
}
