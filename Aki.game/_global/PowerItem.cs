using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PowerItem : GridProxyAbstract<PowerItemInfo>
{
	private enum EPowerItem
	{
		Item1,
		Item2,
		Item3,
		ImageIcon,
		ImageQuality,
		Lock,
		IconRole,
		ImageRoleBg,
		TextLevel,
		Stage,
		TextNumber
	}

	[StaticVariableRuleIgnore]
	private static readonly FColor CoinNotEnoughColor = FColor.FromHex("9D2437FF");

	private PowerItemInfo ItemInfo;

	private Action<PowerItemInfo>? ClickCallback;

	public PowerItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	public override void Refresh(PowerItemInfo data, bool isSelected, int gridIndex)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo = data;
		GetText(10).text = data.StackValue.ToString();
		if (data.CostValue > data.StackValue)
		{
			((UUIItem)GetText(10)).SetColor(CoinNotEnoughColor);
		}
		((UActorComponent)GetSprite(7)).SetActive(false, false);
		((UActorComponent)GetItem(9)).SetActive(false, false);
		((UActorComponent)GetItem(5)).SetActive(false, false);
		SetItemIcon(GetTexture(3), data.ItemId);
	}

	public void SetClickCallback(Action<PowerItemInfo> toggleFunction)
	{
		ClickCallback = toggleFunction;
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ClickCallback?.Invoke(ItemInfo);
		}
	}

	public void SetIntoToggleGroup(UUIItem group)
	{
		GetExtendToggle(0).SetToggleGroup(((UActorComponent)group).GetOwner());
	}

	static PowerItem()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
