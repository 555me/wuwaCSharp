using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Module.Skin;

[Config(0)]
public class UiRoleCameraConfig : ConfigBase
{
	private static UiRoleCameraConfig? _Instance;

	public static UiRoleCameraConfig Instance => _Instance;

	public SUiRoleCameraSetting? GetRoleCameraConfig(string rowName)
	{
		DataTableUtil.TryGetDataTableRowStruct<SUiRoleCameraSetting>(EDataTable.UiRoleCameraSettings, rowName, out SUiRoleCameraSetting? value);
		return value;
	}

	public SUiRoleCameraSetting? GetRoleCameraConfigBySkin(string rowName, int skinId)
	{
		return GetRoleCameraConfig(GetOverrideRowName(rowName, skinId));
	}

	private string GetOverrideRowName(string rowName, int skinId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (skinId <= 0)
		{
			return rowName;
		}
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(skinId);
		if (!roleSkinConfig.HasValue)
		{
			return rowName;
		}
		RoleSkin value = roleSkinConfig.Value;
		int uiCameraSettingOverridesLength = value.UiCameraSettingOverridesLength;
		for (int i = 0; i < uiCameraSettingOverridesLength; i++)
		{
			value = roleSkinConfig.Value;
			Nullable val = value.UiCameraSettingOverrides(i);
			if (val.HasValue)
			{
				DicStringString value2 = val.Value;
				if (!(value2.Key != rowName))
				{
					value2 = val.Value;
					string value3 = value2.Value;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("皮肤Id", skinId);
					buffer[1] = ("原配置行", rowName);
					buffer[2] = ("替换为", value3);
					instance.Info((ELogModule)67, (ELogAuthor)98, "相机配置按皮肤替换", (ReadOnlySpan<(string, object)>)buffer);
					return value3;
				}
			}
		}
		return rowName;
	}

	public SUiRoleCameraSetting? GetDefaultRoleCameraConfig()
	{
		return GetRoleCameraConfig("默认");
	}

	public SUiRoleCameraOffsetSetting? GetRoleCameraOffsetConfig(string roleBody)
	{
		DataTableUtil.TryGetDataTableRowStruct<SUiRoleCameraOffsetSetting>(EDataTable.UiRoleCameraOffsetSettings, roleBody, out SUiRoleCameraOffsetSetting? value);
		return value;
	}

	public static UiRoleCameraConfig GetOrCreateInstance()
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
		_Instance = new UiRoleCameraConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UiRoleCameraConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
