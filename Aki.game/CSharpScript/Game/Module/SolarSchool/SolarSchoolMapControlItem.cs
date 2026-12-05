using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMapControlItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnAdd = 0;

		public const int BtnReduce = 1;

		public const int VerticalSlider = 2;
	}

	public const float ScaleStep = 0.1f;

	private LongPressButtonItem? LongPressAdd;

	private LongPressButtonItem? LongPressReduce;

	private Action<float>? ScaleChangedCallback;

	private float MinValue = 1f;

	private float MaxValue = 1f;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUISliderComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		LongPressAdd = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(0)), LongPressButtonItem.ELongPressConfigId.LongPressOne, OnPressAdd)
		{
			ShouldPlayLongPressSound = true
		};
		LongPressReduce = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(1)), LongPressButtonItem.ELongPressConfigId.LongPressOne, OnPressReduce)
		{
			ShouldPlayLongPressSound = true
		};
		UUISliderComponent slider = GetSlider(2);
		if (slider != null)
		{
			MinValue = slider.GetMinValue();
			MaxValue = slider.GetMaxValue();
			slider.OnValueChangeCb.Bind((Action<float>)OnSliderValueChanged);
			OnSliderValueChanged(slider.GetValue());
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUISliderComponent? slider = GetSlider(2);
		if (slider != null)
		{
			((FScriptDelegate)slider.OnValueChangeCb).Unbind();
		}
		LongPressAdd?.Clear();
		LongPressAdd = null;
		LongPressReduce?.Clear();
		LongPressReduce = null;
		ScaleChangedCallback = null;
	}

	public void SetOnScaleChanged(Action<float>? callback)
	{
		ScaleChangedCallback = callback;
	}

	public float GetValue()
	{
		UUISliderComponent? slider = GetSlider(2);
		if (slider == null)
		{
			return 1f;
		}
		return slider.GetValue();
	}

	public void SetValue(float value)
	{
		UUISliderComponent? slider = GetSlider(2);
		if (slider != null)
		{
			slider.SetValue(MathUtils.Instance.Clamp(value, MinValue, MaxValue), true);
		}
	}

	private void OnSliderValueChanged(float value)
	{
		LongPressAdd?.SetInteractive(value < MaxValue);
		LongPressReduce?.SetInteractive(value > MinValue);
		ScaleChangedCallback?.Invoke(value);
	}

	private void OnPressAdd(bool _)
	{
		SetValue(GetValue() + 0.1f);
	}

	private void OnPressReduce(bool _)
	{
		SetValue(GetValue() - 0.1f);
	}
}
