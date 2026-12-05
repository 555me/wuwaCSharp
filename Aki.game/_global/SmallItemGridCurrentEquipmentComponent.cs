using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class SmallItemGridCurrentEquipmentComponent : SmallItemGridVisibleComponent
{
	private enum EChildType
	{
		Sprite,
		TopSprite
	}

	private const string BG_COLOR = "D5A831FF";

	private const string TOP_COLOR = "FFFFFFFF";

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		FColor color = FColor.FromHex("D5A831FF");
		((UUIItem)GetSprite(0)).SetColor(color);
		FColor color2 = FColor.FromHex("FFFFFFFF");
		((UUIItem)GetSprite(1)).SetColor(color2);
	}

	protected override string? GetResourceId()
	{
		return "UiItem_ItemSelTick";
	}

	protected override void OnRefresh(object bVisible)
	{
		base.OnRefresh(bVisible);
		SetUiActive((bool)bVisible);
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
