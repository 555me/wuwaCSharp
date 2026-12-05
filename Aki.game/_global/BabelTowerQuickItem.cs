using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerQuickItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TopTextColor = 0;

		public const int BuffScroll = 1;

		public const int BuffItem = 2;

		public const int BuffTips = 3;

		public const int TitleName = 4;
	}

	private class EBuffItemSubComponent
	{
		public const int QuickItem = 0;

		public const int ColorSprite = 1;

		public const int TitleText = 2;

		public const int DescText = 3;

		public const int DeLevelArt = 4;

		public const int LockItem = 5;
	}

	private LoopScrollView<QuickOptionItem, BabelTowerQuick>? QuickLoopScroll;

	private int InstId;

	private int SelectedQuickIndex = -1;

	private int PrevSelectedQuickIndex = -1;

	public Action<BabelTowerQuick>? OnQuickSelectApplied;

	public Action? OnQuickSelectCleared;

	public int GetSelectedQuickIndex()
	{
		return SelectedQuickIndex;
	}

	public int GetPrevSelectedQuickIndex()
	{
		return PrevSelectedQuickIndex;
	}

	public UUIItem? GetFirstQuickItem()
	{
		if (QuickLoopScroll == null)
		{
			return null;
		}
		return QuickLoopScroll.UnsafeGetGridProxy(0, logError: true)?.GetRootItem();
	}

	public void BindLateUpdate(Action<float> callBack)
	{
		QuickLoopScroll?.BindLateUpdate(callBack);
	}

	public void UnBindLateUpdate()
	{
		QuickLoopScroll?.UnBindLateUpdate();
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(1);
		UUIItem item = GetItem(2);
		if (loopScrollViewComponent != null && item != null)
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			AUIBaseActor val = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
			if (val != null)
			{
				QuickLoopScroll = new LoopScrollView<QuickOptionItem, BabelTowerQuick>(loopScrollViewComponent, val, InitQuickOptionItem);
			}
		}
	}

	public void SetLevelId(int levelId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(levelId);
		InstId = babelTowerLevelConfig.InstId;
		RefreshQuickList();
	}

	private QuickOptionItem InitQuickOptionItem()
	{
		return new QuickOptionItem
		{
			OnQuickOptionClickWithIndex = OnQuickOptionClickHandlerWithIndex
		};
	}

	private void OnQuickOptionClickHandlerWithIndex(BabelTowerQuick quickConfig, int index)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedQuickIndex >= 0 && SelectedQuickIndex != index)
		{
			UUIExtendToggle val = (QuickLoopScroll?.UnsafeGetGridProxy(SelectedQuickIndex))?.GetQuickToggle();
			if (val != null)
			{
				val.SetToggleStateForce((EToggleState)0, false, false, false);
			}
		}
		PrevSelectedQuickIndex = SelectedQuickIndex;
		SelectedQuickIndex = index;
		BabelTowerModel.Instance.CurrentQuickIndex = index;
		OnQuickSelectApplied?.Invoke(quickConfig);
	}

	public void RefreshQuickList()
	{
		IReadOnlyList<BabelTowerQuick> babelTowerQuickByInstId = BabelTowerConfig.Instance.GetBabelTowerQuickByInstId(InstId);
		if (babelTowerQuickByInstId == null || babelTowerQuickByInstId.Count == 0)
		{
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			QuickLoopScroll?.RefreshByData(new List<BabelTowerQuick>());
		}
		else
		{
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			QuickLoopScroll?.RefreshByData(new List<BabelTowerQuick>(babelTowerQuickByInstId));
		}
	}

	public void RefreshQuickListWithSelection()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedQuickIndex >= 0)
		{
			QuickOptionItem quickOptionItem = QuickLoopScroll?.UnsafeGetGridProxy(SelectedQuickIndex);
			Nullable val = quickOptionItem?.GetCurrentData();
			if (quickOptionItem != null && val.HasValue)
			{
				quickOptionItem.Refresh(val.Value, isSelected: true, SelectedQuickIndex);
			}
		}
	}

	public void ClearSelection()
	{
		if (SelectedQuickIndex >= 0)
		{
			UUIExtendToggle val = (QuickLoopScroll?.UnsafeGetGridProxy(SelectedQuickIndex))?.GetQuickToggle();
			if (val != null)
			{
				val.SetToggleStateForce((EToggleState)0, false, false, false);
			}
		}
		PrevSelectedQuickIndex = SelectedQuickIndex;
		SelectedQuickIndex = -1;
		BabelTowerModel.Instance.CurrentQuickIndex = -1;
		OnQuickSelectCleared?.Invoke();
	}

	public void ClearSelectionWithoutCallback()
	{
		if (SelectedQuickIndex >= 0)
		{
			UUIExtendToggle val = (QuickLoopScroll?.UnsafeGetGridProxy(SelectedQuickIndex))?.GetQuickToggle();
			if (val != null)
			{
				val.SetToggleStateForce((EToggleState)0, false, false, false);
			}
		}
		PrevSelectedQuickIndex = SelectedQuickIndex;
		SelectedQuickIndex = -1;
	}

	public void PlayContentAnimController()
	{
		QuickLoopScroll?.ResetGridController();
	}
}
