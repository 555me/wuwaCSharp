using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class RoleSkillInnerSkillAndOuterAttributeItem : RoleSkillChainItem
{
	private enum EComponent
	{
		InnerSkillItem,
		OuterAttributeItem1,
		OuterAttributeItem2,
		LineItem1,
		LineItem2
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RoleSkillInnerSkillItem roleSkillInnerSkillItem = new RoleSkillInnerSkillItem();
		roleSkillInnerSkillItem.SetSkillBranchEnable(IsSkillBranchEnable);
		roleSkillInnerSkillItem.CreateThenShowByActor(((UActorComponent)GetItem(0)).GetOwner());
		SkillNodeItemList.Add(roleSkillInnerSkillItem);
		EComponent[] array = new EComponent[2]
		{
			EComponent.OuterAttributeItem1,
			EComponent.OuterAttributeItem2
		};
		foreach (EComponent name in array)
		{
			UUIItem item = GetItem((int)name);
			RoleSkillOuterAttributeSkillItem roleSkillOuterAttributeSkillItem = new RoleSkillOuterAttributeSkillItem();
			roleSkillOuterAttributeSkillItem.SetSkillBranchEnable(IsSkillBranchEnable);
			roleSkillOuterAttributeSkillItem.CreateThenShowByActor(((UActorComponent)item).GetOwner());
			SkillNodeItemList.Add(roleSkillOuterAttributeSkillItem);
		}
		array = new EComponent[2]
		{
			EComponent.LineItem1,
			EComponent.LineItem2
		};
		foreach (EComponent name2 in array)
		{
			UUIItem item2 = GetItem((int)name2);
			LineItemList.Add(item2);
		}
	}
}
