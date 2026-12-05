using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class SmallItemGridLockAndDeprecateComponent : SmallItemGridComponent
{
	private enum EComponent
	{
		SpriteLock,
		SpriteDeprecate
	}

	protected override string? GetResourceId()
	{
		return "UiItem_InventoryItemState";
	}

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

	protected override void OnRefresh(object? tempData)
	{
		ISmallItemGridLockAndDeprecate smallItemGridLockAndDeprecate = (ISmallItemGridLockAndDeprecate)tempData;
		bool valueOrDefault = smallItemGridLockAndDeprecate.IsLock == true;
		bool valueOrDefault2 = smallItemGridLockAndDeprecate.IsDeprecate == true;
		((UUIItem)GetSprite(0)).SetUIActive(valueOrDefault);
		((UUIItem)GetSprite(1)).SetUIActive(valueOrDefault2);
		SetActive(valueOrDefault | valueOrDefault2);
	}
}
