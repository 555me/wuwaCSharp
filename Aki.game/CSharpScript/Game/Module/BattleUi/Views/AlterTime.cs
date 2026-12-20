using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class AlterTime : UiPanelBase
{
	private enum EComponents
	{
		UITimeText
	}

	private UUIText? TimeText;

	private bool IsVisible;

	private double? CountdownTime;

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

	protected override void OnBeforeDestroy()
	{
		TimeText = null;
		IsVisible = false;
		CountdownTime = null;
	}

	protected override void OnStart()
	{
		TimeText = GetText(0);
		SetUiActive(IsVisible);
		RefreshCountdownText();
	}

	public void SetVisible(bool visible)
	{
		IsVisible = visible;
		SetUiActive(visible);
	}

	public void SetCountdownText(double time)
	{
		CountdownTime = time;
		RefreshCountdownText();
	}

	private void RefreshCountdownText()
	{
		if (TimeText != null && CountdownTime.HasValue)
		{
			int value = (int)Math.Floor(CountdownTime.Value / (double)TimeUtil.Instance.InverseMillisecond);
			string text = (CountdownTime.Value % (double)TimeUtil.Instance.InverseMillisecond).ToString(CultureInfo.InvariantCulture);
			text = text.Substring(0, Math.Min(2, text.Length));
			TimeText.SetText($"{value}:{text}", true);
		}
	}
}
