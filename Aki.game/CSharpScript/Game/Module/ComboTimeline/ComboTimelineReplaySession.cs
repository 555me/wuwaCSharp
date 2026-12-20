using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineReplaySession
{
	private readonly ComboTimelineRuntimeData RuntimeData;

	private ComboTimelinePlaybackProgress Progress;

	public EReplayPhase Phase => Progress.Phase;

	public int BlockedFailureCount => Progress.BlockedFailureCount;

	public ComboTimelineReplaySession(ComboTimelineRuntimeData runtimeData, ComboTimelinePlaybackProgress progress)
	{
		RuntimeData = runtimeData;
		Progress = progress;
	}

	public void ReplaceProgress(ComboTimelinePlaybackProgress progress)
	{
		Progress = progress;
	}

	public void BeginReplaying(double nowMs)
	{
		Progress.Phase = EReplayPhase.Replaying;
		Progress.PlaybackStartNowMs = nowMs;
		Progress.PauseStartedNowMs = 0.0;
		Progress.CurrentFrame = Progress.StartFrame;
		Progress.BlockedOperation = null;
		Progress.BlockedFailureCount = 0;
		Progress.BlockedTimeoutReported = false;
		Progress.TimelineExhausted = false;
	}

	public bool Pause(double nowMs)
	{
		if (Progress.Phase != EReplayPhase.Replaying)
		{
			return false;
		}
		CurrentFrame(nowMs);
		Progress.PauseStartedNowMs = nowMs;
		Progress.Phase = EReplayPhase.Paused;
		return true;
	}

	public bool Resume(double nowMs)
	{
		if (Progress.Phase != EReplayPhase.Paused)
		{
			return false;
		}
		double num = nowMs - Progress.PauseStartedNowMs;
		Progress.PlaybackStartNowMs += num;
		if (Progress.BlockedOperation != null)
		{
			Progress.BlockedSinceNowMs += num;
		}
		Progress.PauseStartedNowMs = 0.0;
		Progress.Phase = EReplayPhase.Replaying;
		return true;
	}

	public int CurrentFrame(double nowMs)
	{
		if (Progress.Phase == EReplayPhase.Paused)
		{
			return Progress.CurrentFrame;
		}
		if (Progress.BlockedOperation != null)
		{
			Progress.CurrentFrame = Progress.BlockedOperation.Frame;
			return Progress.CurrentFrame;
		}
		int num = (int)Math.Round((nowMs - Progress.PlaybackStartNowMs) / 16.666666666666668, MidpointRounding.AwayFromZero);
		Progress.CurrentFrame = Progress.StartFrame + num;
		return Progress.CurrentFrame;
	}

	public bool TryTakeNextDue(double nowMs, out ComboTimelineReplayOperation? operation)
	{
		operation = null;
		if (Progress.Phase != EReplayPhase.Replaying || Progress.BlockedOperation != null || Progress.TimelineExhausted)
		{
			return false;
		}
		int num = CurrentFrame(nowMs);
		IReadOnlyList<ComboTimelineReplayOperation> replayOperations = RuntimeData.ReplayOperations;
		if (Progress.NextOperationIndex >= replayOperations.Count)
		{
			Progress.TimelineExhausted = true;
			return false;
		}
		ComboTimelineReplayOperation comboTimelineReplayOperation = replayOperations[Progress.NextOperationIndex];
		if (comboTimelineReplayOperation.Frame > num)
		{
			return false;
		}
		Progress.NextOperationIndex++;
		operation = comboTimelineReplayOperation;
		return true;
	}

	public bool TryGetBlocked(out ComboTimelineReplayOperation? operation)
	{
		operation = Progress.BlockedOperation;
		return operation != null;
	}

	public void Block(ComboTimelineReplayOperation operation, double nowMs)
	{
		Progress.BlockedOperation = operation;
		Progress.CurrentFrame = operation.Frame;
		Progress.BlockedSinceNowMs = nowMs;
		Progress.BlockedFailureCount = 1;
		Progress.BlockedTimeoutReported = false;
	}

	public void MarkBlockedRetryFailed()
	{
		Progress.BlockedFailureCount++;
	}

	public bool TryMarkBlockedTimeout(double nowMs)
	{
		if (Progress.Phase != EReplayPhase.Replaying || Progress.BlockedOperation == null || Progress.BlockedTimeoutReported || GetBlockedElapsedMs(nowMs) < 15000)
		{
			return false;
		}
		Progress.BlockedTimeoutReported = true;
		return true;
	}

	public int GetBlockedElapsedMs(double nowMs)
	{
		if (Progress.Phase == EReplayPhase.Paused)
		{
			nowMs = Progress.PauseStartedNowMs;
		}
		if (Progress.BlockedOperation == null)
		{
			return 0;
		}
		return (int)(nowMs - Progress.BlockedSinceNowMs);
	}

	public void CompleteBlocked(double nowMs)
	{
		ComboTimelineReplayOperation blockedOperation = Progress.BlockedOperation;
		if (blockedOperation != null)
		{
			int num = blockedOperation.Frame - Progress.StartFrame;
			Progress.PlaybackStartNowMs = nowMs - (double)num * 16.666666666666668;
			Progress.CurrentFrame = blockedOperation.Frame;
			Progress.BlockedOperation = null;
			Progress.BlockedFailureCount = 0;
			Progress.BlockedTimeoutReported = false;
		}
	}

	public bool CheckFinished()
	{
		if (Progress.Phase != EReplayPhase.Replaying || !Progress.TimelineExhausted || Progress.BlockedOperation != null)
		{
			return false;
		}
		Progress.Phase = EReplayPhase.Finished;
		return true;
	}
}
