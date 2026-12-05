using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotSceneView;

public class PlotSceneArtWordTextPanel : UiPanelBase
{
	private enum EComponents
	{
		Text,
		PnlPivot
	}

	private float? BasePivotOffsetY;

	private float? BaseTextOffsetY;

	private readonly FloatingSubtitleSpaceMarkWatcher SpaceMarkWatcher = new FloatingSubtitleSpaceMarkWatcher();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void ApplyConfig(FloatingSubtitle3D config, string lineText, float fontSize)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		if (text != null)
		{
			text.SetText(lineText, true);
		}
		if (!string.IsNullOrEmpty(config.Color) && text != null)
		{
			((UUIItem)text).SetColor(FColor.FromHex(config.Color));
		}
		if (fontSize > 0f)
		{
			if (text != null)
			{
				text.SetFontSize(fontSize);
			}
			FloatingSubtitleLanguageUtil.Instance.EnableTextAdaptSize(text);
		}
		ApplyLayoutScale(text, FloatingSubtitleLanguageUtil.Instance.GetLayoutScale(fontSize));
		SpaceMarkWatcher.Start(text);
	}

	protected override void OnBeforeDestroy()
	{
		SpaceMarkWatcher.Stop();
	}

	private void ApplyLayoutScale(UUIText? text, float scale)
	{
		if (text != null)
		{
			float valueOrDefault = BaseTextOffsetY.GetValueOrDefault();
			if (!BaseTextOffsetY.HasValue)
			{
				valueOrDefault = ((UUIItem)text).GetAnchorOffsetY();
				BaseTextOffsetY = valueOrDefault;
			}
			((UUIItem)text).SetAnchorOffsetY(BaseTextOffsetY.Value * scale);
		}
		UUIItem item = GetItem(1);
		if (item != null)
		{
			float valueOrDefault = BasePivotOffsetY.GetValueOrDefault();
			if (!BasePivotOffsetY.HasValue)
			{
				valueOrDefault = item.GetAnchorOffsetY();
				BasePivotOffsetY = valueOrDefault;
			}
			item.SetAnchorOffsetY(BasePivotOffsetY.Value * scale);
		}
	}
}
