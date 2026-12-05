using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class PhotoSliderSetItem : PhotographSetupBase
{
	private enum EComponents
	{
		TextValue,
		SliderInfoHor,
		SpriteHandle,
		SpriteNormalBg,
		SpriteTempBg,
		ItemFillArea,
		ToggleRoot,
		TextSettingTitle,
		BtnReset,
		ItemLock,
		ItemUnlock,
		ItemSubIconBg
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISliderComponent)),
			(2, typeof(UUISprite)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnResetClick)) };
	}

	protected override void OnStart()
	{
		GetSlider(1).OnValueChangeCb.Bind((Action<float>)OnValueChanged);
		PhotographController instance = PhotographController.Instance;
		instance.OnPhotographOptionChanged = (Action<EPhotoSetupValueType, float>)Delegate.Combine(instance.OnPhotographOptionChanged, new Action<EPhotoSetupValueType, float>(OnPhotographOptionChanged));
	}

	private void OnPhotographOptionChanged(EPhotoSetupValueType valueType, float value)
	{
		if (IsInCurrentMode && valueType == SetupValueType)
		{
			Refresh();
		}
	}

	public override void Refresh()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (SetupConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(7);
			PhotoSetup value = SetupConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			UUISliderComponent? slider = GetSlider(1);
			value = SetupConfig.Value;
			float[] array = value.ValueRange();
			slider.SetMinValue(array[0], false, false);
			slider.SetMaxValue(array[1], false, false);
			float num = PhotographModel.Instance.GetPhotographOption(SetupValueType) ?? array[2];
			SetNumText(num);
			value = SetupConfig.Value;
			if (value.IsReverseSet)
			{
				num = MathUtils.Instance.RangeClamp(num, array[0], array[1], array[1], array[0]);
			}
			slider.SetValue(num, false);
		}
	}

	private void SetNumText(float value)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(0);
		MathUtils instance = MathUtils.Instance;
		double num = value;
		PhotoSetup value2 = SetupConfig.Value;
		string floatPointFloorString = instance.GetFloatPointFloorString(num, value2.Digits);
		value2 = SetupConfig.Value;
		text.SetText(floatPointFloorString + value2.Unit, true);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetSlider(1).OnValueChangeCb).Unbind();
		PhotographController instance = PhotographController.Instance;
		instance.OnPhotographOptionChanged = (Action<EPhotoSetupValueType, float>)Delegate.Remove(instance.OnPhotographOptionChanged, new Action<EPhotoSetupValueType, float>(OnPhotographOptionChanged));
	}

	private void OnValueChanged(float value)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (SetupConfig.HasValue)
		{
			float num = value;
			PhotoSetup value2 = SetupConfig.Value;
			if (value2.IsReverseSet)
			{
				value2 = SetupConfig.Value;
				Span<float> valueRangeBytes = value2.GetValueRangeBytes();
				num = MathUtils.Instance.RangeClamp(value, valueRangeBytes[0], valueRangeBytes[1], valueRangeBytes[1], valueRangeBytes[0]);
			}
			PhotographController instance = PhotographController.Instance;
			value2 = SetupConfig.Value;
			int valueType = value2.ValueType;
			MathUtils instance2 = MathUtils.Instance;
			float num2 = num;
			value2 = SetupConfig.Value;
			instance.SetPhotographOption((EPhotoSetupValueType)valueType, instance2.GetFloatPointFloor(num2, value2.Digits), isInit: false, bNotifyChanged: false);
			SetNumText(num);
		}
	}

	private void OnResetClick()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (SetupConfig.HasValue)
		{
			PhotoSetup value = SetupConfig.Value;
			float[] array = value.ValueRange();
			float num = array[2];
			float num2 = num;
			value = SetupConfig.Value;
			if (value.IsReverseSet)
			{
				num2 = MathUtils.Instance.RangeClamp(num, array[0], array[1], array[1], array[0]);
			}
			GetSlider(1).SetValue(num2, true);
		}
	}

	public override void SetSubItem(bool bSubItem)
	{
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(bSubItem);
		}
	}

	public override void SetLock(bool bLock)
	{
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(bLock);
		}
		if (!bLock)
		{
			Refresh();
		}
	}
}
