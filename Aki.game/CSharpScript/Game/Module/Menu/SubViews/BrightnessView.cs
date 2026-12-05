using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class BrightnessView : UiViewBase
{
	private const int STEP = 5;

	private const float SLIDER_MIN_VALUE = 0f;

	private const float SLIDER_MAX_VALUE = 100f;

	protected MenuData? MenuDataIns;

	protected bool IsConfirm;

	private float Scalar;

	private float LastData;

	private IReadOnlyList<object?>? MenuSettingParam;

	private Action<int, float>? MenuSettingCallback;

	private LongPressButtonItem? AddLongPress;

	private LongPressButtonItem? RemoveLongPress;

	public BrightnessView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUISliderComponent)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnYes)),
			(1, new Action(OnReset)),
			(2, new Action<float>(OnSlide))
		};
	}

	private void OnSub(bool _)
	{
		float newVal = GetSlider(2).GetValue() - 5f;
		ChangeSlider(newVal);
	}

	private void OnAdd(bool _)
	{
		float newVal = GetSlider(2).GetValue() + 5f;
		ChangeSlider(newVal);
	}

	private void ChangeSlider(float newVal, bool isFire = true)
	{
		if (newVal >= 100f)
		{
			((UUISelectableComponent)GetButton(7)).SetSelfInteractive(false);
		}
		else if (newVal <= 0f)
		{
			((UUISelectableComponent)GetButton(6)).SetSelfInteractive(false);
		}
		else
		{
			((UUISelectableComponent)GetButton(6)).SetSelfInteractive(true);
			((UUISelectableComponent)GetButton(7)).SetSelfInteractive(true);
		}
		GetSlider(2).SetValue(MathUtils.Instance.Clamp(newVal, 0f, 100f), isFire);
	}

	protected override void OnStart()
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		ChildPopView?.PopItem.OverrideBackBtnCallBack(OnClose);
		MenuSettingParam = OpenParam as IReadOnlyList<object>;
		MenuDataIns = ((MenuSettingParam != null && MenuSettingParam.Count > 0) ? (MenuSettingParam[0] as MenuData) : null);
		if (MenuSettingParam != null && MenuSettingParam.Count > 1)
		{
			MenuSettingCallback = MenuSettingParam[1] as Action<int, float>;
		}
		float num = MenuDataIns.SliderRange[0];
		float num2 = MenuDataIns.SliderRange[1];
		Scalar = Math.Abs(num2 - num) * 0.5f;
		LastData = (float)MenuController.Instance.GetTargetConfig(MenuDataIns.FunctionId) * Scalar;
		MenuSettingCallback((int)MenuDataIns.FunctionId, LastData / Scalar);
		float num3 = MathUtils.Instance.RangeClamp(LastData, num, num2, 0f, 100f);
		UUISliderComponent? slider = GetSlider(2);
		slider.SetMaxValue(100f, true, false);
		slider.SetMinValue(0f, true, false);
		slider.SetValue(num3, true);
		AddLongPress = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(7)), LongPressButtonItem.ELongPressConfigId.LongPressOne, OnAdd);
		RemoveLongPress = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(6)), LongPressButtonItem.ELongPressConfigId.LongPressOne, OnSub);
	}

	private void OnClose()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		float num = MenuDataIns.SliderRange[0];
		float num2 = MenuDataIns.SliderRange[1];
		float value = GetSlider(2).GetValue();
		float num3 = MathUtils.Instance.RangeClamp(value, 0f, 100f, num, num2);
		if (IsConfirm && LastData != num3)
		{
			MenuSettingCallback((int)MenuDataIns.FunctionId, num3 / Scalar);
			IsConfirm = false;
		}
		else
		{
			MenuSettingCallback((int)MenuDataIns.FunctionId, LastData / Scalar);
		}
		AddLongPress?.Clear();
		RemoveLongPress?.Clear();
		AddLongPress = null;
		RemoveLongPress = null;
	}

	private void OnYes()
	{
		GenericPromptController.Instance.ShowPromptByCode("AdjustBrighness");
		IsConfirm = true;
		OnClose();
	}

	private void OnSlide(float value)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		float num = 2.2f;
		float num2 = Scalar / 2f;
		num = ((!(value < num2)) ? MathUtils.Instance.Lerp(2.2f, 3.5f, (value - num2) / num2) : MathUtils.Instance.Lerp(1.5f, 2.2f, value / num2));
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetUiShowBrightnessMaterialParameterCollection(), RenderConfig.UIShowBrightness, num);
		ChangeSlider(value, isFire: false);
	}

	private void OnReset()
	{
		float sliderDefault = MenuDataIns.SliderDefault;
		float sliderPosition = FunctionItemViewTool.GetSliderPosition(MenuDataIns.SliderRange, sliderDefault * Scalar, MenuDataIns.SliderDigits);
		GetSlider(2).SetValue(sliderPosition, true);
	}
}
