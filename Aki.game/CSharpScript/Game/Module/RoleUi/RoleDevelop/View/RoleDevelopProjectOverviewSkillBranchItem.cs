using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectOverviewSkillBranchItem : CommonRoleSkillBranchSwitchItem
{
	private enum EComponentType
	{
		SkillBranchToggle,
		TagSprite,
		LeftTagIconSprite,
		LeftSelectItem,
		RightTagIconSprite,
		RightSelectItem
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
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		SetToggleInteractive(interactive: false);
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
					if (active)
					{
						SetTagFlipped(isLeft: true);
					}
				}
			},
			new SkillBranchSwitchItemGroup
			{
				SpriteTagIcon = GetSprite(4),
				ActiveIndexHandler = (bool active) =>
				{
					GetItem(5).SetUIActive(active);
					if (active)
					{
						SetTagFlipped(isLeft: false);
					}
				}
			}
		};
	}

	protected override UUIExtendToggle GetBranchToggle()
	{
		return GetExtendToggle(0);
	}

	private void SetTagFlipped(bool isLeft)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(1);
		FVector val = new FVector((float)((!isLeft) ? 1 : (-1)), 1f, 1f);
		((UUIItem)sprite).SetUIRelativeScale3D(ref val);
	}
}
