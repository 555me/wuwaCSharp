using System;
using System.Collections.Generic;
using CSharpScript.Typing;

namespace CSharpScript.Game.Module.PerformanceExceed;

[Controller(0)]
public class PerfExceedFramework : ControllerBase
{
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
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		if (!PerfExceedDefaults.IsEnabled)
		{
			return true;
		}
		PerfExceedSubMetric[] values = Enum.GetValues<PerfExceedSubMetric>();
		foreach (PerfExceedSubMetric perfExceedSubMetric in values)
		{
			StateMachines[perfExceedSubMetric] = new PerfExceedStateMachine(perfExceedSubMetric, PerfExceedThresholds.GetThreshold(perfExceedSubMetric));
		}
		SampleTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnSampleTick, 500f, 1f, (Stat)null, "PerfExceedSampling", true);
		if (SampleTimer == null)
		{
			Log.Instance.Error((ELogModule)140, (ELogAuthor)37, "PerfExceed采样定时器创建失败", new ReadOnlySpan<(string, object)>(("intervalMs", (object)500)));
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
		StopSampling();
		Reporter.Clear();
		return true;
	}

	private void StopSampling()
	{
		if (SampleTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(SampleTimer);
			SampleTimer = null;
		}
	}

	private void OnSampleTick(float _)
	{
		if (!PerfExceedDefaults.IsEnabled)
		{
			return;
		}
		if (PerfExceedReporter.IsIgnoredMap(GameModeModel.Instance.MapPath))
		{
			foreach (PerfExceedStateMachine value in StateMachines.Values)
			{
				value.ResetContinuity();
			}
			return;
		}
		if (!SessionLimiter.CanReport)
		{
			StopSampling();
			return;
		}
		PerfExceedSample perfExceedSample;
		try
		{
			perfExceedSample = Provider.Sample();
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)140, (ELogAuthor)37, "PerfExceed采样异常", ex, default(ReadOnlySpan<(string, object)>));
			perfExceedSample = null;
		}
		if (!LoggedFirstSample && perfExceedSample != null)
		{
			LoggedFirstSample = true;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("totalActive", perfExceedSample.TotalActive);
			buffer[1] = ("totalScalability", perfExceedSample.TotalScalability);
			buffer[2] = ("totalParticles", perfExceedSample.TotalParticles);
			buffer[3] = ("totalEmitters", perfExceedSample.TotalEmitters);
			instance.Info((ELogModule)140, (ELogAuthor)37, "PerfExceed首次采样完成", (ReadOnlySpan<(string, object)>)buffer);
		}
		UpdateAndReport(KuroTime.GetMilliseconds64(), perfExceedSample);
		if (!SessionLimiter.CanReport)
		{
			StopSampling();
		}
	}

	private void UpdateAndReport(double nowMs, PerfExceedSample? sample)
	{
		PerfExceedSample perfExceedSample = null;
		bool flag = false;
		foreach (KeyValuePair<PerfExceedSubMetric, PerfExceedStateMachine> stateMachine in StateMachines)
		{
			PerfExceedSubMetric key = stateMachine.Key;
			PerfExceedStateMachine value = stateMachine.Value;
			value.UpdateTotals(nowMs, sample, SessionLimiter.CanReport);
			if (!value.NeedsReportDetails)
			{
				continue;
			}
			try
			{
				if (!flag)
				{
					flag = true;
					perfExceedSample = NiagaraMetricProvider.CaptureDetails();
				}
			}
			catch (Exception ex)
			{
				Log.Instance.ErrorWithStack((ELogModule)140, (ELogAuthor)37, "PerfExceed明细采样异常", ex, default(ReadOnlySpan<(string, object)>));
				continue;
			}
			if (perfExceedSample != null)
			{
				Report(key, value, perfExceedSample);
			}
		}
	}

	private void Report(PerfExceedSubMetric metric, PerfExceedStateMachine stateMachine, PerfExceedSample sample)
	{
		bool flag = false;
		try
		{
			stateMachine.PrepareReport(sample.GetTopAssetIds(metric, 3));
			if (!stateMachine.HasReportEvent)
			{
				return;
			}
			PerfExceedPayload payload = NiagaraMetricProvider.BuildPayloadFromSample(sample, metric);
			flag = Reporter.Report(metric, payload, stateMachine.ExceedDurationMs);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)140, (ELogAuthor)37, "PerfExceed组装/上报异常", ex, default(ReadOnlySpan<(string, object)>));
		}
		if (flag)
		{
			SessionLimiter.OnReported();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("metric", metric.ToString());
			buffer[1] = ("key", stateMachine.LastReportedKey);
			buffer[2] = ("sessionRemaining", SessionLimiter.Remaining);
			instance.Info((ELogModule)140, (ELogAuthor)37, "PerfExceed已提交SDK", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			stateMachine.RollbackLastReport();
		}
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
