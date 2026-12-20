using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameMatchInitStage : DiceGameMatchStageBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchInitStage _003C_003E4__this;

		public DiceGameMatchInitNotify notify;

		public int generation;

		private CancellationToken _003Ctoken_003E5__2;

		private DiceGameMatchModel _003Cmodel_003E5__3;

		private DiceGameMatchController _003Ccontroller_003E5__4;

		private DiceGameBattleMainView _003Cview_003E5__5;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0369: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchInitStage diceGameMatchInitStage = _003C_003E4__this;
			try
			{
				if ((uint)num > 4u)
				{
					diceGameMatchInitStage.InitNotify = notify;
					diceGameMatchInitStage.Generation = generation;
					_003Ctoken_003E5__2 = diceGameMatchInitStage.GetCancellationToken();
				}
				try
				{
					UniTask val3;
					Awaiter val;
					Awaiter<bool> val2;
					switch (num)
					{
					default:
						diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.Init);
						diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
						_003Cmodel_003E5__3 = DiceGameMatchModel.Instance;
						_003Cmodel_003E5__3.ApplyInitNotify(notify);
						_003Cmodel_003E5__3.Fsm.WaitForRoundStart();
						notify.Units.Clear();
						val3 = diceGameMatchInitStage.PrepareWorldAndWaitLoadingAsync(_003Ctoken_003E5__2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__28>(ref val, ref this);
							return;
						}
						goto IL_00fd;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00fd;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01aa;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0225;
					case 3:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02fc;
					case 4:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_01aa:
						val.GetResult();
						diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
						val3 = _003Ccontroller_003E5__4.BoardPresentation.PlayInitialAppearanceAsync(animate: true, _003Ctoken_003E5__2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__28>(ref val, ref this);
							return;
						}
						goto IL_0225;
						IL_00fd:
						val.GetResult();
						diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
						_003Ccontroller_003E5__4 = DiceGameMatchController.Instance;
						_003Cview_003E5__5 = _003Ccontroller_003E5__4.BattleMainView ?? throw new InvalidOperationException("Initial view is unavailable.");
						diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.Entrance);
						val3 = _003Ccontroller_003E5__4.PrepareDicePresentationAsync(diceGameMatchInitStage.Generation, _003Ctoken_003E5__2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__28>(ref val, ref this);
							return;
						}
						goto IL_01aa;
						IL_02fc:
						val2.GetResult();
						goto IL_0304;
						IL_0225:
						val.GetResult();
						diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
						diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.Weather);
						if (!notify.IsReconnect && DiceGameConfig.Instance.GetWeather(_003Cmodel_003E5__3.WeatherId).HasValue)
						{
							_003Cview_003E5__5.BeginActionPresentation();
							val2 = DiceGameBattlePopups.PlayPresentationAsync(EUiViewName.DiceGameWeatherView, _003Cmodel_003E5__3.WeatherId, _003Ctoken_003E5__2).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitializeAsync_003Ed__28>(ref val2, ref this);
								return;
							}
							goto IL_02fc;
						}
						goto IL_0304;
						IL_0304:
						diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
						_003Cview_003E5__5.RestoreTrialTask(_003Cmodel_003E5__3.SelfPlayer?.CoreBadge?.GetBadgeTask());
						diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.Actions);
						val3 = diceGameMatchInitStage.Executor.ExecuteAsync((IReadOnlyList<DiceGameMatchActionMsg>)notify.Actions, _003Ctoken_003E5__2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__28>(ref val, ref this);
							return;
						}
						break;
					}
					val.GetResult();
					diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
					notify.Actions.Clear();
					notify.LegalGrabList.Clear();
					_003Cview_003E5__5.RefreshWeatherCounters();
					_003Cview_003E5__5.FinishActionPresentation();
					diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.Ready);
					_003Ccontroller_003E5__4.CompleteBattleInitialization();
					_003Cmodel_003E5__3 = null;
					_003Ccontroller_003E5__4 = null;
					_003Cview_003E5__5 = null;
				}
				catch (OperationCanceledException innerException) when (!_003Ctoken_003E5__2.IsCancellationRequested && generation == DiceGameMatchModel.Instance.MatchVersion && !DiceGameMatchModel.Instance.Exiting)
				{
					throw new InvalidOperationException("Initialization presentation was interrupted.", innerException);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctoken_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctoken_003E5__2 = default;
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
	private struct _003CPrepareWorldAndWaitLoadingAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchInitStage _003C_003E4__this;

		public CancellationToken token;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchInitStage diceGameMatchInitStage = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = diceGameMatchInitStage.WaitForWorldDoneAsync(token);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareWorldAndWaitLoadingAsync_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_007d;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007d;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fe;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00fe:
					val.GetResult();
					diceGameMatchInitStage.CheckCurrent(token);
					diceGameMatchInitStage.WorldPreparation.TrySetResult();
					val2 = diceGameMatchInitStage.WaitForLoadingClosedAsync(token);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareWorldAndWaitLoadingAsync_003Ed__29>(ref val, ref this);
						return;
					}
					break;
					IL_007d:
					val.GetResult();
					diceGameMatchInitStage.CheckCurrent(token);
					diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.WorldDone);
					val2 = DiceGameMatchController.Instance.PrepareBattlePresentationAsync(diceGameMatchInitStage.Generation, token);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareWorldAndWaitLoadingAsync_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_00fe;
				}
				val.GetResult();
				diceGameMatchInitStage.CheckCurrent(token);
				diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.CloseLoading);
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

	internal const int WorldPreparationTimeoutMs = 240000;

	private UniTaskCompletionSource EnterContext = new UniTaskCompletionSource();

	private UniTaskCompletionSource WorldDone = new UniTaskCompletionSource();

	private UniTaskCompletionSource LoadingClosed = new UniTaskCompletionSource();

	private UniTaskCompletionSource WorldPreparation = new UniTaskCompletionSource();

	private int Generation;

	internal DiceGameMatchInitNotify? InitNotify { get; set; }

	internal DiceGameMatchInitStep Step { get; private set; }

	internal bool HasWorldDone()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		UniTask task = WorldDone.Task;
		return (int)task.Status == 1;
	}

	internal bool HasEnterContext()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		UniTask task = EnterContext.Task;
		return (int)task.Status == 1;
	}

	internal bool HasLoadingClosed()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		UniTask task = LoadingClosed.Task;
		return (int)task.Status == 1;
	}

	internal UniTask WaitForWorldPreparationAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return WorldPreparation.Task;
	}

	internal void NotifyEnterContextAccepted()
	{
		EnterContext.TrySetResult();
	}

	internal void NotifyLoadingClosed()
	{
		LoadingClosed.TrySetResult();
	}

	internal void ReleaseWorldPreparation()
	{
		WorldPreparation.TrySetResult();
	}

	internal UniTask WaitForWorldDoneAsync(CancellationToken token)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		return UniTaskExtensions.AttachExternalCancellation(UniTask.WhenAll(new UniTask[2] { EnterContext.Task, WorldDone.Task }), token);
	}

	internal UniTask WaitForLoadingClosedAsync(CancellationToken token)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return UniTaskExtensions.AttachExternalCancellation(LoadingClosed.Task, token);
	}

	internal void MarkFailed()
	{
		Step = DiceGameMatchInitStep.Failed;
	}

	internal void ResetWorldLifecycle()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		WorldPreparation.TrySetResult();
		EnterContext = new UniTaskCompletionSource();
		WorldDone = new UniTaskCompletionSource();
		LoadingClosed = new UniTaskCompletionSource();
		WorldPreparation = new UniTaskCompletionSource();
		Step = DiceGameMatchInitStep.None;
	}

	internal override void Cancel()
	{
		Step = DiceGameMatchInitStep.Cancelled;
		base.Cancel();
	}

	private void ChangeStep(DiceGameMatchInitStep step)
	{
		Step = step;
		Log.Instance.Info((ELogModule)202, (ELogAuthor)59, $"[DiceGame][Init] Step={step} Gen={Generation}", default(ReadOnlySpan<(string, object)>));
	}

	private void CheckCurrent(CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		if (Generation != instance.MatchVersion)
		{
			throw new OperationCanceledException();
		}
		if (instance.ActionGateClosed)
		{
			throw new InvalidOperationException("Initialization was aborted.");
		}
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__28))]
	internal UniTask InitializeAsync(DiceGameMatchInitNotify notify, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.notify = notify;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareWorldAndWaitLoadingAsync_003Ed__29))]
	private UniTask PrepareWorldAndWaitLoadingAsync(CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareWorldAndWaitLoadingAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareWorldAndWaitLoadingAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void OnWorldDone()
	{
		WorldDone.TrySetResult();
	}

	public DiceGameMatchInitStage()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
	}
}
