using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Flow;

public sealed class DartsActionExecutor
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsValueResult<bool>> _003C_003Et__builder;

		public DartsActionExecutor _003C_003E4__this;

		public DartsActionPlan action;

		public DartsAsyncGuard guard;

		private Awaiter<DartsActionPlaybackResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsActionExecutor dartsActionExecutor = _003C_003E4__this;
			DartsValueResult<bool> result;
			try
			{
				if (num == 0)
				{
					goto IL_019a;
				}
				if (dartsActionExecutor.ActiveAction != null)
				{
					result = DartsResult.FailValue<bool>(EDartsResultCode.InvalidState, "Another darts action is still executing");
				}
				else if (!action.IsFrozen)
				{
					result = DartsResult.FailValue<bool>(EDartsResultCode.InvalidState, "Darts action must be frozen before execution");
				}
				else if (dartsActionExecutor.Model.IsActionCommitted(action.ActionId))
				{
					result = (dartsActionExecutor.TryGetCommittedActionResult(action.ActionId, action.ProjectileCount, out var checkoutCommitted) ? DartsResult.OkValue(checkoutCommitted) : DartsResult.FailValue<bool>(EDartsResultCode.InvalidState, "Committed darts action records are incomplete: " + action.ActionId));
				}
				else
				{
					dartsActionExecutor.BuildPendingThrows(action, guard);
					DartsResult dartsResult = dartsActionExecutor.Model.CreatePendingAction(action.ActionId, dartsActionExecutor.PendingThrowScratch, action.ProjectileCount);
					if (dartsResult.Success)
					{
						for (int i = 0; i < action.ProjectileCount; i++)
						{
							EventSystem.Instance.Emit(EEventName.DartsPendingThrowCreated, dartsActionExecutor.PendingThrowScratch[i]);
						}
						DartsSkillBubblePlan dartsSkillBubblePlan = SelectActionBubble(action.Projectiles, out var projectileIndex);
						if (dartsSkillBubblePlan != null)
						{
							dartsActionExecutor.OnSkillBubble?.Invoke(dartsSkillBubblePlan, dartsActionExecutor.PendingThrowScratch[projectileIndex].ThrowIndex);
						}
						dartsActionExecutor.BeginExecution(action, in guard);
						goto IL_019a;
					}
					dartsActionExecutor.OnFatalError(dartsResult.Message);
					result = DartsResult.FailValue<bool>(dartsResult.Code, dartsResult.Message);
				}
				goto end_IL_000e;
				IL_019a:
				try
				{
					Awaiter<DartsActionPlaybackResult> val;
					if (num != 0)
					{
						val = dartsActionExecutor.Presentation.PlayOpponentThrowAction(action, guard.Token, dartsActionExecutor.ProjectileCompletedCallback).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsActionPlaybackResult>, _003CExecute_003Ed__17>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					DartsActionPlaybackResult result2 = val.GetResult();
					if (guard.Token.IsCancelled || result2.Reason == EDartsPresentationCompletionReason.Cancelled)
					{
						dartsActionExecutor.Model.CancelPendingAction(action.ActionId, guard.Generation);
						result = DartsResult.FailValue<bool>(EDartsResultCode.Cancelled, "Darts action presentation was cancelled");
					}
					else if (!result2.Started || dartsActionExecutor.ExecutionFailed)
					{
						dartsActionExecutor.Model.CancelPendingAction(action.ActionId, guard.Generation);
						string text = "Darts action presentation failed before ordered commit: " + action.ActionId;
						dartsActionExecutor.OnFatalError(text);
						result = DartsResult.FailValue<bool>(EDartsResultCode.PresentationFailed, text);
					}
					else if (dartsActionExecutor.CommitCursor == dartsActionExecutor.ActiveProjectileCount)
					{
						result = ((dartsActionExecutor.CommittedProjectileMask == CreateProjectileMask(dartsActionExecutor.ActiveProjectileCount)) ? DartsResult.OkValue(dartsActionExecutor.CheckoutCommitted) : DartsResult.FailValue<bool>(EDartsResultCode.InvalidState, "Darts action has uncommitted projectiles: " + action.ActionId));
					}
					else
					{
						dartsActionExecutor.Model.CancelPendingAction(action.ActionId, guard.Generation);
						string text2 = "Darts action presentation completed without every projectile barrier: " + action.ActionId;
						dartsActionExecutor.OnFatalError(text2);
						result = DartsResult.FailValue<bool>(EDartsResultCode.PresentationFailed, text2);
					}
				}
				finally
				{
					if (num < 0)
					{
						dartsActionExecutor.EndExecution();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int FIRST_PROJECTILE_BIT = 1;

	private readonly DartsModel Model;

	private readonly DartsPresentationCoordinator Presentation;

	private readonly DartsThrowPipeline ThrowPipeline;

	private readonly Action<string> OnFatalError;

	private readonly Action<DartsSkillBubblePlan?, int>? OnSkillBubble;

	private readonly DartsPendingThrowResult[] PendingThrowScratch = new DartsPendingThrowResult[3];

	private readonly Action<DartsProjectilePlaybackResult> ProjectileCompletedCallback;

	private DartsActionPlan? ActiveAction;

	private DartsAsyncGuard ActiveGuard;

	private int ActiveProjectileCount;

	private int ReadyProjectileMask;

	private int CommittedProjectileMask;

	private int CommitCursor;

	private bool ExecutionFailed;

	private bool CheckoutCommitted;

	public DartsActionExecutor(DartsModel model, DartsPresentationCoordinator presentation, DartsThrowPipeline throwPipeline, Action<string> onFatalError, Action<DartsSkillBubblePlan?, int>? onSkillBubble = null)
	{
		Model = model;
		Presentation = presentation;
		ThrowPipeline = throwPipeline;
		OnFatalError = onFatalError;
		OnSkillBubble = onSkillBubble;
		ProjectileCompletedCallback = OnProjectileCompleted;
	}

	[AsyncStateMachine(typeof(_003CExecute_003Ed__17))]
	public UniTask<DartsValueResult<bool>> Execute(DartsActionPlan action, DartsAsyncGuard guard)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecute_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsValueResult<bool>>.Create();
		obj._003C_003E4__this = this;
		obj.action = action;
		obj.guard = guard;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecute_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void BuildPendingThrows(DartsActionPlan action, DartsAsyncGuard guard)
	{
		int count = Model.TurnRecords.Count;
		for (int i = 0; i < action.ProjectileCount; i++)
		{
			DartsProjectilePlan dartsProjectilePlan = action.Projectiles[i];
			PendingThrowScratch[i] = new DartsPendingThrowResult
			{
				ThrowId = $"{action.ActionId}:{dartsProjectilePlan.ProjectileIndex}",
				ActionId = action.ActionId,
				ProjectileIndex = dartsProjectilePlan.ProjectileIndex,
				MatchGeneration = guard.Generation,
				Owner = action.Owner,
				Round = Model.MatchState.Round,
				ThrowIndex = count + i,
				BoardLocal = new DartsBoardLocal
				{
					Xmm = dartsProjectilePlan.BoardLocal.Xmm,
					Ymm = dartsProjectilePlan.BoardLocal.Ymm
				},
				Region = dartsProjectilePlan.Region,
				RadialBand = dartsProjectilePlan.RadialBand,
				SectorBaseScore = dartsProjectilePlan.SectorBaseScore,
				RawScore = dartsProjectilePlan.RawScore,
				AppliedScore = dartsProjectilePlan.AppliedScore,
				Result = ToThrowResult(dartsProjectilePlan.Disposition),
				Disposition = dartsProjectilePlan.Disposition,
				HitMode = dartsProjectilePlan.HitMode,
				PlannedRemainBefore = dartsProjectilePlan.RemainBefore,
				PlannedRemainAfter = dartsProjectilePlan.RemainAfter,
				LocksRegionNextPlayerTurn = dartsProjectilePlan.LocksRegionNextPlayerTurn,
				Grade = ToThrowGrade(dartsProjectilePlan.HitMode)
			};
		}
	}

	private void BeginExecution(DartsActionPlan action, in DartsAsyncGuard guard)
	{
		ActiveAction = action;
		ActiveGuard = guard;
		ActiveProjectileCount = action.ProjectileCount;
		ReadyProjectileMask = 0;
		CommittedProjectileMask = 0;
		CommitCursor = 0;
		ExecutionFailed = false;
		CheckoutCommitted = false;
	}

	private void OnProjectileCompleted(DartsProjectilePlaybackResult playback)
	{
		DartsActionPlan activeAction = ActiveAction;
		int projectileIndex = playback.ProjectileIndex;
		if (activeAction == null || ExecutionFailed || projectileIndex < 0 || projectileIndex >= ActiveProjectileCount)
		{
			return;
		}
		int projectileBit = GetProjectileBit(projectileIndex);
		if ((ReadyProjectileMask & projectileBit) != 0)
		{
			return;
		}
		if (!playback.HitReached)
		{
			ExecutionFailed = true;
			OnFatalError($"Darts projectile did not reach its presentation barrier: {activeAction.ActionId}:{projectileIndex}");
			return;
		}
		ReadyProjectileMask |= projectileBit;
		while (CommitCursor < ActiveProjectileCount && (ReadyProjectileMask & GetProjectileBit(CommitCursor)) != 0)
		{
			DartsValueResult<DartsCommitResult> dartsValueResult = ThrowPipeline.CommitPlannedThrow(PendingThrowScratch[CommitCursor], ActiveGuard);
			if (!dartsValueResult.Success)
			{
				ExecutionFailed = true;
				break;
			}
			CommittedProjectileMask |= GetProjectileBit(CommitCursor);
			if (dartsValueResult.Value.Record.Result == EDartsThrowResult.Checkout)
			{
				CheckoutCommitted = true;
			}
			CommitCursor++;
		}
	}

	private void EndExecution()
	{
		for (int i = 0; i < ActiveProjectileCount; i++)
		{
			PendingThrowScratch[i] = null;
		}
		ActiveAction = null;
		ActiveProjectileCount = 0;
	}

	private static int GetProjectileBit(int projectileIndex)
	{
		return 1 << projectileIndex;
	}

	private static int CreateProjectileMask(int projectileCount)
	{
		return (1 << projectileCount) - 1;
	}

	private static EDartsThrowResult ToThrowResult(EDartsProjectileDisposition disposition)
	{
		return disposition switch
		{
			EDartsProjectileDisposition.Bust => EDartsThrowResult.Bust, 
			EDartsProjectileDisposition.Checkout => EDartsThrowResult.Checkout, 
			_ => EDartsThrowResult.Normal, 
		};
	}

	private static EDartsThrowGrade ToThrowGrade(EDartsHitMode hitMode)
	{
		switch (hitMode)
		{
		case EDartsHitMode.Precise:
		case EDartsHitMode.Forced:
			return EDartsThrowGrade.Perfect;
		case EDartsHitMode.Scatter:
			return EDartsThrowGrade.Good;
		default:
			return EDartsThrowGrade.Bad;
		}
	}

	private static DartsSkillBubblePlan? SelectActionBubble(IReadOnlyList<DartsProjectilePlan> projectiles, out int projectileIndex)
	{
		DartsSkillBubblePlan dartsSkillBubblePlan = null;
		projectileIndex = 0;
		for (int i = 0; i < projectiles.Count; i++)
		{
			DartsSkillBubblePlan bubble = projectiles[i].Bubble;
			if (bubble != null && (dartsSkillBubblePlan == null || DartsBubblePolicy.ShouldReplaceSkillBubble(bubble.Priority, bubble.StableIndex, dartsSkillBubblePlan.Priority, dartsSkillBubblePlan.StableIndex)))
			{
				dartsSkillBubblePlan = bubble;
				projectileIndex = i;
			}
		}
		return dartsSkillBubblePlan;
	}

	private bool TryGetCommittedActionResult(string actionId, int expectedCount, out bool checkoutCommitted)
	{
		int num = 0;
		checkoutCommitted = false;
		foreach (DartsThrowRecord allRecord in Model.MatchState.AllRecords)
		{
			if (!(allRecord.ActionId != actionId))
			{
				if (allRecord.ProjectileIndex < 0 || allRecord.ProjectileIndex >= expectedCount)
				{
					return false;
				}
				int projectileBit = GetProjectileBit(allRecord.ProjectileIndex);
				if ((num & projectileBit) != 0)
				{
					return false;
				}
				num |= projectileBit;
				if (allRecord.Result == EDartsThrowResult.Checkout)
				{
					checkoutCommitted = true;
				}
			}
		}
		return num == CreateProjectileMask(expectedCount);
	}
}
