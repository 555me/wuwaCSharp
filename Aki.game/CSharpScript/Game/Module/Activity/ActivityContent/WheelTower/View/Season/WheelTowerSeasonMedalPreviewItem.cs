using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;

public class WheelTowerSeasonMedalPreviewItem : UiPanelBase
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

	public void Refresh(IWheelTowerMedalGroupData group, bool isActive, FColor highlightColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		Nullable lastMedalConfigByGroupId = WheelTowerUtil.GetLastMedalConfigByGroupId(group.GroupId);
		NewTowerMedal value;
		if (lastMedalConfigByGroupId.HasValue)
		{
			value = lastMedalConfigByGroupId.Value;
			SetTextureByPath(value.Icon, GetTexture(1));
			value = lastMedalConfigByGroupId.Value;
			SetTextureByPath(value.Background, GetTexture(0));
		}
		UUITexture texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(isActive);
		}
		if (isActive && texture != null)
		{
			((UUIItem)texture).SetColor(highlightColor);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!group.IsMaxLevel);
		}
		int medalId;
		if (!lastMedalConfigByGroupId.HasValue)
		{
			medalId = ((group.CurrentMedalId != 0) ? group.CurrentMedalId : group.NextMedalId);
		}
		else
		{
			value = lastMedalConfigByGroupId.Value;
			medalId = value.Id;
		}
		bool flag = WheelTowerDefine.IsXinyuehuMedal(medalId);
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
	}
}
