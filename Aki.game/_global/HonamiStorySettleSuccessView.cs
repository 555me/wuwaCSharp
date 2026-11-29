using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStorySettleSuccessView : UiViewBase
{
	private enum EComponentType
	{
		ScrollView,
		RewardText,
		NewRecordItem,
		ConfirmButton
	}

	private GenericScrollViewNew<HonamiStorySettleItem, IHonamiStorySettleItemParams>? ScrollView;

	public HonamiStorySettleSuccessView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnConfirmClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollViewNew<HonamiStorySettleItem, IHonamiStorySettleItemParams>(GetScrollViewWithScrollbar(0), InitItem);
	}

	protected override void OnBeforeShow()
	{
		if (OpenParam is IHonamiStorySettleSuccessViewParams honamiStorySettleSuccessViewParams)
		{
			ScrollView?.RefreshByData(honamiStorySettleSuccessViewParams.DisplayItems, null, playGridAnim: true);
			GetText(1).SetText(honamiStorySettleSuccessViewParams.TotalReward.ToString(), true);
			GetItem(2).SetUIActive(honamiStorySettleSuccessViewParams.IsNewRecord);
			SetDialogAndSound();
		}
	}

	private HonamiStorySettleItem InitItem()
	{
		return new HonamiStorySettleItem();
	}

	private void OnConfirmClick()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryController.Instance.LeaveHonamiDungeon();
	}

	private void SetDialogAndSound()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable randomDialogData = HonamiStoryModel.Instance.GetRandomDialogData(2);
		AudioSystem instance = AudioSystem.Instance;
		HonamiStoryOutDialog value = randomDialogData.Value;
		instance.PostEvent(value.AudioEvent);
	}
}
