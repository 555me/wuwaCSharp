using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HeadIconEnergyBarXigelika : HeadIconEnergyBarBase
{
	private enum EChildType
	{
		PnlBar,
		SprBar1,
		SprBar2
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		((UUIItem)GetSprite(1)).SetUIActive(true);
		RefreshBarPercent(bForce: true);
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	private void RefreshBarPercent(bool bForce = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool flag = curPercent <= 0.5f;
		float fillAmount = (flag ? (curPercent * 2f) : ((curPercent - 0.5f) * 2f));
		((UUIItem)GetSprite(2)).SetUIActive(!flag);
		if (flag)
		{
			GetSprite(1).SetFillAmount(fillAmount);
			return;
		}
		GetSprite(1).SetFillAmount(1f);
		GetSprite(2).SetFillAmount(fillAmount);
	}
}
