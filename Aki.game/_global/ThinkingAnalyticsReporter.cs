using System;

public class ThinkingAnalyticsReporter : Singleton
{
	private static ThinkingAnalyticsReporter? _instance;

	public static ThinkingAnalyticsReporter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ThinkingAnalyticsReporter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		RealThinkingAnalyticsReporter.Instance.Init();
		RealKRAnalyticsReporter.Instance.Init();
	}

	public void Report(string key, string jsonLog)
	{
		RealThinkingAnalyticsReporter.Instance.Report(key, jsonLog);
		RealKRAnalyticsReporter.Instance.Report(key, jsonLog);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ThinkingAnalyticsReporter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ThinkingAnalyticsReporter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
