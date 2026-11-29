using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class PhotographValueWithoutTitleSetup : PhotographSetupBase
{
	private enum EChildType
	{
		ValueSlider,
		SpriteHandle,
		TextNum,
		ItemRedDot,
		BtnReset
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(2, typeof(UUIText)),
			(0, typeof(UUISliderComponent)),
			(1, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent))
		};
		int num = 1;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (4, new Action(OnClickReset));
		BtnBindInfo = list;
	}

	protected override void OnStart()
	{
		GetSlider(0).OnValueChangeCb.Bind((Action<float>)OnValueChanged);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		EventSystem.Instance.Add(EEventName.OnResetPhotographCamera, (Action)OnResetPhotographCamera);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetSlider(0).OnValueChangeCb).Unbind();
		LevelSequencePlayer = null;
		EventSystem.Instance.Remove(EEventName.OnResetPhotographCamera, (Action)OnResetPhotographCamera);
	}

	protected override void OnBeforeShow()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName("Start01");
	}

	private void OnValueChanged(float value)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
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
		instance.SetPhotographOption((EPhotoSetupValueType)valueType, instance2.GetFloatPointFloor(num2, value2.Digits));
		SetNumText(num);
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
		PhotoSetup value2 = SetupConfig.Value;
		string floatPointFloorString = instance.GetFloatPointFloorString(num, value2.Digits);
		value2 = SetupConfig.Value;
		text.SetText(floatPointFloorString + value2.Unit, true);
	}

	public override void Refresh()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (!SetupConfig.HasValue)
		{
			return;
		}
		PhotoSetup value = SetupConfig.Value;
		if (value.Type == 3)
		{
			UUISliderComponent? slider = GetSlider(0);
			value = SetupConfig.Value;
			Span<float> valueRangeBytes = value.GetValueRangeBytes();
			slider.SetMinValue(valueRangeBytes[0], false, false);
			slider.SetMaxValue(valueRangeBytes[1], false, false);
			float? num = PhotographModel.Instance.GetPhotographOption(SetupValueType);
			value = SetupConfig.Value;
			if (value.IsReverseSet)
			{
				num = MathUtils.Instance.RangeClamp(num ?? valueRangeBytes[2], valueRangeBytes[0], valueRangeBytes[1], valueRangeBytes[1], valueRangeBytes[0]);
			}
			float num2 = num ?? valueRangeBytes[2];
			slider.SetValue(num2, false);
			SetNumText(num2);
		}
	}

	private void OnClickReset()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		PhotoSetup value = SetupConfig.Value;
		Span<float> valueRangeBytes = value.GetValueRangeBytes();
		float num = valueRangeBytes[2];
		float num2 = num;
		value = SetupConfig.Value;
		if (value.IsReverseSet)
		{
			num2 = MathUtils.Instance.RangeClamp(num, valueRangeBytes[0], valueRangeBytes[1], valueRangeBytes[1], valueRangeBytes[0]);
		}
		GetSlider(0).SetValue(num2, true);
	}

	private void OnResetPhotographCamera()
	{
		if (SetupConfig.HasValue)
		{
			Refresh();
		}
	}
}
