using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerResultRoleItem : GridProxyAbstract<int>
{
	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIItem? item4 = GetItem(6);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		int id = roleId;
		if (RoleModel.Instance.IsMainRole(roleId))
		{
			id = RoleModel.Instance.GetCurSelectMainRoleId().Value;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(id);
		if (roleConfig.HasValue)
		{
			RoleInfo value = roleConfig.Value;
			SetTextureShowUntilLoaded(value.Card, GetTexture(1));
		}
	}
}
