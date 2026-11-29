using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingLevelUpView : UiViewBase
{
	private class EComponents
	{
		public const int Button = 0;

		public const int TxtLast = 1;

		public const int TxtCurrent = 2;

		public const int MaxItem = 3;
	}

	public FishingLevelUpView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		FishingLevelUpData fishingLevelUpData = OpenParam as FishingLevelUpData;
		bool isMax = fishingLevelUpData.IsCurrentLevelMax();
		RefreshView(fishingLevelUpData.LastLevel, fishingLevelUpData.CurrentLevel, isMax);
	}

	private void RefreshView(int lastLevel, int currentLevel, bool isMax)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Fishing_LevelUpTip", new _003C_003Ez__ReadOnlySingleElementList<object>(lastLevel));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "Fishing_LevelUpTip", new _003C_003Ez__ReadOnlySingleElementList<object>(currentLevel));
		GetItem(3).SetUIActive(isMax);
	}

	private void OnClickButton()
	{
		CloseMe();
	}
}
