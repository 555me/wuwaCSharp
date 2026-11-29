using System;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;

namespace CSharpScript.Game.InputSetting;

public class InputKeyUtils
{
	public static string GetGamepadKeyIconPath(string keyName)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable gamepadKeyConfig = InputSettingsConfig.Instance.GetGamepadKeyConfig(keyName);
		if (gamepadKeyConfig.HasValue)
		{
			GamepadKey valueOrDefault = gamepadKeyConfig.GetValueOrDefault();
			if (Info.Instance.IsPsGamepad())
			{
				return valueOrDefault.PsKeyIconPath;
			}
			if (Info.Instance.IsBackBoneGamepad())
			{
				return valueOrDefault.BackBoneKeyIconPath;
			}
			if (Info.Instance.IsNsProGamepad())
			{
				return valueOrDefault.NsKeyIconPath;
			}
			return valueOrDefault.KeyIconPath;
		}
		return "";
	}

	public static string GetGamepadKeyIconPathByType(string keyName, EInputControllerType type)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		Nullable gamepadKeyConfig = InputSettingsConfig.Instance.GetGamepadKeyConfig(keyName);
		if (gamepadKeyConfig.HasValue)
		{
			GamepadKey valueOrDefault = gamepadKeyConfig.GetValueOrDefault();
			if ((int)type == 3 || (int)type == 4)
			{
				return valueOrDefault.PsKeyIconPath;
			}
			if ((int)type == 6)
			{
				return valueOrDefault.BackBoneKeyIconPath;
			}
			if ((int)type == 7)
			{
				return valueOrDefault.NsKeyIconPath;
			}
			if ((int)type == 2)
			{
				return valueOrDefault.KeyIconPath;
			}
			return "";
		}
		return "";
	}

	public static string? GetPcKeyIconPathByCurrentPlatform(string keyName)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Nullable pcKeyConfig = InputSettingsConfig.Instance.GetPcKeyConfig(keyName);
		if (pcKeyConfig.HasValue)
		{
			PcKey valueOrDefault = pcKeyConfig.GetValueOrDefault();
			if ((int)Info.Instance.PlatformType == 4)
			{
				return valueOrDefault.MacKeyIconPath;
			}
			if (InputSettingsManager.Instance.CheckUseFrenchKeyboard && !StringUtils.IsBlank(valueOrDefault.FrenchKeyIconPath))
			{
				return valueOrDefault.FrenchKeyIconPath;
			}
			return LanguageKeyTransUtils.GetKeyTrans(InputSettingsManager.Instance.CurrentDeviceLang).GetPcKeyIconPath(valueOrDefault);
		}
		return null;
	}

	public static EInputControllerType GetLastGamepadEnum()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsPs5Platform())
		{
			return (EInputControllerType)4;
		}
		return LocalStorage.GetGlobal<EInputControllerType>(ELocalStorageGlobalKey.LastGamepadEnum, (EInputControllerType)2);
	}

	public static string ConvertKeyToActionOrAxis(string keyName, bool isActionOrAxis)
	{
		if (isActionOrAxis && keyName == EKey.Gamepad_LeftTriggerAxis)
		{
			return EKey.Gamepad_LeftTrigger;
		}
		if (isActionOrAxis && keyName == EKey.Gamepad_RightTriggerAxis)
		{
			return EKey.Gamepad_RightTrigger;
		}
		if (!isActionOrAxis && keyName == EKey.Gamepad_LeftTrigger)
		{
			return EKey.Gamepad_LeftTriggerAxis;
		}
		if (!isActionOrAxis && keyName == EKey.Gamepad_RightTrigger)
		{
			return EKey.Gamepad_RightTriggerAxis;
		}
		return keyName;
	}
}
