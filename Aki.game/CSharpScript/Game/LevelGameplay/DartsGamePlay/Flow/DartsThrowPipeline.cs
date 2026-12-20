using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Flow;

public class DartsThrowPipeline
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSubmit_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsValueResult<DartsCommitResult>> _003C_003Et__builder;

		public DartsThrowPipeline _003C_003E4__this;

		public DartsPendingThrowResult pending;

		public DartsAsyncGuard guard;

		private Awaiter<DartsThrowPlaybackResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsThrowPipeline dartsThrowPipeline = _003C_003E4__this;
			DartsValueResult<DartsCommitResult> result;
			try
			{
				Awaiter<DartsThrowPlaybackResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ec;
				}
				DartsResult dartsResult = dartsThrowPipeline.Context.Model.CreatePendingThrow(pending);
				if (dartsResult.Success)
				{
					EventSystem.Instance.Emit(EEventName.DartsPendingThrowCreated, pending);
					val = dartsThrowPipeline.Context.Presentation.PlayPlayerThrowAction(pending, guard.Token).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsThrowPlaybackResult>, _003CSubmit_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_00ec;
				}
				dartsThrowPipeline.Context.OnFatalError(dartsResult.Message);
				result = DartsResult.FailValue<DartsCommitResult>(dartsResult.Code, dartsResult.Message);
				goto end_IL_000e;
				IL_00ec:
				DartsThrowPlaybackResult result2 = val.GetResult();
				if (result2.Reason == EDartsPresentationCompletionReason.Cancelled)
				{
					dartsThrowPipeline.Context.Model.CancelPendingThrow(pending.ThrowId, guard.Generation);
					result = DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.Cancelled, "Darts throw presentation was cancelled");
				}
				else if (!dartsThrowPipeline.Context.IsGuardCurrent(guard))
				{
					dartsThrowPipeline.Context.Model.CancelPendingThrow(pending.ThrowId, guard.Generation);
					result = DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.StaleGuard, "Darts throw guard is stale");
				}
				else if (!result2.HitReached)
				{
					dartsThrowPipeline.Context.Model.CancelPendingThrow(pending.ThrowId, guard.Generation);
					string text = "Darts hit barrier did not complete";
					dartsThrowPipeline.Context.OnFatalError(text);
					result = DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.PresentationFailed, text);
				}
				else
				{
					result = dartsThrowPipeline.CommitPlannedThrow(pending, guard);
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

	private readonly DartsThrowPipelineContext Context;

	public DartsThrowPipeline(DartsThrowPipelineContext context)
	{
		Context = context;
	}

	[AsyncStateMachine(typeof(_003CSubmit_003Ed__2))]
	public UniTask<DartsValueResult<DartsCommitResult>> Submit(DartsPendingThrowResult pending, DartsAsyncGuard guard)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSubmit_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsValueResult<DartsCommitResult>>.Create();
		obj._003C_003E4__this = this;
		obj.pending = pending;
		obj.guard = guard;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSubmit_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public DartsValueResult<DartsCommitResult> CommitPlannedThrow(DartsPendingThrowResult pending, DartsAsyncGuard guard)
	{
		if (!Context.IsGuardCurrent(guard))
		{
			return DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.StaleGuard, "Darts throw guard is stale");
		}
		DartsRuntimeConfig runtimeConfig = Context.Model.RuntimeConfig;
		if (runtimeConfig == null)
		{
			return DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.InvalidState, "Darts runtime config is missing");
		}
		DartsHitResult dartsHitResult = DartsScoreUtil.ScoreBoardLocal(pending.BoardLocal, runtimeConfig.Rule.BoardGeometry);
		if (dartsHitResult.RawScore != pending.RawScore)
		{
			string text = $"Darts planned score mismatch for {pending.ThrowId}: {pending.RawScore} != {dartsHitResult.RawScore}";
			Context.OnFatalError(text);
			return DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.InvalidState, text);
		}
		DartsValueResult<DartsCommitResult> dartsValueResult = Context.Model.CommitPendingThrow(pending.ThrowId, guard.Generation, guard.MatchId);
		if (!dartsValueResult.Success)
		{
			Context.OnFatalError(dartsValueResult.Message);
			return dartsValueResult;
		}
		DartsCommitResult value = dartsValueResult.Value;
		if (value.Status == EDartsCommitStatus.AlreadyCommitted)
		{
			return dartsValueResult;
		}
		DartsThrowRecord record = value.Record;
		EventSystem.Instance.Emit(EEventName.DartsThrowCommitted, record, record.CommittedRemain);
		Context.Presentation.StartCommittedFeedback(record);
		Context.OnCommitted?.Invoke(record);
		bool oneShotEnabled = record.CommittedRemain > 0 && runtimeConfig != null && runtimeConfig.BoardLookup.CanScoreWithSingleDart(record.CommittedRemain);
		Context.BoardEffects.PlayHitFeedback(record);
		Context.BoardEffects.SetRemainingScore(record.CommittedRemain, oneShotEnabled, playRefresh: false);
		if (record.Result == EDartsThrowResult.Bust)
		{
			EventSystem.Instance.Emit(EEventName.DartsBust, record.ThrowId, record.Owner, record.RawScore, record.CommittedRemain);
		}
		return dartsValueResult;
	}
}
