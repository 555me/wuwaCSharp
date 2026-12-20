using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class TimeOfDayModel : ModelBase
{
	private readonly TodDayTime GameTimeInternal = new TodDayTime();

	private double LastCacheRecordTime;

	private float TimeScaleInternal = 1f;

	private float OldTimeScaleInternal = 1f;

	public bool FreezeTimeScale;

	public string? PlayerAccount;

	public TimeOfDaySecondItemSt? CurrentSelectTimeItemSt;

	private double CurrentCachedSecondInternal;

	private double CurrentDay;

	private double PassSceneTime;

	private bool? IsClientState;

	public bool TimeRunLockStateClient;

	public bool TimeRunLockStateServer;

	public bool TimeSyncLockStateClient;

	public bool TimeSyncLockStateServer;

	private static TimeOfDayModel? _Instance;

	public TodDayTime GameTime => GameTimeInternal;

	public bool TimeRunLockState
	{
		get
		{
			if (!IsClientState.HasValue || !IsClientState.Value)
			{
				return TimeRunLockStateServer;
			}
			return TimeRunLockStateClient;
		}
	}

	public bool TimeSynLockState
	{
		get
		{
			if (!IsClientState.HasValue || !IsClientState.Value)
			{
				return TimeSyncLockStateServer;
			}
			return TimeSyncLockStateClient;
		}
	}

	public float OldTimeScale => OldTimeScaleInternal;

	public float TimeScale => TimeScaleInternal;

	public static TimeOfDayModel Instance => _Instance;

	public void SetTimeRunLockStateClient(bool state, bool needNotifyTs = true)
	{
		TimeRunLockStateClient = state;
		if (needNotifyTs)
		{
			EventSystem.Instance.Emit(EEventName.CsRequestLockTimeRunStateClient, state);
		}
	}

	public void SetTimeSyncLockStateClient(bool state, bool needNotifyTs = true)
	{
		TimeSyncLockStateClient = state;
		if (needNotifyTs)
		{
			EventSystem.Instance.Emit(EEventName.CsRequestLockTimeSyncLockStateClient, state);
		}
	}

	public double GetPassSceneTime()
	{
		return PassSceneTime;
	}

	public void SetPassSceneTime(double time)
	{
		PassSceneTime = time;
	}

	public void SetTimeScale(float value, bool needNotifyTs = true)
	{
		if (!FreezeTimeScale && !(value < 0f))
		{
			OldTimeScaleInternal = TimeScaleInternal;
			TimeScaleInternal = value;
			if (needNotifyTs)
			{
				EventSystem.Instance.Emit(EEventName.CsRequestSetTimeScale, value);
			}
		}
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public void CacheTimeRecords()
	{
		CurrentCachedSecondInternal = GameTime.Second;
		LastCacheRecordTime = Time.Instance.Now;
	}

	public bool CheckCanCacheRecord()
	{
		if (LastCacheRecordTime == 0.0)
		{
			return true;
		}
		if (Time.Instance.Now - LastCacheRecordTime < 120000.0)
		{
			return false;
		}
		return true;
	}

	public bool IsCurrentTimePassedNormally()
	{
		if (CurrentCachedSecondInternal == 0.0)
		{
			return GameTime.Second >= 86280.0;
		}
		if (GameTime.Second < 120.0)
		{
			if (!(CurrentCachedSecondInternal >= 86280.0 + GameTime.Second))
			{
				return CurrentCachedSecondInternal <= GameTime.Second;
			}
			return true;
		}
		if (GameTime.Second - CurrentCachedSecondInternal > 0.0)
		{
			return GameTime.Second - CurrentCachedSecondInternal < 120.0;
		}
		return false;
	}

	public TimeOfDaySecondItemSt[] GetTimeOfDayShowData()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		List<TimeOfDaySecondItemSt> list = new List<TimeOfDaySecondItemSt>();
		Nullable config = TimeOfDayConfig.Instance.GetConfig();
		TimeOfDay value = config.Value;
		int timePresetLength = value.TimePresetLength;
		int num = 0;
		double second = GameTime.Second;
		IReadOnlyList<DaySelectPreset> dayTimeChangePresets = TimeOfDayConfig.Instance.GetDayTimeChangePresets();
		for (int i = 0; i < dayTimeChangePresets.Count; i++)
		{
			for (int j = 0; j < timePresetLength; j++)
			{
				value = config.Value;
				Nullable val = value.TimePreset(j);
				DaySelectPreset val2 = dayTimeChangePresets[i];
				DicIntString value2;
				if (val2.ChangeDayNum == 0)
				{
					value2 = val.Value;
					if (second > (double)value2.Key)
					{
						continue;
					}
				}
				TimeOfDaySecondItemSt timeOfDaySecondItemSt = new TimeOfDaySecondItemSt();
				timeOfDaySecondItemSt.Id = num;
				timeOfDaySecondItemSt.ChangeDayIndex = i;
				value2 = val.Value;
				timeOfDaySecondItemSt.SetTime = value2.Key;
				val2 = dayTimeChangePresets[i];
				timeOfDaySecondItemSt.ShowName = ConfigMultiTextLang.GetLocalTextNew(val2.Title, (string)null);
				list.Add(timeOfDaySecondItemSt);
				num++;
			}
		}
		return list.ToArray();
	}

	public void SetCurrentDay(double day)
	{
		_ = CurrentDay;
		CurrentDay = day;
	}

	public double GetCurrentDay()
	{
		return CurrentDay;
	}

	public void SetUseClientLockState(bool enable)
	{
		IsClientState = enable;
		Log.Instance.Info((ELogModule)94, (ELogAuthor)27, "使用客户端时间锁定状态", new ReadOnlySpan<(string, object)>(("enable", (object)enable)));
	}

	public static TimeOfDayModel GetOrCreateInstance()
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
		_Instance = new TimeOfDayModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TimeOfDayModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
