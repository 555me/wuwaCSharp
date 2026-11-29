using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.PerformanceExceed;

public class PerfExceedStateMachine
{
	private enum EState
	{
		Idle,
		Exceeding,
		Reporting
	}

	private readonly int Threshold;

	private readonly PerfExceedSubMetric SubMetric;

	public readonly int TriggerWindowMs;

	public readonly int ReReportIntervalMs;

	public readonly int ReArmDelayMs;

	private EState State;

	private double FirstExceedAtMs = -1.0;

	private double? LastReportOrWindowAtMs;

	private double? FallBelowSinceMs;

	private readonly HashSet<string> ReportedKeys = new HashSet<string>();

	public bool HasReportEvent { get; private set; }

	public double ExceedDurationMs { get; private set; }

	public string? LastReportedKey { get; private set; }

	public int ReportedKeyCount => ReportedKeys.Count;

	public PerfExceedStateMachine(PerfExceedSubMetric subMetric, int threshold, int triggerWindowMs = 2500, int reReportIntervalMs = 60000, int reArmDelayMs = 3000)
	{
		SubMetric = subMetric;
		Threshold = threshold;
		TriggerWindowMs = triggerWindowMs;
		ReReportIntervalMs = reReportIntervalMs;
		ReArmDelayMs = reArmDelayMs;
	}

	public void Update(double nowMs, PerfExceedSample? sample, List<string> top3AssetIds, bool canReport)
	{
		HasReportEvent = false;
		LastReportedKey = null;
		bool num = sample != null && sample.GetValue(SubMetric) > Threshold;
		ExceedDurationMs = ((State != EState.Idle && FirstExceedAtMs >= 0.0) ? (nowMs - FirstExceedAtMs) : 0.0);
		if (!num)
		{
			if (State == EState.Exceeding)
			{
				ResetWindow();
			}
			else
			{
				HandleFallBelow(nowMs);
			}
			return;
		}
		FallBelowSinceMs = null;
		if (State == EState.Idle)
		{
			State = EState.Exceeding;
			FirstExceedAtMs = nowMs;
			LastReportOrWindowAtMs = null;
			return;
		}
		ExceedDurationMs = nowMs - FirstExceedAtMs;
		if (State == EState.Exceeding)
		{
			if (ExceedDurationMs >= (double)TriggerWindowMs)
			{
				TryReport(nowMs, top3AssetIds, canReport);
			}
			return;
		}
		double num2 = LastReportOrWindowAtMs ?? nowMs;
		if (nowMs - num2 >= (double)ReReportIntervalMs)
		{
			TryReport(nowMs, top3AssetIds, canReport);
		}
	}

	private void HandleFallBelow(double nowMs)
	{
		if (State != EState.Idle)
		{
			double valueOrDefault = FallBelowSinceMs.GetValueOrDefault();
			if (!FallBelowSinceMs.HasValue)
			{
				valueOrDefault = nowMs;
				FallBelowSinceMs = valueOrDefault;
			}
			if (nowMs - FallBelowSinceMs >= (double)ReArmDelayMs)
			{
				ResetWindow();
			}
		}
	}

	private void ResetWindow()
	{
		State = EState.Idle;
		FirstExceedAtMs = -1.0;
		LastReportOrWindowAtMs = null;
		FallBelowSinceMs = null;
		ExceedDurationMs = 0.0;
	}

	private void TryReport(double nowMs, List<string> top3AssetIds, bool canReport)
	{
		State = EState.Reporting;
		LastReportOrWindowAtMs = nowMs;
		if (canReport)
		{
			string text = BuildKey(top3AssetIds);
			if (!ReportedKeys.Contains(text))
			{
				ReportedKeys.Add(text);
				HasReportEvent = true;
				LastReportedKey = text;
			}
		}
	}

	private static string BuildKey(List<string> top3AssetIds)
	{
		if (top3AssetIds == null || top3AssetIds.Count == 0)
		{
			return "<none>";
		}
		List<string> list = new List<string>(top3AssetIds);
		list.Sort(StringComparer.Ordinal);
		return string.Join("|", list);
	}

	public void RollbackLastReport()
	{
		if (LastReportedKey != null)
		{
			ReportedKeys.Remove(LastReportedKey);
			LastReportedKey = null;
		}
	}
}
