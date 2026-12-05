using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class UnOpenedAreaCountDownFloatTips(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EChildComponent
	{
		public const int CountDownText = 0;

		public const int TipText = 1;
	}

	private UUIText? CountDownText;

	private LevelSequencePlayer? LevelSequencePlayer;

	private int LastDisplayNum = -1;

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
		CountDownText = GetText(0);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		UnOpenedAreaCountDownFloatTipsParam unOpenedAreaCountDownFloatTipsParam = OpenParam as UnOpenedAreaCountDownFloatTipsParam;
		if (!string.IsNullOrEmpty(unOpenedAreaCountDownFloatTipsParam?.TidCountDownTip))
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(unOpenedAreaCountDownFloatTipsParam.TidCountDownTip);
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(configTextByKey, true);
			}
		}
		if (unOpenedAreaCountDownFloatTipsParam != null)
		{
			SetRemainTime(unOpenedAreaCountDownFloatTipsParam.RemainSec);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<float>(EEventName.OnUnOpenedAreaCountDownUpdate, OnCountDownUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<float>(EEventName.OnUnOpenedAreaCountDownUpdate, OnCountDownUpdate);
	}

	protected override void OnTick(float delta)
	{
		if (LevelSequencePlayer.GetCurrentSequence() != "Loop")
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Loop");
		}
	}

	private void OnCountDownUpdate(float remainTimeSec)
	{
		if (remainTimeSec <= 0f)
		{
			UpdateCountDown(0);
			CloseMe();
			return;
		}
		int num = (int)Math.Ceiling(remainTimeSec);
		if (num != LastDisplayNum)
		{
			UpdateCountDown(num);
		}
	}

	private void SetRemainTime(float remainTimeSec)
	{
		if (remainTimeSec <= 0f)
		{
			UpdateCountDown(0);
			return;
		}
		int num = (int)Math.Ceiling(remainTimeSec);
		if (num != LastDisplayNum)
		{
			UpdateCountDown(num);
		}
	}

	private void UpdateCountDown(int second)
	{
		LastDisplayNum = second;
		CountDownText.SetText(second.ToString(), true);
	}
}
