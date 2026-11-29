using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MingSuTiHeadState : HeadStateViewBase
{
	private enum EChildType
	{
		HpHorizontalBox,
		HpSprite1,
		HpSprite2,
		HpSprite3,
		HpSprite4,
		HpSprite5,
		HpSprite6,
		HpSprite7,
		HpSprite8,
		HpSprite9,
		HpSprite10,
		HpSprite11,
		HpSprite12,
		HpSprite13,
		HpSprite14,
		HpSprite15,
		HpSprite16,
		HpSprite17,
		HpSprite18,
		HpSprite19,
		HpSprite20
	}

	private List<UUISprite>? HpStateSpriteList;

	private float CurrentHp;

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		num2++;
		span[num2] = (17, typeof(UUISprite));
		num2++;
		span[num2] = (18, typeof(UUISprite));
		num2++;
		span[num2] = (19, typeof(UUISprite));
		num2++;
		span[num2] = (20, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_MingsutiState_Prefab";
	}

	protected override void OnStart()
	{
		int num = 20;
		List<UUISprite> list = new List<UUISprite>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<UUISprite> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = GetSprite(1);
		num2++;
		span[num2] = GetSprite(2);
		num2++;
		span[num2] = GetSprite(3);
		num2++;
		span[num2] = GetSprite(4);
		num2++;
		span[num2] = GetSprite(5);
		num2++;
		span[num2] = GetSprite(6);
		num2++;
		span[num2] = GetSprite(7);
		num2++;
		span[num2] = GetSprite(8);
		num2++;
		span[num2] = GetSprite(9);
		num2++;
		span[num2] = GetSprite(10);
		num2++;
		span[num2] = GetSprite(11);
		num2++;
		span[num2] = GetSprite(12);
		num2++;
		span[num2] = GetSprite(13);
		num2++;
		span[num2] = GetSprite(14);
		num2++;
		span[num2] = GetSprite(15);
		num2++;
		span[num2] = GetSprite(16);
		num2++;
		span[num2] = GetSprite(17);
		num2++;
		span[num2] = GetSprite(18);
		num2++;
		span[num2] = GetSprite(19);
		num2++;
		span[num2] = GetSprite(20);
		HpStateSpriteList = list;
	}

	protected override void ActiveBattleHeadState(HeadStateData headStateData)
	{
		base.ActiveBattleHeadState(headStateData);
		RefreshHp();
		RefreshHpColor();
		InitHp();
	}

	protected override void OnHealthChanged()
	{
		RefreshHp();
	}

	private UUISprite? GetHpStateSprite(int index)
	{
		return ListExtensions.GetValueOrDefault<UUISprite>((IReadOnlyList<UUISprite>)HpStateSpriteList, index);
	}

	private void RefreshHp()
	{
		var (num, num2) = GetHpAndMaxHp();
		if (CurrentHp == num)
		{
			return;
		}
		CurrentHp = num;
		for (int i = 0; (double)i < Math.Floor(num2); i++)
		{
			UUISprite hpStateSprite = GetHpStateSprite(i);
			if (hpStateSprite != null && (float)i < num != ((UUIItem)hpStateSprite).bIsUIActive)
			{
				((UUIItem)hpStateSprite).SetUIActive((float)i < num);
			}
		}
	}

	private void InitHp()
	{
		for (int i = (int)GetMaxHp(); i < HpStateSpriteList.Count; i++)
		{
			UUISprite hpStateSprite = GetHpStateSprite(i);
			if (hpStateSprite != null)
			{
				((UUIItem)hpStateSprite).GetParentAsUIItem().SetUIActive(false);
			}
		}
	}

	private void RefreshHpColor()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		string hpColor = GetHpColor();
		if (string.IsNullOrEmpty(hpColor))
		{
			return;
		}
		FColor color = FColor.FromHex(hpColor);
		foreach (UUISprite hpStateSprite in HpStateSpriteList)
		{
			((UUIItem)hpStateSprite).SetColor(color);
		}
	}

	protected override void RefreshOnCampChanged()
	{
		RefreshHpColor();
	}
}
