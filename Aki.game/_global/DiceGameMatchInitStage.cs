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
	private struct _003CInitializeAsync_003Ed__36 : IAsyncStateMachine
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
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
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
						diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.Init, 240000);
						diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
						_003Cmodel_003E5__3 = DiceGameMatchModel.Instance;
						_003Cmodel_003E5__3.ApplyInitNotify(notify);
						_003Cmodel_003E5__3.Fsm.WaitForRoundStart();
						_003Cmodel_003E5__3.SnapshotAccepted = false;
						notify.Units.Clear();
						val3 = diceGameMatchInitStage.PrepareWorldAndWaitLoadingAsync(restoring: false, _003Ctoken_003E5__2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_010f;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010f;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01c1;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_023c;
					case 3:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0304;
					case 4:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_01c1:
						val.GetResult();
						diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
						val3 = _003Ccontroller_003E5__4.BoardPresentation.PlayInitialAppearanceAsync(animate: true, _003Ctoken_003E5__2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_023c;
						IL_010f:
						val.GetResult();
						diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
						_003Ccontroller_003E5__4 = DiceGameMatchController.Instance;
						_003Cview_003E5__5 = _003Ccontroller_003E5__4.BattleMainView ?? throw new InvalidOperationException("Initial view is unavailable.");
						diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.Entrance, 90000);
						val3 = _003Ccontroller_003E5__4.PrepareDicePresentationAsync(diceGameMatchInitStage.Generation, _003Ctoken_003E5__2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_01c1;
						IL_030c:
						diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
						diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.Actions, 120000);
						val3 = diceGameMatchInitStage.Executor.ExecuteAsync((IReadOnlyList<DiceGameMatchActionMsg>)notify.Actions, _003Ctoken_003E5__2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__36>(ref val, ref this);
							return;
						}
						break;
						IL_023c:
						val.GetResult();
						diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
						diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.Weather, 0);
						if (DiceGameConfig.Instance.GetWeather(_003Cmodel_003E5__3.WeatherId).HasValue)
						{
							_003Cview_003E5__5.BeginActionPresentation();
							val2 = DiceGameBattlePopups.PlayPresentationAsync(EUiViewName.DiceGameWeatherView, _003Cmodel_003E5__3.WeatherId, _003Ctoken_003E5__2).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitializeAsync_003Ed__36>(ref val2, ref this);
								return;
							}
							goto IL_0304;
						}
						goto IL_030c;
						IL_0304:
						val2.GetResult();
						goto IL_030c;
					}
					val.GetResult();
					diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
					notify.Actions.Clear();
					notify.LegalGrabList.Clear();
					_003Cview_003E5__5.RefreshWeatherCounters();
					_003Cview_003E5__5.FinishActionPresentation();
					diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.Ready, 0);
					_003Ccontroller_003E5__4.CompleteBattleInitialization();
					_003Cmodel_003E5__3 = null;
					_003Ccontroller_003E5__4 = null;
					_003Cview_003E5__5 = null;
				}
				catch (OperationCanceledException innerException) when (!_003Ctoken_003E5__2.IsCancellationRequested && generation == DiceGameMatchModel.Instance.MatchVersion && !DiceGameMatchModel.Instance.Exiting)
				{
					throw new InvalidOperationException("Initialization presentation was interrupted.", innerException);
				}
				finally
				{
					if (num < 0)
					{
						diceGameMatchInitStage.StopTimeout();
					}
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
	private struct _003CPrepareWorldAndWaitLoadingAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchInitStage _003C_003E4__this;

		public CancellationToken token;

		public bool restoring;

		private DiceGameMatchController _003Ccontroller_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchInitStage diceGameMatchInitStage = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				switch (num)
				{
				default:
					val3 = diceGameMatchInitStage.WaitForWorldDoneAsync(token);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareWorldAndWaitLoadingAsync_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0085;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0117;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019d;
				case 3:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022f;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_022f:
					if (!val2.GetResult())
					{
						throw new InvalidOperationException("Snapshot presentation restore failed.");
					}
					diceGameMatchInitStage.CheckCurrent(token);
					(_003Ccontroller_003E5__2.BattleMainView ?? throw new InvalidOperationException("Snapshot view is unavailable.")).RestoreTrialTask(DiceGameMatchModel.Instance.SelfPlayer?.CoreBadge?.GetBadgeTask());
					goto IL_0290;
					IL_0085:
					val.GetResult();
					diceGameMatchInitStage.CheckCurrent(token);
					diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.WorldDone, 240000);
					_003Ccontroller_003E5__2 = DiceGameMatchController.Instance;
					val3 = _003Ccontroller_003E5__2.PrepareBattlePresentationAsync(diceGameMatchInitStage.Generation, token);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareWorldAndWaitLoadingAsync_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0117;
					IL_019d:
					val.GetResult();
					diceGameMatchInitStage.CheckCurrent(token);
					val2 = (_003Ccontroller_003E5__2.BoardPresentation ?? throw new InvalidOperationException("Snapshot board is unavailable.")).RestoreSnapshotAsync(DiceGameMatchModel.Instance, token).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareWorldAndWaitLoadingAsync_003Ed__38>(ref val2, ref this);
						return;
					}
					goto IL_022f;
					IL_0117:
					val.GetResult();
					diceGameMatchInitStage.CheckCurrent(token);
					if (restoring)
					{
						val3 = _003Ccontroller_003E5__2.PrepareDicePresentationAsync(diceGameMatchInitStage.Generation, token);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareWorldAndWaitLoadingAsync_003Ed__38>(ref val, ref this);
							return;
						}
						goto IL_019d;
					}
					goto IL_0290;
					IL_0290:
					diceGameMatchInitStage.CheckCurrent(token);
					diceGameMatchInitStage.WorldPreparation.TrySetResult();
					diceGameMatchInitStage.ArmTimeout(30000);
					val3 = diceGameMatchInitStage.WaitForLoadingClosedAsync(token);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareWorldAndWaitLoadingAsync_003Ed__38>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				diceGameMatchInitStage.CheckCurrent(token);
				diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.CloseLoading, 0);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontroller_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontroller_003E5__2 = null;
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
	private struct _003CRestoreAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchInitStage _003C_003E4__this;

		public int generation;

		public DiceGameMatchSnapshotNotify notify;

		private CancellationToken _003Ctoken_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected Obj, but got Unknown
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchInitStage diceGameMatchInitStage = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					diceGameMatchInitStage.Generation = generation;
					_003Ctoken_003E5__2 = diceGameMatchInitStage.GetCancellationToken();
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.Init, 240000);
						diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
						DiceGameMatchModel instance = DiceGameMatchModel.Instance;
						DiceGameMatchController.Instance.ReleaseStoppedPresenters();
						instance.ApplySnapshotNotify(notify);
						instance.Fsm.BeginDiceTurn();
						if (notify.DiceThrowResult.Count > 0)
						{
							instance.Fsm.BeginDiceRoll();
							instance.Fsm.CompleteDiceRoll();
						}
						instance.SnapshotAccepted = true;
						diceGameMatchInitStage.SnapshotNotify = new DiceGameMatchSnapshotNotify
						{
							MatchId = notify.MatchId
						};
						UniTask val = diceGameMatchInitStage.PrepareWorldAndWaitLoadingAsync(restoring: true, _003Ctoken_003E5__2);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRestoreAsync_003Ed__37>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val2.GetResult();
					diceGameMatchInitStage.CheckCurrent(_003Ctoken_003E5__2);
					diceGameMatchInitStage.ChangeStep(DiceGameMatchInitStep.Ready, 0);
					DiceGameMatchController.Instance.CompleteBattleInitialization();
				}
				finally
				{
					if (num < 0)
					{
						diceGameMatchInitStage.StopTimeout();
					}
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

	internal const int WorldPreparationTimeoutMs = 240000;

	private UniTaskCompletionSource EnterContext = new UniTaskCompletionSource();

	private UniTaskCompletionSource WorldDone = new UniTaskCompletionSource();

	private UniTaskCompletionSource LoadingClosed = new UniTaskCompletionSource();

	private UniTaskCompletionSource WorldPreparation = new UniTaskCompletionSource();

	private TimerHandle? Watchdog;

	private int Generation;

	private int TimeoutSerial;

	private int ActiveTimeoutMs;

	private int WatchdogPauseCount;

	internal DiceGameMatchInitNotify? InitNotify { get; set; }

	internal DiceGameMatchSnapshotNotify? SnapshotNotify { get; set; }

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
		if (EnterContext.TrySetResult() && InitNotify == null && SnapshotNotify == null && Step == DiceGameMatchInitStep.None)
		{
			Generation = DiceGameMatchModel.Instance.MatchVersion;
			ArmTimeout(30000);
		}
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
		StopTimeout();
		Step = DiceGameMatchInitStep.Failed;
	}

	internal void ResetWorldLifecycle()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		StopTimeout();
		WorldPreparation.TrySetResult();
		EnterContext = new UniTaskCompletionSource();
		WorldDone = new UniTaskCompletionSource();
		LoadingClosed = new UniTaskCompletionSource();
		WorldPreparation = new UniTaskCompletionSource();
		Step = DiceGameMatchInitStep.None;
	}

	internal override void Cancel()
	{
		StopTimeout();
		Step = DiceGameMatchInitStep.Cancelled;
		base.Cancel();
	}

	private void ChangeStep(DiceGameMatchInitStep step, int timeoutMs)
	{
		Step = step;
		ArmTimeout(timeoutMs);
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

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__36))]
	internal UniTask InitializeAsync(DiceGameMatchInitNotify notify, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.notify = notify;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRestoreAsync_003Ed__37))]
	internal UniTask RestoreAsync(DiceGameMatchSnapshotNotify notify, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRestoreAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.notify = notify;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRestoreAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareWorldAndWaitLoadingAsync_003Ed__38))]
	private UniTask PrepareWorldAndWaitLoadingAsync(bool restoring, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareWorldAndWaitLoadingAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.restoring = restoring;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareWorldAndWaitLoadingAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void PauseTimeout()
	{
		WatchdogPauseCount++;
		if (WatchdogPauseCount == 1)
		{
			StopTimeout(preserveDuration: true);
		}
	}

	internal void ResumeTimeout()
	{
		if (WatchdogPauseCount > 0)
		{
			WatchdogPauseCount--;
			if (WatchdogPauseCount == 0 && ActiveTimeoutMs > 0)
			{
				ArmTimeout(ActiveTimeoutMs);
			}
		}
	}

	private void ArmTimeout(int milliseconds)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		StopTimeout();
		ActiveTimeoutMs = milliseconds;
		if (milliseconds == 0 || WatchdogPauseCount > 0)
		{
			return;
		}
		int serial = TimeoutSerial;
		int generation = Generation;
		DiceGameMatchInitStep step = Step;
		Watchdog = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Watchdog = null;
			if (serial == TimeoutSerial && generation == DiceGameMatchModel.Instance.MatchVersion)
			{
				DiceGameMatchController.Instance.FailBattleInitialization(generation, $"Initialization timed out Step={step}.");
			}
		}), (float)milliseconds, (Stat)null, "DiceGame initialization", false, 1f);
	}

	private void StopTimeout(bool preserveDuration = false)
	{
		TimeoutSerial++;
		if (!preserveDuration)
		{
			ActiveTimeoutMs = 0;
			WatchdogPauseCount = 0;
		}
		TimerHandle watchdog = Watchdog;
		Watchdog = null;
		if (watchdog != null && watchdog.Valid())
		{
			TimerSystem.Instance.Remove(watchdog);
		}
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
