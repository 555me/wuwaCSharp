using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AchievementProgressConfirmItem : UiPanelBase
{
	private enum EComponents
	{
		ConfirmBtn,
		RedDot
	}

	private Action? OnClickCallback;

	public AchievementProgressConfirmItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	public void SetClickCallback(Action call)
	{
		OnClickCallback = call;
	}

	private void OnClickButton()
	{
		OnClickCallback?.Invoke();
	}

	public void RefreshRedPoint(bool value)
	{
		GetItem(1).SetUIActive(value);
	}
}
