using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchUnlockSuccessPanel : UiPanelBase
{
	private class EComponents
	{
		public const int BtnClose = 0;

		public const int TextDes = 1;
	}

	public UiBehaviorLevelSequence? UiLevelSequence { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnCloseBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		UiLevelSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiLevelSequence);
	}

	public void RefreshPanel(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId);
		SetUiActive(visibility: true);
		UiLevelSequence?.PlaySequence("Start");
	}

	private void OnCloseBtnClick()
	{
		UiLevelSequence?.PlaySequence("Close");
	}
}
