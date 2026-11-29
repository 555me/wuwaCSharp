using System;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews.BasicGraphicSetting;

public class BasicGraphicSettingSliderBrightnessData : BasicGraphicSettingSliderData
{
	private readonly float Scalar;

	public BasicGraphicSettingSliderBrightnessData(MenuData metaData)
		: base(metaData)
	{
		Scalar = 100f;
		int? currentValue = GameSettingsManager.Instance.GetCurrentValue(metaData.FunctionId);
		if (currentValue.HasValue)
		{
			CurValueInternal = currentValue.Value;
		}
		else
		{
			CurValueInternal = metaData.SliderDefault;
		}
	}

	public new void OnChangeValue(float value)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		float num = 2.2f;
		if (value <= 0f)
		{
			num = MathUtils.Instance.Lerp(1.5f, 2.2f, (value + Scalar) / Scalar);
		}
		if (value > 0f)
		{
			num = MathUtils.Instance.Lerp(2.2f, 3.5f, value / Scalar);
		}
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetUiShowColorSettingMaterialParameterCollection(), RenderConfig.UIShowBrightness, num);
		CurValueInternal = value;
	}

	public new void OnApplyValue()
	{
		float num = MathUtils.Instance.Lerp(-1f, 1f, (CurValueInternal + Scalar) / (Scalar * 2f));
		GameSettingsManager.Instance.HandleValueChange(FunctionId.Value, (int)MathF.Round(num * 100f), EGameSettingsApplyReason.WhenUi);
	}
}
