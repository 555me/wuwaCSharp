using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourTimerView : UiTickViewBase
{
	private class EComponent
	{
		public const int TextTime = 0;
	}

	private const int ONE_HUNDRED = 100;

	private long StartFlowTime;

	public MotorParkourTimerView(UiViewInfo info)
		: base(info)
	{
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

	protected override void OnStart()
	{
		StartFlowTime = (long)OpenParam;
	}

	protected override void OnTick(float delta)
	{
		if (StartFlowTime == 0L)
		{
			return;
		}
		double num = (TimeUtil.Instance.GetServerStopTimeStamp() - (double)StartFlowTime) * TimeUtil.Instance.Millisecond;
		if (Time.Instance.FlowTimeDilation != 0f)
		{
			int num2 = (int)Math.Floor(num % TimeUtil.Instance.Hour / TimeUtil.Instance.Minute);
			string value = $"{((num2 < 10) ? "0" : "")}{num2}";
			int num3 = (int)Math.Floor(num % TimeUtil.Instance.Minute);
			string value2 = $"{((num3 < 10) ? "0" : "")}{num3}";
			int num4 = (int)Math.Floor((num - Math.Floor(num)) * 100.0);
			string value3 = $"{((num4 < 10) ? "0" : "")}{num4}";
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText($"{value}:{value2}:{value3}", true);
			}
		}
	}
}
