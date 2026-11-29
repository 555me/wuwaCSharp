using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews.BasicGraphicSetting;

public class BasicGraphicSettingSliderItem : GridProxyAbstract<BasicGraphicSettingSliderData>
{
	private BasicGraphicSettingSliderData? Data;

	private LongPressButtonItem? LongPressAdd;

	private LongPressButtonItem? LongPressReduce;

	private UUISliderComponent? Slider;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUISliderComponent)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		LongPressAdd = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(1)), LongPressButtonItem.ELongPressConfigId.LongPressOne, OnAdd);
		LongPressReduce = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(0)), LongPressButtonItem.ELongPressConfigId.LongPressOne, OnReduce);
		LongPressAdd.ShouldPlayLongPressSound = true;
		LongPressReduce.ShouldPlayLongPressSound = true;
		Slider = GetSlider(2);
		Slider.OnValueChangeCb.Bind((Action<float>)OnValueChange);
	}

	protected override void OnBeforeDestroy()
	{
		LongPressAdd.ShouldPlayLongPressSound = false;
		LongPressReduce.ShouldPlayLongPressSound = false;
		LongPressAdd.Clear();
		LongPressReduce.Clear();
		LongPressAdd = null;
		LongPressReduce = null;
	}

	public override void Refresh(BasicGraphicSettingSliderData data, bool isSelected, int gridIndex)
	{
		Data = data;
		LguiUtil.Instance.TrySetLocalTextNew(GetText(4), data.Title);
		UUISliderComponent? slider = GetSlider(2);
		slider.SetMaxValue(data.MaxValue, true, false);
		slider.SetMinValue(data.MinValue, true, false);
		slider.SetValue(data.CurValue, true);
		float sliderDisplayValue = FunctionItemViewTool.GetSliderDisplayValue(data.MenuData, data.CurValue);
		GetText(3).SetText(sliderDisplayValue.ToString(), true);
	}

	private void OnReduce(bool _)
	{
		if (Data != null)
		{
			float actualSliderStep = FunctionItemViewTool.GetActualSliderStep(Data.MenuData, 1f);
			float num = Math.Max(Data.CurValue - actualSliderStep, Data.MinValue);
			Slider.SetValue(num, true);
		}
	}

	private void OnAdd(bool _)
	{
		if (Data != null)
		{
			float actualSliderStep = FunctionItemViewTool.GetActualSliderStep(Data.MenuData, 1f);
			float num = Math.Min(Data.CurValue + actualSliderStep, Data.MaxValue);
			Slider.SetValue(num, true);
		}
	}

	private void OnValueChange(float value)
	{
		if (Data != null)
		{
			Data.OnChangeValue(value);
			float sliderDisplayValue = FunctionItemViewTool.GetSliderDisplayValue(Data.MenuData, value);
			GetText(3).SetText(sliderDisplayValue.ToString(), true);
		}
	}
}
