using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;

public class PhantomArenaBattleFloatTips(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EDefine
	{
		public const int MainTextItem = 0;

		public const int ExtraTextItem = 1;
	}

	private float CurrentTime;

	private string Millisecond = "";

	private string MinuteText = "";

	private string SecondText = "";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnTick(float delta)
	{
		if (!TickSystem.Instance.IsPaused)
		{
			CurrentTime += delta * Time.Instance.TimeDilation / 1000f;
			UpdateCountDown();
			SetExtraText(MinuteText, SecondText, Millisecond);
		}
	}

	private void UpdateCountDown()
	{
		float currentTime = CurrentTime;
		int num = (int)Math.Floor((double)currentTime % TimeUtil.Instance.Hour / TimeUtil.Instance.Minute);
		MinuteText = ((num < 10) ? "0" : "") + num;
		int num2 = (int)Math.Floor((double)currentTime % TimeUtil.Instance.Minute);
		SecondText = ((num2 < 10) ? "0" : "") + num2;
		int num3 = (int)Math.Floor(((double)currentTime - Math.Floor(currentTime)) * 100.0);
		Millisecond = ((num3 < 10) ? "0" : "") + num3;
	}

	protected void SetExtraText(string minute, string second, string millionSecond)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(minute + ":" + second + ":" + millionSecond, true);
		}
	}
}
