using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyKeyItem : LongPressKeyItemBase
{
	private enum EChildType
	{
		KeyTexture,
		LongPressItem,
		LongPressTexture,
		KeyText
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override UUIText? GetKeyText()
	{
		return GetText(3);
	}

	protected override UUITexture? GetKeyTexture()
	{
		return GetTexture(0);
	}

	protected override UUITexture? GetLongPressTexture()
	{
		return GetTexture(2);
	}

	protected override UUIItem? GetLongPressItem()
	{
		return GetItem(1);
	}
}
