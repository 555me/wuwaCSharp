using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class TeamRoleSelectSkillBranchItem : CommonRoleSkillBranchSwitchItem
{
	private enum EChild
	{
		Toggle,
		ItemMiddle,
		SpriteTagIconL,
		ItemTagL,
		SpriteTagIconR,
		ItemTagR
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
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
				SpriteTagIcon = GetSprite(2),
				ActiveIndexHandler = (bool active) =>
				{
					GetItem(3).SetUIActive(active);
				}
			},
			new SkillBranchSwitchItemGroup
			{
				SpriteTagIcon = GetSprite(4),
				ActiveIndexHandler = (bool active) =>
				{
					GetItem(5).SetUIActive(active);
					SetMiddleTagItemToRight(active);
				}
			}
		};
	}

	private void SetMiddleTagItemToRight(bool isRight)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(1);
		FVector val = new FVector(0f, (float)(isRight ? 180 : 0), 0f);
		FRotator val2 = FRotator.MakeFromEuler(ref val);
		item.SetUIRelativeRotation(ref val2);
	}
}
