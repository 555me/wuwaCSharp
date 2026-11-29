using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HeadIconEnergyBarLuxier : HeadIconEnergyBarBase
{
	private enum EChildType
	{
		PnlBarNor,
		BarNor
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if ((int)AttributeId == 147)
		{
			MaxAttributeId = (EAttributeType)146;
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		RefreshBarPercent();
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	private void RefreshBarPercent()
	{
		float curPercent = PercentMachine.GetCurPercent();
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			sprite.SetFillAmount(curPercent);
		}
	}
}
