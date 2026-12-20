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

	private double FirstExceedAtMs;

	private double LastReportAttemptAtMs;

	private double? FallBelowSinceMs;

	private readonly HashSet<string> ReportedKeys = new HashSet<string>();

	public bool HasReportEvent => LastReportedKey != null;

	public bool NeedsReportDetails { get; private set; }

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
		UpdateTotals(nowMs, sample, canReport);
		PrepareReport(top3AssetIds);
	}

	public void UpdateTotals(double nowMs, PerfExceedSample? sample, bool canReport)
	{
		NeedsReportDetails = false;
		LastReportedKey = null;
		bool num = sample != null && sample.GetValue(SubMetric) > Threshold;
		ExceedDurationMs = ((State != EState.Idle) ? (nowMs - FirstExceedAtMs) : 0.0);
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
		}
		else if (State == EState.Exceeding)
		{
			if (ExceedDurationMs >= (double)TriggerWindowMs)
			{
				BeginReportAttempt(nowMs, canReport);
			}
		}
		else if (nowMs - LastReportAttemptAtMs >= (double)ReReportIntervalMs)
		{
			BeginReportAttempt(nowMs, canReport);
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
		FirstExceedAtMs = 0.0;
		LastReportAttemptAtMs = 0.0;
		FallBelowSinceMs = null;
		ExceedDurationMs = 0.0;
	}

	public void ResetContinuity()
	{
		ResetWindow();
		NeedsReportDetails = false;
		LastReportedKey = null;
	}

	private void BeginReportAttempt(double nowMs, bool canReport)
	{
		State = EState.Reporting;
		LastReportAttemptAtMs = nowMs;
		NeedsReportDetails = canReport;
	}

	public void PrepareReport(List<string> top3AssetIds)
	{
		if (NeedsReportDetails)
		{
			NeedsReportDetails = false;
			string text = BuildKey(top3AssetIds);
			if (ReportedKeys.Add(text))
			{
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
