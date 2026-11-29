using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Menu.SubViews.BasicGraphicSetting;

public class BasicGraphicSettingData : IStaticVariableResetter
{
	private static EFunction[]? BasicGraphicFunctionIds;

	static BasicGraphicSettingData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		BasicGraphicFunctionIds = new EFunction[3]
		{
			EFunction.BRIGHTNESS,
			EFunction.Saturation,
			EFunction.Contrast
		};
	}

	public static void ResetStaticDefaultValue()
	{
		BasicGraphicFunctionIds = null;
	}

	private static BasicGraphicSettingSliderData? CreateBasicGraphicSettingSliderData(MenuData metaData)
	{
		return metaData.FunctionId switch
		{
			EFunction.BRIGHTNESS => (BasicGraphicSettingSliderData?)new BasicGraphicSettingSliderBrightnessData(metaData), 
			EFunction.Saturation => new BasicGraphicSettingSliderSaturationData(metaData), 
			EFunction.Contrast => new BasicGraphicSettingSliderContrastData(metaData), 
			_ => null, 
		};
	}

	public static List<BasicGraphicSettingSliderData> GetBasicGraphicSettingSliderDataList()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		List<BasicGraphicSettingSliderData> list = new List<BasicGraphicSettingSliderData>();
		EFunction[] basicGraphicFunctionIds = BasicGraphicFunctionIds;
		foreach (EFunction key in basicGraphicFunctionIds)
		{
			if (!GameSettingsManager.Instance.ValidApplyConfigMap.TryGetValue(key, out var value))
			{
				continue;
			}
			MenuData menuData = new MenuData(value);
			if (menuData != null)
			{
				BasicGraphicSettingSliderData basicGraphicSettingSliderData = CreateBasicGraphicSettingSliderData(menuData);
				if (basicGraphicSettingSliderData != null)
				{
					list.Add(basicGraphicSettingSliderData);
				}
			}
		}
		return list;
	}
}
