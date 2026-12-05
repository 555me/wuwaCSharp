using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

public class RedDotItemHandBook : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnItemReadRedDotUpdate, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnItemReadRedDotUpdate, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		List<HandBookEntry> handBookInfoList = HandBookModel.Instance.GetHandBookInfoList(EHandBookTabType.Item);
		if (handBookInfoList == null)
		{
			return false;
		}
		int count = handBookInfoList.Count;
		for (int i = 0; i < count; i++)
		{
			HandBookEntry handBookEntry = handBookInfoList[i];
			ItemHandBook value = HandBookConfig.Instance.GetItemHandBookConfigById(handBookEntry.Id).Value;
			if (value.Type == uId && !handBookEntry.IsRead)
			{
				return true;
			}
		}
		return false;
	}
}
