using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameTurnSwitchAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEndPreviousRoundAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken ct;

		public DiceGamePlayerDataComponent player;

		public DiceGameTurnSwitchAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTurnSwitchAction diceGameTurnSwitchAction = _003C_003E4__this;
			try
			{
				Awaiter val4;
				if (num != 0)
				{
					ct.ThrowIfCancellationRequested();
					DiceGamePlayerViewComponent diceGamePlayerViewComponent = player?.GetEntity()?.GetComponent<DiceGamePlayerViewComponent>();
					UniTask val = UniTask.CompletedTask;
					if (diceGamePlayerViewComponent == null)
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][TurnSwitch] previous player view missing MatchId={diceGameTurnSwitchAction.Model.MatchId} Entity={player?.IncId}", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						val = diceGamePlayerViewComponent.PlayRoundEndAnimAsync(ct);
					}
					UniTask val2 = UniTask.CompletedTask;
					if (diceGameTurnSwitchAction.Board != null && diceGameTurnSwitchAction.Board.IsNativeAvailable())
					{
						val2 = diceGameTurnSwitchAction.Board.SetDiceDisplayModeAsync(DiceGameDisplayMode.HideAllDice, ct);
					}
					UniTask val3 = UniTask.WhenAll(new UniTask[2] { val, val2 });
					val4 = val3.GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEndPreviousRoundAsync_003Ed__2>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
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
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameTurnSwitchAction _003C_003E4__this;

		private DiceGameMatchTurnSwitchAction _003Cturn_003E5__2;

		private DiceGamePlayerDataComponent _003Ccurrent_003E5__3;

		private DiceGameBattleMainView _003Cview_003E5__4;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_042c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0434: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0461: Unknown result type (might be due to invalid IL or missing references)
			//IL_0466: Unknown result type (might be due to invalid IL or missing references)
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_046f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0356: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0484: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_040c: Unknown result type (might be due to invalid IL or missing references)
			//IL_040e: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTurnSwitchAction diceGameTurnSwitchAction = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				bool result;
				int num2;
				DiceGameBattleMainView battleMainView;
				switch (num)
				{
				default:
				{
					cancellationToken.ThrowIfCancellationRequested();
					_003Cturn_003E5__2 = diceGameTurnSwitchAction.Action.TurnSwitch;
					bool flag = diceGameTurnSwitchAction.Model.Fsm.DicePhase == DiceGameDicePhase.WaitingRoundStart;
					DiceGamePlayerDataComponent player = diceGameTurnSwitchAction.Model.SelfPlayer;
					if (!diceGameTurnSwitchAction.Model.IsSelfTurn)
					{
						player = diceGameTurnSwitchAction.Model.NpcPlayer;
					}
					_003Ccurrent_003E5__3 = diceGameTurnSwitchAction.Model.SelfPlayer;
					if (!_003Cturn_003E5__2.IsSelfTurn)
					{
						_003Ccurrent_003E5__3 = diceGameTurnSwitchAction.Model.NpcPlayer;
					}
					_003Cview_003E5__4 = DiceGameMatchController.Instance.BattleMainView;
					diceGameTurnSwitchAction.Model.SetTurn(_003Cturn_003E5__2.IsSelfTurn, startNewTurn: true);
					diceGameTurnSwitchAction.Model.Fsm.BeginDiceTurn();
					DiceGameMatchController.Instance.ClearDiceSelection();
					_003Cview_003E5__4?.RefreshRoundPresentation();
					if (!flag)
					{
						val3 = diceGameTurnSwitchAction.EndPreviousRoundAsync(player, cancellationToken);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_016c;
					}
					goto IL_01e8;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016c;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e1;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0283;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0342;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03b0;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0443;
				case 6:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0283:
					result = val2.GetResult();
					num2 = CreatureModel.Instance?.GetInstanceId() ?? 0;
					if (result && _003Cturn_003E5__2.IsSelfTurn && num2 > 0)
					{
						EventSystem.Instance.Emit(EEventName.OnDiceGameRoundIntroFinished, num2, diceGameTurnSwitchAction.Model.LocalRoundNumber);
					}
					battleMainView = DiceGameMatchController.Instance.BattleMainView;
					if (battleMainView != null)
					{
						val3 = battleMainView.PlayRoundEffectsAsync((IReadOnlyList<DiceGameMatchEffect>)_003Cturn_003E5__2.Effects);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_0342;
					}
					goto IL_0349;
					IL_016c:
					val.GetResult();
					if (diceGameTurnSwitchAction.Board != null)
					{
						val3 = diceGameTurnSwitchAction.Board.ClearRoundDiceEffectsAsync(cancellationToken);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_01e1;
					}
					goto IL_01e8;
					IL_01e1:
					val.GetResult();
					goto IL_01e8;
					IL_0349:
					val3 = diceGameTurnSwitchAction.StartCurrentRoundAsync(_003Ccurrent_003E5__3, cancellationToken);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_03b0;
					IL_0342:
					val.GetResult();
					goto IL_0349;
					IL_01e8:
					_003Cview_003E5__4?.PrepareRoundPresentation();
					val2 = DiceGameBattlePopups.PlayPresentationAsync(EUiViewName.DiceGameRoundView, new DiceGameRoundViewData(_003Cturn_003E5__2.IsSelfTurn, diceGameTurnSwitchAction.Model.LocalRoundNumber), cancellationToken, 1000).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteCoreAsync_003Ed__1>(ref val2, ref this);
						return;
					}
					goto IL_0283;
					IL_0443:
					val.GetResult();
					val3 = diceGameTurnSwitchAction.Board.SyncLessScoreAsync(diceGameTurnSwitchAction.Model.LessScoreDiceIncIds, cancellationToken);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
						return;
					}
					break;
					IL_03b0:
					val.GetResult();
					if (diceGameTurnSwitchAction.Board != null && diceGameTurnSwitchAction.Board.IsNativeAvailable())
					{
						val3 = diceGameTurnSwitchAction.Board.ResetTurnAsync(_003Cturn_003E5__2.IsSelfTurn, cancellationToken);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_0443;
					}
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cturn_003E5__2 = null;
				_003Ccurrent_003E5__3 = null;
				_003Cview_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cturn_003E5__2 = null;
			_003Ccurrent_003E5__3 = null;
			_003Cview_003E5__4 = null;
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
	private struct _003CStartCurrentRoundAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken ct;

		public DiceGamePlayerDataComponent player;

		public DiceGameTurnSwitchAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTurnSwitchAction diceGameTurnSwitchAction = _003C_003E4__this;
			try
			{
				Awaiter val4;
				if (num != 0)
				{
					ct.ThrowIfCancellationRequested();
					DiceGamePlayerViewComponent diceGamePlayerViewComponent = player?.GetEntity()?.GetComponent<DiceGamePlayerViewComponent>();
					UniTask val = UniTask.CompletedTask;
					if (diceGamePlayerViewComponent == null)
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][TurnSwitch] current player view missing MatchId={diceGameTurnSwitchAction.Model.MatchId} Entity={player?.IncId}", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						val = diceGamePlayerViewComponent.PlayRoundStartAnimAsync(ct);
					}
					UniTask val2 = UniTask.CompletedTask;
					if (diceGameTurnSwitchAction.Board != null && diceGameTurnSwitchAction.Board.IsNativeAvailable())
					{
						DiceGameDisplayMode mode = DiceGameDisplayMode.ShowSelfDice;
						if (!diceGameTurnSwitchAction.Action.TurnSwitch.IsSelfTurn)
						{
							mode = DiceGameDisplayMode.ShowNpcDice;
						}
						val2 = diceGameTurnSwitchAction.Board.SetDiceDisplayModeAsync(mode, ct);
					}
					UniTask val3 = UniTask.WhenAll(new UniTask[2] { val, val2 });
					val4 = val3.GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartCurrentRoundAsync_003Ed__3>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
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

	internal DiceGameTurnSwitchAction(DiceGameMatchActionMsg action)
		: base(action)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__1))]
	protected override UniTask ExecuteCoreAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEndPreviousRoundAsync_003Ed__2))]
	private UniTask EndPreviousRoundAsync(DiceGamePlayerDataComponent? player, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CEndPreviousRoundAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.player = player;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndPreviousRoundAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartCurrentRoundAsync_003Ed__3))]
	private UniTask StartCurrentRoundAsync(DiceGamePlayerDataComponent? player, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CStartCurrentRoundAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.player = player;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartCurrentRoundAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
