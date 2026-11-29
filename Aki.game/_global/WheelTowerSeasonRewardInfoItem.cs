using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerSeasonRewardInfoItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void Refresh(TItem data, string? previewIcon = null)
	{
		string path;
		if (!string.IsNullOrEmpty(previewIcon))
		{
			path = previewIcon;
		}
		else
		{
			int itemId = data.ItemData.ItemId;
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
			if (itemConfigData == null)
			{
				return;
			}
			path = itemConfigData.Icon;
		}
		SetTextureByPath(path, GetTexture(0));
		SetTextureByPath(path, GetTexture(1));
		SetTextureByPath(path, GetTexture(2));
	}
}
