using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolLoadingView : UiTickViewBase
{
	private class EComponents
	{
		public const int ProgressSld = 0;

		public const int ProgressNumText = 1;

		public const int TipsText = 2;
	}

	private const string MUTE_MUSIC_STATE_GROUP = "mute_3_8_avgloading_music";

	private const string MUTE_STATE = "mute";

	private const string NONE_STATE = "none";

	private bool Closing;

	private float ProgressSpeed = 1f;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISliderComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public SolarSchoolLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		float? floatConfig = ConfigCommonParamById.GetFloatConfig("SolarSchoolLoadSpeed");
		if (floatConfig.HasValue)
		{
			ProgressSpeed = floatConfig.Value;
		}
		InitProgress();
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), "SolarSchoolLoadingtext");
	}

	protected override void OnTick(float delta)
	{
		float delta2 = delta / (float)TimeUtil.Instance.InverseMillisecond;
		TickProgress(delta2);
	}

	private void TickProgress(float delta)
	{
		if (!Closing)
		{
			SolarSchoolModel instance = SolarSchoolModel.Instance;
			int num = 100;
			float num2 = Math.Min(instance.CurrentProgress + ProgressSpeed * delta, (float)instance.CurrentPhase);
			float progressRate = num2 / (float)num;
			instance.CurrentProgress = num2;
			UpdateProgress(progressRate, num2);
			if (num2 >= (float)num)
			{
				Closing = true;
				UiManager.Instance.CloseView(ViewInfo.Name);
			}
		}
	}

	protected override void OnAfterHide()
	{
		SolarSchoolModel.Instance.OnLoadingViewHidden();
	}

	private void InitProgress()
	{
		float currentProgress = SolarSchoolModel.Instance.CurrentProgress;
		float progressRate = currentProgress / 100f;
		UpdateProgress(progressRate, currentProgress);
	}

	private void UpdateProgress(float progressRate, float progressValue)
	{
		GetSlider(0).SetValue(progressRate, true);
		double num = Math.Round(progressValue);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), "SolarSchoolLoadingNum", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
	}

	protected override void OnBeforeShow()
	{
		GameAudioController.Instance.UpdateLoadingType(ELoadingPerform.Loading);
		AudioSystem.Instance.SetState("mute_3_8_avgloading_music", "mute", true);
	}

	protected override void OnBeforeHide()
	{
		GameAudioController.Instance.UpdateLoadingType(null);
		AudioSystem.Instance.SetState("mute_3_8_avgloading_music", "none", true);
	}
}
