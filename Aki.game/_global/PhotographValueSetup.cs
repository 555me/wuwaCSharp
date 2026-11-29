using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class PhotographValueSetup : PhotographSetupBase
{
	private enum EChildType
	{
		OptionNameText,
		ValueSlider,
		SpriteHandle
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISliderComponent)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		GetSlider(1).OnValueChangeCb.Bind((Action<float>)OnValueChanged);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetSlider(1).OnValueChangeCb).Unbind();
		LevelSequencePlayer = null;
	}

	protected override void OnBeforeShow()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName("Start01");
	}

	private void OnValueChanged(float value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		PhotoSetup value2 = SetupConfig.Value;
		if (value2.IsReverseSet)
		{
			value2 = SetupConfig.Value;
			float[] array = value2.ValueRange();
			float value3 = MathUtils.Instance.RangeClamp(value, array[0], array[1], array[1], array[0]);
			PhotographController instance = PhotographController.Instance;
			value2 = SetupConfig.Value;
			instance.SetPhotographOption((EPhotoSetupValueType)value2.ValueType, value3);
		}
		else
		{
			PhotographController instance2 = PhotographController.Instance;
			value2 = SetupConfig.Value;
			instance2.SetPhotographOption((EPhotoSetupValueType)value2.ValueType, value);
		}
	}

	public override void Initialize(EPhotoSetupValueType setupValueType)
	{
		SetupValueType = setupValueType;
		Refresh();
	}

	public override void Refresh()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (!SetupConfig.HasValue)
		{
			return;
		}
		PhotoSetup value = SetupConfig.Value;
		if (value.Type != 0)
		{
			value = SetupConfig.Value;
			string name = value.Name;
			UUIText text = GetText(0);
			LguiUtil.Instance.SetLocalTextNew(text, name);
			UUISliderComponent? slider = GetSlider(1);
			value = SetupConfig.Value;
			float[] array = value.ValueRange();
			slider.SetMinValue(array[0], false, false);
			slider.SetMaxValue(array[1], false, false);
			float num = PhotographModel.Instance.GetPhotographOption(SetupValueType) ?? array[2];
			value = SetupConfig.Value;
			if (value.IsReverseSet)
			{
				num = MathUtils.Instance.RangeClamp(num, array[0], array[1], array[1], array[0]);
			}
			slider.SetValue(num, false);
		}
	}
}
