namespace CSharpScript.Launcher.ThinkDataReport;

public class ThinkDataLaunchReporter : Singleton
{
	public const bool ENABLE_THINKING_ANALYTICS = true;

	public const bool ENABLE_KD_ANALYTICS = true;

	public const int EXIT_WAIT_TIME = 1;

	public const int MAX_PENDING_LOG = 1000;

	public const int SEND_HTTP_TIMEOUT = 10000;

	public const int CALIBRATE_INTERVAL = 10;

	public const bool CALIBRATE_STOP_TIMER = true;

	public string ClientVersion = "";

	private static ThinkDataLaunchReporter? _instance;

	public static ThinkDataLaunchReporter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ThinkDataLaunchReporter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void InitializeInstance()
	{
		RealThinkDataLaunchReporter.InitializeInstance();
		RealKRDataLaunchReporter.InitializeInstance();
	}

	public void CalibrateInstanceTime()
	{
		RealThinkDataLaunchReporter.CalibrateInstanceTime();
		RealKRDataLaunchReporter.CalibrateInstanceTime();
	}

	public void Report(string key, string jsonLog)
	{
		RealThinkDataLaunchReporter.Report(key, jsonLog);
		RealKRDataLaunchReporter.Report(key, jsonLog);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ThinkDataLaunchReporter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ThinkDataLaunchReporter()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
