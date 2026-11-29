using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public class DartsUiFeedbackCoordinator
{
	private DartsPresentationTask? ActiveBlockingTask;

	private readonly float TaskTimeoutSeconds;

	public DartsUiFeedbackCoordinator(float taskTimeoutSeconds)
	{
		TaskTimeoutSeconds = taskTimeoutSeconds;
	}

	public DartsPresentationTask PlayTurnReady(int round, EDartsSide side)
	{
		return ReplaceBlockingTask(GetMainView()?.PlayRoundTips(round, side, TaskTimeoutSeconds));
	}

	public DartsPresentationTask PlayTurnExchange(int round, EDartsSide from, EDartsSide to)
	{
		return ReplaceBlockingTask(null);
	}

	public DartsPresentationTask PlayTurnSummary(DartsTurnSummary summary)
	{
		if (summary.SpecialScore == EDartsSpecialTurnScore.None)
		{
			return DartsPresentationTask.CompletedTask();
		}
		return ReplaceBlockingTask(GetMainView()?.PlaySpecialScoreTips(summary.Side, summary.AppliedTotal, summary.SpecialScore, TaskTimeoutSeconds));
	}

	public void SetPlayerThrowUiVisible(bool visible)
	{
		GetMainView()?.SetPlayerThrowUiVisible(visible);
	}

	public DartsPresentationTask PlayThrowFeedback(DartsPendingThrowResult pending)
	{
		return GetMainView()?.PlayThrowFeedback(pending, TaskTimeoutSeconds) ?? ResourceMissingTask();
	}

	public void StartCommittedFeedback(DartsThrowRecord record)
	{
		GetMainView()?.ApplyCommittedFeedback(record);
	}

	public void CancelThrowFeedback()
	{
		GetMainView()?.CancelThrowFeedback();
	}

	public void CancelAll()
	{
		ActiveBlockingTask?.Cancel();
		ActiveBlockingTask = null;
		GetMainView()?.CancelFeedback();
	}

	private DartsPresentationTask ReplaceBlockingTask(DartsPresentationTask? task)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		ActiveBlockingTask?.Cancel();
		if (task != null)
		{
			ActiveBlockingTask = task;
			return task;
		}
		DartsPresentationTask dartsPresentationTask = new DartsPresentationTask();
		dartsPresentationTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
		ActiveBlockingTask = dartsPresentationTask;
		return dartsPresentationTask;
	}

	private static DartsPresentationTask ResourceMissingTask()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		DartsPresentationTask dartsPresentationTask = new DartsPresentationTask();
		dartsPresentationTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
		return dartsPresentationTask;
	}

	private DartsMainView? GetMainView()
	{
		if (!(UiManager.Instance.GetViewByName(EUiViewName.DartsMainView) is DartsMainView result))
		{
			return null;
		}
		return result;
	}
}
