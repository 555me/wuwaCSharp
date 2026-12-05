using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestViewButton : UiPanelBase
{
	private class EChildComponent
	{
		public const int Button = 0;

		public const int ButtonText = 1;
	}

	private Action? ButtonClickFunction;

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
		span2[num] = (0, new Action(OnButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ButtonClickFunction = OpenParam as Action;
	}

	public void SetButtonText(string textTableId, bool bCommonTextTable)
	{
		if (bCommonTextTable)
		{
			LguiUtil.Instance.SetLocalText(GetText(1), textTableId);
			return;
		}
		string text = ConfigMultiTextLang.GetLocalTextNew(textTableId, (string)null) ?? textTableId;
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void OnButtonClick()
	{
		ButtonClickFunction?.Invoke();
	}
}
