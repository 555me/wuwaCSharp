using System;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.ComboTimeline;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class PlaybackShowTimelineBehaviorNode(int nodeId) : TickBehaviorNode(nodeId)
{
	private string ShowTimelineFileName = "";

	private ComboTimelineReplayRun? ReplayRun;

	private int RunGeneration;

	private int SubmitGeneration;

	private bool ReplayFinished;

	private bool SubmitSuccess;

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		if (base.OnCreate(nodeConfig))
		{
			IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
			if (val != null)
			{
				IQuestCondition condition = val.Condition;
				IPlaybackShowTimelineQuestCondition val2 = (IPlaybackShowTimelineQuestCondition)(object)((condition is IPlaybackShowTimelineQuestCondition) ? condition : null);
				if (val2 != null)
				{
					ShowTimelineFileName = val2.ShowTimelineFileName;
					IntervalTime = 1000f;
					return true;
				}
			}
		}
		return false;
	}

	protected override void OnStart(ENodeStatusUpdateReason reason)
	{
		StopOwnedReplay();
		RemoveTimer();
		base.OnStart(reason);
		int generation = RunGeneration;
		if (!ComboTimelineReplayController.Start(ShowTimelineFileName, out ReplayRun, () =>
		{
			OnReplayFinished(generation);
		}))
		{
			RemoveTimer();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("TreeIncId", TreeIncId);
			buffer[1] = ("NodeId", NodeId);
			buffer[2] = ("FileId", ShowTimelineFileName);
			instance.Error((ELogModule)157, (ELogAuthor)96, "[PlaybackShowTimeline] 演示序列启动失败", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	protected override void OnEnd(bool bFinished)
	{
		StopOwnedReplay();
		base.OnEnd(bFinished);
	}

	protected override void OnDestroy()
	{
		StopOwnedReplay();
		RemoveTimer();
		base.OnDestroy();
	}

	private void StopOwnedReplay()
	{
		RunGeneration++;
		ReplayFinished = false;
		SubmitSuccess = false;
		ComboTimelineReplayRun replayRun = ReplayRun;
		ReplayRun = null;
		if (replayRun != null)
		{
			ComboTimelineReplayController.Stop(replayRun);
		}
	}

	private void OnReplayFinished(int generation)
	{
		if (generation == RunGeneration && InProgress && Blackboard != null && Context != null)
		{
			ReplayRun = null;
			ReplayFinished = true;
			TrySubmitReplay();
		}
	}

	protected override void OnTick(float delta)
	{
		TrySubmitReplay();
	}

	private void TrySubmitReplay()
	{
		if (ReplayFinished && InProgress && !SubmitSuccess)
		{
			SubmitNode();
		}
	}

	protected override void OnBeforeSubmit()
	{
		SubmitGeneration = RunGeneration;
		base.OnBeforeSubmit();
	}

	protected override void OnAfterSubmit(bool submitSuccess)
	{
		base.OnAfterSubmit(submitSuccess);
		if (SubmitGeneration == RunGeneration)
		{
			SubmitSuccess = submitSuccess;
			if (submitSuccess)
			{
				RemoveTimer();
			}
		}
	}
}
