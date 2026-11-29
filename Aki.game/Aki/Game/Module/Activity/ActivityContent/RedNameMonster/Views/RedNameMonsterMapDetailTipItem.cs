using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

internal sealed class RedNameMonsterMapDetailTipItem : UiPanelBase
{
	private enum EChildComponent
	{
		TxtL,
		TxtR
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void SetLeftTextKey(string textKey)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textKey);
	}

	public void SetLefttText(string text)
	{
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetRightTextKey(string textKey)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textKey);
	}

	public void SetRightText(string text)
	{
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}
}
