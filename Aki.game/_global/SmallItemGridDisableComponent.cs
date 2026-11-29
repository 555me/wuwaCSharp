using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class SmallItemGridDisableComponent : SmallItemGridComponent
{
	private class EChildType
	{
		public const int Sprite = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(object bVisible)
	{
		SetActive(bVisible as bool? == true);
	}

	public void SetSpriteColor(string hexColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		FColor color = FColor.FromHex(hexColor);
		((UUIItem)GetSprite(0)).SetColor(color);
	}

	protected override string GetResourceId()
	{
		return "UiItem_SmallItemDark";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
