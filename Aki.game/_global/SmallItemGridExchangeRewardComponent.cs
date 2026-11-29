using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class SmallItemGridExchangeRewardComponent : SmallItemGridVisibleComponent
{
	private enum EComponents
	{
		TxtContent,
		SpriteBg
	}

	protected override string? GetResourceId()
	{
		return "UiItem_ItemBFirstReward";
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(1)).SetColor(FColor.FromHex("#468fba"));
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "InstanceDungeon_ExchangeReward");
	}
}
