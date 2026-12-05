using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class RoleSkillOuterAttributeSkillItem : RoleSkillTreeSkillItemBase
{
	private enum EComponents
	{
		SkillIconItem,
		LockItem,
		StrongArrowUpItem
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
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override UUIItem? GetSkillIconItem()
	{
		return GetItem(0);
	}

	protected override UUIItem? GetLockItem()
	{
		return GetItem(1);
	}

	protected override UUIItem? GetStrongArrowUpItem()
	{
		return GetItem(2);
	}

	public override ESkillTreeNodeType? GetType()
	{
		return ESkillTreeNodeType.OuterAttribute;
	}

	public override bool IsIconTexture()
	{
		return true;
	}
}
