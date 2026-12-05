using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeInfoTipsView : UiTickViewBase
{
	private class EComponents
	{
		public const int RootItem = 0;

		public const int FloatTipsItem = 1;
	}

	private const int MAX_LIST_COUNT = 2;

	private const int ITEM_INTERVAL_TIME = 200;

	private const int ITEM_SLIDER_TIME = 200;

	private const int ITEM_SHOW_TIME = 1500;

	private ListSliderControl<FloatTipsItem>? ListSlideControl;

	public RoverlikeInfoTipsView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (RoverlikeModel.Instance.IsFloatTextEmpty)
		{
			CloseMe();
			return;
		}
		UUIItem item = GetItem(1);
		item.SetUIActive(false);
		ListSliderControlData<FloatTipsItem> listSliderControlData = new ListSliderControlData<FloatTipsItem>(GetRootItem(), CreateProxyFunction, CheckNext);
		listSliderControlData.ChildTemplate = item;
		listSliderControlData.MaxShowCount = 2;
		listSliderControlData.AddItemTime = 200f;
		listSliderControlData.ItemShowTime = 1500f;
		listSliderControlData.ItemSliderTime = 200f;
		listSliderControlData.TickMode = ETickItemMode.TickOnlyTop;
		listSliderControlData.FinishCallback = FinishCallback;
		ListSlideControl = new ListSliderControl<FloatTipsItem>(listSliderControlData);
		ListSlideControl.DisEnableParentLayout();
	}

	protected override void OnBeforeDestroy()
	{
	}

	protected override void OnTick(float delta)
	{
		ListSlideControl?.Tick(delta);
	}

	private FloatTipsItem CreateProxyFunction()
	{
		return new FloatTipsItem();
	}

	private bool CheckNext()
	{
		return !RoverlikeModel.Instance.IsFloatTextEmpty;
	}

	private void FinishCallback()
	{
		CloseMe();
	}
}
