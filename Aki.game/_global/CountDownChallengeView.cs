using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CountDownChallengeView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EViewComponent
	{
		public const int BgTexture = 0;

		public const int TipsText = 1;

		public const int CountDownText = 2;

		public const int ChangeText = 3;
	}

	private const int ONE_HUNDRED = 100;

	private const string SWITCH_ANIM = "Switch";

	private const string ADD_ANIM = "Add";

	private double LastRemainTime;

	private double RemainTime;

	private double TimerEndTime;

	private string TitleKey = "";

	private UUIArtText? CountDownText;

	private UUIArtText? ChangeText;

	private ULGUIArtTextData? YellowArtTextData;

	private ULGUIArtTextData? RedArtTextData;

	protected LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIArtText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ChallengeCountDownViewParams challengeCountDownViewParams = OpenParam as ChallengeCountDownViewParams;
		TimerEndTime = challengeCountDownViewParams.TimerEndTime;
		TitleKey = challengeCountDownViewParams.UiTitleKey;
		CountDownText = GetArtText(2);
		ChangeText = GetArtText(3);
		SequencePlayer = new LevelSequencePlayer(RootItem);
		YellowArtTextData = CountDownText.GetArtTextData();
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("TextData_NumB1");
		ResourceSystem.Instance.LoadAsync<ULGUIArtTextData>(resourcePath, (Action<ULGUIArtTextData, string>)((ULGUIArtTextData? artTextData, string loadPath) =>
		{
			if (artTextData == null || !((UnrealObject)artTextData).IsValid())
			{
				Log.Instance.Error((ELogModule)209, (ELogAuthor)19, "CountDownChallengeView找不到artTextData：TextData_NumB1", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				RedArtTextData = artTextData;
			}
		}), 100, MemoryTag);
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

	private void UpdateCountDown(double remainTime, double timerEndTime)
	{
		LastRemainTime = RemainTime;
		RemainTime = remainTime;
		if (RemainTime <= 0.0)
		{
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
		bool flag = RemainTime >= 10.0;
		if (LastRemainTime >= 10.0 && !flag)
		{
			if (SequencePlayer.GetCurrentSequence() == "Switch")
			{
				SequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			}
			SequencePlayer.PlayLevelSequenceByName("Switch");
		}
		int num = (int)Math.Floor(RemainTime % TimeUtil.Instance.Hour / TimeUtil.Instance.Minute);
		string value = $"{((num < 10) ? "0" : "")}{num}";
		int num2 = (int)Math.Floor(RemainTime % TimeUtil.Instance.Minute);
		string value2 = $"{((num2 < 10) ? "0" : "")}{num2}";
		int num3 = (int)Math.Floor((RemainTime - Math.Floor(RemainTime)) * 100.0);
		string value3 = $"{((num3 < 10) ? "0" : "")}{num3}";
		UUIArtText? countDownText = CountDownText;
		if (countDownText != null)
		{
			countDownText.SetText($"{value}:{value2}:{value3}");
		}
		UUIArtText? countDownText2 = CountDownText;
		if (countDownText2 != null)
		{
			countDownText2.SetArtTextData(flag ? YellowArtTextData : RedArtTextData);
		}
		if (timerEndTime != 0.0)
		{
			UUIArtText? changeText = ChangeText;
			if (changeText != null)
			{
				changeText.SetArtTextData(flag ? YellowArtTextData : RedArtTextData);
			}
			int num4 = (int)Math.Round((timerEndTime - TimerEndTime) / 1000.0);
			TimerEndTime = timerEndTime;
			if (num4 != 0)
			{
				UUIArtText? changeText2 = ChangeText;
				if (changeText2 != null)
				{
					changeText2.SetText((num4 > 0) ? $"+{num4}s" : $"{num4}s");
				}
				if (SequencePlayer.GetCurrentSequence() == "Add")
				{
					SequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
				}
				SequencePlayer.PlayLevelSequenceByName("Add");
			}
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(TitleKey, true);
		}
	}
}
