using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public class DartsPresentationCoordinator
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayGreeting_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationCoordinator _003C_003E4__this;

		public DartsCancellationToken token;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPresentationCoordinator dartsPresentationCoordinator = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				}
				DartsPresentationAdapter dartsPresentationAdapter = dartsPresentationCoordinator.RequireAdapter();
				if (dartsPresentationAdapter != null)
				{
					val = dartsPresentationAdapter.PlayGreeting(token).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CPlayGreeting_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_007b;
				}
				goto end_IL_000e;
				IL_007b:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayOpponentEntrance_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationCoordinator _003C_003E4__this;

		public DartsCancellationToken token;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPresentationCoordinator dartsPresentationCoordinator = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				}
				DartsPresentationAdapter dartsPresentationAdapter = dartsPresentationCoordinator.RequireAdapter();
				if (dartsPresentationAdapter != null)
				{
					val = dartsPresentationAdapter.PlayOpponentEntrance(token).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CPlayOpponentEntrance_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_007b;
				}
				goto end_IL_000e;
				IL_007b:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayOpponentThrowAction_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsActionPlaybackResult> _003C_003Et__builder;

		public DartsPresentationCoordinator _003C_003E4__this;

		public DartsCancellationToken token;

		public DartsActionPlan action;

		public Action<DartsProjectilePlaybackResult> onProjectileCompleted;

		private Awaiter<DartsPresentationTaskResult<DartsActionPlaybackResult>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPresentationCoordinator dartsPresentationCoordinator = _003C_003E4__this;
			DartsActionPlaybackResult result;
			try
			{
				Awaiter<DartsPresentationTaskResult<DartsActionPlaybackResult>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cc;
				}
				dartsPresentationCoordinator.CanAcceptInputInternal = false;
				DartsPresentationAdapter dartsPresentationAdapter = dartsPresentationCoordinator.RequireAdapter();
				if (dartsPresentationAdapter != null && !token.IsCancelled)
				{
					val = dartsPresentationAdapter.PlayThrowDartActorBatch(action, token, onProjectileCompleted).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<DartsActionPlaybackResult>>, _003CPlayOpponentThrowAction_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00cc;
				}
				result = new DartsActionPlaybackResult
				{
					Reason = EDartsPresentationCompletionReason.Cancelled,
					Started = false,
					CompletedProjectileCount = 0
				};
				goto end_IL_000e;
				IL_00cc:
				DartsPresentationTaskResult<DartsActionPlaybackResult> result2 = val.GetResult();
				result = ((result2.Reason == EDartsPresentationCompletionReason.Completed || result2.Value.Started || result2.Value.CompletedProjectileCount > 0) ? result2.Value : new DartsActionPlaybackResult
				{
					Reason = result2.Reason,
					Started = false,
					CompletedProjectileCount = 0
				});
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayPlayerCheckout_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationCoordinator _003C_003E4__this;

		public DartsCancellationToken token;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPresentationCoordinator dartsPresentationCoordinator = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				}
				DartsPresentationAdapter dartsPresentationAdapter = dartsPresentationCoordinator.RequireAdapter();
				if (dartsPresentationAdapter != null)
				{
					val = dartsPresentationAdapter.PlayPlayerCheckout(token).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CPlayPlayerCheckout_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_007b;
				}
				goto end_IL_000e;
				IL_007b:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayPlayerExchangeTurn_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationCoordinator _003C_003E4__this;

		public DartsCancellationToken token;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPresentationCoordinator dartsPresentationCoordinator = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				}
				DartsPresentationAdapter dartsPresentationAdapter = dartsPresentationCoordinator.RequireAdapter();
				if (dartsPresentationAdapter != null)
				{
					val = dartsPresentationAdapter.PlayPlayerExchangeTurn(token).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CPlayPlayerExchangeTurn_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_007b;
				}
				goto end_IL_000e;
				IL_007b:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayPlayerThrowAction_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsThrowPlaybackResult> _003C_003Et__builder;

		public DartsPresentationCoordinator _003C_003E4__this;

		public DartsPendingThrowResult pending;

		public DartsCancellationToken token;

		private DartsPresentationAdapter _003Cadapter_003E5__2;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private Awaiter<DartsPresentationTaskResult<EDartsDartHitKind>> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPresentationCoordinator dartsPresentationCoordinator = _003C_003E4__this;
			DartsThrowPlaybackResult result;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val3;
				Awaiter val2;
				Awaiter<DartsPresentationTaskResult<EDartsDartHitKind>> val;
				UniTask val4;
				DartsPresentationTaskResult<EDartsDartHitKind> result2;
				switch (num)
				{
				default:
					dartsPresentationCoordinator.CanAcceptInputInternal = false;
					_003Cadapter_003E5__2 = dartsPresentationCoordinator.RequireAdapter();
					if (_003Cadapter_003E5__2 == null)
					{
						result = dartsPresentationCoordinator.CancelledResult();
						break;
					}
					val3 = _003Cadapter_003E5__2.PlayThrowUiFeedback(pending).Wait().GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CPlayPlayerThrowAction_003Ed__10>(ref val3, ref this);
						return;
					}
					goto IL_00b6;
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b6;
				case 1:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015c;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c5;
				case 3:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0288;
					}
					IL_01c5:
					val2.GetResult();
					if (token.IsCancelled)
					{
						result = dartsPresentationCoordinator.CancelledResult();
						break;
					}
					goto IL_01e5;
					IL_015c:
					val3.GetResult();
					val4 = dartsPresentationCoordinator.PlayPlayerCheckout(token);
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPlayerThrowAction_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_01c5;
					IL_01e5:
					if (!dartsPresentationCoordinator.SpawnedThrowIds.Contains(pending.ThrowId))
					{
						dartsPresentationCoordinator.SpawnedThrowIds.Add(pending.ThrowId);
						val = _003Cadapter_003E5__2.PlayThrowDartActor(pending, token).Wait().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<EDartsDartHitKind>>, _003CPlayPlayerThrowAction_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_0288;
					}
					result = new DartsThrowPlaybackResult
					{
						Reason = EDartsPresentationCompletionReason.Completed,
						HitReached = true,
						VirtualHit = false
					};
					break;
					IL_00b6:
					if (val3.GetResult().Reason == EDartsPresentationCompletionReason.Cancelled || token.IsCancelled)
					{
						result = dartsPresentationCoordinator.CancelledResult();
						break;
					}
					if (pending.Result == EDartsThrowResult.Checkout)
					{
						val3 = new DartsPresentationTask(0.5f, token).Wait().GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CPlayPlayerThrowAction_003Ed__10>(ref val3, ref this);
							return;
						}
						goto IL_015c;
					}
					goto IL_01e5;
					IL_0288:
					result2 = val.GetResult();
					if (result2.Reason == EDartsPresentationCompletionReason.Cancelled || token.IsCancelled)
					{
						result = dartsPresentationCoordinator.CancelledResult();
					}
					else if (result2.Reason == EDartsPresentationCompletionReason.ResourceMissing || result2.Reason == EDartsPresentationCompletionReason.Timeout || result2.Value == EDartsDartHitKind.ActorDestroyed)
					{
						_003Cadapter_003E5__2.ShowVirtualHit(pending);
						result = new DartsThrowPlaybackResult
						{
							Reason = result2.Reason,
							HitReached = true,
							VirtualHit = true
						};
					}
					else
					{
						result = new DartsThrowPlaybackResult
						{
							Reason = result2.Reason,
							HitReached = true,
							VirtualHit = false
						};
					}
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cadapter_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cadapter_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySettlement_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationCoordinator _003C_003E4__this;

		public DartsFinishPayload payload;

		public DartsCancellationToken token;

		private DartsPresentationAdapter _003Cadapter_003E5__2;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPresentationCoordinator dartsPresentationCoordinator = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				}
				_003Cadapter_003E5__2 = dartsPresentationCoordinator.RequireAdapter();
				if (_003Cadapter_003E5__2 != null)
				{
					val = _003Cadapter_003E5__2.PlaySettlement(payload, token).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CPlaySettlement_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0098;
				}
				goto end_IL_000e;
				IL_0098:
				if (val.GetResult().Reason != EDartsPresentationCompletionReason.Cancelled && !token.IsCancelled && !dartsPresentationCoordinator.SettlementOpened)
				{
					dartsPresentationCoordinator.SettlementOpened = true;
					_003Cadapter_003E5__2.OpenSettlementUiOnce(payload);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cadapter_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cadapter_003E5__2 = null;
			_003C_003Et__builder.SetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTurnExchange_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationCoordinator _003C_003E4__this;

		public EDartsSide from;

		public EDartsSide to;

		public DartsCancellationToken token;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPresentationCoordinator dartsPresentationCoordinator = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				}
				DartsPresentationAdapter dartsPresentationAdapter = dartsPresentationCoordinator.RequireAdapter();
				if (dartsPresentationAdapter != null)
				{
					val = dartsPresentationAdapter.PlayTurnExchange(from, to, token).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CPlayTurnExchange_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0087;
				}
				goto end_IL_000e;
				IL_0087:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTurnReady_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationCoordinator _003C_003E4__this;

		public EDartsSide side;

		public DartsCancellationToken token;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPresentationCoordinator dartsPresentationCoordinator = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0081;
				}
				DartsPresentationAdapter dartsPresentationAdapter = dartsPresentationCoordinator.RequireAdapter();
				if (dartsPresentationAdapter != null)
				{
					val = dartsPresentationAdapter.PlayTurnReady(side, token).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CPlayTurnReady_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0081;
				}
				goto end_IL_000e;
				IL_0081:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTurnSummary_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationCoordinator _003C_003E4__this;

		public DartsTurnSummary summary;

		public DartsCancellationToken token;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPresentationCoordinator dartsPresentationCoordinator = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0081;
				}
				DartsPresentationAdapter dartsPresentationAdapter = dartsPresentationCoordinator.RequireAdapter();
				if (dartsPresentationAdapter != null)
				{
					val = dartsPresentationAdapter.PlayTurnSummary(summary, token).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CPlayTurnSummary_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0081;
				}
				goto end_IL_000e;
				IL_0081:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreparePlayScene_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DartsPresentationCoordinator _003C_003E4__this;

		public DartsCancellationToken token;

		private DartsPresentationAdapter _003Cadapter_003E5__2;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPresentationCoordinator dartsPresentationCoordinator = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009e;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0153;
				}
				_003Cadapter_003E5__2 = dartsPresentationCoordinator.RequireAdapter();
				if (_003Cadapter_003E5__2 != null)
				{
					val = _003Cadapter_003E5__2.PreparePlayScene(token).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CPreparePlayScene_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_009e;
				}
				result = false;
				goto end_IL_000e;
				IL_0153:
				DartsPresentationTaskResult<UniTaskVoid> result2 = val.GetResult();
				if (result2.Reason == EDartsPresentationCompletionReason.Cancelled || result2.Reason == EDartsPresentationCompletionReason.ResourceMissing || result2.Reason == EDartsPresentationCompletionReason.Timeout)
				{
					Log.Instance.Info((ELogModule)47, (ELogAuthor)105, "[DartsPresentationCoordinator] Gameplay UI preparation cancelled", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					result = true;
				}
				goto end_IL_000e;
				IL_009e:
				result2 = val.GetResult();
				if (result2.Reason != EDartsPresentationCompletionReason.Cancelled && result2.Reason != EDartsPresentationCompletionReason.ResourceMissing && result2.Reason != EDartsPresentationCompletionReason.Timeout)
				{
					val = _003Cadapter_003E5__2.Show(token).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CPreparePlayScene_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0153;
				}
				Log.Instance.Info((ELogModule)47, (ELogAuthor)105, "[DartsPresentationCoordinator] Board preparation cancelled", default(ReadOnlySpan<(string, object)>));
				result = false;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cadapter_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cadapter_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRebuildBoardGeometry_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DartsPresentationCoordinator _003C_003E4__this;

		public DartsCancellationToken token;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPresentationCoordinator dartsPresentationCoordinator = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				DartsPresentationAdapter dartsPresentationAdapter = dartsPresentationCoordinator.RequireAdapter();
				if (dartsPresentationAdapter != null)
				{
					val = dartsPresentationAdapter.RebuildBoardGeometry(token).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CRebuildBoardGeometry_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				result = false;
				goto end_IL_000e;
				IL_0085:
				result = val.GetResult().Reason == EDartsPresentationCompletionReason.Completed;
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

	private DartsPresentationAdapter? Adapter;

	private readonly HashSet<string> SpawnedThrowIds = new HashSet<string>();

	private readonly HashSet<string> CommittedFeedbackThrowIds = new HashSet<string>();

	private bool SettlementOpened;

	private bool CanAcceptInputInternal;

	private const float CheckoutDelaySeconds = 0.5f;

	private readonly DartsDebugPresentationRuntimeConfig Config;

	public DartsPresentationCoordinator(DartsDebugPresentationRuntimeConfig config)
	{
		Config = config;
	}

	public void SetAdapter(DartsPresentationAdapter adapter)
	{
		Adapter?.Destroy();
		Adapter = adapter;
	}

	[AsyncStateMachine(typeof(_003CPreparePlayScene_003Ed__9))]
	public UniTask<bool> PreparePlayScene(DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreparePlayScene_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreparePlayScene_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayPlayerThrowAction_003Ed__10))]
	public UniTask<DartsThrowPlaybackResult> PlayPlayerThrowAction(DartsPendingThrowResult pending, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPlayerThrowAction_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsThrowPlaybackResult>.Create();
		obj._003C_003E4__this = this;
		obj.pending = pending;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPlayerThrowAction_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayOpponentThrowAction_003Ed__11))]
	public UniTask<DartsActionPlaybackResult> PlayOpponentThrowAction(DartsActionPlan action, DartsCancellationToken token, Action<DartsProjectilePlaybackResult> onProjectileCompleted)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayOpponentThrowAction_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsActionPlaybackResult>.Create();
		obj._003C_003E4__this = this;
		obj.action = action;
		obj.token = token;
		obj.onProjectileCompleted = onProjectileCompleted;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayOpponentThrowAction_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StartCommittedFeedback(DartsThrowRecord record)
	{
		if (!CommittedFeedbackThrowIds.Contains(record.ThrowId))
		{
			CommittedFeedbackThrowIds.Add(record.ThrowId);
			Adapter?.StartCommittedFeedback(record);
		}
	}

	public void RecycleTurnDarts(EDartsProjectileRecycleMode mode)
	{
		Adapter?.RecycleTurnDarts(mode);
	}

	[AsyncStateMachine(typeof(_003CPlayTurnSummary_003Ed__14))]
	public UniTask PlayTurnSummary(DartsTurnSummary summary, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTurnSummary_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.summary = summary;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTurnSummary_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTurnExchange_003Ed__15))]
	public UniTask PlayTurnExchange(EDartsSide from, EDartsSide to, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTurnExchange_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.from = from;
		obj.to = to;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTurnExchange_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTurnReady_003Ed__16))]
	public UniTask PlayTurnReady(EDartsSide side, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTurnReady_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.side = side;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTurnReady_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayOpponentEntrance_003Ed__17))]
	public UniTask PlayOpponentEntrance(DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayOpponentEntrance_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayOpponentEntrance_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayPlayerExchangeTurn_003Ed__18))]
	public UniTask PlayPlayerExchangeTurn(DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPlayerExchangeTurn_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPlayerExchangeTurn_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayPlayerCheckout_003Ed__19))]
	public UniTask PlayPlayerCheckout(DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPlayerCheckout_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPlayerCheckout_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetPlayerThrowUiVisible(bool visible)
	{
		Adapter?.SetPlayerThrowUiVisible(visible);
	}

	[AsyncStateMachine(typeof(_003CPlayGreeting_003Ed__21))]
	public UniTask PlayGreeting(DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayGreeting_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayGreeting_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySettlement_003Ed__22))]
	public UniTask PlaySettlement(DartsFinishPayload payload, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySettlement_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.payload = payload;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySettlement_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RenderDebugSnapshot(DartsMatchState snapshot)
	{
		Adapter?.RenderDebug(snapshot);
	}

	public void RenderOpponentAiPlan(DartsTurnPlan plan)
	{
		Adapter?.RenderOpponentAiPlan(plan);
	}

	public void UpdateOpponentAiAction(int actionIndex, bool completed)
	{
		Adapter?.UpdateOpponentAiAction(actionIndex, completed);
	}

	public void Tick(float deltaSeconds)
	{
		Adapter?.Tick(deltaSeconds);
	}

	[AsyncStateMachine(typeof(_003CRebuildBoardGeometry_003Ed__27))]
	public UniTask<bool> RebuildBoardGeometry(DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRebuildBoardGeometry_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebuildBoardGeometry_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CanAcceptThrowInput()
	{
		return CanAcceptInputInternal;
	}

	public void SetCanAcceptThrowInput(bool value)
	{
		CanAcceptInputInternal = value;
	}

	public void ShowError(IReadOnlyList<string> errors)
	{
		Adapter?.ShowError((errors as List<string>) ?? new List<string>(errors));
	}

	public void CancelAll()
	{
		CanAcceptInputInternal = false;
		Adapter?.CancelAll();
	}

	public void Destroy()
	{
		CancelAll();
		Adapter?.Destroy();
		Adapter = null;
		SpawnedThrowIds.Clear();
		CommittedFeedbackThrowIds.Clear();
		SettlementOpened = false;
	}

	private DartsPresentationAdapter? RequireAdapter()
	{
		if (Adapter == null)
		{
			Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsPresentationCoordinator] Presentation adapter is not configured", default(ReadOnlySpan<(string, object)>));
		}
		return Adapter;
	}

	private DartsThrowPlaybackResult CancelledResult()
	{
		return new DartsThrowPlaybackResult
		{
			Reason = EDartsPresentationCompletionReason.Cancelled,
			HitReached = false,
			VirtualHit = false
		};
	}
}
