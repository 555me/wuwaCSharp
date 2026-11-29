using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Plot;

public class PinballPlotSelectionItem : UiPanelBase
{
	private enum EComponent
	{
		OptionButton,
		OptionTitleText
	}

	private IPinballPlotSelectionItemData? Data;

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
		span2[num] = (0, new Action(OnOptionButtonClick));
		BtnBindInfo = list2;
	}

	public void Refresh(IPinballPlotSelectionItemData data)
	{
		Data = data;
		string text = PinballConfig.Instance.CovertOptionIndexToText(data.OptionIndex);
		GetText(1).SetText(text, true);
	}

	private void OnOptionButtonClick()
	{
		if (Data != null)
		{
			Data.OptionDelegate(Data.OptionIndex);
		}
	}
}
