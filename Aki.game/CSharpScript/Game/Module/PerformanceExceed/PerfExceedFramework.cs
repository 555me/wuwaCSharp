using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.PerformanceExceed;

[Controller(0)]
public class PerfExceedFramework : ControllerBase
{
	private const float TIMER_INTERVAL_MS = 500f;

	private readonly NiagaraMetricProvider Provider = new NiagaraMetricProvider();

	private readonly PerfExceedReporter Reporter = new PerfExceedReporter();

	private readonly PerfExceedSessionLimiter SessionLimiter = new PerfExceedSessionLimiter();

	private readonly Dictionary<PerfExceedSubMetric, PerfExceedStateMachine> StateMachines = new Dictionary<PerfExceedSubMetric, PerfExceedStateMachine>();

	private TimerHandle? SampleTimer;

	private bool LoggedFirstSample;

	private static PerfExceedFramework? _Instance;

	public static PerfExceedFramework Instance => _Instance;

	protected override bool OnInit()
	{
		PerfExceedSubMetric[] values = Enum.GetValues<PerfExceedSubMetric>();
		foreach (PerfExceedSubMetric perfExceedSubMetric in values)
		{
			StateMachines[perfExceedSubMetric] = new PerfExceedStateMachine(perfExceedSubMetric, PerfExceedThresholds.GetThreshold(perfExceedSubMetric));
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("sampleIntervalMs", 500);
		buffer[1] = ("sessionLimit", 50);
		instance.Info((ELogModule)140, (ELogAuthor)37, "PerfExceed框架初始化完成", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	protected override bool OnClear()
	{
		if (SampleTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(SampleTimer);
			SampleTimer = null;
		}
		Reporter.Clear();
		return true;
	}

	private void OnSampleTick(float _)
	{
	}

	public static PerfExceedFramework GetOrCreateInstance()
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
		_Instance = new PerfExceedFramework();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PerfExceedFramework()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
