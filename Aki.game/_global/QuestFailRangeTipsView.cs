using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestFailRangeTipsView : UiTickViewBase
{
	private static class EChildComponent
	{
		public const int CountDownText = 0;
	}

	private UUIText? CountDownText;

	private LevelSequencePlayer? LevelSequencePlayer;

	private double RemainTime;

	public QuestFailRangeTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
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
		CountDownText = GetText(0);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		double num = (double)OpenParam;
		RemainTime = num - TimeUtil.Instance.GetServerStopTimeStamp();
		UpdateCountDown();
	}

	protected override void OnTick(float delta)
	{
		if (Time.Instance.FlowTimeDilation != 0f)
		{
			RemainTime = Math.Max(RemainTime - (double)(delta * Time.Instance.TimeDilation), 0.0);
			UpdateCountDown();
			if (LevelSequencePlayer.GetCurrentSequence() != "Loop")
			{
				LevelSequencePlayer.PlayLevelSequenceByName("Loop");
			}
		}
	}

	private void UpdateCountDown()
	{
		int num = (int)Math.Floor(RemainTime / 1000.0);
		CountDownText.SetText(num.ToString(), true);
	}
}
