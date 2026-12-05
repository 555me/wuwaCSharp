using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingGetScrollItem : UiPanelBase
{
	private class EComponents
	{
		public const int Layout = 0;

		public const int Item = 1;
	}

	private const int MAX_LIST_COUNT = 7;

	private const int ITEM_INTERVAL_TIME = 200;

	private const int ITEM_SILDER_TIME = 200;

	protected ListSliderControl<FishingGetItem> ListSlideControl;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ListSliderControlData<FishingGetItem> listSliderControlData = new ListSliderControlData<FishingGetItem>(GetItem(1).GetParentAsUIItem(), CreateProxyFunction, CheckNext);
		listSliderControlData.MaxShowCount = 7;
		listSliderControlData.AddItemTime = 200f;
		listSliderControlData.ItemSliderTime = RewardConfig.Instance.GetSliderTime();
		listSliderControlData.ItemShowTime = ConfigCommonParamById.GetIntConfig("FishingQteGetListItemShowTime");
		listSliderControlData.ItemSliderTime = 200f;
		listSliderControlData.TickMode = ETickItemMode.TickOnlyTop;
		ListSlideControl = new ListSliderControl<FishingGetItem>(listSliderControlData);
		ListSlideControl.DisEnableParentLayout();
	}

	public void OnTick(float delta)
	{
		ListSlideControl?.Tick(delta);
	}

	private FishingGetItem CreateProxyFunction()
	{
		return new FishingGetItem();
	}

	private bool CheckNext()
	{
		return !FishingQteModel.Instance.IsTempGetDataEmpty();
	}
}
