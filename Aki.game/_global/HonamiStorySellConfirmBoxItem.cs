using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class HonamiStorySellConfirmBoxItem : GridProxyAbstract<IHonamiStoryItemSellItemInfo>
{
	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IHonamiStoryItemSellItemInfo data, bool isSelected, int gridIndex)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryItemDataBase itemData = data.ItemData;
		string name = itemData.GetName();
		string text = ConfigMultiTextLang.GetLocalTextNew(name, (string)null) ?? name;
		int number = data.Number;
		if (number > 1)
		{
			text = text + " x" + number;
		}
		GetText(2).SetText(text, true);
		GetText(3).SetText((number * itemData.GetSellPrice()).ToString(), true);
		UUITexture texture = GetTexture(1);
		SetItemIcon(texture, itemData.GetItemId());
		int activityId = HonamiStoryModel.Instance.ActivityId;
		Nullable honamiStoryActivityConfig = HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(activityId);
		UUITexture? texture2 = GetTexture(4);
		HonamiStoryActivity value = honamiStoryActivityConfig.Value;
		SetItemIcon(texture2, value.OutCoinItemId);
	}
}
