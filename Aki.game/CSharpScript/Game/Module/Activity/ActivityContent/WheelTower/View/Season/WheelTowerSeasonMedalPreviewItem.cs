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
		int num = 4;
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
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void Refresh(IWheelTowerMedalGroupData group, bool isActive, FColor highlightColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Nullable lastMedalConfigByGroupId = WheelTowerUtil.GetLastMedalConfigByGroupId(group.GroupId);
		if (lastMedalConfigByGroupId.HasValue)
		{
			NewTowerMedal value = lastMedalConfigByGroupId.Value;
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
		UUITexture? texture2 = GetTexture(3);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!group.IsMaxLevel);
		}
	}
}
