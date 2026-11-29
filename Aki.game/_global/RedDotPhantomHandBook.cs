using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class RedDotPhantomHandBook : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomReadRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnHandBookRedDotUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomReadRedDotUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnHandBookRedDotUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		List<HandBookEntry> handBookInfoList = HandBookModel.Instance.GetHandBookInfoList(EHandBookTabType.Phantom);
		if (handBookInfoList == null)
		{
			return false;
		}
		int count = handBookInfoList.Count;
		for (int i = 0; i < count; i++)
		{
			if (!handBookInfoList[i].IsRead)
			{
				return true;
			}
		}
		return false;
	}
}
