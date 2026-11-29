using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiCamera;

[Config(0)]
public class UiCameraConfig : ConfigBase
{
	private Dictionary<string, UiCameraMapping>? UiCameraMappingByViewName;

	private Dictionary<string, ChildUiCameraMapping>? ChildUiCameraMappingByViewName;

	private static UiCameraConfig? _Instance;

	public static UiCameraConfig Instance => _Instance;

	public Nullable GetViewConfig(EUiViewName viewName)
	{
		return ConfigUiShowByViewName.GetConfig((string)viewName, true);
	}

	public float GetLoadingCameraAnimationLength()
	{
		return ConfigCommonParamById.GetIntConfig("LoadingViewCameraAnimationLength").GetValueOrDefault();
	}

	public float GetLoadingCameraFocalDistance()
	{
		return ConfigCommonParamById.GetFloatConfig("LoadingViewManualFocusDistance").GetValueOrDefault();
	}

	public float GetLoadingCameraAperture()
	{
		return ConfigCommonParamById.GetFloatConfig("LoadingViewAperture").GetValueOrDefault();
	}

	public SUiCameraAnimationSettings? GetUiCameraAnimationConfig(string handleName)
	{
		return DataTableUtil.GetDataTableRowFromName<SUiCameraAnimationSettings>(EDataTable.UiCameraAnimationSettings, handleName);
	}

	public SUiCameraAnimationBlendSettings? GetUiCameraAnimationBlendData(string blendName)
	{
		return DataTableUtil.GetDataTableRowFromName<SUiCameraAnimationBlendSettings>(EDataTable.UiCameraAnimationBlendSettings, blendName);
	}

	public Nullable GetUiCameraMappingConfig(string viewName)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		EnsureUiCameraMappingCache();
		if (UiCameraMappingByViewName == null || !UiCameraMappingByViewName.TryGetValue(viewName, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetBlendName(string fromViewName, string? toViewName)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiCameraMappingConfig = GetUiCameraMappingConfig(fromViewName);
		if (uiCameraMappingConfig.HasValue)
		{
			return GetBlendName(uiCameraMappingConfig.Value, toViewName);
		}
		Nullable childUiCameraMappingConfig = GetChildUiCameraMappingConfig(fromViewName);
		if (childUiCameraMappingConfig.HasValue)
		{
			return GetBlendName(childUiCameraMappingConfig.Value, toViewName);
		}
		return null;
	}

	public string? GetDefaultHandleName(string viewName)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiCameraMappingConfig = GetUiCameraMappingConfig(viewName);
		if (uiCameraMappingConfig.HasValue)
		{
			UiCameraMapping value = uiCameraMappingConfig.Value;
			return value.DefaultUiCameraSettingsName;
		}
		Nullable childUiCameraMappingConfig = GetChildUiCameraMappingConfig(viewName);
		if (!childUiCameraMappingConfig.HasValue)
		{
			return null;
		}
		ChildUiCameraMapping valueOrDefault = childUiCameraMappingConfig.GetValueOrDefault();
		return valueOrDefault.DefaultUiCameraSettingsName;
	}

	public int GetUiCameraDelayTime(string viewName)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiCameraMappingConfig = GetUiCameraMappingConfig(viewName);
		if (uiCameraMappingConfig.HasValue)
		{
			UiCameraMapping value = uiCameraMappingConfig.Value;
			return value.UiCameraDelayTime;
		}
		Nullable childUiCameraMappingConfig = GetChildUiCameraMappingConfig(viewName);
		if (!childUiCameraMappingConfig.HasValue)
		{
			return 0;
		}
		ChildUiCameraMapping valueOrDefault = childUiCameraMappingConfig.GetValueOrDefault();
		return valueOrDefault.UiCameraDelayTime;
	}

	public EUiCameraAnimationTargetType GetBodyTargetType(string viewName)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiCameraMappingConfig = GetUiCameraMappingConfig(viewName);
		if (uiCameraMappingConfig.HasValue)
		{
			UiCameraMapping value = uiCameraMappingConfig.Value;
			return (EUiCameraAnimationTargetType)value.BodyTargetType;
		}
		Nullable childUiCameraMappingConfig = GetChildUiCameraMappingConfig(viewName);
		if (childUiCameraMappingConfig.HasValue)
		{
			ChildUiCameraMapping value2 = childUiCameraMappingConfig.Value;
			return (EUiCameraAnimationTargetType)value2.BodyTargetType;
		}
		return EUiCameraAnimationTargetType.None;
	}

	public string? GetBodyHandleName(string viewName, string bodyKey)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiCameraMappingConfig = GetUiCameraMappingConfig(viewName);
		DicStringString val2;
		if (uiCameraMappingConfig.HasValue)
		{
			int num = 0;
			while (true)
			{
				int num2 = num;
				UiCameraMapping value = uiCameraMappingConfig.Value;
				if (num2 >= value.BodyCameraSettingsNameMapLength)
				{
					break;
				}
				value = uiCameraMappingConfig.Value;
				Nullable val = value.BodyCameraSettingsNameMap(num);
				object obj;
				if (!val.HasValue)
				{
					obj = null;
				}
				else
				{
					val2 = val.GetValueOrDefault();
					obj = val2.Key;
				}
				if ((string?)obj == bodyKey)
				{
					val2 = val.Value;
					if (!string.IsNullOrEmpty(val2.Value))
					{
						val2 = val.Value;
						return val2.Value;
					}
				}
				num++;
			}
			return null;
		}
		Nullable childUiCameraMappingConfig = GetChildUiCameraMappingConfig(viewName);
		if (!childUiCameraMappingConfig.HasValue)
		{
			return null;
		}
		int num3 = 0;
		while (true)
		{
			int num4 = num3;
			ChildUiCameraMapping value2 = childUiCameraMappingConfig.Value;
			if (num4 >= value2.BodyCameraSettingsNameMapLength)
			{
				break;
			}
			value2 = childUiCameraMappingConfig.Value;
			Nullable val3 = value2.BodyCameraSettingsNameMap(num3);
			object obj2;
			if (!val3.HasValue)
			{
				obj2 = null;
			}
			else
			{
				val2 = val3.GetValueOrDefault();
				obj2 = val2.Key;
			}
			if ((string?)obj2 == bodyKey)
			{
				val2 = val3.Value;
				if (!string.IsNullOrEmpty(val2.Value))
				{
					val2 = val3.Value;
					return val2.Value;
				}
			}
			num3++;
		}
		return null;
	}

	public bool ShouldPlayLoadingCameraAnimation(string viewName)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiCameraMappingConfig = GetUiCameraMappingConfig(viewName);
		if (uiCameraMappingConfig.HasValue)
		{
			UiCameraMapping value = uiCameraMappingConfig.Value;
			return value.BPlayLoadingCameraAnimation;
		}
		Nullable childUiCameraMappingConfig = GetChildUiCameraMappingConfig(viewName);
		if (!childUiCameraMappingConfig.HasValue)
		{
			return false;
		}
		ChildUiCameraMapping valueOrDefault = childUiCameraMappingConfig.GetValueOrDefault();
		return valueOrDefault.BPlayLoadingCameraAnimation;
	}

	private static string? GetBlendName(UiCameraMapping mapping, string? toViewName)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(toViewName))
		{
			for (int i = 0; i < mapping.UiCameraBlendNameMapLength; i++)
			{
				Nullable val = mapping.UiCameraBlendNameMap(i);
				object obj;
				DicStringString val2;
				if (!val.HasValue)
				{
					obj = null;
				}
				else
				{
					val2 = val.GetValueOrDefault();
					obj = val2.Key;
				}
				if ((string?)obj == toViewName)
				{
					val2 = val.Value;
					if (!string.IsNullOrEmpty(val2.Value))
					{
						val2 = val.Value;
						return val2.Value;
					}
				}
			}
		}
		return mapping.DefaultCameraBlendName;
	}

	private static string? GetBlendName(ChildUiCameraMapping mapping, string? toViewName)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(toViewName))
		{
			for (int i = 0; i < mapping.UiCameraBlendNameMapLength; i++)
			{
				Nullable val = mapping.UiCameraBlendNameMap(i);
				object obj;
				DicStringString val2;
				if (!val.HasValue)
				{
					obj = null;
				}
				else
				{
					val2 = val.GetValueOrDefault();
					obj = val2.Key;
				}
				if ((string?)obj == toViewName)
				{
					val2 = val.Value;
					if (!string.IsNullOrEmpty(val2.Value))
					{
						val2 = val.Value;
						return val2.Value;
					}
				}
			}
		}
		return mapping.DefaultCameraBlendName;
	}

	public Nullable GetUiCameraMappingConfigById(int cameraId)
	{
		return ConfigUiCameraMappingById.GetConfig(cameraId, true);
	}

	public Nullable GetChildUiCameraMappingConfig(string viewName)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		EnsureChildUiCameraMappingCache();
		if (ChildUiCameraMappingByViewName == null || !ChildUiCameraMappingByViewName.TryGetValue(viewName, out var value))
		{
			return null;
		}
		return value;
	}

	public IReadOnlyList<UiCameraMapping>? GetAllUiCameraMappingConfig()
	{
		return ConfigUiCameraMappingAll.GetConfigList(true);
	}

	public IReadOnlyList<ChildUiCameraMapping>? GetAllChildUiCameraMappingConfig()
	{
		return ConfigChildUiCameraMappingAll.GetConfigList(true);
	}

	private void EnsureUiCameraMappingCache()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (UiCameraMappingByViewName != null)
		{
			return;
		}
		IReadOnlyList<UiCameraMapping> allUiCameraMappingConfig = GetAllUiCameraMappingConfig();
		if (allUiCameraMappingConfig == null)
		{
			return;
		}
		UiCameraMappingByViewName = new Dictionary<string, UiCameraMapping>(allUiCameraMappingConfig.Count);
		foreach (UiCameraMapping item in allUiCameraMappingConfig)
		{
			UiCameraMapping current = item;
			UiCameraMappingByViewName[current.ViewName] = current;
		}
	}

	private void EnsureChildUiCameraMappingCache()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (ChildUiCameraMappingByViewName != null)
		{
			return;
		}
		IReadOnlyList<ChildUiCameraMapping> allChildUiCameraMappingConfig = GetAllChildUiCameraMappingConfig();
		if (allChildUiCameraMappingConfig == null)
		{
			return;
		}
		ChildUiCameraMappingByViewName = new Dictionary<string, ChildUiCameraMapping>(allChildUiCameraMappingConfig.Count);
		foreach (ChildUiCameraMapping item in allChildUiCameraMappingConfig)
		{
			ChildUiCameraMapping current = item;
			ChildUiCameraMappingByViewName[current.ViewName] = current;
		}
	}

	public static UiCameraConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new UiCameraConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UiCameraConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
