using System;
using Aki.Config;

[Config(0)]
public class PlatformConfig : ConfigBase
{
	private static PlatformConfig? _Instance;

	public static PlatformConfig Instance => _Instance;

	public Nullable GetDeviceConfigByProductIdAndVendorId(string productIdAndVendorId)
	{
		return ConfigDevicePlatformByPidAndVid.GetConfig(productIdAndVendorId, true);
	}

	public static PlatformConfig GetOrCreateInstance()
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
		_Instance = new PlatformConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlatformConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
