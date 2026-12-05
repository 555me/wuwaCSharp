using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.NetworkDetection;

public class NetworkDetectionTips : UiPanelBase
{
	private enum EComponents
	{
		TxtTips,
		TexIcon
	}

	private TimerHandle? TipTimerHandle;

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
	}

	protected override void OnAfterShow()
	{
		SequencePlayer?.PlaySequence("Loop");
	}

	public void SetTextureIconActive(bool active)
	{
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(active);
		}
	}

	public void SetTipsText(string text)
	{
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetTipsLocalText(string textKey)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textKey);
	}

	protected override void OnAfterHide()
	{
		RemoveTipTimer();
	}

	public void ShowTip(string textKey)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		SetTipsLocalText(textKey);
		Show();
		RemoveTipTimer();
		TipTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			Hide();
		}), (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
	}

	private void RemoveTipTimer()
	{
		if (TipTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(TipTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(TipTimerHandle);
		}
	}
}
