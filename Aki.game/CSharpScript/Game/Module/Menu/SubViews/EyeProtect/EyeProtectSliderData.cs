using System;
using CSharpScript.Game.GameSettings;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews.EyeProtect;

public class EyeProtectSliderData
{
	protected float MinValueInternal;

	protected float MaxValueInternal;

	protected float CurValueInternal;

	protected float DefaultValueInternal;

	protected string TitleInternal = "";

	protected EyeProtectViewModel? ViewModel;

	protected EFunction? FunctionIdInternal;

	protected MenuData? MetaData;

	protected EModeValue? ModeValue;

	public Action<float> OnChangeValue;

	public Action OnApplyValue;

	public MenuData MenuData => MetaData;

	public float MinValue => MinValueInternal;

	public float MaxValue => MaxValueInternal;

	public float CurValue => CurValueInternal;

	public float DefaultCurValue => DefaultValueInternal;

	public string Title => TitleInternal;

	public EFunction? FunctionId => FunctionIdInternal;

	public EyeProtectSliderData(MenuData metaData, EyeProtectViewModel viewModel, EModeValue modeValue)
	{
		FunctionIdInternal = metaData.FunctionId;
		MinValueInternal = metaData.SliderRange[0];
		MaxValueInternal = metaData.SliderRange[1];
		ViewModel = viewModel;
		if (modeValue == EModeValue.Custom)
		{
			CurValueInternal = GameSettingsManager.Instance.GetCurrentValueFloat(metaData.FunctionId) ?? metaData.SliderDefault;
		}
		else
		{
			CurValueInternal = metaData.SliderDefault;
			UKuroScreenBlueLightFilterParameter val = null;
			switch (modeValue)
			{
			case EModeValue.Strong:
				val = ViewModel?.ParamStrong;
				break;
			case EModeValue.Weak:
				val = ViewModel?.ParamWeak;
				break;
			}
			if (val != null)
			{
				switch (FunctionIdInternal)
				{
				case EFunction.EyeProtectionTemp:
					CurValueInternal = val.ScreenBlueLightFilterTemperature;
					break;
				case EFunction.EyeProtectionStrength:
					CurValueInternal = val.ScreenBlueLightFilterStrength;
					break;
				case EFunction.EyeProtectionBrightness:
					CurValueInternal = val.ScreenBrightnessClampMax;
					break;
				case EFunction.EyeProtectionTexture:
					CurValueInternal = val.ScreenBlueLightFilterTextureIntensity;
					break;
				}
			}
		}
		DefaultValueInternal = metaData.SliderDefault;
		TitleInternal = metaData.FunctionName;
		MetaData = metaData;
		ViewModel = viewModel;
		ModeValue = modeValue;
		OnChangeValue = OnChangeValueImpl;
		OnApplyValue = OnApplyValueImpl;
	}

	public EModeValue? GetModeValue()
	{
		return ModeValue;
	}

	private void OnChangeValueImpl(float value)
	{
		if (GetModeValue() != EModeValue.Custom || ViewModel == null)
		{
			return;
		}
		ViewModel.IsSliderDirty = true;
		ViewModel.OnSliderValueChange?.Invoke();
		CurValueInternal = value;
		EFunction? functionId = FunctionId;
		if (functionId.HasValue)
		{
			switch (functionId.GetValueOrDefault())
			{
			case EFunction.EyeProtectionTemp:
				GameSettingsUtils.ApplyEyeProtectionTemp(value, (int)ModeValue.Value);
				break;
			case EFunction.EyeProtectionStrength:
				GameSettingsUtils.ApplyEyeProtectionStrength(value, (int)ModeValue.Value);
				break;
			case EFunction.EyeProtectionBrightness:
				GameSettingsUtils.ApplyEyeProtectionBrightness(value, (int)ModeValue.Value);
				break;
			case EFunction.EyeProtectionTexture:
				GameSettingsUtils.ApplyEyeProtectionTexture(value, (int)ModeValue.Value);
				break;
			}
		}
	}

	public void OnSetValue()
	{
		EFunction? functionId = FunctionId;
		if (functionId.HasValue)
		{
			switch (functionId.GetValueOrDefault())
			{
			case EFunction.EyeProtectionTemp:
				GameSettingsUtils.ApplyEyeProtectionTemp(CurValueInternal, (int)ModeValue.Value);
				break;
			case EFunction.EyeProtectionStrength:
				GameSettingsUtils.ApplyEyeProtectionStrength(CurValueInternal, (int)ModeValue.Value);
				break;
			case EFunction.EyeProtectionBrightness:
				GameSettingsUtils.ApplyEyeProtectionBrightness(CurValueInternal, (int)ModeValue.Value);
				break;
			case EFunction.EyeProtectionTexture:
				GameSettingsUtils.ApplyEyeProtectionTexture(CurValueInternal, (int)ModeValue.Value);
				break;
			}
		}
	}

	private void OnApplyValueImpl()
	{
		if (GetModeValue() == EModeValue.Custom)
		{
			GameSettingsManager.Instance.HandleValueChangeFloat(FunctionId.Value, CurValueInternal, EGameSettingsApplyReason.WhenUi);
		}
	}
}
