using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRewardButton : UiPanelBase
{
	protected class ERewardBtnComponent
	{
		public const int RootBtn = 0;

		public const int TxtNum = 1;

		public const int RedDot = 2;
	}

	public Action? ClickCallback;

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
		span2[num] = (0, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	public void SetProgressNumText(int curNum, int totalNum)
	{
		GetText(1).SetText($"{curNum}/{totalNum}", true);
	}

	public void SetRedDotShow(bool isShow)
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(isShow);
		}
	}

	private void OnClickBtn()
	{
		ClickCallback?.Invoke();
	}
}
