using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ItemHintViewNew : UiTickViewBase
{
	private enum EItemHintViewCom
	{
		ItemPriorHintItem,
		ItemHintItem,
		TitleRoot,
		TextTitle
	}

	private ListSliderControl<ItemHintItem>? ListSlideControl;

	private ListSliderControl<ItemPriorHintItem>? ListPriorSlideControl;

	private ItemHintViewNewData? Data;

	public ItemHintViewNew(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIItem)),
			(0, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
	}

	protected override void OnBeforeCreate()
	{
		base.OnBeforeCreate();
		Data = OpenParam as ItemHintViewNewData;
	}

	protected override void OnBeforeDestroy()
	{
		if (ListSlideControl != null)
		{
			ListSlideControl.DestroyMe();
			ListSlideControl = null;
		}
		if (ListPriorSlideControl != null)
		{
			ListPriorSlideControl.DestroyMe();
			ListPriorSlideControl = null;
		}
	}

	protected override void OnStart()
	{
		if (!CheckNext() && !CheckPriorNext())
		{
			Log.Instance.Warn((ELogModule)53, (ELogAuthor)8, "进包列表为空, 但打开了界面!", default(ReadOnlySpan<(string, object)>));
			CloseMe();
			return;
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(Data?.TitleTextId != null);
		}
		if (item != null && item.IsUIActiveSelf())
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(3), Data.TitleTextId);
		}
		UUIItem item2 = GetItem(1);
		UUIItem item3 = GetItem(0);
		item2.SetUIActive(false);
		item3.SetUIActive(false);
		if (CheckNext())
		{
			ListSliderControlData<ItemHintItem> listSliderControlData = new ListSliderControlData<ItemHintItem>(item2.GetParentAsUIItem(), CreateItemProxy, CheckNext);
			listSliderControlData.MaxShowCount = Data?.MaxShowCount;
			listSliderControlData.AddItemTime = Data?.AddItemTime;
			listSliderControlData.ItemSliderTime = Data?.ItemSliderTime;
			listSliderControlData.ItemShowTime = Data?.ItemShowTime;
			listSliderControlData.FinishCallback = FinishCallback;
			listSliderControlData.SliderMode = ESliderMode.SliderWhenPlayEnd;
			listSliderControlData.ChildResourceId = Data?.SlotResourceId ?? "UiItem_ItemListB";
			ListSlideControl = new ListSliderControl<ItemHintItem>(listSliderControlData);
			ListSlideControl.DisEnableParentLayout();
		}
		if (CheckPriorNext())
		{
			ListSliderControlData<ItemPriorHintItem> listSliderControlData2 = new ListSliderControlData<ItemPriorHintItem>(item3.GetParentAsUIItem(), CreatePriorItemProxy, CheckPriorNext);
			listSliderControlData2.MaxShowCount = Data?.PriorMaxShowCount;
			listSliderControlData2.AddItemTime = Data?.AddPriorItemTime;
			listSliderControlData2.ItemSliderTime = Data?.PriorItemSliderTime;
			listSliderControlData2.ItemShowTime = Data?.PriorItemShowTime;
			listSliderControlData2.FinishCallback = FinishCallback;
			listSliderControlData2.SliderMode = ESliderMode.SliderWhenPlayEnd;
			listSliderControlData2.ChildResourceId = Data?.PriorSlotResourceId ?? "UiItem_ItemListA";
			ListPriorSlideControl = new ListSliderControl<ItemPriorHintItem>(listSliderControlData2);
			ListPriorSlideControl.DisEnableParentLayout();
		}
	}

	protected override void OnTick(float delta)
	{
		if (ListPriorSlideControl != null)
		{
			ListPriorSlideControl.Tick(delta);
		}
		if (ListSlideControl != null)
		{
			ListSlideControl.Tick(delta);
		}
	}

	private ItemHintItem CreateItemProxy()
	{
		ItemHintItem itemHintItem = new ItemHintItem();
		itemHintItem.SetShiftData(ShiftItem);
		return itemHintItem;
	}

	private ItemPriorHintItem CreatePriorItemProxy()
	{
		ItemPriorHintItem itemPriorHintItem = new ItemPriorHintItem();
		itemPriorHintItem.SetShiftData(ShiftPriorItem);
		return itemPriorHintItem;
	}

	private void FinishCallback()
	{
		if (ListPriorSlideControl != null)
		{
			ListSliderControl<ItemPriorHintItem>? listPriorSlideControl = ListPriorSlideControl;
			if (listPriorSlideControl == null || !listPriorSlideControl.IsFinish)
			{
				return;
			}
		}
		if (ListSlideControl != null)
		{
			ListSliderControl<ItemHintItem>? listSlideControl = ListSlideControl;
			if (listSlideControl == null || !listSlideControl.IsFinish)
			{
				return;
			}
		}
		CloseMe();
	}

	private bool CheckNext()
	{
		return Data?.CheckNext?.Invoke() == true;
	}

	private ItemRewardInfo? ShiftItem()
	{
		return Data?.ShiftItem?.Invoke();
	}

	private bool CheckPriorNext()
	{
		return Data?.CheckPriorNext?.Invoke() == true;
	}

	private ItemRewardInfo? ShiftPriorItem()
	{
		return Data?.ShiftPriorItem?.Invoke();
	}
}
