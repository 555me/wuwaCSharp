using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.NumberSelect;

public class NumberSelectComponent : UiPanelBase
{
	public enum ECompDefine
	{
		ReduceButton,
		AddButton,
		MinText,
		MaxText,
		Slider,
		BuyNumberTips,
		SpriteHandle,
		MaxButton
	}

	private const int MAX_VALUE = 9999;

	private LongPressButtonItem? ReduceLongPress;

	private LongPressButtonItem? AddLongPress;

	private UUISliderComponent? Slider;

	private UUIText? BuyNumberTips;

	private INumberSelectData? Data;

	private int SelectNumber;

	private int MaxValue;

	private int LimitMaxValue = 9999;

	private int MinValue = 1;

	private bool UseCustomMinValue;

	public NumberSelectComponent(UUIItem? uiItem = null)
	{
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISliderComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickMax));
		BtnBindInfo = list2;
	}

	private void OnClickMax()
	{
		SelectMax();
	}

	protected override void OnStart()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Slider = GetSlider(4);
		Slider.OnValueChangeCb.Bind((Action<float>)SliderValueChange);
		ReduceLongPress = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(0)), LongPressButtonItem.ELongPressConfigId.LongPressOne, ReducePointClick);
		AddLongPress = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(1)), LongPressButtonItem.ELongPressConfigId.LongPressOne, AddPointClick);
		BuyNumberTips = GetText(5);
		SelectNumber = 1;
		ReduceLongPress.ShouldPlayLongPressSound = true;
		AddLongPress.ShouldPlayLongPressSound = true;
	}

	private void SliderValueChange(float value)
	{
		SelectNumber = (int)value;
		AddLongPress.SetInteractive(value != Slider.MaxValue);
		ReduceLongPress.SetInteractive(value != Slider.MinValue);
		((UUISelectableComponent)GetButton(7)).SetSelfInteractive(value != Slider.MaxValue);
		TableTextArgNew tableTextArgNew = Data.GetExchangeTableText?.Invoke(SelectNumber);
		if (tableTextArgNew != null)
		{
			LguiUtil.Instance.SetLocalTextNew(BuyNumberTips, tableTextArgNew.TextKey, tableTextArgNew.Params);
		}
		Data.ValueChangeFunction?.Invoke(SelectNumber);
	}

	private void ReducePointClick(bool _)
	{
		Slider.SetValue((float)(SelectNumber - 1), true);
	}

	private void AddPointClick(bool _)
	{
		Slider.SetValue((float)(SelectNumber + 1), true);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)Slider.OnValueChangeCb).Unbind();
		AddLongPress.ShouldPlayLongPressSound = false;
		ReduceLongPress.ShouldPlayLongPressSound = false;
		ReduceLongPress.Clear();
		AddLongPress.Clear();
	}

	private void InitSlider()
	{
		UUIText? text = GetText(2);
		UUIText text2 = GetText(3);
		bool ifLimit = GetIfLimit();
		int num = ((!ifLimit) ? 1 : 0);
		int num2 = (UseCustomMinValue ? MinValue : num);
		int num3 = ((!UseCustomMinValue) ? 1 : MinValue);
		text.SetText(num2.ToString(), true);
		text2.SetText(MaxValue.ToString(), true);
		Slider.SetMaxValue((float)MaxValue, false, true);
		Slider.SetMinValue((float)num2, false, true);
		Slider.SetValue((float)num3, false);
		SliderValueChange(num3);
		SetComponentLimitState(ifLimit);
	}

	public void SetMaxBtnShowState(bool state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(state);
		}
	}

	public bool GetIfLimit()
	{
		return MaxValue <= 1;
	}

	public bool GetIfSelectMax()
	{
		return SelectNumber == MaxValue;
	}

	public void SelectMax()
	{
		Slider.SetValue((float)MaxValue, false);
		SliderValueChange(MaxValue);
	}

	public void SetNumberSelectTipsText(string text)
	{
		BuyNumberTips.SetText(text, true);
	}

	public void SetNumberSelectTipsVisible(bool bVisible)
	{
		((UUIItem)BuyNumberTips).SetUIActive(bVisible);
	}

	public virtual void SetComponentLimitState(bool isLimit)
	{
		SetMinTextShowState(!isLimit);
		GetItem(6).SetRaycastTarget(!isLimit);
		((UUISelectableComponent)Slider).SetSelfInteractive(!isLimit);
		SetAddReduceButtonActive(!isLimit);
	}

	public void SetMinTextShowState(bool state)
	{
		((UUIItem)GetText(2)).SetUIActive(state);
	}

	public void SetAddReduceButtonActive(bool state)
	{
		ReduceLongPress.SetActive(state);
		AddLongPress.SetActive(state);
	}

	public void SetAddReduceButtonInteractive(bool state)
	{
		SetAddButtonInteractive(state);
		SetReduceButtonInteractive(state);
	}

	public void SetAddButtonInteractive(bool state)
	{
		((UUISelectableComponent)GetButton(1)).SetSelfInteractive(state);
	}

	public void SetReduceButtonInteractive(bool state)
	{
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(state);
	}

	public void Init(INumberSelectData data)
	{
		Data = data;
		Refresh(Data.MaxNumber);
	}

	public int GetSelectNumber()
	{
		return SelectNumber;
	}

	public void SetLimitMaxValue(int value)
	{
		LimitMaxValue = Math.Min(value, 9999);
	}

	public void SetLimitMaxValueForce(int value)
	{
		LimitMaxValue = value;
	}

	public void ResetLimitMaxValue()
	{
		LimitMaxValue = 9999;
	}

	public void SetMinValue(int value)
	{
		MinValue = value;
	}

	public void EnableUseCustomMinValue(bool enable)
	{
		UseCustomMinValue = enable;
	}

	public void Refresh(int maxNumber)
	{
		MaxValue = MathUtils.Instance.Clamp(maxNumber, MinValue, LimitMaxValue);
		InitSlider();
	}

	public void ChangeValue(int value, bool forceRefresh = true)
	{
		if (forceRefresh || SelectNumber != value)
		{
			Slider.SetValue((float)value, false);
			SliderValueChange(value);
		}
	}

	public void SetSliderAndButtonInteractive(bool state)
	{
		ReduceLongPress.SetInteractive(state);
		AddLongPress.SetInteractive(state);
		((UUISelectableComponent)Slider).SetSelfInteractive(state);
		GetItem(6).SetRaycastTarget(state);
	}
}
