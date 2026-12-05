using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Plot;

public class PinballPlotOptionItem : GridProxyAbstract<IPinballPlotOptionItemData>
{
	private enum EComponent
	{
		OptionButton,
		OptionTitleText,
		OptionDescText
	}

	private IPinballPlotOptionItemData? Data;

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
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnOptionButtonClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(IPinballPlotOptionItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		string text = PinballConfig.Instance.CovertOptionIndexToText(data.OptionIndex);
		GetText(1).SetText(text, true);
		TableTextArgNew optionText = data.OptionText;
		string textStringId = optionText.TextKey ?? "";
		IReadOnlyList<object> args = optionText.Params ?? Array.Empty<object>();
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId, args);
	}

	private void OnOptionButtonClick()
	{
		if (Data != null)
		{
			Data.OptionDelegate(Data.OptionIndex);
		}
	}
}
