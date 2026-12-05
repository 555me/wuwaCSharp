using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;

public class RedDotRoleHandBook : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.RedDotStart, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.RedDotStart, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoleInfo> roleListByType = RoleConfig.Instance.GetRoleListByType(ERoleType.Common);
		int count = roleListByType.Count;
		for (int i = 0; i < count; i++)
		{
			RoleInfo val = roleListByType[i];
			int id = val.Id;
			if (val.PartyId == 9)
			{
				continue;
			}
			Nullable val2 = null;
			int num = 0;
			using (Dictionary<int, int>.Enumerator enumerator = val.ExchangeConsume().GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<int, int> current = enumerator.Current;
					int key = current.Key;
					int value = current.Value;
					val2 = ItemConfig.Instance.GetConfig(key);
					num = value;
				}
			}
			RoleInstance? roleInstanceById = RoleModel.Instance.GetRoleInstanceById(id);
			InventoryModel instance = InventoryModel.Instance;
			ItemInfo value2 = val2.Value;
			int itemCountByConfigId = instance.GetItemCountByConfigId(value2.Id);
			if (roleInstanceById == null && itemCountByConfigId >= num)
			{
				return true;
			}
		}
		return false;
	}
}
