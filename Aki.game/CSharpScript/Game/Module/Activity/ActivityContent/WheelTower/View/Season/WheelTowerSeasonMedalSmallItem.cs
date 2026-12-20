using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;

public class WheelTowerSeasonMedalSmallItem : GridProxyAbstract<IWheelTowerMedalItemData>
{
	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IWheelTowerMedalItemData data, bool isSelected, int gridIndex)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		IWheelTowerMedalGroupData medalGroupData = WheelTowerModel.Instance.GetMedalGroupData(data.GroupId);
		if (medalGroupData == null)
		{
			return;
		}
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(medalGroupData.IsMaxLevel);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!medalGroupData.IsMaxLevel);
		}
		bool flag = WheelTowerDefine.IsXinyuehuMedal((medalGroupData.CurrentMedalId != 0) ? medalGroupData.CurrentMedalId : medalGroupData.NextMedalId);
		UUITexture? texture2 = GetTexture(4);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!flag);
		}
		UUITexture? texture3 = GetTexture(5);
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(flag);
		}
		if (medalGroupData.CurrentMedalId != 0)
		{
			Nullable medalConfigById = WheelTowerConfig.Instance.GetMedalConfigById(medalGroupData.CurrentMedalId);
			if (medalConfigById.HasValue)
			{
				NewTowerMedal value = medalConfigById.Value;
				SetTextureByPath(value.Background, GetTexture(0));
				value = medalConfigById.Value;
				SetTextureByPath(value.Icon, GetTexture(1));
			}
		}
	}
}
