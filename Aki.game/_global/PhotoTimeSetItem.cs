using System;
using System.Collections.Generic;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhotoTimeSetItem : UiPanelBase
{
	private enum EComponents
	{
		TextTitle,
		TextTime,
		Slider,
		SpriteHandle
	}

	private int CurrentHour = -1;

	private const float APPLY_DELAY = 200f;

	private TimerHandle? Timer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUISliderComponent)),
			(3, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		UUISliderComponent? slider = GetSlider(2);
		if (slider != null)
		{
			slider.SetMinValue(0f, false, false);
		}
		if (slider != null)
		{
			slider.SetMaxValue(24f, false, false);
		}
		if (slider != null)
		{
			slider.OnValueChangeCb.Bind((Action<float>)OnValueChanged);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUISliderComponent? slider = GetSlider(2);
		if (slider != null)
		{
			((FScriptDelegate)slider.OnValueChangeCb).Unbind();
		}
		TimerHandle? timer = Timer;
		if (timer != null)
		{
			timer.Remove();
		}
		Timer = null;
	}

	public void Refresh()
	{
		TimerHandle? timer = Timer;
		if (timer != null)
		{
			timer.Remove();
		}
		Timer = null;
		int num = (CurrentHour = (int)Math.Floor(GetEffectComponent()?.GetPhotoTime() ?? ((float)TodDayTime.ConvertToHour(TimeOfDayModel.Instance.GameTime.Second))));
		SetTimeText(num);
		UUISliderComponent? slider = GetSlider(2);
		if (slider != null)
		{
			slider.SetValue((float)num, false);
		}
	}

	private void OnValueChanged(float value)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		int timeText = (int)Math.Round(value);
		SetTimeText(timeText);
		TimerHandle? timer = Timer;
		if (timer != null)
		{
			timer.Remove();
		}
		Timer = TimerSystem.RealTimeInstance.Delay((TTimerAction)OnChangeTime, 200f, (Stat)null, (string)null, true, 1f);
	}

	private void OnChangeTime(float _)
	{
		Timer = null;
		UUISliderComponent? slider = GetSlider(2);
		int num = (int)Math.Round(slider.Value);
		slider.SetValue((float)num, false);
		if (num != CurrentHour)
		{
			CurrentHour = num;
			SetTimeText(num);
			GetEffectComponent()?.SetPhotoTime(num);
		}
	}

	private PhotoCameraEffectComponent? GetEffectComponent()
	{
		return PhotographController.Instance.GetPhotoCameraComponent<PhotoCameraEffectComponent>(EPhotoCameraComponent.Effect);
	}

	private void SetTimeText(int hour)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"{hour:D2}:00", true);
		}
	}
}
