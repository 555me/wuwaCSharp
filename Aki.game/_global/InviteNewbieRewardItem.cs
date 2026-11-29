using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class InviteNewbieRewardItem : UiPanelBase
{
	private class EComponent
	{
		public const int ConfirmButton = 0;

		public const int ScoreText = 1;

		public const int RedDotItem = 2;
	}

	private InviteNewbieProtocolContext? CurrentData;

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
		span2[num] = (0, new Action(OnClickRewardButton));
		BtnBindInfo = list2;
	}

	public void SetActivityData(InviteNewbieProtocolContext data)
	{
		CurrentData = data;
	}

	private void OnClickRewardButton()
	{
		ActivityInviteNewbieController.Instance.HandleOnRewardClick(CurrentData);
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void RefreshByDataExternal(string textId, string score)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), textId, new _003C_003Ez__ReadOnlySingleElementList<object>(score));
	}
}
