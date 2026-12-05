using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ItemHintPanel<T, TData> : UiPanelBase where T : ItemHintItemBase<TData>
{
	private enum EItemHintViewCom
	{
		TitleRoot,
		TextTitle,
		ItemLayout
	}

	private readonly IItemHintPanelData<T, TData>? Data;

	private ListSliderControl<T>? ListSlideControl;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	public ItemHintPanel(IItemHintPanelData<T, TData> data)
	{
		Data = data;
	}

	protected override void OnBeforeDestroy()
	{
		if (ListSlideControl != null)
		{
			ListSlideControl.DestroyMe();
			ListSlideControl = null;
		}
	}

	protected override void OnStart()
	{
		if (!CheckNext())
		{
			Log.Instance.Warn((ELogModule)53, (ELogAuthor)8, "进包列表为空, 但打开了界面!", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(Data?.TitleTextId != null);
		}
		if (item != null && item.IsUIActiveSelf())
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), Data.TitleTextId);
		}
		ListSliderControlData<T> listSliderControlData = new ListSliderControlData<T>(GetItem(2), CreateProxyFunction, CheckNext);
		listSliderControlData.ChildTemplate = Data?.ChildTemplate;
		listSliderControlData.ChildResourceId = Data?.ChildResourceId;
		listSliderControlData.MaxShowCount = Data?.MaxShowCount;
		listSliderControlData.AddItemTime = Data?.AddItemTime;
		listSliderControlData.ItemSliderTime = Data?.ItemSliderTime;
		listSliderControlData.ItemShowTime = Data?.ItemShowTime;
		listSliderControlData.SliderMode = Data?.SliderMode;
		listSliderControlData.TickMode = Data?.TickMode;
		listSliderControlData.FinishCallback = Data?.FinishCallback;
		ListSlideControl = new ListSliderControl<T>(listSliderControlData);
		ListSlideControl.DisEnableParentLayout();
	}

	public void OnTick(float delta)
	{
		if (ListSlideControl != null)
		{
			ListSlideControl.Tick(delta);
		}
	}

	private T CreateProxyFunction()
	{
		T val = Data.CreateProxyFunction();
		val.SetShiftData(ShiftItem);
		return val;
	}

	private bool CheckNext()
	{
		return Data?.CheckNext?.Invoke() == true;
	}

	private TData? ShiftItem()
	{
		if (Data == null)
		{
			return default;
		}
		return Data.ShiftItem();
	}
}
