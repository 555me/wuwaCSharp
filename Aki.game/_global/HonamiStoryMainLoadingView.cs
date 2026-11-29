using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryMainLoadingView : LoadingViewBase
{
	private enum EHonamiStoryLoadingComponents
	{
		ProgressText,
		TitleText,
		DescText
	}

	private Nullable LoadingConfig;

	public HonamiStoryMainLoadingView(UiViewInfo uiViewInfo)
		: base(uiViewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		IHonamiStoryLoadingData curLoadingData = HonamiStoryModel.Instance.GetCurLoadingData();
		if (curLoadingData != null)
		{
			IHonamiStoryLoadingData honamiStoryLoadingData = curLoadingData;
			if (honamiStoryLoadingData.LoadingId.HasValue && honamiStoryLoadingData.LoadingId > 0)
			{
				LoadingConfig = HonamiStoryConfig.Instance.GetLoadingPerformConfigById(honamiStoryLoadingData.LoadingId.Value);
			}
			UpdateHonamiStoryLoading();
		}
	}

	protected override void UpdateProgressRate(float rate)
	{
	}

	protected override void UpdateProgressValue(float value)
	{
		SetTextProgressValue(0, value);
	}

	private void UpdateHonamiStoryLoading()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (LoadingConfig.HasValue)
		{
			Nullable loadingConfig = LoadingConfig;
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			HonamiStoryLoadingPerform value = loadingConfig.Value;
			instance.SetLocalTextNew(text, value.Title);
			HonamiStoryModel.Instance.ClearCurLoadingData();
		}
	}

	protected override void OnLevelSequencePlayerBandStateChange(bool state)
	{
		PlaySequence("Start");
	}
}
