using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class HonamiStoryBackpackPanelBase : UiPanelBase
{
	public Action<HonamiStoryItemGridItem?, EHonamiStoryBackpackType>? OnEnterGridCb;

	public Action? OnExitGridCb;

	public Action? OnDownGridCb;

	public Action<HonamiStoryEquipGridItem?, HonamiStoryInteractOperateAgent>? OnCheckAttrGridCb;

	public Action<HonamiStoryItemGridItem?, Vector2D, Vector2D, EHonamiStoryBackpackType>? OnClickedGridCb;

	protected HonamiStoryInteractController InteractController;

	protected void OnEnterItem(HonamiStoryItemGridItem? item)
	{
		if (OnEnterGridCb != null)
		{
			OnEnterGridCb(item, (EHonamiStoryBackpackType)GetBackpackType());
		}
	}

	protected void OnExitItem()
	{
		OnExitGridCb?.Invoke();
	}

	protected void OnDownItem()
	{
		OnDownGridCb?.Invoke();
	}

	protected void OnClickItem(HonamiStoryItemGridItem? item, Vector2D loc, Vector2D size)
	{
		if (OnClickedGridCb != null)
		{
			OnClickedGridCb(item, loc, size, (EHonamiStoryBackpackType)GetBackpackType());
		}
	}

	protected void OnCheckAttrItem(HonamiStoryEquipGridItem? item, HonamiStoryInteractOperateAgent operateAgent)
	{
		OnCheckAttrGridCb?.Invoke(item, operateAgent);
	}

	public void RegisterDragController(HonamiStoryInteractController controller)
	{
		InteractController = controller;
	}

	public abstract int GetBackpackType();

	public virtual bool OnDragBegin(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		InteractController.DragBegin(this, item);
		return true;
	}

	public virtual bool OnDrag(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		InteractController.OnDrag(eventData);
		return true;
	}

	public virtual void OnDragEnd(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		InteractController.DragEnd(eventData, item);
	}

	public virtual void RefreshSingleItem(HonamiStoryItemDataBase itemData)
	{
	}

	public abstract void OnHover(ULGUIPointerEventData eventData, HonamiStoryInteractOperateAgent operateAgent);

	public abstract void OnHoverEnd();

	public abstract bool CheckDragItemInViewport(ULGUIPointerEventData eventData);

	public abstract HonamiStoryBagUpdateContext? GetUpdateInfoInSameBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase item);

	public abstract HonamiStoryBagUpdateContext? GetUpdateInfoInSendBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateItem, HashSet<HonamiStoryItemDataBase> exchangeItemSet);

	public abstract HonamiStoryBagUpdateContext? GetUpdateInfoInReceiveBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateItem, HashSet<HonamiStoryItemDataBase> exchangeItemSet);

	public abstract HashSet<HonamiStoryItemDataBase>? GetExchangeItemSet(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateItem);

	public abstract void OnBackpackLogicStateChange(EHonamiStoryBackpackLogicState state);

	public abstract List<HonamiStoryGridItemBase> GetUpdateContextEffectGridItems(HonamiStoryBagUpdateContext updateContext);

	public virtual List<HonamiStoryGridItemBase> GetCurrentGridListGamepad()
	{
		return new List<HonamiStoryGridItemBase>();
	}

	public virtual bool CheckPositionValidGamepad(int position)
	{
		return false;
	}

	public virtual void OnScrollValueChangedGamepad(bool isUp)
	{
	}

	public virtual void OnScrollToTopOrBottomGamepad(bool toTop)
	{
	}

	public virtual void OnHoverGamepad(HonamiStoryGridItemBase item, int position, HonamiStoryInteractOperateAgent operateAgent)
	{
	}

	public virtual HonamiStoryBagUpdateContext? GetUpdateInfoInSameBackpackGamepad(HonamiStoryGridItemBase gridItem, HonamiStoryItemDataBase item)
	{
		return null;
	}

	public virtual HonamiStoryBagUpdateContext? GetUpdateInfoInSendBackpackGamepad(HonamiStoryGridItemBase gridItem, HonamiStoryItemDataBase operateItem, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		return null;
	}

	public virtual HonamiStoryBagUpdateContext? GetUpdateInfoInReceiveBackpackGamepad(HonamiStoryGridItemBase gridItem, HonamiStoryItemDataBase operateItem, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		return null;
	}

	public virtual HashSet<HonamiStoryItemDataBase>? GetExchangeItemSetGamepad(HonamiStoryGridItemBase gridItem, HonamiStoryItemDataBase operateItem)
	{
		return null;
	}
}
