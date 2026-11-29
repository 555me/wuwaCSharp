using System;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineReplayRun
{
	public readonly ComboTimelineRuntimeData RuntimeData;

	public readonly ComboTimelineReplaySession Session;

	public readonly ComboTimelineReplayParameters Parameters;

	public readonly ComboTimelineReplayTimeControl TimeControl = new ComboTimelineReplayTimeControl();

	public EComboTimelineRollbackState RollbackState;

	public int TargetSegmentIndex = -1;

	public int EnteredSegmentIndex = -1;

	public int LastCompletedOperationId = -1;

	private Action? OnFinished;

	public ComboTimelineReplayPrepareFlow? PrepareFlow { get; private set; }

	public bool IsFastForward
	{
		get
		{
			if (RollbackState != EComboTimelineRollbackState.FastForward)
			{
				return RollbackState == EComboTimelineRollbackState.ManualFastForward;
			}
			return true;
		}
	}

	public ComboTimelineReplayRun(ComboTimelineRuntimeData runtimeData, ComboTimelineReplaySession session, ComboTimelineReplayParameters parameters, Action? onFinished = null)
	{
		RuntimeData = runtimeData;
		Session = session;
		Parameters = parameters;
		OnFinished = onFinished;
	}

	internal Action? TakeFinishedCallback()
	{
		Action? onFinished = OnFinished;
		OnFinished = null;
		return onFinished;
	}

	public void SetPrepareFlow(ComboTimelineReplayPrepareFlow prepareFlow)
	{
		PrepareFlow = prepareFlow;
	}

	public void DisposePrepareFlow()
	{
		ComboTimelineReplayPrepareFlow? prepareFlow = PrepareFlow;
		PrepareFlow = null;
		prepareFlow?.Dispose();
	}
}
