using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerBossBuffItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void Refresh(IWheelTowerBossBuffData data)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		Nullable bossBuffConfig = WheelTowerConfig.Instance.GetBossBuffConfig(data.BuffId);
		if (bossBuffConfig.HasValue)
		{
			NewTowerBossBuff value = bossBuffConfig.Value;
			SetTextureByPath(value.SkillIcon, GetTexture(1));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			value = bossBuffConfig.Value;
			instance.SetLocalTextNew(text, value.SkillTitle);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(3);
			value = bossBuffConfig.Value;
			instance2.SetLocalTextNew(text2, value.SkillDesc);
			value = bossBuffConfig.Value;
			SetSpriteByPath(value.DetailTipBgQuality, GetSprite(5), setSize: false);
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(data.IsActivate);
			}
		}
	}
}
