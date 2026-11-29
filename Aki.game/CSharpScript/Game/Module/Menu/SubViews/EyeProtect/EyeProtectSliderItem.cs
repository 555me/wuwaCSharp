using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews.EyeProtect;

public class EyeProtectSliderItem : GridProxyAbstract<EyeProtectSliderData>
{
	public class ESliderComponent
	{
		public const int NumText = 0;

		public const int Slider = 1;

		public const int TitleText = 2;

		public const int TemperatureBg = 3;

		public const int FillArea = 4;
	}

	protected EyeProtectSliderData? Data;

	protected bool IsTemp;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISliderComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		GetSlider(1).OnValueChangeCb.Bind((Action<float>)OnSliderValueChange);
	}

	public override void Refresh(EyeProtectSliderData data, bool isSelected, int gridIndex)
	{
		UUISliderComponent? slider = GetSlider(1);
		slider.SetMaxValue(data.MaxValue, true, false);
		slider.SetMinValue(data.MinValue, true, false);
		slider.SetValue(data.CurValue, true);
		IsTemp = data.FunctionId == EFunction.EyeProtectionTemp;
		Init(data);
		Data = data;
		float sliderDisplayValue = FunctionItemViewTool.GetSliderDisplayValue(data.MenuData, data.CurValue);
		string text = (IsTemp ? "k" : "");
		GetText(0).SetText(sliderDisplayValue + text, true);
	}

	private void Init(EyeProtectSliderData data)
	{
		if (Data == null)
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(2), data.Title);
			if (IsTemp)
			{
				GetItem(3).SetUIActive(true);
				GetItem(4).SetUIActive(false);
			}
		}
	}

	private void OnSliderValueChange(float value)
	{
		if (Data != null)
		{
			Data.OnChangeValue(value);
			float sliderDisplayValue = FunctionItemViewTool.GetSliderDisplayValue(Data.MenuData, value);
			string text = (IsTemp ? "k" : "");
			GetText(0).SetText(sliderDisplayValue + text, true);
		}
	}
}
