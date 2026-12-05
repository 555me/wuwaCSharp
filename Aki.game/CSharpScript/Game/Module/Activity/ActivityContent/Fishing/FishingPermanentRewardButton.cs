using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingPermanentRewardButton : UiPanelBase
{
	private class EComponents
	{
		public const int Button = 0;

		public const int TxtProgress = 1;

		public const int RedDot = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	public void Refresh()
	{
		RefreshRedDot();
		RefreshProgress();
	}

	private void RefreshRedDot()
	{
		bool handBookRewardRedDotState = FishingModel.Instance.GetHandBookRewardRedDotState();
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(handBookRewardRedDotState);
		}
	}

	private void RefreshProgress()
	{
		int handBookRewardHaveTakenCount = FishingModel.Instance.GetHandBookRewardHaveTakenCount();
		int count = FishingModel.Instance.FishingItemHandBookRewardMap.Count;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(handBookRewardHaveTakenCount + "/" + count, true);
		}
	}

	private void OnClickedButton()
	{
		UiManager.Instance.OpenView(EUiViewName.FishingHandBookRewardView);
	}
}
