using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public abstract class DartsPresentationAdapter
{
	public abstract DartsPresentationTask Show(DartsCancellationToken token);

	public abstract void Tick(float deltaSeconds);

	public abstract DartsPresentationTask RebuildBoardGeometry(DartsCancellationToken token);

	public abstract void RenderDebug(DartsMatchState snapshot);

	public virtual void RenderOpponentAiPlan(DartsTurnPlan plan)
	{
	}

	public virtual void UpdateOpponentAiAction(int actionIndex, bool completed)
	{
	}

	public abstract DartsPresentationTask PreparePlayScene(DartsCancellationToken token);

	public abstract DartsPresentationTask PlayGreeting(DartsCancellationToken token);

	public abstract DartsPresentationTask PlayTurnReady(EDartsSide side, DartsCancellationToken token);

	public abstract void SetPlayerThrowUiVisible(bool visible);

	public abstract DartsPresentationTask PlayThrowUiFeedback(DartsPendingThrowResult pending);

	public abstract DartsPresentationTask<EDartsDartHitKind> PlayThrowDartActor(DartsPendingThrowResult pending, DartsCancellationToken token);

	public virtual DartsPresentationTask<DartsActionPlaybackResult> PlayThrowDartActorBatch(DartsActionPlan action, DartsCancellationToken token, Action<DartsProjectilePlaybackResult> onProjectileCompleted)
	{
		DartsPresentationTask<DartsActionPlaybackResult> dartsPresentationTask = new DartsPresentationTask<DartsActionPlaybackResult>();
		dartsPresentationTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing, new DartsActionPlaybackResult
		{
			Reason = EDartsPresentationCompletionReason.ResourceMissing,
			Started = false,
			CompletedProjectileCount = 0
		});
		return dartsPresentationTask;
	}

	public abstract void ShowVirtualHit(DartsPendingThrowResult pending);

	public abstract void StartCommittedFeedback(DartsThrowRecord record);

	public virtual void RecycleTurnDarts(EDartsProjectileRecycleMode mode)
	{
	}

	public abstract DartsPresentationTask PlayTurnSummary(DartsTurnSummary summary, DartsCancellationToken token);

	public abstract DartsPresentationTask PlayTurnExchange(EDartsSide from, EDartsSide to, DartsCancellationToken token);

	public virtual DartsPresentationTask PlayOpponentEntrance(DartsCancellationToken token)
	{
		return CreateOptionalPresentationMissingTask();
	}

	public virtual DartsPresentationTask PlayPlayerExchangeTurn(DartsCancellationToken token)
	{
		return CreateOptionalPresentationMissingTask();
	}

	public virtual DartsPresentationTask PlayPlayerCheckout(DartsCancellationToken token)
	{
		return CreateOptionalPresentationMissingTask();
	}

	public abstract DartsPresentationTask PlaySettlement(DartsFinishPayload payload, DartsCancellationToken token);

	public abstract void OpenSettlementUiOnce(DartsFinishPayload payload);

	public abstract void ShowError(List<string> errors);

	public abstract void CancelAll();

	public abstract void Destroy();

	private static DartsPresentationTask CreateOptionalPresentationMissingTask()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		DartsPresentationTask dartsPresentationTask = new DartsPresentationTask();
		dartsPresentationTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
		return dartsPresentationTask;
	}
}
