using System;
using Aki.Config;

[Config(0)]
public class LogReportConfig : ConfigBase
{
	private static LogReportConfig? _Instance;

	public static LogReportConfig Instance => _Instance;

	public Nullable GetBeginnerGuideConfig(int id)
	{
		Nullable config = ConfigBeginnerGuideById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)140, (ELogAuthor)8, "新手打点表分表BeginnerGuide配置找不到", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public static LogReportConfig GetOrCreateInstance()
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
		_Instance = new LogReportConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LogReportConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
