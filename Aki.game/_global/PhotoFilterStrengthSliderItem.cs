using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhotoFilterStrengthSliderItem : UiPanelBase
{
	private enum EComponents
	{
		TextValue,
		Slider,
		SpriteHandle,
		SpriteNormalBg,
		SpriteTempBg,
		ItemFillArea,
		ToggleRoot,
		TextName,
		BtnReset,
		ItemLock
	}

	private FilterSettingViewModel? ParentViewModel => OpenParam as FilterSettingViewModel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISliderComponent)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnResetClick)) };
	}

	protected override void OnStart()
	{
		UUISliderComponent? slider = GetSlider(1);
		if (slider != null)
		{
			slider.OnValueChangeCb.Bind((Action<float>)OnSliderValueChanged);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUISliderComponent? slider = GetSlider(1);
		if (slider != null)
		{
			((FScriptDelegate)slider.OnValueChangeCb).Unbind();
		}
	}

	private void OnSliderValueChanged(float value)
	{
		if (ParentViewModel != null && !ParentViewModel.IsPropertyDirty(2))
		{
			ParentViewModel.IntensityNormalized = value;
			ParentViewModel.OnSliderChanged?.Invoke();
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(ParentViewModel.IntensityString, true);
			}
			RefreshResetBtn();
		}
	}

	private void OnResetClick()
	{
		ParentViewModel?.OnResetSingleParamClick?.Invoke(EFilterSettingValueIndex.Intensity);
		RefreshByViewModel();
	}

	public void RefreshByViewModel()
	{
		if (ParentViewModel != null)
		{
			UUISliderComponent? slider = GetSlider(1);
			if (slider != null)
			{
				slider.SetValue(ParentViewModel.IntensityNormalized, false);
			}
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(ParentViewModel.IntensityString, true);
			}
			RefreshResetBtn();
		}
	}

	private void RefreshResetBtn()
	{
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(FilterSettingController.Instance.IsFilterParamChanged(EFilterSettingValueIndex.Intensity));
		}
	}
}
