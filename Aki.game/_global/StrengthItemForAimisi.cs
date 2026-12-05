using System;
using System.Collections.Generic;
using UnrealEngine;

public class StrengthItemForAimisi : StrengthItem
{
	private new enum EChildType
	{
		NormalBarSprite,
		LowBarSprite,
		StrengthLineItem,
		StrengthSingleLineItem,
		FrontMarker,
		TemporaryItem,
		TemporaryBarSprite,
		TemporaryLineItem,
		TemporarySingleLineItem,
		AnimStart,
		AnimClose,
		AnimFull,
		AnimNone,
		AnimPickUp,
		AnimTempStart,
		AnimTempClose,
		AutoMovingItem,
		NoneItem,
		BuffItem,
		DeBuffItem,
		DisableItem,
		MaxCount
	}

	private readonly Dictionary<int, int> ChildTypeMap = new Dictionary<int, int>
	{
		{ 8, 0 },
		{ 7, 1 },
		{ 11, 2 },
		{ 10, 3 },
		{ 3, 5 },
		{ 9, 6 },
		{ 13, 7 },
		{ 12, 8 },
		{ 14, 9 },
		{ 15, 10 },
		{ 16, 11 },
		{ 17, 12 },
		{ 18, 13 },
		{ 19, 14 },
		{ 20, 15 },
		{ 21, 16 },
		{ 2, 17 },
		{ 4, 18 },
		{ 5, 19 },
		{ 6, 20 }
	};

	protected override string GetResourceId()
	{
		return "UiItem_EnduranceAimisi";
	}

	protected override void OnRegisterComponent()
	{
		Dictionary<int, Type> dictionary = new Dictionary<int, Type>
		{
			{
				1,
				typeof(UUISprite)
			},
			{
				0,
				typeof(UUISprite)
			},
			{
				6,
				typeof(UUISprite)
			}
		};
		ComponentRegisterInfos = new List<(int, Type)>();
		for (int i = 0; i < 21; i++)
		{
			ComponentRegisterInfos.Add((i, dictionary.TryGetValue(i, out var value) ? value : typeof(UUIItem)));
		}
	}

	private int GetEnumValue(int value)
	{
		if (!ChildTypeMap.TryGetValue(value, out var value2))
		{
			return value;
		}
		return value2;
	}

	protected override int ResolveChildType(int name)
	{
		return GetEnumValue(name);
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		if (EnableByHighPriority)
		{
			OnEnableByHighPriority(EnableByHighPriority);
		}
	}

	protected override void InitUi()
	{
	}

	protected override void OnAddEntityEvents()
	{
	}

	protected override void SetNormal(bool bNormal)
	{
		if (IsNormalState != bNormal)
		{
			IsNormalState = bNormal;
			UUISprite sprite = GetSprite(1);
			UUISprite sprite2 = GetSprite(0);
			if (((UUIItem)sprite).IsUIActiveSelf() == bNormal)
			{
				((UUIItem)sprite).SetUIActive(!bNormal);
			}
			if (((UUIItem)sprite).IsUIActiveSelf() != bNormal)
			{
				((UUIItem)sprite2).SetUIActive(bNormal);
			}
		}
	}
}
