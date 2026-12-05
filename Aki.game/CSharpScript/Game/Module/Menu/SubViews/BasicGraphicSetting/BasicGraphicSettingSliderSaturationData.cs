using CSharpScript.Game.Render;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews.BasicGraphicSetting;

public class BasicGraphicSettingSliderSaturationData : BasicGraphicSettingSliderData
{
	public BasicGraphicSettingSliderSaturationData(MenuData metaData)
		: base(metaData)
	{
	}

	public new void OnChangeValue(float value)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		float num2 = 2f;
		float num3 = 1f;
		if (value <= 50f)
		{
			num3 = MathUtils.Instance.Lerp(num, 1f, value * 2f / 100f);
		}
		if (value > 50f)
		{
			num3 = MathUtils.Instance.Lerp(1f, num2, (value - 50f) * 2f / 100f);
		}
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetUiShowColorSettingMaterialParameterCollection(), RenderConfig.UIShowSaturation, num3);
		CurValueInternal = value;
	}
}
