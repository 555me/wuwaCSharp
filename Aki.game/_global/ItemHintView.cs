using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ItemHintView : UiTickViewBase
{
	private enum EItemHintViewCom
	{
		ItemPriorHintItem,
		ItemHintItem
	}

	private ListSliderControl<ItemHintItem>? ListSlideControl;

	private ListSliderControl<ItemPriorHintItem>? ListPriorSlideControl;

	public ItemHintView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIItem)),
			(0, typeof(UUIItem))
		};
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
			Log.Instance.Warn((ELogModule)55, (ELogAuthor)8, "进包列表为空, 但打开了界面!", default(ReadOnlySpan<(string, object)>));
			CloseMe();
			return;
		}
		UUIItem item = GetItem(1);
		UUIItem? item2 = GetItem(0);
		item.SetUIActive(false);
		item2.SetUIActive(false);
		ListSlideControl = new ListSliderControl<ItemHintItem>(new ListSliderControlData<ItemHintItem>(item.GetParentAsUIItem(), CreateItemProxy, CheckNext)
		{
			MaxShowCount = GetIntoBagMaxCount(),
			AddItemTime = AddItemTime(),
			ItemSliderTime = RewardConfig.Instance.GetSliderTime(),
			ItemShowTime = RewardConfig.Instance.GetShowTime(),
			FinishCallback = FinishCallback,
			SliderMode = ESliderMode.SliderWhenPlayEnd,
			ChildResourceId = "UiItem_ItemListB"
		});
		ListSlideControl.DisEnableParentLayout();
		ListSliderControlData<ItemPriorHintItem> listSliderControlData = new ListSliderControlData<ItemPriorHintItem>(item2.GetParentAsUIItem(), CreatePriorItemProxy, CheckPriorNext);
		listSliderControlData.MaxShowCount = GetPriorIntoBagMaxCount();
		listSliderControlData.AddItemTime = AddItemTime();
		listSliderControlData.ItemSliderTime = RewardConfig.Instance.GetSliderTime();
		listSliderControlData.ItemShowTime = RewardConfig.Instance.GetShowTime();
		listSliderControlData.FinishCallback = FinishCallback;
		listSliderControlData.SliderMode = ESliderMode.SliderWhenPlayEnd;
		listSliderControlData.ChildResourceId = "UiItem_ItemListA";
		ListPriorSlideControl = new ListSliderControl<ItemPriorHintItem>(listSliderControlData);
		ListPriorSlideControl.DisEnableParentLayout();
	}

	private ItemHintItem CreateItemProxy()
	{
		return new ItemHintItem();
	}

	private ItemPriorHintItem CreatePriorItemProxy()
	{
		return new ItemPriorHintItem();
	}

	private int GetIntoBagMaxCount()
	{
		return ItemConfig.Instance.GetItemListMaxSize();
	}

	private int GetPriorIntoBagMaxCount()
	{
		return ItemConfig.Instance.GetPriorItemListMaxSize();
	}

	private bool CheckNext()
	{
		return !ItemHintModel.Instance.IsMainInterfaceDataEmpty;
	}

	private bool CheckPriorNext()
	{
		return !ItemHintModel.Instance.IsPriorInterfaceDataEmpty;
	}

	private int AddItemTime()
	{
		return RewardConfig.Instance.GetNextItemTime();
	}

	private void FinishCallback()
	{
		if (ListPriorSlideControl.IsFinish && ListSlideControl.IsFinish)
		{
			CloseMe();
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
}
