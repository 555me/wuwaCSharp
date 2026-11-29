using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryLoadingView : LoadingViewBase
{
	private enum EHonamiStoryLoadingComponents
	{
		BgTexture,
		ProgressText,
		TitleText,
		DescText,
		FxBusFirst,
		FxBusNormal,
		FxBusSuccess,
		FxBusFail
	}

	private Nullable LoadingConfig;

	public HonamiStoryLoadingView(UiViewInfo uiViewInfo)
		: base(uiViewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		IHonamiStoryLoadingData curLoadingData = HonamiStoryModel.Instance.GetCurLoadingData();
		if (curLoadingData == null)
		{
			return;
		}
		IHonamiStoryLoadingData honamiStoryLoadingData = curLoadingData;
		if (honamiStoryLoadingData.LoadingId.HasValue && honamiStoryLoadingData.LoadingId > 0)
		{
			LoadingConfig = HonamiStoryConfig.Instance.GetLoadingPerformConfigById(honamiStoryLoadingData.LoadingId.Value);
		}
		else if (honamiStoryLoadingData.Timing.HasValue && honamiStoryLoadingData.Timing > 0)
		{
			if (honamiStoryLoadingData.BtId.HasValue && honamiStoryLoadingData.BtId > 0)
			{
				LoadingConfig = HonamiStoryConfig.Instance.GetLoadingPerformConfigByBtAndTime(honamiStoryLoadingData.BtId.Value, honamiStoryLoadingData.Timing.Value);
			}
			else
			{
				IReadOnlyList<HonamiStoryLoadingPerform> loadingPerformConfigListByTiming = HonamiStoryConfig.Instance.GetLoadingPerformConfigListByTiming(honamiStoryLoadingData.Timing.Value);
				int count = loadingPerformConfigListByTiming.Count;
				int index = new Random().Next(0, count);
				LoadingConfig = loadingPerformConfigListByTiming[index];
			}
		}
		UiViewSequence?.AddSequenceStartEvent("Start", OnStartSequenceEvent);
		UiViewSequence?.AddSequenceStartEvent("Close", OnCloseSequenceEvent);
		UpdateHonamiStoryLoading();
	}

	protected override void UpdateProgressRate(float rate)
	{
	}

	protected override void UpdateProgressValue(float value)
	{
		SetTextProgressValue(1, value);
	}

	private void UpdateHonamiStoryLoading()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (LoadingConfig.HasValue)
		{
			Nullable loadingConfig = LoadingConfig;
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			HonamiStoryLoadingPerform value = loadingConfig.Value;
			instance.SetLocalTextNew(text, value.Title);
			value = loadingConfig.Value;
			bool flag = !StringUtils.IsBlank(value.Tips);
			if (flag)
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(3);
				value = loadingConfig.Value;
				instance2.SetLocalTextNew(text2, value.Tips);
			}
			((UUIItem)GetText(3)).SetUIActive(flag);
			GetItem(4).SetUIActive(false);
			GetItem(5).SetUIActive(false);
			GetItem(6).SetUIActive(false);
			GetItem(7).SetUIActive(false);
			value = loadingConfig.Value;
			switch ((EHonamiStoryLoadingPerformType)value.PerformType)
			{
			case EHonamiStoryLoadingPerformType.MainEnter:
				GetItem(4).SetUIActive(true);
				break;
			case EHonamiStoryLoadingPerformType.GamePlayEnter:
				GetItem(5).SetUIActive(true);
				break;
			case EHonamiStoryLoadingPerformType.FailLeave:
				GetItem(7).SetUIActive(true);
				break;
			case EHonamiStoryLoadingPerformType.SuccessLeave:
				GetItem(6).SetUIActive(true);
				break;
			}
			HonamiStoryModel.Instance.ClearCurLoadingData();
		}
	}

	protected override void OnLevelSequencePlayerBandStateChange(bool state)
	{
		PlaySequence("Start");
	}

	private void OnStartSequenceEvent(string _)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (LoadingConfig.HasValue)
		{
			HonamiStoryLoadingPerform value = LoadingConfig.Value;
			if (!(value.StartAudioEvent == ""))
			{
				AudioSystem instance = AudioSystem.Instance;
				value = LoadingConfig.Value;
				instance.PostEvent(value.StartAudioEvent);
			}
		}
	}

	private void OnCloseSequenceEvent(string _)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (LoadingConfig.HasValue)
		{
			HonamiStoryLoadingPerform value = LoadingConfig.Value;
			if (!(value.EndAudioEvent == ""))
			{
				AudioSystem instance = AudioSystem.Instance;
				value = LoadingConfig.Value;
				instance.PostEvent(value.EndAudioEvent);
			}
		}
	}
}
