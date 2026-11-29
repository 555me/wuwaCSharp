using System;
using CSharpScript.Game.Common.Event;

public class CustomerServerRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.SdkCustomerRedPointRefresh, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.SdkCustomerRedPointRefresh, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return KuroSdkController.Instance.GetCustomerServiceRedPointState();
	}
}
