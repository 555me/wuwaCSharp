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
	}

	protected override void OnStart()
	{
		TimeText = GetText(0);
		SetUiActive(visibility: false);
	}

	public void SetCountdownText(double time)
	{
		int value = (int)Math.Floor(time / (double)TimeUtil.Instance.InverseMillisecond);
		string value2 = (time % (double)TimeUtil.Instance.InverseMillisecond).ToString(CultureInfo.InvariantCulture).Substring(0, 2);
		TimeText.SetText($"{value}:{value2}", true);
	}
}
