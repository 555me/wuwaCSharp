using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class RoleSkillOuterPassiveSkillItem : RoleSkillTreeSkillItemBase
{
	private enum EComponents
	{
		SkillIconItem,
		LockItem,
		StrongArrowUpItem,
		NameText,
		LeftBranchItem,
		LeftBranchIconSprite,
		RightBranchItem,
		RightBranchIconSprite
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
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

	protected override UUIText? GetNameText()
	{
		return GetText(3);
	}

	protected override UUIItem? GetStrongArrowUpItem()
	{
		return GetItem(2);
	}

	public override ESkillTreeNodeType? GetType()
	{
		return ESkillTreeNodeType.OuterPassiveSkill;
	}

	protected override UUIItem? GetLeftBranchItem()
	{
		return GetItem(4);
	}

	protected override UUISprite? GetLeftBranchIcon()
	{
		return GetSprite(5);
	}

	protected override UUIItem? GetRightBranchItem()
	{
		return GetItem(6);
	}

	protected override UUISprite? GetRightBranchIcon()
	{
		return GetSprite(7);
	}
}
