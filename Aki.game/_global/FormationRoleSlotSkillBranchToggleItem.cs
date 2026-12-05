using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal class FormationRoleSlotSkillBranchToggleItem : CommonRoleSkillBranchSwitchItem
{
	private enum ESlotSkillBranchChild
	{
		Toggle,
		SpriteTagBgL,
		SpriteTagBgR,
		SpriteTagIconL,
		ItemTagL,
		SpriteTagIconR,
		ItemTagR
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleStateChange));
		BtnBindInfo = list2;
	}

	protected override UUIExtendToggle GetBranchToggle()
	{
		return GetExtendToggle(0);
	}

	protected override SkillBranchSwitchItemGroup[] CollectBranchItems()
	{
		return new SkillBranchSwitchItemGroup[2]
		{
			new SkillBranchSwitchItemGroup
			{
				SpriteTagIcon = GetSprite(3),
				ActiveIndexHandler = (bool active) =>
				{
					GetItem(4).SetUIActive(active);
					((UUIItem)GetSprite(1)).SetUIActive(active);
				}
			},
			new SkillBranchSwitchItemGroup
			{
				SpriteTagIcon = GetSprite(5),
				ActiveIndexHandler = (bool active) =>
				{
					GetItem(6).SetUIActive(active);
					((UUIItem)GetSprite(2)).SetUIActive(active);
				}
			}
		};
	}
}
