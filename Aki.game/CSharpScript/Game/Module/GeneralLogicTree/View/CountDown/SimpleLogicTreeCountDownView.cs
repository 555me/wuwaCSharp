using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GeneralLogicTree.View.CountDown;

public class SimpleLogicTreeCountDownView : UiViewBase
{
	public static class ESimpleLogicTreeCountDownView
	{
		public const int TxtCountDown = 0;

		public const int TxtTitle = 1;
	}

	public SimpleLogicTreeCountDownView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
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

	protected override void OnStart()
	{
		if (OpenParam is SimpleLogicTreeCountDownViewParam simpleLogicTreeCountDownViewParam)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(simpleLogicTreeCountDownViewParam.Title, true);
			}
		}
		EventSystem.Instance.Add<double, double>(EEventName.OnGamePlayCdChanged, OnCountDownChanged);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnGamePlayCdChanged, (Delegate)new Action<double, double>(OnCountDownChanged));
	}

	private void HandleCountDownEnd()
	{
		GeneralLogicTreeModel.Instance.CountDownViewClosing = true;
		UiManager.Instance.CloseView(ViewInfo.Name, (bool success) =>
		{
			if (success)
			{
				GeneralLogicTreeModel.Instance.CountDownViewClosing = false;
			}
		});
	}

	private void OnCountDownChanged(double remainTime, double timerEndTime)
	{
		UUIText text = GetText(0);
		if (remainTime <= 0.0)
		{
			HandleCountDownEnd();
			return;
		}
		string remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat5(remainTime);
		if (text != null)
		{
			text.SetText(remainTimeDataFormat, true);
		}
	}
}
