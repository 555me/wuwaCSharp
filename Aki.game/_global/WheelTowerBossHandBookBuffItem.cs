using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerBossHandBookBuffItem : GridProxyAbstract<IWheelTowerBossHandBookBuffData>
{
	private GenericLayout<WheelTowerBossHandBookDescItem, IWheelTowerBossHandBookBuffDescData>? DescLayout;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		DescLayout = new GenericLayout<WheelTowerBossHandBookDescItem, IWheelTowerBossHandBookBuffDescData>((UUILayoutBase)(object)GetVerticalLayout(1), () => new WheelTowerBossHandBookDescItem());
	}

	public override void Refresh(IWheelTowerBossHandBookBuffData data, bool isSelected, int gridIndex)
	{
		string format = ConfigMultiTextLang.GetLocalTextNew("WheelTower_BossHandBook_BossRound", (string)null) ?? string.Empty;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(string.Format(format, data.Round), true);
		}
		List<IWheelTowerBossHandBookBuffDescData> list = new List<IWheelTowerBossHandBookBuffDescData>();
		foreach (int buffId in data.BuffIdList)
		{
			list.Add(new WheelTowerBossHandBookBuffDescData
			{
				BuffId = buffId,
				IsActivate = data.IsActivate
			});
		}
		DescLayout?.RefreshByData(list);
	}
}
