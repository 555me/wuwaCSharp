using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

internal class RoundTab : AutoAttachItem<RoundTabData>
{
	private int Round = -1;

	public Action<int>? OnClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void OnSelect()
	{
		OnClickCallback?.Invoke(Round);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
	}

	protected override void OnUnSelect()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	protected override void OnMoveItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	protected override void OnRefreshItem(RoundTabData? data)
	{
		if (data == null)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				((UUISelectableComponent)extendToggle).SetSelfInteractive(false);
			}
			int currentShowItemIndex = GetCurrentShowItemIndex();
			int maxChallengeRound = WheelTowerModel.Instance.GetMaxChallengeRound();
			if (currentShowItemIndex < 0)
			{
				UUIItem? rootItem = RootItem;
				if (rootItem != null)
				{
					rootItem.SetAlpha(0f);
				}
				return;
			}
			if (WheelTowerModel.Instance.IsLastRound(maxChallengeRound) || currentShowItemIndex > maxChallengeRound + 1)
			{
				UUIItem? rootItem2 = RootItem;
				if (rootItem2 != null)
				{
					rootItem2.SetAlpha(0f);
				}
				return;
			}
			UUIItem? rootItem3 = RootItem;
			if (rootItem3 != null)
			{
				rootItem3.SetAlpha(1f);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "WheelTower_RoundSelectTab", new _003C_003Ez__ReadOnlySingleElementList<object>(currentShowItemIndex + 1));
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
		else
		{
			Round = data.Round;
			UUIItem? rootItem4 = RootItem;
			if (rootItem4 != null)
			{
				rootItem4.SetAlpha(1f);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "WheelTower_RoundSelectTab", new _003C_003Ez__ReadOnlySingleElementList<object>(Round + 1));
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(data.IsLock);
			}
			UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
			if (extendToggle2 != null)
			{
				((UUISelectableComponent)extendToggle2).SetSelfInteractive(!data.IsLock);
			}
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		OnSelect();
	}

	public RoundTab()
		: base((AActor?)null)
	{
	}
}
