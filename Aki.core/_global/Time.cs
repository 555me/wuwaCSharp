using System;
using CSharpScript.Typing;

public class Time : Singleton
{
	private const float MsToSecond = 0.001f;

	private int FrameInternal;

	private double FrameNowInternal;

	private double FramePlayerTimeInternal;

	private double FrameWorldTimeInternal;

	private double FramePlayerWorldTimeInternal;

	private double FrameFlowTimeInternal;

	private float DeltaTimeMsInternal;

	private double SystemNowInternal;

	private double SystemStart;

	private double ServerTimeStampOffsetInternal;

	private double ServerFlowTimeStampOffsetInternal;

	private double ServerStopTimeStampOffsetInner;

	private double ServerTimeOffsetInternal;

	private double ServerCombatTimeOffsetInternal;

	private float WorldTimeDilationInternal = 1f;

	private float FlowTimeDilationInternal = 1f;

	private float InverseSelfCenteredTimeDilationInternal = 1f;

	public float OriginTimeDilation = 1f;

	public int LastPauseTimeFrame;

	public int LastResumeTimeFrame;

	public double LastServerTime;

	private int AfterTickFrameInternal;

	private static Time? _instance;

	public double ServerTimeStamp => KuroTime.GetMilliseconds64() + ServerTimeStampOffsetInternal;

	public float TimeDilation => WorldTimeDilationInternal;

	public float FlowTimeDilation => FlowTimeDilationInternal;

	public double ServerStopTimeStamp => ServerStopTimeStampOffsetInner + WorldTime + (double)(NetInfo.Instance.RttMs / 2f);

	public float InverseSelfCenteredTimeDilation => InverseSelfCenteredTimeDilationInternal;

	public double ServerFlowTimeStamp => ServerFlowTimeStampOffsetInternal + FlowTime + (double)(NetInfo.Instance.RttMs / 2f);

	public double ServerCombatStopTime => Math.Floor(ServerCombatTimeOffsetInternal + FlowTime + (double)(NetInfo.Instance.RttMs / 2f));

	public double CombatServerTime => (long)Math.Floor(ServerTimeOffsetInternal + Now + (double)(NetInfo.Instance.RttMs / 2f));

	public float DeltaTime => DeltaTimeMsInternal;

	public float DeltaTimeSeconds => DeltaTimeMsInternal * 0.001f;

	public int Frame => FrameInternal;

	public double Now => FrameNowInternal;

	public double NowSeconds => FrameNowInternal * 0.0010000000474974513;

	public double PlayerTime => FramePlayerTimeInternal;

	public double PlayerTimeSeconds => FramePlayerTimeInternal * 0.0010000000474974513;

	public double WorldTime => FrameWorldTimeInternal;

	public double WorldTimeSeconds => FrameWorldTimeInternal * 0.0010000000474974513;

	public double PlayerWorldTime => FramePlayerWorldTimeInternal;

	public double PlayerWorldTimeSeconds => FramePlayerWorldTimeInternal * 0.0010000000474974513;

	public double FlowTime => FrameFlowTimeInternal;

	public double SystemNow => SystemNowInternal;

	public double SystemNowSeconds => SystemNowInternal * 0.0010000000474974513;

	public bool IsAfterPrePhysicTick => AfterTickFrameInternal == Frame;

	public static Time Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new Time();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void SetServerTimeStamp(double serverTimeStampMs)
	{
		double lastServerTime = (ServerTimeStampOffsetInternal = serverTimeStampMs + (double)(NetInfo.Instance.RttMs / 2f) - KuroTime.GetMilliseconds64());
		if (LastServerTime == 0.0)
		{
			LastServerTime = lastServerTime;
		}
	}

	public void SetServerFlowTimeStamp(double flowTimeStampMs)
	{
		ServerFlowTimeStampOffsetInternal = flowTimeStampMs + (double)(NetInfo.Instance.RttMs / 2f) - FlowTime;
	}

	public void SyncTime(double serverTimeStampMs, double flowTimeStampMs, double serverCombatTimeOffsetMs, double serverStopTimeOffsetMs)
	{
		SetServerTimeStamp(serverTimeStampMs);
		SetServerTimeOffset(serverTimeStampMs - Now);
		SetServerStopTimeOffset(serverStopTimeOffsetMs);
		SetServerFlowTimeStamp(flowTimeStampMs);
		ServerCombatTimeOffsetInternal = serverCombatTimeOffsetMs;
	}

	public void SetServerTimeOffset(double serverTimeOffsetMs)
	{
		ServerTimeOffsetInternal = serverTimeOffsetMs;
	}

	public void SetServerStopTimeOffset(double serverStopTimeOffsetMs)
	{
		ServerStopTimeStampOffsetInner = serverStopTimeOffsetMs;
	}

	public void SetTimeDilation(float timeDilation)
	{
		WorldTimeDilationInternal = timeDilation;
	}

	public void SetFlowTimeDilation(float timeDilation)
	{
		FlowTimeDilationInternal = timeDilation;
	}

	public void SetInverseSelfCenteredTimeDilation(float timeDilation)
	{
		InverseSelfCenteredTimeDilationInternal = timeDilation;
	}

	public void AfterTickPriority1(float delta)
	{
		AfterTickFrameInternal = FrameInternal;
	}

	public void Initialize()
	{
		FrameInternal = 0;
		FrameNowInternal = 0.0;
		FrameWorldTimeInternal = 0.0;
		FrameFlowTimeInternal = 0.0;
		DeltaTimeMsInternal = 0f;
		SystemNowInternal = 0.0;
		SystemStart = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		OriginTimeDilation = 1f;
		WorldTimeDilationInternal = 1f;
		FlowTimeDilationInternal = 1f;
	}

	public void Tick(float delta)
	{
		DeltaTimeMsInternal = delta;
		FrameInternal++;
		FrameNowInternal += delta;
		FramePlayerTimeInternal += (double)delta * (double)InverseSelfCenteredTimeDilationInternal;
		FrameWorldTimeInternal += (double)delta * (double)WorldTimeDilationInternal;
		FramePlayerWorldTimeInternal += (double)delta * (double)WorldTimeDilationInternal * (double)InverseSelfCenteredTimeDilationInternal;
		FrameFlowTimeInternal += (double)delta * (double)WorldTimeDilationInternal * (double)FlowTimeDilationInternal;
		SystemNowInternal = (double)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - SystemStart;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Time? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static Time()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
