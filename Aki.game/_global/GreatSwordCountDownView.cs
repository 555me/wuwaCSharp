using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GreatSwordCountDownView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private double RemainTime;

	private double TimerEndTime;

	private double LastRemainTime;

	private readonly int ColorChangeTime = 10;

	private UUIArtText? CountDownText;

	private UUIArtText? AdditionText;

	private ULGUIArtTextData? YellowArtTextData;

	private ULGUIArtTextData? RedArtTextData;

	private UUITexture? TexTimeBg;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIArtText))
		};
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add(EEventName.OnGamePlayCdChanged, (Delegate)new Action<double, double>(OnCountDownChanged));
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove(EEventName.OnGamePlayCdChanged, (Delegate)new Action<double, double>(OnCountDownChanged));
	}

	protected override void OnStart()
	{
		CountDownText = GetArtText(0);
		AdditionText = GetArtText(3);
		YellowArtTextData = CountDownText.GetArtTextData();
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("TextData_NumB1");
		ResourceSystem.Instance.LoadAsync<ULGUIArtTextData>(resourcePath, (Action<ULGUIArtTextData, string>)((ULGUIArtTextData? artTextData, string path) =>
		{
			if (artTextData != null && ((UnrealObject)artTextData).IsValid())
			{
				RedArtTextData = artTextData;
			}
		}), (EResourceLoadPriority)100, MemoryTag);
		TexTimeBg = GetTexture(2);
	}

	private void OnCountDownChanged(double remainTime, double timerEndTime)
	{
		LastRemainTime = RemainTime;
		RemainTime = remainTime;
		if (RemainTime <= 0.0)
		{
			HandleCountDownEnd();
			return;
		}
		UpdateTimeDisplay();
		TryPlayColorChangeSequence();
		HandleTimerEndTime(timerEndTime);
	}

	private void HandleCountDownEnd()
	{
		GeneralLogicTreeModel.Instance.CountDownViewClosing = true;
		CloseMe((bool success) =>
		{
			if (success)
			{
				GeneralLogicTreeModel.Instance.CountDownViewClosing = false;
			}
		});
	}

	private void TryPlayColorChangeSequence()
	{
		bool flag = RemainTime >= (double)ColorChangeTime;
		bool flag2 = LastRemainTime >= (double)ColorChangeTime;
		if (flag2 && !flag)
		{
			UiViewSequence?.PlaySequence("ColorChange");
			UUIArtText? countDownText = CountDownText;
			if (countDownText != null)
			{
				countDownText.SetArtTextData(RedArtTextData);
			}
		}
		else if (!flag2 & flag)
		{
			UiViewSequence?.PlaySequence("ColorChange1");
			UUIArtText? countDownText2 = CountDownText;
			if (countDownText2 != null)
			{
				countDownText2.SetArtTextData(YellowArtTextData);
			}
		}
	}

	private void HandleTimerEndTime(double timerEndTime)
	{
		if (TimerEndTime == 0.0)
		{
			TimerEndTime = timerEndTime;
			return;
		}
		int num = (int)Math.Round((timerEndTime - TimerEndTime) / 1000.0);
		TimerEndTime = timerEndTime;
		if (num != 0)
		{
			ShowAdditionTime(num);
		}
	}

	private void ShowAdditionTime(int diff)
	{
		string value = ((diff > 0) ? "+" : "-");
		UUIArtText? additionText = AdditionText;
		if (additionText != null)
		{
			additionText.SetText($"{value}{Math.Abs(diff)}s");
		}
		bool flag = diff < 0;
		UUIArtText? additionText2 = AdditionText;
		if (additionText2 != null)
		{
			additionText2.SetArtTextData(flag ? RedArtTextData : YellowArtTextData);
		}
		SetBgTextureByTimeChange(flag);
		UiBehaviorLevelSequence? uiViewSequence = UiViewSequence;
		if (uiViewSequence != null && uiViewSequence.HasSequenceNameInPlaying("TimeIn"))
		{
			UiViewSequence?.StopSequenceByKey("TimeIn", needEvent: false, toLastFrame: true);
		}
		UiViewSequence?.PlaySequence("TimeIn");
	}

	private void UpdateTimeDisplay()
	{
		string remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat5(RemainTime);
		UUIArtText? countDownText = CountDownText;
		if (countDownText != null)
		{
			countDownText.SetText(remainTimeDataFormat);
		}
	}

	private void SetBgTextureByTimeChange(bool isReduce)
	{
		if (TexTimeBg == null)
		{
			return;
		}
		((UUIItem)TexTimeBg).SetUIActive(false);
		string resourceId = (isReduce ? "T_BlackBladeCountDownBgRed" : "T_BlackBladeCountDownBgGreen");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, TexTimeBg, null, (bool _) =>
		{
			UUITexture? texTimeBg = TexTimeBg;
			if (texTimeBg != null)
			{
				((UUIItem)texTimeBg).SetUIActive(true);
			}
		});
	}
}
