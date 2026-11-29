using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotArtWord2dTextPanel : UiPanelBase
{
	private enum EComponents
	{
		Text
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void SetTextKey(string textKey)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textKey);
	}

	public void ApplyLanguageScale(float scale)
	{
		if (!(Math.Abs(scale - 1f) < 0.0001f))
		{
			UUIText text = GetText(0);
			if (text != null)
			{
				float num = text.GetSize() * scale;
				text.SetFontSize(num);
				((UUIItem)text).SetWidth(num);
			}
		}
	}

	public void SetTextAlpha(float alpha)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetAlpha(alpha);
		}
	}

	public void ApplySpaceMark()
	{
		FloatingSubtitleLanguageUtil.Instance.ApplySpaceMark(GetText(0));
	}

	public AActor? GetTextActor()
	{
		UUIText? text = GetText(0);
		if (text == null)
		{
			return null;
		}
		return ((UActorComponent)text).GetOwner();
	}
}
