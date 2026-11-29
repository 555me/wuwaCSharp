using System;
using System.Collections.Generic;
using UnrealEngine;

public class RecommendSkillBranchItem : CommonRoleSkillBranchSwitchItem
{
	private enum EComp
	{
		ItemSpriteMiddle,
		SpriteTagIconL,
		ItemTagL,
		SpriteTagIconR,
		ItemTagR
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem))
		};
	}

	protected override SkillBranchSwitchItemGroup[] CollectBranchItems()
	{
		return new SkillBranchSwitchItemGroup[2]
		{
			new SkillBranchSwitchItemGroup
			{
				SpriteTagIcon = GetSprite(1),
				ActiveIndexHandler = (bool active) =>
				{
					GetItem(2).SetUIActive(active);
					SetMiddleIconToLeft(active);
				}
			},
			new SkillBranchSwitchItemGroup
			{
				SpriteTagIcon = GetSprite(3),
				ActiveIndexHandler = (bool active) =>
				{
					GetItem(4).SetUIActive(active);
				}
			}
		};
	}

	protected override UUIExtendToggle GetBranchToggle()
	{
		return null;
	}

	private void SetMiddleIconToLeft(bool isLeft)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		FVector val = new FVector(0f, (float)((!isLeft) ? 180 : 0), 0f);
		FRotator val2 = FRotator.MakeFromEuler(ref val);
		item.SetUIRelativeRotation(ref val2);
	}
}
