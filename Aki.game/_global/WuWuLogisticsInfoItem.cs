using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WuWuLogisticsInfoItem : GridProxyAbstract<IWuWuLogisticsInfoItemData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(IWuWuLogisticsInfoItemData data, bool isSelected, int gridIndex)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(2);
		if (data == null)
		{
			return;
		}
		if (data.CfgId > 0)
		{
			Nullable descById = WuWuLogisticsConfig.Instance.GetDescById(data.CfgId);
			if (!descById.HasValue)
			{
				return;
			}
			if (text != null)
			{
				WuWuLogisticsDesc value = descById.Value;
				text.ShowTextNew(value.Desc);
			}
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(!data.IsToday);
			}
			UUISprite? sprite2 = GetSprite(1);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(data.IsToday);
			}
		}
		else if (!string.IsNullOrEmpty(data.Content))
		{
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.ShowTextNew(data.Content);
			}
		}
		if (text != null)
		{
			bool flag = !data.IsToday;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
		}
	}
}
