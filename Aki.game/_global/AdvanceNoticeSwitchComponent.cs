using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class AdvanceNoticeSwitchComponent
{
	private AdvanceNoticeViewModel? ViewModel;

	private UUIButtonComponent? ContentLeftArrowButton;

	private UUIButtonComponent? ContentRightArrowButton;

	private UUIScrollViewWithScrollbarComponent? ThumbScrollViewComponent;

	private UUIItem? ThumbTemplateItem;

	private GenericScrollViewNew<AdvanceNoticeThumbItem, AdvanceNoticeThumbItemData>? ThumbScrollView;

	private bool IsInitialized;

	public void Initialize(UUIButtonComponent contentLeftArrowButton, UUIButtonComponent contentRightArrowButton, UUIScrollViewWithScrollbarComponent thumbScrollView, UUIItem thumbTemplateItem)
	{
		if (!IsInitialized)
		{
			IsInitialized = true;
			ContentLeftArrowButton = contentLeftArrowButton;
			ContentRightArrowButton = contentRightArrowButton;
			ThumbScrollViewComponent = thumbScrollView;
			ThumbTemplateItem = thumbTemplateItem;
			UUIScrollViewWithScrollbarComponent? thumbScrollViewComponent = ThumbScrollViewComponent;
			Func<AdvanceNoticeThumbItem> gridProxyCreateFunction = CreateThumbItem;
			AActor owner = ((UActorComponent)ThumbTemplateItem).GetOwner();
			ThumbScrollView = new GenericScrollViewNew<AdvanceNoticeThumbItem, AdvanceNoticeThumbItemData>(thumbScrollViewComponent, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		}
	}

	private AdvanceNoticeThumbItem CreateThumbItem()
	{
		return new AdvanceNoticeThumbItem
		{
			OnItemToggleClickDelegate = OnThumbItemClicked,
			CanItemToggleChangeDelegate = CanThumbItemToggleChange
		};
	}

	public void Refresh(AdvanceNoticeViewModel viewModel)
	{
		ViewModel = viewModel;
		DataCheck();
		ThumbScrollView?.RefreshByData(ViewModel.AdvanceNoticeThumbItemDataList, LateScrollTo);
		RefreshContent();
	}

	private void LateScrollTo()
	{
		UUIScrollViewWithScrollbarComponent? thumbScrollViewComponent = ThumbScrollViewComponent;
		if (thumbScrollViewComponent != null && ((UnrealObject)thumbScrollViewComponent).IsValid() && ViewModel != null)
		{
			AdvanceNoticeThumbItem advanceNoticeThumbItem = ThumbScrollView?.GetScrollItemByIndex(ViewModel.CurrentSubTabIndex);
			if (advanceNoticeThumbItem != null)
			{
				ThumbScrollView?.LateScrollTo(advanceNoticeThumbItem.GetRootItem());
			}
		}
	}

	public void RefreshContent()
	{
		RefreshContentArrowActive();
	}

	public void DataCheck()
	{
		if (ViewModel != null)
		{
			List<AdvanceNoticeThumbItemData> advanceNoticeThumbItemDataList = ViewModel.AdvanceNoticeThumbItemDataList;
			for (int i = 0; i < advanceNoticeThumbItemDataList.Count; i++)
			{
				advanceNoticeThumbItemDataList[i].IsSelected = i == ViewModel.CurrentSubTabIndex;
			}
		}
	}

	private void OnThumbItemClicked(AdvanceNoticeThumbItemData data, int gridIndex)
	{
		if (TabIdCheck(data.TabId))
		{
			SelectThumb(gridIndex);
			ViewModel?.ClickTabLogEvent();
		}
	}

	private bool CanThumbItemToggleChange(AdvanceNoticeThumbItemData data, int gridIndex)
	{
		return TabIdCheck(data.TabId);
	}

	private bool TabIdCheck(int tabId)
	{
		return tabId == ViewModel.TabId;
	}

	public void SelectThumb(int gridIndex)
	{
		if (ViewModel == null || !CheckIndexInRange(gridIndex) || ViewModel.CurrentSubTabIndex == gridIndex)
		{
			return;
		}
		int currentSubTabIndex = ViewModel.CurrentSubTabIndex;
		if (currentSubTabIndex != -1)
		{
			(ThumbScrollView?.GetScrollItemByIndex(currentSubTabIndex))?.RefreshToggleState(isSelected: false);
		}
		ViewModel.CurrentSubTabIndex = gridIndex;
		AdvanceNoticeThumbItem advanceNoticeThumbItem = ThumbScrollView?.GetScrollItemByIndex(gridIndex);
		if (advanceNoticeThumbItem != null)
		{
			advanceNoticeThumbItem.RefreshToggleState(isSelected: true);
			UUIScrollViewWithScrollbarComponent? thumbScrollViewComponent = ThumbScrollViewComponent;
			if (thumbScrollViewComponent != null)
			{
				thumbScrollViewComponent.ScrollTo(advanceNoticeThumbItem.GetRootItem(), true);
			}
		}
		RefreshContent();
		ViewModel.OnSwitchSubTab(gridIndex);
	}

	public void SelectPreviousThumb()
	{
		if (ViewModel != null)
		{
			SelectThumb(ViewModel.CurrentSubTabIndex - 1);
		}
	}

	public void SelectNextThumb()
	{
		if (ViewModel != null)
		{
			SelectThumb(ViewModel.CurrentSubTabIndex + 1);
		}
	}

	public bool CheckIndexInRange(int index)
	{
		if (index >= 0)
		{
			return index < ViewModel.AdvanceNoticeThumbItemDataList.Count;
		}
		return false;
	}

	public void RefreshContentArrowActive()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null)
		{
			int count = ViewModel.AdvanceNoticeThumbItemDataList.Count;
			((ULGUIBehaviour)ContentLeftArrowButton).RootUIComp.Get().SetUIActive(ViewModel.CurrentSubTabIndex > 0);
			((ULGUIBehaviour)ContentRightArrowButton).RootUIComp.Get().SetUIActive(ViewModel.CurrentSubTabIndex < count - 1);
		}
	}
}
