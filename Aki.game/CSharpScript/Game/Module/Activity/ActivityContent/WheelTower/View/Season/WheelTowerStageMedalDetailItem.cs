using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;

public class WheelTowerStageMedalDetailItem : UiPanelBase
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
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void Refresh(IWheelTowerMedalGroupData groupData)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		int currentMedalId = groupData.CurrentMedalId;
		bool flag = currentMedalId == 0;
		UUITexture texture = GetTexture(1);
		UUITexture texture2 = GetTexture(2);
		UUITexture texture3 = GetTexture(4);
		UUITexture texture4 = GetTexture(5);
		UUITexture? texture5 = GetTexture(0);
		if (texture5 != null)
		{
			((UUIItem)texture5).SetUIActive(flag);
		}
		UUITexture? texture6 = GetTexture(3);
		if (texture6 != null)
		{
			((UUIItem)texture6).SetUIActive(flag);
		}
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!flag);
		}
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!flag);
		}
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(!flag);
		}
		if (texture4 != null)
		{
			((UUIItem)texture4).SetUIActive(!flag);
		}
		if (!flag)
		{
			int id = ((currentMedalId == 0) ? groupData.NextMedalId : currentMedalId);
			Nullable medalConfigById = WheelTowerConfig.Instance.GetMedalConfigById(id);
			NewTowerMedal value = medalConfigById.Value;
			string background = value.Background;
			value = medalConfigById.Value;
			string icon = value.Icon;
			SetTextureByPath(background, texture);
			SetTextureByPath(icon, texture2);
			SetTextureByPath(background, texture3);
			SetTextureByPath(icon, texture4);
		}
	}
}
