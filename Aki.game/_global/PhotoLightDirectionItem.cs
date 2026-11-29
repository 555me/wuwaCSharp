using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhotoLightDirectionItem : UiPanelBase
{
	private enum EComponents
	{
		TextValue,
		Slider,
		SpriteHandle,
		SpriteSldBg,
		SpriteSldBgTemperature,
		ItemFillArea,
		ToggleItem,
		TextTitle,
		BtnReset,
		ItemLock
	}

	private float ResetValue;

	public Action<float> OnDirectionChanged = (float value) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISliderComponent)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnResetClick)) };
	}

	protected override void OnStart()
	{
		UUISliderComponent? slider = GetSlider(1);
		if (slider != null)
		{
			slider.SetMinValue(0f, false, false);
		}
		if (slider != null)
		{
			slider.SetMaxValue(359f, false, false);
		}
		if (slider != null)
		{
			slider.OnValueChangeCb.Bind((Action<float>)OnValueChanged);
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

	public void SetDirection(float direction, float resetValue)
	{
		ResetValue = resetValue;
		UUISliderComponent? slider = GetSlider(1);
		if (slider != null)
		{
			slider.SetValue(direction, false);
		}
		SetNumText(direction);
	}

	private void SetNumText(float value)
	{
		string value2 = ConfigMultiTextLang.GetLocalTextNew("LightDirection_UnitText", (string)null) ?? "";
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText($"{(int)value}{value2}", true);
		}
	}

	private void OnValueChanged(float value)
	{
		SetNumText(value);
		OnDirectionChanged(value);
	}

	private void OnResetClick()
	{
		UUISliderComponent? slider = GetSlider(1);
		if (slider != null)
		{
			slider.SetValue(ResetValue, true);
		}
	}
}
