using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerBossBuffSmallItem : GridProxyAbstract<int>
{
	private int BuffId;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnButtonClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		BuffId = data;
		Nullable bossBuffConfig = WheelTowerConfig.Instance.GetBossBuffConfig(data);
		if (bossBuffConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			NewTowerBossBuff value = bossBuffConfig.Value;
			instance.SetLocalTextNew(text, value.SkillTitle);
			value = bossBuffConfig.Value;
			SetTextureByPath(value.SmallIcon, GetTexture(2));
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				value = bossBuffConfig.Value;
				((UUIItem)sprite).SetColor(FColor.FromHex(value.BuffColor));
			}
		}
	}

	private void OnButtonClick()
	{
		WheelTowerBossBuffData param = new WheelTowerBossBuffData
		{
			Round = 0,
			BuffId = BuffId,
			IsActivate = true
		};
		UiManager.Instance.OpenView(EUiViewName.WheelTowerBossBuffTip, param);
	}
}
