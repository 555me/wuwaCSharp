using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryMainButtonGoItem : UiPanelBase
{
	private Action? OnBtnEnterCallback;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnEnter));
		BtnBindInfo = list2;
	}

	public void RefreshButtonState()
	{
		bool flag = FunctionModel.Instance.IsOpen(10112);
		GetItem(3).SetUIActive(!flag);
		GetItem(4).SetUIActive(flag);
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		if (activityData == null)
		{
			GetItem(2).SetUIActive(false);
			return;
		}
		bool uIActive = activityData.IsLevelSelectHasViewRedDot();
		GetItem(2).SetUIActive(uIActive);
	}

	public void SetOnBtnEnterCallback(Action callback)
	{
		OnBtnEnterCallback = callback;
	}

	private void OnBtnEnter()
	{
		OnBtnEnterCallback?.Invoke();
	}
}
