using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseShareTips : UiPanelBase
{
	private class EShare
	{
		public const int TxtTips = 0;

		public const int TxtCost = 1;

		public const int TexCost = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigShareRewardById.GetConfig(8, true);
		if (!config.HasValue)
		{
			return;
		}
		ShareReward value = config.Value;
		Dictionary<int, int> dictionary = value.Reward();
		int itemConfigId = 0;
		int value2 = 0;
		using (Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				itemConfigId = current.Key;
				value2 = current.Value;
			}
		}
		ItemInfo value3 = InventoryConfig.Instance.GetItemConfig(itemConfigId).Value;
		string iconSmall = value3.IconSmall;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"{value2}", true);
		}
		SetTextureByPath(iconSmall, GetTexture(2));
	}
}
