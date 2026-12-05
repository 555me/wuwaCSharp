using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HeadIconEnergyBarSuisui : HeadIconEnergyBarBase
{
	private enum EState
	{
		Normal,
		Feixian
	}

	private enum EChildType
	{
		SprPartFg01,
		SprPartFg02,
		SprPartFg03,
		FullBar
	}

	private static readonly int FeixianCountTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1SuisuiMd10011.飞仙.飞仙次数"];

	private static readonly int FeixianStateTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1SuisuiMd10011.飞仙.允许飞仙"];

	private int FeixianCount;

	private EState CurState;

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		ComponentRegisterInfos = list;
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagCountChanged(FeixianCountTagId, OnFeixianCountChanged);
		ListenForTagAddOrRemoveChanged(FeixianStateTagId, OnFeixianStateChanged);
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
		RemoveListenTagCountChanged(FeixianCountTagId);
		RemoveListenTagAddOrRemove(FeixianStateTagId);
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		SetState(GetCurrentState(), isForced: true);
	}

	private EState GetCurrentState()
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent == null || !tagComponent.HasTag(FeixianStateTagId))
		{
			return EState.Normal;
		}
		return EState.Feixian;
	}

	private void OnFeixianStateChanged(int tagId, bool tagExist)
	{
		SetState(tagExist ? EState.Feixian : EState.Normal);
	}

	private void SetState(EState state, bool isForced = false)
	{
		if (CurState != state || isForced)
		{
			CurState = state;
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(CurState == EState.Feixian);
			}
			if (CurState == EState.Feixian)
			{
				RefreshFeixianCount(GetFeixianCount(), isForced: true);
			}
		}
	}

	private int GetFeixianCount()
	{
		return TagComponent?.GetTagCount(FeixianCountTagId) ?? 0;
	}

	private void OnFeixianCountChanged(int count, int tagId, int exactTagId, int oldCount)
	{
		if (count != oldCount && CurState != EState.Normal)
		{
			RefreshFeixianCount(count);
		}
	}

	private void RefreshFeixianCount(int count, bool isForced = false)
	{
		if (FeixianCount != count || isForced)
		{
			FeixianCount = count;
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(count >= 1);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(count >= 2);
			}
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetUIActive(count >= 3);
			}
		}
	}
}
