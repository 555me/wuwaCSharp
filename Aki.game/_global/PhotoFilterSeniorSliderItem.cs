using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhotoFilterSeniorSliderItem : GridProxyAbstract<FilterSeniorSetting>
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

	public FilterSettingViewModel? ParentViewModel;

	public Action? OnParamValueChanged;

	private FilterSeniorSetting FilterSeniorSetting;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISliderComponent)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnResetClick)) };
	}

	protected override void OnStart()
	{
		GetSlider(1).OnValueChangeCb.Bind((Action<float>)OnSliderValueChanged);
	}

	public override void Refresh(FilterSeniorSetting data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		FilterSeniorSetting = data;
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.IsNeedSpecialBg);
		}
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(!data.IsNeedSpecialBg);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(!data.IsNeedSpecialBg);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(7), data.Name);
		RefreshValue();
	}

	public override object GetKey(FilterSeniorSetting data, int displayIndex)
	{
		return data.ParamIndex;
	}

	private void RefreshValue()
	{
		int filterSettingIdCache = MenuModel.Instance.FilterSettingIdCache;
		if (MenuModel.Instance.FilterSettingValuesCache.TryGetValue(filterSettingIdCache, out float[] value))
		{
			double num = Math.Round(value[FilterSeniorSetting.ParamIndex] * (float)FilterSeniorSetting.Ratio);
			GetText(0).SetText($"{num}{FilterSeniorSetting.Unit}", true);
			double num2 = MathUtils.Instance.RangeClamp(num, (double)FilterSeniorSetting.RangeMin, (double)FilterSeniorSetting.RangeMax, 0.0, 1.0);
			UUISliderComponent? slider = GetSlider(1);
			if (slider != null)
			{
				slider.SetValue((float)num2, false);
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)247, (ELogAuthor)72, "全局滤镜高级参数未找到默认值", new ReadOnlySpan<(string, object)>(("param", (object)FilterSeniorSetting.ParamIndex)));
		}
		RefreshResetBtn();
	}

	private void RefreshResetBtn()
	{
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(FilterSettingController.Instance.IsFilterParamChanged((EFilterSettingValueIndex)FilterSeniorSetting.ParamIndex));
		}
	}

	private void OnSliderValueChanged(float value)
	{
		FilterSettingViewModel? parentViewModel = ParentViewModel;
		if (parentViewModel == null || !parentViewModel.IsPropertyDirty(512))
		{
			float num = MathUtils.Instance.RangeClamp(value, 0f, 1f, FilterSeniorSetting.RangeMin, FilterSeniorSetting.RangeMax);
			float arg = num / (float)FilterSeniorSetting.Ratio;
			ParentViewModel?.OnSeniorSliderChanged?.Invoke((EFilterSettingValueIndex)FilterSeniorSetting.ParamIndex, arg);
			GetText(0).SetText($"{Math.Round(num)}{FilterSeniorSetting.Unit}", true);
			RefreshResetBtn();
			OnParamValueChanged?.Invoke();
		}
	}

	private void OnResetClick()
	{
		ParentViewModel?.OnResetSingleParamClick?.Invoke((EFilterSettingValueIndex)FilterSeniorSetting.ParamIndex);
		RefreshValue();
		OnParamValueChanged?.Invoke();
	}
}
