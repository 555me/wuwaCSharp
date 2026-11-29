using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridRoleSkillBranchComponent : MediumItemGridComponent
{
	private class EComponent
	{
		public const int ItemTag = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemRoleTag";
	}

	protected override void OnRefresh(object? data)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (data is int num)
		{
			SetActive(visibility: true);
			UUIItem? item = GetItem(0);
			int num2 = ((num != 0) ? 180 : 0);
			FVector val = new FVector(0f, (float)num2, 0f);
			FRotator val2 = FRotator.MakeFromEuler(ref val);
			item.SetUIRelativeRotation(ref val2);
		}
	}
}
