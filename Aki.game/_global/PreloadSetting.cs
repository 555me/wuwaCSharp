using System;

public class PreloadSetting : IStaticVariableResetter
{
	private static PreloadSetting? _default;

	private static bool UseNewPreloadInternal;

	public static bool LoadAllPreloadData;

	public static PreloadSetting Default => _default;

	public static bool UseNewPreload => UseNewPreloadInternal;

	static PreloadSetting()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void SetUseNewPreload(bool value)
	{
		UseNewPreloadInternal = value;
	}

	public static void CreateStaticDefaultValue()
	{
		_default = new PreloadSetting();
		UseNewPreloadInternal = true;
		LoadAllPreloadData = false;
	}

	public static void ResetStaticDefaultValue()
	{
		_default = null;
		UseNewPreloadInternal = true;
		LoadAllPreloadData = false;
	}
}
