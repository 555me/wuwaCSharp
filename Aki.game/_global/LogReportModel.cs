using System;
using System.Collections.Generic;
using UnrealEngine;

[Model(0)]
public class LogReportModel : ModelBase
{
	private const int RECORD_HANG_UP_OFFSET = 30;

	private double LastOperateTime;

	private double HangUpTimeInternal;

	private readonly Dictionary<string, double> HangUpRecord = new Dictionary<string, double>();

	private readonly Dictionary<string, AssemblyLogData> TimerAssemblyLogDataMap = new Dictionary<string, AssemblyLogData>();

	private static LogReportModel? _Instance;

	public double HangUpTime => HangUpTimeInternal;

	public static LogReportModel Instance => _Instance;

	protected override bool OnInit()
	{
		TimerAssemblyLogDataMap.Add("1012", new ExploreToolAssemblyLogData("1001"));
		TimerAssemblyLogDataMap.Add("1013", new ExploreToolAssemblyLogData("1003"));
		TimerAssemblyLogDataMap.Add("1014", new ExploreToolAssemblyLogData("1004"));
		TimerAssemblyLogDataMap.Add("1025", new ExploreToolAssemblyLogData("1013"));
		return true;
	}

	public void RecordOperateTime(bool isCheck = false, string key = "", double value = 0.0)
	{
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		if (LastOperateTime == 0.0)
		{
			LastOperateTime = serverTimeStamp;
		}
		if (isCheck && !string.IsNullOrEmpty(key))
		{
			if (HangUpRecord.TryGetValue(key, out var value2) && value2 == value)
			{
				return;
			}
			HangUpRecord[key] = value;
		}
		double num = (serverTimeStamp - LastOperateTime) * TimeUtil.Instance.Millisecond;
		if (num > 30.0)
		{
			HangUpTimeInternal += num;
			HangUpTimeLogData hangUpTimeLogData = new HangUpTimeLogData();
			hangUpTimeLogData.f_hang_up_time = num.ToString();
			LogReportController.Instance.LogReport(hangUpTimeLogData);
		}
		LastOperateTime = serverTimeStamp;
	}

	public void SetTimerAssemblyLogData(string eventId, AssemblyLogData assemblyLogData)
	{
		TimerAssemblyLogDataMap[eventId] = assemblyLogData;
	}

	public AssemblyLogData? GetTimerAssemblyLogData(string eventId)
	{
		return TimerAssemblyLogDataMap.GetValueOrDefault(eventId);
	}

	public ICollection<AssemblyLogData> GetAllTimerAssemblyLogData()
	{
		return TimerAssemblyLogDataMap.Values;
	}

	public PresetProperties GetPresetProperties()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		PresetProperties presetProperties = new PresetProperties
		{
			system_language = UKismetInternationalizationLibrary.GetCurrentLanguage(),
			os_version = UKuroStaticLibrary.GetOSVersion(),
			device_id = UThinkingAnalytics.GetDeviceId(0)
		};
		FVector2D gameResolution = UKuroRenderingRuntimeBPPluginBPLibrary.GetGameResolution();
		presetProperties.screen_height = gameResolution.Y.ToString();
		presetProperties.screen_width = gameResolution.X.ToString();
		return presetProperties;
	}

	public static LogReportModel GetOrCreateInstance()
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
		_Instance = new LogReportModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LogReportModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
