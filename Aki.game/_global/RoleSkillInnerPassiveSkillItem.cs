using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class RoleSkillInnerPassiveSkillItem : RoleSkillTreeSkillItemBase
{
	private enum EComponents
	{
		SkillIconItem,
		LevelText,
		NameText,
		StrongArrowUpItem,
		LeftBranchItem,
		LeftBranchIconSprite,
		RightBranchItem,
		RightBranchIconSprite,
		ShowTagItem,
		ShowTagTex
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override UUIItem? GetSkillIconItem()
	{
		return GetItem(0);
	}

	protected override UUIText? GetLevelText()
	{
		return GetText(1);
	}

	protected override UUIText? GetNameText()
	{
		return GetText(2);
	}

	protected override UUIItem? GetStrongArrowUpItem()
	{
		return GetItem(3);
	}

	public override ESkillTreeNodeType? GetType()
	{
		return ESkillTreeNodeType.InnerPassiveSkill;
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

	protected override UUIItem? GetShowTagItem()
	{
		return GetItem(8);
	}

	protected override UUITexture? GetShowTagTex()
	{
		return GetTexture(9);
	}
}
