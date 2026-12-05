using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class CountDownFloatTips(UiViewInfo viewInfo) : GenericPromptFloatTipsBase(viewInfo)
{
	private class ECountDownFloatTips
	{
		public const int RedBar = 2;

		public const int BlueBar = 3;
	}

	private const int ONE_HUNDRED = 100;

	private double CdRemainTime;

	private string Millisecond = "";

	private string MinuteText = "";

	private string SecondText = "";

	private Nullable WhiteColor;

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUINiagara)));
		ComponentRegisterInfos.Add((3, typeof(UUINiagara)));
		WhiteColor = FColor.FromHex("FFFFFFFF");
	}

	protected override void OnStart()
	{
		base.OnStart();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add<double, double>(EEventName.OnGamePlayCdChanged, UpdateCountDown);
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove(EEventName.OnGamePlayCdChanged, (Delegate)new Action<double, double>(UpdateCountDown));
	}

	protected override void OnTick(float delta)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (MinuteText == "" || SecondText == "" || Millisecond == "")
		{
			return;
		}
		if (CdRemainTime <= 10.0)
		{
			if (LevelSequencePlayer.GetCurrentSequence() != "Loop")
			{
				LevelSequencePlayer.PlayLevelSequenceByName("Loop");
			}
		}
		else
		{
			if (LevelSequencePlayer.GetCurrentSequence() == "Loop")
			{
				LevelSequencePlayer.StopCurrentSequence();
			}
			((UUIItem)MainText).SetColor(WhiteColor.Value);
			((UUIItem)ExtraText).SetColor(WhiteColor.Value);
			((UUIItem)MainText).SetUIItemScale(Vector.OneVector);
			((UUIItem)ExtraText).SetUIItemScale(Vector.OneVector);
		}
		if (CdRemainTime == 0.0)
		{
			Millisecond = "00";
		}
		SetExtraText(new _003C_003Ez__ReadOnlyArray<object>(new object[3] { MinuteText, SecondText, Millisecond }));
	}

	private void UpdateCountDown(double cdRemainTime, double d)
	{
		CdRemainTime = cdRemainTime;
		if (cdRemainTime <= 0.0)
		{
			((UUIItem)GetUiNiagara(2)).SetUIActive(false);
			((UUIItem)GetUiNiagara(3)).SetUIActive(false);
			GeneralLogicTreeModel.Instance.CountDownViewClosing = true;
			CloseMe((bool success) =>
			{
				if (success)
				{
					GeneralLogicTreeModel.Instance.CountDownViewClosing = false;
				}
			});
			return;
		}
		((UUIItem)GetUiNiagara(2)).SetUIActive(cdRemainTime <= 10.0);
		((UUIItem)GetUiNiagara(3)).SetUIActive(cdRemainTime > 10.0);
		double num = Math.Floor(cdRemainTime % TimeUtil.Instance.Hour / TimeUtil.Instance.Minute);
		MinuteText = $"{((num < 10.0) ? "0" : "")}{num}";
		double num2 = Math.Floor(cdRemainTime % TimeUtil.Instance.Minute);
		SecondText = $"{((num2 < 10.0) ? "0" : "")}{num2}";
		double num3 = Math.Floor((cdRemainTime - Math.Floor(cdRemainTime)) * 100.0);
		Millisecond = $"{((num3 < 10.0) ? "0" : "")}{num3}";
	}
}
