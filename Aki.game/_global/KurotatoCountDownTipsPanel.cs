using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class KurotatoCountDownTipsPanel : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int PanelRed = 0;

		public const int TextureLight1 = 1;

		public const int TextureLight2 = 2;

		public const int TextNum = 3;
	}

	private const float LOW_TIME_RATIO = 0.1f;

	private float TotalTime;

	private float RemainTime;

	private bool NeedTick;

	private bool TickEnabled;

	private bool IsLowTime;

	private LevelSequencePlayer SeqPlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
		SeqPlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				Hide();
			}
		});
	}

	protected override void OnBeforeShow()
	{
		TickEnabled = true;
	}

	protected override void OnBeforeHide()
	{
		TickEnabled = false;
	}

	public void ShowTips()
	{
		Show();
		SeqPlayer.PlayOrReplaySequenceByName("Start");
	}

	public void HideTips()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null && rootItem.IsUIActiveSelf())
		{
			SeqPlayer.PlayOrReplaySequenceByName("Close");
		}
	}

	public void InitCountDown(float remainTime)
	{
		TotalTime = remainTime;
		RemainTime = remainTime;
		NeedTick = true;
		IsLowTime = false;
		GetText(3).SetText(Math.Ceiling(RemainTime).ToString(), true);
	}

	public void OnTick(float delta)
	{
		if (TickEnabled && NeedTick && !TickSystem.Instance.IsPaused)
		{
			float num = (RemainTime = Math.Max(RemainTime - delta * (float)TimeUtil.Instance.Millisecond, 0f));
			GetText(3).SetText(Math.Ceiling(RemainTime).ToString(), true);
			if (!IsLowTime && num <= TotalTime * 0.1f)
			{
				IsLowTime = true;
				SeqPlayer.PlayOrReplaySequenceByName("Switch");
			}
			if (num <= 0f)
			{
				NeedTick = false;
				EventSystem.Instance.Emit(EEventName.KurotatoOnWaveCountDownFinish);
			}
		}
	}
}
