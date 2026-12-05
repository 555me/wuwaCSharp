using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class FightPhotoSliderItem : FightPhotoSetupBase
{
	private enum EChildType
	{
		ValueSlider,
		SpriteHandle,
		TxtNum,
		ItemRedDot,
		BtnRefresh,
		TxtTitle
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISliderComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnClickRefresh)) };
	}

	protected override void OnStart()
	{
		GetSlider(0).OnValueChangeCb.Bind((Action<float>)OnValueChanged);
	}

	public override void Refresh()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (SetupConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(5);
			FightPhotoSetup value = SetupConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			value = SetupConfig.Value;
			float num = value.ValueRange(0);
			value = SetupConfig.Value;
			float num2 = value.ValueRange(1);
			value = SetupConfig.Value;
			float num3 = value.ValueRange(2);
			UUISliderComponent? slider = GetSlider(0);
			slider.SetMinValue(num, false, false);
			slider.SetMaxValue(num2, false, false);
			FightPhotoModel instance2 = FightPhotoModel.Instance;
			value = SetupConfig.Value;
			float num4 = ((float?)instance2.GetFightPhotoSetupOption((EFightPhotoSetupOptionType)value.Id)) ?? num3;
			value = SetupConfig.Value;
			float num5 = (value.IsReverseSet ? MathUtils.Instance.RangeClamp(num4, num, num2, num2, num) : num4);
			slider.SetValue(num5, false);
			UUIText? text2 = GetText(2);
			value = SetupConfig.Value;
			((UUIItem)text2).SetUIActive(value.IsShowText);
			SetNumText(num4);
		}
	}

	private void SetNumText(float value)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(2);
		MathUtils instance = MathUtils.Instance;
		double num = value;
		FightPhotoSetup value2 = SetupConfig.Value;
		string floatPointFloorString = instance.GetFloatPointFloorString(num, value2.Digits);
		value2 = SetupConfig.Value;
		text.SetText(floatPointFloorString + value2.Unit, true);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetSlider(0).OnValueChangeCb).Unbind();
	}

	private void OnValueChanged(float value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		FightPhotoSetup value2 = SetupConfig.Value;
		float num = value2.ValueRange(0);
		value2 = SetupConfig.Value;
		float num2 = value2.ValueRange(1);
		value2 = SetupConfig.Value;
		float num3 = (value2.IsReverseSet ? MathUtils.Instance.RangeClamp(value, num, num2, num2, num) : value);
		MathUtils instance = MathUtils.Instance;
		value2 = SetupConfig.Value;
		float floatPointFloor = instance.GetFloatPointFloor(num3, value2.Digits);
		SetNumText(num3);
		OnSetupValueChange((int)floatPointFloor);
	}

	private void OnClickRefresh()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (SetupConfig.HasValue)
		{
			FightPhotoSetup value = SetupConfig.Value;
			float num = value.ValueRange(0);
			value = SetupConfig.Value;
			float num2 = value.ValueRange(1);
			value = SetupConfig.Value;
			float num3 = value.ValueRange(2);
			value = SetupConfig.Value;
			float num4 = (value.IsReverseSet ? MathUtils.Instance.RangeClamp(num3, num, num2, num2, num) : num3);
			GetSlider(0).SetValue(num4, true);
		}
	}
}
