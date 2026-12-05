using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;

internal class WheelTowerMedalRuleItem : GridProxyAbstract<WheelTowerMedalRuleItemData>
{
	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(WheelTowerMedalRuleItemData data, bool isSelected, int gridIndex)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Nullable medalConfigById = WheelTowerConfig.Instance.GetMedalConfigById(data.MedalId);
		if (medalConfigById.HasValue)
		{
			NewTowerMedal value = medalConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(0));
			value = medalConfigById.Value;
			SetTextureByPath(value.Background, GetTexture(4));
			UUIText? text = GetText(1);
			if (text != null)
			{
				value = medalConfigById.Value;
				text.ShowTextNew(value.Desc);
			}
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(data.IsCompleted);
			}
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(!data.IsCompleted);
			}
		}
	}
}
