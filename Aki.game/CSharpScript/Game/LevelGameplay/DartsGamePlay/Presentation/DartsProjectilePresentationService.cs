using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public sealed class DartsProjectilePresentationService : IDartsProjectileCompletionSink
{
	private const float DART_FIN_ROTATION_SYMMETRY_DEGREES = 90f;

	private readonly DartsProjectileMeshRepository ProjectileMeshRepository;

	private readonly DartsProjectileActorPool ActorPool;

	private readonly DartsProjectilePresentationRuntimeConfig Config;

	private readonly float BarrierTimeoutSeconds;

	private readonly Func<DartsBoardLayoutSnapshot?> GetBoardLayout;

	private readonly DartsProjectileActor[] AcquiredActors;

	private readonly bool[] CompletionFlags;

	private readonly DartsProjectilePresentationRequest[] RequestScratch;

	private DartsPresentationTask<DartsActionPlaybackResult>? ActiveTask;

	private Action<DartsProjectilePlaybackResult>? ActiveCallback;

	private DartsCancellationToken? ActiveToken;

	private TimerHandle? TimeoutHandle;

	private int ActiveGeneration;

	private int ActiveCount;

	private int CompletedCount;

	private bool ActiveStarted;

	private EDartsProjectileRecycleMode? PendingRecycleMode;

	public DartsProjectilePresentationService(DartsPreparedResources resources, DartsProjectilePresentationRuntimeConfig config, float barrierTimeoutSeconds, Func<DartsBoardLayoutSnapshot?> getBoardLayout)
	{
		ProjectileMeshRepository = resources.ProjectileMeshRepository;
		ActorPool = resources.ProjectileActorPool;
		Config = config;
		BarrierTimeoutSeconds = barrierTimeoutSeconds;
		GetBoardLayout = getBoardLayout;
		AcquiredActors = new DartsProjectileActor[ActorPool.Capacity];
		CompletionFlags = new bool[ActorPool.Capacity];
		RequestScratch = new DartsProjectilePresentationRequest[ActorPool.Capacity];
	}

	public DartsPresentationTask<DartsActionPlaybackResult> PlayAction(DartsActionPlan action, DartsCancellationToken token, Action<DartsProjectilePlaybackResult> onProjectileCompleted)
	{
		if (action.ProjectileCount > RequestScratch.Length)
		{
			return FailedTask("Darts action exceeds prepared projectile actor pool capacity");
		}
		for (int i = 0; i < action.ProjectileCount; i++)
		{
			DartsProjectilePlan dartsProjectilePlan = action.Projectiles[i];
			RequestScratch[i] = new DartsProjectilePresentationRequest(action.Owner, dartsProjectilePlan.ProjectileIndex, dartsProjectilePlan.BoardLocal, dartsProjectilePlan.LocksRegionNextPlayerTurn ? EDartsProjectileLifetime.ThroughNextPlayerTurn : EDartsProjectileLifetime.CurrentTurn);
		}
		return PlayBatch(RequestScratch, action.ProjectileCount, token, onProjectileCompleted);
	}

	public DartsPresentationTask<DartsActionPlaybackResult> PlaySingle(DartsPendingThrowResult pending, DartsCancellationToken token, Action<DartsProjectilePlaybackResult> onProjectileCompleted)
	{
		RequestScratch[0] = new DartsProjectilePresentationRequest(pending.Owner, (pending.ProjectileIndex >= 0) ? pending.ProjectileIndex : 0, pending.BoardLocal, pending.LocksRegionNextPlayerTurn ? EDartsProjectileLifetime.ThroughNextPlayerTurn : EDartsProjectileLifetime.CurrentTurn);
		return PlayBatch(RequestScratch, 1, token, onProjectileCompleted);
	}

	public void Tick(float deltaSeconds)
	{
		ActorPool.Tick(deltaSeconds);
	}

	public void Cancel()
	{
		CompleteActiveBatch(EDartsPresentationCompletionReason.Cancelled);
		PendingRecycleMode = null;
		ActorPool.ReleaseAll();
	}

	public void RecycleTurnDarts(EDartsProjectileRecycleMode mode)
	{
		if (ActiveTask != null)
		{
			PendingRecycleMode = MergeRecycleMode(PendingRecycleMode, mode);
			return;
		}
		PendingRecycleMode = null;
		ActorPool.ReleaseTurnDarts(mode);
	}

	public void OnProjectileCompleted(DartsProjectileActor projectile, int projectileIndex, int generation)
	{
		if (generation != ActiveGeneration || ActiveTask == null)
		{
			ActorPool.Release(projectile);
			return;
		}
		int num = FindActiveSlot(projectile);
		if (num < 0 || CompletionFlags[num])
		{
			ActorPool.Release(projectile);
			return;
		}
		CompletionFlags[num] = true;
		CompletedCount++;
		if (!projectile.IsRetainedOnBoard)
		{
			ActorPool.Release(projectile);
		}
		AcquiredActors[num] = null;
		ActiveCallback?.Invoke(new DartsProjectilePlaybackResult(projectileIndex, EDartsPresentationCompletionReason.Completed, hitReached: true, virtualHit: false));
		if (CompletedCount == ActiveCount)
		{
			CompleteActiveBatch(EDartsPresentationCompletionReason.Completed);
		}
	}

	private DartsPresentationTask<DartsActionPlaybackResult> PlayBatch(DartsProjectilePresentationRequest[] requests, int count, DartsCancellationToken token, Action<DartsProjectilePlaybackResult> onProjectileCompleted)
	{
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Expected Obj, but got Unknown
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		if (ActiveTask != null)
		{
			return FailedTask("Another darts projectile batch is still active");
		}
		if (token.IsCancelled)
		{
			return CompletedTask(EDartsPresentationCompletionReason.Cancelled, started: false, 0);
		}
		DartsBoardLayoutSnapshot dartsBoardLayoutSnapshot = GetBoardLayout();
		APlayerController? playerController = Global.PlayerController;
		AActor val = ((playerController != null) ? ((AController)playerController).GetViewTarget() : null);
		if (dartsBoardLayoutSnapshot == null || val == null || !((UnrealObject)val).IsValid())
		{
			return FailedTask("Darts board layout or active throw camera is unavailable");
		}
		if (!ProjectileMeshRepository.TryGet(requests[0].Owner, out DartsDartVisualHandle handle))
		{
			return FailedTask($"Prepared dart visual is unavailable for side {requests[0].Owner}");
		}
		if (!ActorPool.TryAcquireBatch(count, AcquiredActors))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("requested", count);
			buffer[1] = ("capacity", ActorPool.Capacity);
			instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsProjectilePresentationService] Projectile pool cannot satisfy atomic batch", (ReadOnlySpan<(string, object)>)buffer);
			return FailedTask("Darts projectile actor pool capacity is insufficient");
		}
		FVector val2 = DartsBoardCoordinateMapper.ResolveCameraLocalSpawn(val, Config.ProjectileSpawnOffsetCameraLocalCm);
		FVector upAxis = DartsBoardCoordinateMapper.ResolveCameraUp(val);
		FVector start = val2;
		for (int i = 0; i < count; i++)
		{
			start = DartsProjectileTrajectory.ResolveStart(in start, DartsBoardCoordinateMapper.Map(requests[i].BoardLocal, dartsBoardLayoutSnapshot).Location, in upAxis, Config.ProjectileArcHeightCm);
		}
		int generation = ++ActiveGeneration;
		for (int j = 0; j < count; j++)
		{
			CompletionFlags[j] = false;
			DartsProjectileWorldTarget dartsProjectileWorldTarget = DartsBoardCoordinateMapper.Map(requests[j].BoardLocal, dartsBoardLayoutSnapshot);
			bool outsideModel = dartsProjectileWorldTarget.OutsideModel;
			DartsProjectileTrajectory trajectory = new DartsProjectileTrajectory(in start, dartsProjectileWorldTarget.Location, in upAxis, Config.ProjectileFlightDurationSeconds, Config.ProjectileArcHeightCm, outsideModel ? Config.ProjectileMissContinueSeconds : 0f);
			if (!AcquiredActors[j].Configure(handle.Mesh, requests[j].ProjectileIndex, generation, in trajectory, dartsProjectileWorldTarget.FrontNormal, dartsBoardLayoutSnapshot.BoardFrame.Up, handle.HitEffectPath, handle.TrailEffectPath, DartsRuntimeRandomSource.Shared.NextUnitFloat() * 90f, !outsideModel, !outsideModel, requests[j].Lifetime, this))
			{
				ReleaseAcquired(count);
				return FailedTask($"Failed to configure darts projectile actor at slot {j}");
			}
		}
		ActiveTask = new DartsPresentationTask<DartsActionPlaybackResult>();
		ActiveCallback = onProjectileCompleted;
		ActiveToken = token;
		ActiveCount = count;
		CompletedCount = 0;
		ActiveStarted = true;
		token.AddListener(OnTokenCancelled);
		if (BarrierTimeoutSeconds > 0f)
		{
			TimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				CompleteActiveBatch(EDartsPresentationCompletionReason.Timeout);
			}), BarrierTimeoutSeconds * 1000f, (Stat)null, (string)null, true, 1f);
		}
		for (int num = 0; num < count; num++)
		{
			AcquiredActors[num].Start();
		}
		return ActiveTask;
	}

	private void OnTokenCancelled()
	{
		CompleteActiveBatch(EDartsPresentationCompletionReason.Cancelled);
	}

	private void CompleteActiveBatch(EDartsPresentationCompletionReason reason)
	{
		DartsPresentationTask<DartsActionPlaybackResult> activeTask = ActiveTask;
		if (activeTask != null)
		{
			TimerHandle? timeoutHandle = TimeoutHandle;
			if (timeoutHandle != null)
			{
				timeoutHandle.Remove();
			}
			TimeoutHandle = null;
			ActiveToken?.RemoveListener(OnTokenCancelled);
			ActiveToken = null;
			if (reason != EDartsPresentationCompletionReason.Completed)
			{
				ReleaseAcquired(ActiveCount);
			}
			int completedCount = CompletedCount;
			bool activeStarted = ActiveStarted;
			ActiveTask = null;
			ActiveCallback = null;
			ActiveCount = 0;
			CompletedCount = 0;
			ActiveStarted = false;
			if (PendingRecycleMode.HasValue)
			{
				EDartsProjectileRecycleMode value = PendingRecycleMode.Value;
				PendingRecycleMode = null;
				ActorPool.ReleaseTurnDarts(value);
			}
			activeTask.TryComplete(reason, new DartsActionPlaybackResult
			{
				Reason = reason,
				Started = activeStarted,
				CompletedProjectileCount = completedCount
			});
		}
	}

	private int FindActiveSlot(DartsProjectileActor actor)
	{
		for (int i = 0; i < ActiveCount; i++)
		{
			if (AcquiredActors[i] == actor)
			{
				return i;
			}
		}
		return -1;
	}

	private void ReleaseAcquired(int count)
	{
		for (int i = 0; i < count; i++)
		{
			DartsProjectileActor dartsProjectileActor = AcquiredActors[i];
			if (dartsProjectileActor != null)
			{
				ActorPool.Release(dartsProjectileActor);
				AcquiredActors[i] = null;
			}
			CompletionFlags[i] = false;
		}
	}

	private static DartsPresentationTask<DartsActionPlaybackResult> FailedTask(string message)
	{
		Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsProjectilePresentationService] Batch did not start", new ReadOnlySpan<(string, object)>(("message", (object)message)));
		return CompletedTask(EDartsPresentationCompletionReason.ResourceMissing, started: false, 0);
	}

	private static EDartsProjectileRecycleMode MergeRecycleMode(EDartsProjectileRecycleMode? current, EDartsProjectileRecycleMode requested)
	{
		if (!current.HasValue || requested == EDartsProjectileRecycleMode.ReleaseAll)
		{
			return requested;
		}
		return current.Value;
	}

	private static DartsPresentationTask<DartsActionPlaybackResult> CompletedTask(EDartsPresentationCompletionReason reason, bool started, int completedCount)
	{
		DartsPresentationTask<DartsActionPlaybackResult> dartsPresentationTask = new DartsPresentationTask<DartsActionPlaybackResult>();
		dartsPresentationTask.TryComplete(reason, new DartsActionPlaybackResult
		{
			Reason = reason,
			Started = started,
			CompletedProjectileCount = completedCount
		});
		return dartsPresentationTask;
	}
}
