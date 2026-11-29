using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Input;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Statistics;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Flow;

public class DartsGameplaySession
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeginInitialPlayerTurn_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0136;
				}
				DartsResult dartsResult = dartsGameplaySession.Context.Model.BeginTurn(EDartsSide.Player);
				UniTask val2;
				if (dartsResult.Success)
				{
					dartsGameplaySession.BubbleController.BeginTurn(EDartsSide.Player);
					dartsGameplaySession.UpdateBoardRemainingScore(playRefresh: false);
					dartsGameplaySession.SetStage(EDartsStage.RoundStart);
					val2 = dartsGameplaySession.Presentation.PlayTurnReady(EDartsSide.Player, dartsGameplaySession.Context.Token);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeginInitialPlayerTurn_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_00c9;
				}
				dartsGameplaySession.ReportFatalError(dartsResult.Message);
				goto end_IL_000e;
				IL_0136:
				val.GetResult();
				goto end_IL_000e;
				IL_00c9:
				val.GetResult();
				if (dartsGameplaySession.IsSessionCurrent())
				{
					dartsGameplaySession.SetStage(EDartsStage.PlayerThrow);
					val2 = dartsGameplaySession.PrepareNextPlayerThrow();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeginInitialPlayerTurn_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0136;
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
	private struct _003CContinueAfterCommittedThrow_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsThrowRecord record;

		public DartsGameplaySession _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (record.Result == EDartsThrowResult.Checkout)
					{
						if (record.Owner == EDartsSide.Player && dartsGameplaySession.Context.Model.TurnRecords.Count == dartsGameplaySession.Context.Config.Rule.DartsPerTurn)
						{
							val2 = dartsGameplaySession.PlayTurnSummary();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CContinueAfterCommittedThrow_003Ed__40>(ref val, ref this);
								return;
							}
							goto IL_00c8;
						}
						goto IL_00dc;
					}
					if (dartsGameplaySession.Context.Model.TurnRecords.Count >= dartsGameplaySession.Context.Config.Rule.DartsPerTurn)
					{
						val2 = dartsGameplaySession.FinishTurn();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CContinueAfterCommittedThrow_003Ed__40>(ref val, ref this);
							return;
						}
						break;
					}
					if (record.Owner == EDartsSide.Player)
					{
						val2 = dartsGameplaySession.PrepareNextPlayerThrow();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CContinueAfterCommittedThrow_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_01db;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013f;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01db;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00c8:
					val.GetResult();
					if (dartsGameplaySession.IsSessionCurrent())
					{
						goto IL_00dc;
					}
					goto end_IL_000e;
					IL_01db:
					val.GetResult();
					goto end_IL_000e;
					IL_013f:
					val.GetResult();
					goto end_IL_000e;
					IL_00dc:
					val2 = dartsGameplaySession.FinishMatch(record.Owner, EDartsSettlementReason.Checkout);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CContinueAfterCommittedThrow_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_013f;
				}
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
	private struct _003CEnterPlay_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_018f;
					}
					val2 = dartsGameplaySession.Presentation.PreparePlayScene(dartsGameplaySession.Context.Token).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterPlay_003Ed__36>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val2.GetResult())
				{
					dartsGameplaySession.ReportFatalError("Darts board preparation failed");
				}
				else if (dartsGameplaySession.IsSessionCurrent())
				{
					dartsGameplaySession.BoardEffects.Initialize(dartsGameplaySession.Context.Model.MatchState.MachineEntityId, dartsGameplaySession.Context.Config.BoardLayout.LogicalBoardRadiusMm, dartsGameplaySession.Context.Config.MaterialHitDurationSeconds, dartsGameplaySession.Context.Config.MaterialRefreshDurationSeconds);
					dartsGameplaySession.Context.Model.SetLaunchStage(EDartsLaunchStage.BoardReady);
					dartsGameplaySession.SetStage(EDartsStage.BoardReady);
					dartsGameplaySession.InputAdapter.Bind();
					EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)dartsGameplaySession.OnViewportChanged);
					UniTask val3 = dartsGameplaySession.BeginInitialPlayerTurn();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterPlay_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_018f;
				}
				goto end_IL_000e;
				IL_018f:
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
	private struct _003CFinishMatch_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		public EDartsSide winner;

		public EDartsSettlementReason reason;

		private DartsFinishPayload _003Cpayload_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0232;
				}
				if (!dartsGameplaySession.FinishFlowStarted)
				{
					dartsGameplaySession.FinishFlowStarted = true;
					dartsGameplaySession.SetPlayerThrowInputEnabled(enabled: false);
					dartsGameplaySession.BubbleController.Cancel();
					val = dartsGameplaySession.WaitForConfiguredDuration(dartsGameplaySession.Context.Config.SettlementDuration).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFinishMatch_003Ed__54>(ref val, ref this);
						return;
					}
					goto IL_00a6;
				}
				goto end_IL_000e;
				IL_0232:
				val2.GetResult();
				if (dartsGameplaySession.IsSessionCurrent())
				{
					dartsGameplaySession.Context.OnFinished(winner == EDartsSide.Player);
					EventSystem.Instance.Emit(EEventName.DartsSettlementRequested, _003Cpayload_003E5__2, DartsStatsBuilder.Build(_003Cpayload_003E5__2, dartsGameplaySession.Context.Config.Rule));
				}
				goto end_IL_000e;
				IL_00a6:
				if (val.GetResult())
				{
					dartsGameplaySession.Presentation.RecycleTurnDarts(EDartsProjectileRecycleMode.ReleaseAll);
					DartsModel model = dartsGameplaySession.Context.Model;
					_003Cpayload_003E5__2 = new DartsFinishPayload
					{
						MatchId = model.MatchState.MatchId,
						MatchGeneration = model.MatchState.MatchGeneration,
						Winner = winner,
						Reason = reason,
						Mode = model.MatchState.Mode,
						Round = model.MatchState.Round,
						PlayerRemain = model.MatchState.PlayerRemain,
						OpponentRemain = model.MatchState.OpponentRemain,
						Records = NoLinq.ToList<DartsThrowRecord>((IEnumerable<DartsThrowRecord>)model.MatchState.AllRecords)
					};
					model.LockLocalFinishResult(_003Cpayload_003E5__2);
					dartsGameplaySession.SetStage(EDartsStage.Settlement);
					EventSystem.Instance.Emit(EEventName.DartsMatchFinished, winner, reason, _003Cpayload_003E5__2);
					dartsGameplaySession.Context.FinishMatch(_003Cpayload_003E5__2, dartsGameplaySession.Context.Token);
					UniTask val3 = dartsGameplaySession.Presentation.PlaySettlement(_003Cpayload_003E5__2, dartsGameplaySession.Context.Token);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishMatch_003Ed__54>(ref val2, ref this);
						return;
					}
					goto IL_0232;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpayload_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpayload_003E5__2 = null;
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
	private struct _003CFinishOpponentTurn_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private DartsModel _003Cmodel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_042b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0430: Unknown result type (might be due to invalid IL or missing references)
			//IL_0438: Unknown result type (might be due to invalid IL or missing references)
			//IL_049e: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0463: Unknown result type (might be due to invalid IL or missing references)
			//IL_0468: Unknown result type (might be due to invalid IL or missing references)
			//IL_046c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0471: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_036f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_0412: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_0488: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				switch (num)
				{
				default:
				{
					_003Cmodel_003E5__2 = dartsGameplaySession.Context.Model;
					dartsGameplaySession.SetStage(EDartsStage.RoundLimitJudge);
					EDartsRoundLimitResult eDartsRoundLimitResult = DartsScoreUtil.JudgeRoundLimit(_003Cmodel_003E5__2.MatchState.Round, _003Cmodel_003E5__2.MatchState.RoundLimit, _003Cmodel_003E5__2.MatchState.PlayerRemain, _003Cmodel_003E5__2.MatchState.OpponentRemain);
					if (eDartsRoundLimitResult != EDartsRoundLimitResult.Invalid)
					{
						if (eDartsRoundLimitResult != EDartsRoundLimitResult.Continue)
						{
							val3 = dartsGameplaySession.FinishMatch((eDartsRoundLimitResult != EDartsRoundLimitResult.PlayerWin) ? EDartsSide.Opponent : EDartsSide.Player, EDartsSettlementReason.RoundLimit);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishOpponentTurn_003Ed__46>(ref val, ref this);
								return;
							}
							goto IL_0109;
						}
						val2 = dartsGameplaySession.WaitForConfiguredDuration(dartsGameplaySession.Context.Config.ExchangeTurnDuration).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFinishOpponentTurn_003Ed__46>(ref val2, ref this);
							return;
						}
						goto IL_0180;
					}
					dartsGameplaySession.ReportFatalError("Darts final round tie invariant failed");
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0180;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0233;
				case 3:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_030e;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03c0;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0447;
				case 6:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0109:
					val.GetResult();
					goto end_IL_000e;
					IL_0180:
					if (val2.GetResult())
					{
						dartsGameplaySession.Presentation.RecycleTurnDarts(EDartsProjectileRecycleMode.PreserveScoreBlocking);
						DartsResult dartsResult = _003Cmodel_003E5__2.AdvanceRound();
						if (dartsResult.Success)
						{
							dartsGameplaySession.SetStage(EDartsStage.ChangeTurn);
							val3 = dartsGameplaySession.Presentation.PlayTurnExchange(EDartsSide.Opponent, EDartsSide.Player, dartsGameplaySession.Context.Token);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishOpponentTurn_003Ed__46>(ref val, ref this);
								return;
							}
							goto IL_0233;
						}
						dartsGameplaySession.ReportFatalError(dartsResult.Message);
					}
					goto end_IL_000e;
					IL_0233:
					val.GetResult();
					if (dartsGameplaySession.IsSessionCurrent())
					{
						DartsResult dartsResult2 = _003Cmodel_003E5__2.BeginTurn(EDartsSide.Player);
						if (dartsResult2.Success)
						{
							dartsGameplaySession.BubbleController.BeginTurn(EDartsSide.Player);
							dartsGameplaySession.BoardEffects.ApplyForbidHitRegionNextPlayerTurn(CopyBlockedRegionLocations(_003Cmodel_003E5__2.MatchState.PlayerScoreBlockedRegions));
							dartsGameplaySession.UpdateBoardRemainingScore(playRefresh: true);
							val2 = dartsGameplaySession.BoardEffects.WaitForRefreshCompleted(dartsGameplaySession.Context.Token).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFinishOpponentTurn_003Ed__46>(ref val2, ref this);
								return;
							}
							goto IL_030e;
						}
						dartsGameplaySession.ReportFatalError(dartsResult2.Message);
					}
					goto end_IL_000e;
					IL_03c0:
					val.GetResult();
					if (dartsGameplaySession.IsSessionCurrent())
					{
						goto IL_03d4;
					}
					goto end_IL_000e;
					IL_03d4:
					dartsGameplaySession.SetStage(EDartsStage.RoundStart);
					val3 = dartsGameplaySession.Presentation.PlayTurnReady(EDartsSide.Player, dartsGameplaySession.Context.Token);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishOpponentTurn_003Ed__46>(ref val, ref this);
						return;
					}
					goto IL_0447;
					IL_030e:
					if (val2.GetResult())
					{
						EventSystem.Instance.Emit(EEventName.DartsTurnChanged, EDartsSide.Opponent, EDartsSide.Player, _003Cmodel_003E5__2.MatchState.Round);
						if (DartsSequencePolicy.ShouldPlayPlayerExchangeTurn(_003Cmodel_003E5__2.MatchState.Round))
						{
							val3 = dartsGameplaySession.Presentation.PlayPlayerExchangeTurn(dartsGameplaySession.Context.Token);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishOpponentTurn_003Ed__46>(ref val, ref this);
								return;
							}
							goto IL_03c0;
						}
						goto IL_03d4;
					}
					goto end_IL_000e;
					IL_0447:
					val.GetResult();
					if (dartsGameplaySession.IsSessionCurrent())
					{
						dartsGameplaySession.SetStage(EDartsStage.PlayerThrow);
						val3 = dartsGameplaySession.PrepareNextPlayerThrow();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishOpponentTurn_003Ed__46>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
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
	private struct _003CFinishPlayerTurn_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private DartsModel _003Cmodel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0336: Unknown result type (might be due to invalid IL or missing references)
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				UniTask val3;
				switch (num)
				{
				default:
					_003Cmodel_003E5__2 = dartsGameplaySession.Context.Model;
					val2 = dartsGameplaySession.WaitForConfiguredDuration(dartsGameplaySession.Context.Config.ExchangeTurnDuration).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFinishPlayerTurn_003Ed__45>(ref val2, ref this);
						return;
					}
					goto IL_00a5;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a5;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ff;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029a;
				case 4:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_031a;
				case 5:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_031a:
					val.GetResult();
					if (dartsGameplaySession.IsSessionCurrent())
					{
						dartsGameplaySession.SetStage(EDartsStage.AiTurn);
						val3 = dartsGameplaySession.RunAiTurn();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishPlayerTurn_003Ed__45>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_00a5:
					if (val2.GetResult())
					{
						dartsGameplaySession.Presentation.RecycleTurnDarts(EDartsProjectileRecycleMode.ReleaseAll);
						dartsGameplaySession.SetStage(EDartsStage.ChangeTurn);
						val3 = dartsGameplaySession.Presentation.PlayTurnExchange(EDartsSide.Player, EDartsSide.Opponent, dartsGameplaySession.Context.Token);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishPlayerTurn_003Ed__45>(ref val, ref this);
							return;
						}
						goto IL_0133;
					}
					goto end_IL_000e;
					IL_01ff:
					if (val2.GetResult())
					{
						EventSystem.Instance.Emit(EEventName.DartsTurnChanged, EDartsSide.Player, EDartsSide.Opponent, _003Cmodel_003E5__2.MatchState.Round);
						val3 = dartsGameplaySession.Presentation.PlayOpponentEntrance(dartsGameplaySession.Context.Token);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishPlayerTurn_003Ed__45>(ref val, ref this);
							return;
						}
						goto IL_029a;
					}
					goto end_IL_000e;
					IL_029a:
					val.GetResult();
					if (dartsGameplaySession.IsSessionCurrent())
					{
						val3 = dartsGameplaySession.Presentation.PlayTurnReady(EDartsSide.Opponent, dartsGameplaySession.Context.Token);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishPlayerTurn_003Ed__45>(ref val, ref this);
							return;
						}
						goto IL_031a;
					}
					goto end_IL_000e;
					IL_0133:
					val.GetResult();
					if (dartsGameplaySession.IsSessionCurrent())
					{
						DartsResult dartsResult = _003Cmodel_003E5__2.BeginTurn(EDartsSide.Opponent);
						if (dartsResult.Success)
						{
							dartsGameplaySession.BubbleController.BeginTurn(EDartsSide.Opponent);
							_003Cmodel_003E5__2.ClearPlayerScoreBlockedRegions();
							dartsGameplaySession.BoardEffects.ClearForbiddenHitLocations(playRefresh: false);
							dartsGameplaySession.UpdateBoardRemainingScore(playRefresh: true);
							val2 = dartsGameplaySession.BoardEffects.WaitForRefreshCompleted(dartsGameplaySession.Context.Token).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFinishPlayerTurn_003Ed__45>(ref val2, ref this);
								return;
							}
							goto IL_01ff;
						}
						dartsGameplaySession.ReportFatalError(dartsResult.Message);
					}
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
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
	private struct _003CFinishTurn_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = dartsGameplaySession.PlayTurnSummary();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishTurn_003Ed__42>(ref val, ref this);
						return;
					}
					goto IL_0077;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0077;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f9;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00f9:
					val.GetResult();
					goto end_IL_000e;
					IL_0077:
					val.GetResult();
					if (dartsGameplaySession.IsSessionCurrent())
					{
						if (dartsGameplaySession.Context.Model.MatchState.ActingSide == EDartsSide.Player)
						{
							val2 = dartsGameplaySession.FinishPlayerTurn();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishTurn_003Ed__42>(ref val, ref this);
								return;
							}
							goto IL_00f9;
						}
						val2 = dartsGameplaySession.FinishOpponentTurn();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishTurn_003Ed__42>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
				}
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
	private struct _003CPlayTurnSummary_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dartsGameplaySession.SetStage(EDartsStage.TurnSummary);
					DartsTurnSummary dartsTurnSummary = dartsGameplaySession.BuildTurnSummary();
					dartsGameplaySession.BubbleController.TryShowTurnScoreBubble(dartsTurnSummary);
					if (dartsTurnSummary.SpecialScore != EDartsSpecialTurnScore.None)
					{
						EventSystem.Instance.Emit(EEventName.DartsSpecialTurnScore, dartsTurnSummary.Side, dartsTurnSummary.AppliedTotal, dartsTurnSummary.SpecialScore);
					}
					UniTask val = dartsGameplaySession.Presentation.PlayTurnSummary(dartsTurnSummary, dartsGameplaySession.Context.Token);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTurnSummary_003Ed__43>(ref val2, ref this);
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
				dartsGameplaySession.IsSessionCurrent();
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
	private struct _003CPrepareNextPlayerThrow_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				bool flag;
				if (!dartsGameplaySession.Stopped)
				{
					dartsGameplaySession.PlayerThrowReady = false;
					dartsGameplaySession.SetPlayerThrowInputEnabled(enabled: false);
					dartsGameplaySession.Presentation.SetPlayerThrowUiVisible(visible: false);
					flag = dartsGameplaySession.Context.Model.TurnRecords.Count > 0;
					if (flag)
					{
						val = dartsGameplaySession.WaitForConfiguredDuration(dartsGameplaySession.Context.Config.PlayerThrowDartDuration).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareNextPlayerThrow_003Ed__41>(ref val, ref this);
							return;
						}
						goto IL_00c4;
					}
					goto IL_00d0;
				}
				goto end_IL_000e;
				IL_00d0:
				if (!flag)
				{
					DartsModel model = dartsGameplaySession.Context.Model;
					if (dartsGameplaySession.IsSessionCurrent() && model.Stage == EDartsStage.PlayerThrow && model.PendingThrow == null)
					{
						int randomState = Random.Shared.Next();
						_ = model.TurnRecords.Count;
						if (!dartsGameplaySession.Context.Config.ResolvedDartsById.TryGetValue(model.MatchState.SelectedDartId, out var value))
						{
							dartsGameplaySession.ReportFatalError($"Resolved dart config is missing for DartItem {model.MatchState.SelectedDartId}");
						}
						else
						{
							dartsGameplaySession.RealtimeThrowState = new DartsRealtimeThrowState(DartsAimSimulator.CreateInitialState(randomState, dartsGameplaySession.InputAdapter.GetCurrentDevice(), dartsGameplaySession.Context.Config.MotionQte, dartsGameplaySession.Context.Config.BoardLayout.LogicalBoardRadiusMm), DartsQteSimulator.CreateInitialState(), in value);
							model.SetThrowSimulationState(dartsGameplaySession.RealtimeThrowState.Aim, dartsGameplaySession.RealtimeThrowState.Qte);
							dartsGameplaySession.PlayerThrowReady = true;
							dartsGameplaySession.Presentation.SetPlayerThrowUiVisible(visible: true);
							if (!dartsGameplaySession.PlayerInputPaused && !dartsGameplaySession.ViewportAdaptationInProgress)
							{
								dartsGameplaySession.SetPlayerThrowInputEnabled(enabled: true);
							}
						}
					}
				}
				goto end_IL_000e;
				IL_00c4:
				flag = !val.GetResult();
				goto IL_00d0;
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
	private struct _003CRebuildBoardGeometryAfterViewportChanged_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		public int generation;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0103;
					}
					dartsGameplaySession.SetPlayerThrowInputEnabled(enabled: false);
					YieldAwaitable val2 = UniTask.Yield();
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRebuildBoardGeometryAfterViewportChanged_003Ed__66>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				if (dartsGameplaySession.IsSessionCurrent() && generation == dartsGameplaySession.ViewportAdaptationGeneration)
				{
					val = dartsGameplaySession.Presentation.RebuildBoardGeometry(dartsGameplaySession.Context.Token).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRebuildBoardGeometryAfterViewportChanged_003Ed__66>(ref val, ref this);
						return;
					}
					goto IL_0103;
				}
				goto end_IL_000e;
				IL_0103:
				bool result = val.GetResult();
				if (dartsGameplaySession.IsSessionCurrent() && generation == dartsGameplaySession.ViewportAdaptationGeneration)
				{
					if (!result)
					{
						dartsGameplaySession.ReportFatalError("Darts board adaptation failed after viewport changed");
					}
					else
					{
						dartsGameplaySession.ViewportAdaptationInProgress = false;
						if (dartsGameplaySession.PlayerThrowReady && !dartsGameplaySession.PlayerInputPaused && dartsGameplaySession.Context.Model.Stage == EDartsStage.PlayerThrow)
						{
							dartsGameplaySession.SetPlayerThrowInputEnabled(enabled: true);
						}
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
	private struct _003CRequestThrow_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private Awaiter<DartsValueResult<DartsCommitResult>> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_006f;
				}
				DartsModel model = dartsGameplaySession.Context.Model;
				DartsAsyncGuard guard = default;
				if (!dartsGameplaySession.Stopped && model.Stage == EDartsStage.PlayerThrow && !dartsGameplaySession.ThrowRequestLocked && model.PendingThrow == null && dartsGameplaySession.Presentation.CanAcceptThrowInput())
				{
					dartsGameplaySession.ThrowRequestLocked = true;
					dartsGameplaySession.PlayerThrowReady = false;
					dartsGameplaySession.SetPlayerThrowInputEnabled(enabled: false);
					guard = dartsGameplaySession.CaptureAsyncGuard(EDartsStage.PlayerThrow);
					goto IL_006f;
				}
				goto end_IL_000e;
				IL_006f:
				try
				{
					Awaiter<DartsValueResult<DartsCommitResult>> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ee;
					}
					Awaiter val2;
					if (num == 1)
					{
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_017d;
					}
					DartsPendingThrowResult dartsPendingThrowResult = dartsGameplaySession.CreatePlayerPendingThrow(guard);
					if (dartsPendingThrowResult != null)
					{
						val = dartsGameplaySession.ThrowPipeline.Submit(dartsPendingThrowResult, guard).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<DartsCommitResult>>, _003CRequestThrow_003Ed__28>(ref val, ref this);
							return;
						}
						goto IL_00ee;
					}
					goto end_IL_006f;
					IL_017d:
					val2.GetResult();
					goto end_IL_006f;
					IL_00ee:
					DartsValueResult<DartsCommitResult> result = val.GetResult();
					if (result.Success && result.Value.Status == EDartsCommitStatus.Committed)
					{
						UniTask val3 = dartsGameplaySession.ContinueAfterCommittedThrow(result.Value.Record);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestThrow_003Ed__28>(ref val2, ref this);
							return;
						}
						goto IL_017d;
					}
					end_IL_006f:;
				}
				catch (Exception error)
				{
					dartsGameplaySession.ReportFatalError(dartsGameplaySession.ToErrorMessage(error));
				}
				finally
				{
					if (num < 0)
					{
						dartsGameplaySession.ThrowRequestLocked = false;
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
	private struct _003CRunAiTurn_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private DartsModel _003Cmodel_003E5__2;

		private DartsTurnPlan _003Cplan_003E5__3;

		private int _003CactionIndex_003E5__4;

		private Awaiter<DartsValueResult<bool>> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private Awaiter<bool> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			//IL_032f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_0338: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Unknown result type (might be due to invalid IL or missing references)
			//IL_034f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				Awaiter<DartsValueResult<bool>> val3;
				Awaiter val;
				Awaiter<bool> val2;
				UniTask val4;
				bool flag;
				DartsValueResult<bool> result;
				switch (num)
				{
				default:
				{
					_003Cmodel_003E5__2 = dartsGameplaySession.Context.Model;
					string turnId = $"{_003Cmodel_003E5__2.MatchState.MatchGeneration}:{_003Cmodel_003E5__2.MatchState.Round}:{1}";
					_003Cplan_003E5__3 = dartsGameplaySession.BuildBasicAiTurnPlan(turnId);
					dartsGameplaySession.Presentation.RenderOpponentAiPlan(_003Cplan_003E5__3);
					_003CactionIndex_003E5__4 = 0;
					goto IL_02b2;
				}
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015f;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0204;
				case 2:
					val2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_028b;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02b2:
					if (_003CactionIndex_003E5__4 < _003Cplan_003E5__3.Actions.Count)
					{
						if (_003Cmodel_003E5__2.Stage == EDartsStage.AiTurn)
						{
							dartsGameplaySession.Presentation.UpdateOpponentAiAction(_003CactionIndex_003E5__4, completed: false);
							val3 = dartsGameplaySession.ActionExecutor.Execute(_003Cplan_003E5__3.Actions[_003CactionIndex_003E5__4], dartsGameplaySession.CaptureAsyncGuard(EDartsStage.AiTurn)).GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<bool>>, _003CRunAiTurn_003Ed__47>(ref val3, ref this);
								return;
							}
							goto IL_015f;
						}
					}
					else
					{
						if (_003Cmodel_003E5__2.MatchState.PlayerRemain == _003Cplan_003E5__3.ProjectedEndState.PlayerRemain && _003Cmodel_003E5__2.MatchState.OpponentRemain == _003Cplan_003E5__3.ProjectedEndState.OpponentRemain)
						{
							val4 = dartsGameplaySession.FinishTurn();
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunAiTurn_003Ed__47>(ref val, ref this);
								return;
							}
							break;
						}
						dartsGameplaySession.ReportFatalError("Darts AI executed state does not match the frozen turn plan");
					}
					goto end_IL_000e;
					IL_028b:
					flag = !val2.GetResult();
					goto IL_0297;
					IL_0297:
					if (!flag)
					{
						int num2 = _003CactionIndex_003E5__4 + 1;
						_003CactionIndex_003E5__4 = num2;
						goto IL_02b2;
					}
					goto end_IL_000e;
					IL_015f:
					result = val3.GetResult();
					if (result.Success)
					{
						dartsGameplaySession.Presentation.UpdateOpponentAiAction(_003CactionIndex_003E5__4, completed: true);
						dartsGameplaySession.Presentation.RenderDebugSnapshot(_003Cmodel_003E5__2.MatchState);
						if (result.Value)
						{
							val4 = dartsGameplaySession.FinishMatch(EDartsSide.Opponent, EDartsSettlementReason.Checkout);
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunAiTurn_003Ed__47>(ref val, ref this);
								return;
							}
							goto IL_0204;
						}
						flag = _003CactionIndex_003E5__4 + 1 < _003Cplan_003E5__3.Actions.Count;
						if (flag)
						{
							val2 = dartsGameplaySession.WaitForAiThrowInterval().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRunAiTurn_003Ed__47>(ref val2, ref this);
								return;
							}
							goto IL_028b;
						}
						goto IL_0297;
					}
					goto end_IL_000e;
					IL_0204:
					val.GetResult();
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003Cplan_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
			_003Cplan_003E5__3 = null;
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
	private struct _003CStartFormal_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011a;
					}
					dartsGameplaySession.Context.Model.SetLaunchStage(EDartsLaunchStage.Greeting);
					val2 = dartsGameplaySession.Presentation.PlayGreeting(dartsGameplaySession.Context.Token);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartFormal_003Ed__26>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				if (dartsGameplaySession.IsSessionCurrent())
				{
					dartsGameplaySession.Context.Model.SetLaunchStage(EDartsLaunchStage.PlotContextExited);
					dartsGameplaySession.Context.Model.SetLaunchStage(EDartsLaunchStage.EnterPlay);
					val2 = dartsGameplaySession.EnterPlay();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartFormal_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_011a;
				}
				goto end_IL_000e;
				IL_011a:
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
	private struct _003CWaitForAiThrowInterval_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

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
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = dartsGameplaySession.WaitForConfiguredDuration(dartsGameplaySession.Context.Config.Ai.AiActionIntervalSeconds).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitForAiThrowInterval_003Ed__50>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CWaitForConfiguredDuration_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		public float durationSeconds;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Expected Obj, but got Unknown
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f2;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018c;
				}
				DartsCancellationToken token = dartsGameplaySession.Context.Token;
				UniTaskCompletionSource<bool> completionSource;
				bool completed;
				TimerHandle timerHandle;
				if (token.IsCancelled)
				{
					result = false;
				}
				else
				{
					if (!(durationSeconds <= 0f))
					{
						completionSource = new UniTaskCompletionSource<bool>();
						completed = false;
						timerHandle = null;
						token.AddListener(onCancelled);
						if (completed)
						{
							val = completionSource.Task.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitForConfiguredDuration_003Ed__51>(ref val, ref this);
								return;
							}
							goto IL_00f2;
						}
						timerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
						{
							if (!completed)
							{
								completed = true;
								token.RemoveListener(onCancelled);
								completionSource.TrySetResult(true);
							}
						}), durationSeconds * 1000f, (Stat)null, (string)null, true, 1f);
						val = completionSource.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitForConfiguredDuration_003Ed__51>(ref val, ref this);
							return;
						}
						goto IL_018c;
					}
					result = true;
				}
				goto end_IL_000e;
				IL_018c:
				result = val.GetResult();
				goto end_IL_000e;
				IL_00f2:
				result = val.GetResult();
				end_IL_000e:
				void onCancelled()
				{
					if (!completed)
					{
						completed = true;
						TimerHandle val2 = timerHandle;
						if (val2 != null)
						{
							val2.Remove();
						}
						timerHandle = null;
						completionSource.TrySetResult(false);
					}
				}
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

	private const float MILLISECONDS_TO_SECONDS = 0.001f;

	private const float SECONDS_TO_MILLISECONDS = 1000f;

	private const float DEFAULT_QTE_SPEED_SCALE = 1f;

	private const float BASIC_AI_MISS_OFFSET_MM = 10f;

	private readonly DartsInputAdapter InputAdapter = new DartsInputAdapter();

	private readonly DartsBoardEffectController BoardEffects = new DartsBoardEffectController();

	private readonly DartsPresentationCoordinator Presentation;

	private readonly DartsThrowPipeline ThrowPipeline;

	private readonly DartsActionExecutor ActionExecutor;

	private readonly DartsBubbleController BubbleController;

	private bool ThrowRequestLocked;

	private bool FinishFlowStarted;

	private bool PlayerThrowReady;

	private bool PlayerInputPaused;

	private bool ViewportAdaptationInProgress;

	private int ThrowSequence;

	private int ViewportAdaptationGeneration;

	private bool Stopped;

	private DartsRealtimeThrowState? RealtimeThrowState;

	private readonly DartsGameplaySessionContext Context;

	public DartsBoardLayoutSnapshot? BoardLayout { get; private set; }

	private DartsGameplaySession(DartsGameplaySessionContext context)
	{
		Context = context;
		BubbleController = new DartsBubbleController(Context.Config, () => Context.Model.MatchState, Context.PreparedResources.BubblePortraitRepository);
		Presentation = new DartsPresentationCoordinator(Context.Config.DebugPresentation);
		ThrowPipeline = new DartsThrowPipeline(new DartsThrowPipelineContext
		{
			Model = Context.Model,
			Presentation = Presentation,
			BoardEffects = BoardEffects,
			IsGuardCurrent = (DartsAsyncGuard guard) => IsGuardCurrent(guard),
			OnFatalError = (string message) =>
			{
				ReportFatalError(message);
			},
			OnCommitted = BubbleController.OnThrowCommitted
		});
		ActionExecutor = new DartsActionExecutor(Context.Model, Presentation, ThrowPipeline, ReportFatalError, BubbleController.TryShowOpponentSkillBubble);
	}

	public static DartsGameplaySession Create(DartsGameplaySessionContext context)
	{
		DartsGameplaySession dartsGameplaySession = new DartsGameplaySession(context);
		dartsGameplaySession.InstallPresentationAdapter();
		return dartsGameplaySession;
	}

	[AsyncStateMachine(typeof(_003CStartFormal_003Ed__26))]
	public UniTask StartFormal()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartFormal_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartFormal_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Tick(float deltaMilliseconds)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		if (Stopped)
		{
			return;
		}
		float deltaSeconds = Math.Max(0f, deltaMilliseconds) * 0.001f;
		Presentation.Tick(deltaSeconds);
		BoardEffects.Tick(deltaSeconds);
		DartsModel model = Context.Model;
		if (model.Stage != EDartsStage.PlayerThrow || model.PendingThrow != null || !Presentation.CanAcceptThrowInput())
		{
			return;
		}
		DartsRealtimeThrowState realtimeThrowState = RealtimeThrowState;
		if (realtimeThrowState != null)
		{
			DartsAimInputFrame input = InputAdapter.ConsumeFrame();
			DartsAimSimulator.TickInPlace(deltaSeconds, input, realtimeThrowState.Aim, Context.Config.MotionQte, realtimeThrowState.DartConfig, Context.Config.BoardLayout.LogicalBoardRadiusMm);
			DartsQteSimulator.TickInPlace(deltaSeconds, realtimeThrowState.Qte, Context.Config.MotionQte.QteCycleDurationSeconds);
			EventSystem.Instance.Emit(EEventName.DartsAimUpdated, realtimeThrowState.Aim, input.Device);
			Presentation.RenderDebugSnapshot(model.MatchState);
			if (input.ThrowPressedThisFrame)
			{
				RequestThrow();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRequestThrow_003Ed__28))]
	public UniTask RequestThrow()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestThrow_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestThrow_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Stop()
	{
		if (!Stopped)
		{
			Stopped = true;
			ViewportAdaptationGeneration++;
			SetPlayerThrowInputEnabled(enabled: false);
			Context.Token.Cancel();
			Presentation.CancelAll();
			EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnViewportChanged);
			InputAdapter.Unbind();
			Presentation.Destroy();
			BoardEffects.ClearAll();
			BubbleController.Cancel();
			ThrowRequestLocked = false;
			FinishFlowStarted = false;
			PlayerThrowReady = false;
			PlayerInputPaused = false;
			ViewportAdaptationInProgress = false;
			RealtimeThrowState = null;
		}
	}

	public void PausePlayerInput()
	{
		PlayerInputPaused = true;
		SetPlayerThrowInputEnabled(enabled: false);
	}

	public void ResumePlayerInput()
	{
		PlayerInputPaused = false;
		if (!Stopped && PlayerThrowReady && !ViewportAdaptationInProgress && Context.Model.Stage == EDartsStage.PlayerThrow)
		{
			SetPlayerThrowInputEnabled(enabled: true);
		}
	}

	public void FeedMobileAim(float x, float y)
	{
		if (!Stopped && Context.Model.Stage == EDartsStage.PlayerThrow)
		{
			InputAdapter.FeedMobileAxis(x, y);
		}
	}

	public void RequestMobileThrow()
	{
		if (!Stopped && Context.Model.Stage == EDartsStage.PlayerThrow)
		{
			InputAdapter.FeedMobileThrow();
		}
	}

	public void ShowError(IReadOnlyList<string> errors)
	{
		Presentation.ShowError(errors);
	}

	public void EnterError()
	{
		if (!Stopped && Context.Model.Stage != EDartsStage.Idle)
		{
			SetStage(EDartsStage.Error);
		}
	}

	[AsyncStateMachine(typeof(_003CEnterPlay_003Ed__36))]
	private UniTask EnterPlay()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterPlay_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterPlay_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InstallPresentationAdapter()
	{
		DartsRolePreviewCameraController prepareRoleCamera = Context.PrepareRoleCamera;
		Context.PrepareRoleCamera = null;
		DartsPresentationAdapter adapter = new DartsFormalPresentationAdapter(Context.Config, () => Context.Model.MatchState, Context.BoardCamera, prepareRoleCamera, Context.PreparedResources, ApplyBoardLayout);
		Presentation.SetAdapter(adapter);
	}

	[AsyncStateMachine(typeof(_003CBeginInitialPlayerTurn_003Ed__38))]
	private UniTask BeginInitialPlayerTurn()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBeginInitialPlayerTurn_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeginInitialPlayerTurn_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DartsPendingThrowResult? CreatePlayerPendingThrow(DartsAsyncGuard guard)
	{
		_ = Context.Model;
		DartsRealtimeThrowState realtimeThrowState = RealtimeThrowState;
		if (realtimeThrowState == null)
		{
			ReportFatalError("Darts player throw context is incomplete");
			return null;
		}
		DartsResolvedDartConfig dart = realtimeThrowState.DartConfig;
		EDartsThrowGrade grade = DartsQteSimulator.SampleGrade(realtimeThrowState.Qte.NormalizedPosition, dart.PerfectWindowRatio, dart.GoodWindowRatio);
		DartsBoardLocal dartsBoardLocal = DartsQteSimulator.ResolveFinalLocal(realtimeThrowState.Aim.CurrentLocal, grade, in dart, DartsRuntimeRandomSource.Shared);
		DartsHitResult hit = DartsScoreUtil.ScoreBoardLocal(dartsBoardLocal, Context.Config.Rule.BoardGeometry);
		return BuildPending(dartsBoardLocal, grade, hit, EDartsSide.Player, guard);
	}

	[AsyncStateMachine(typeof(_003CContinueAfterCommittedThrow_003Ed__40))]
	private UniTask ContinueAfterCommittedThrow(DartsThrowRecord record)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CContinueAfterCommittedThrow_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.record = record;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CContinueAfterCommittedThrow_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareNextPlayerThrow_003Ed__41))]
	private UniTask PrepareNextPlayerThrow()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareNextPlayerThrow_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareNextPlayerThrow_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFinishTurn_003Ed__42))]
	private UniTask FinishTurn()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishTurn_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishTurn_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTurnSummary_003Ed__43))]
	private UniTask PlayTurnSummary()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTurnSummary_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTurnSummary_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DartsTurnSummary BuildTurnSummary()
	{
		List<DartsThrowRecord> turnRecords = Context.Model.TurnRecords;
		int num = 0;
		foreach (DartsThrowRecord item in turnRecords)
		{
			num += item.AppliedScore;
		}
		return new DartsTurnSummary
		{
			Side = Context.Model.MatchState.ActingSide,
			AppliedTotal = num,
			SpecialScore = DartsScoreUtil.GetSpecialTurnScore(turnRecords, Context.Config.Rule),
			Records = NoLinq.ToList<DartsThrowRecord>((IEnumerable<DartsThrowRecord>)turnRecords)
		};
	}

	[AsyncStateMachine(typeof(_003CFinishPlayerTurn_003Ed__45))]
	private UniTask FinishPlayerTurn()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishPlayerTurn_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishPlayerTurn_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFinishOpponentTurn_003Ed__46))]
	private UniTask FinishOpponentTurn()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishOpponentTurn_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishOpponentTurn_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunAiTurn_003Ed__47))]
	private UniTask RunAiTurn()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunAiTurn_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunAiTurn_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DartsTurnPlan BuildBasicAiTurnPlan(string turnId)
	{
		DartsMatchState matchState = Context.Model.MatchState;
		int num = matchState.OpponentRemain;
		List<DartsActionPlan> list = new List<DartsActionPlan>(Context.Config.Rule.DartsPerTurn);
		for (int i = 0; i < Context.Config.Rule.DartsPerTurn; i++)
		{
			if (num <= 0)
			{
				break;
			}
			DartsTargetZone target = SelectBasicAiTarget(num, Context.Config.Rule.DartsPerTurn - i);
			DartsHitResult dartsHitResult = DartsScoreUtil.ScoreBoardLocal(target.CanonicalPoint, Context.Config.Rule.BoardGeometry);
			DartsThrowJudgeResult dartsThrowJudgeResult = DartsScoreUtil.JudgeThrow(num, dartsHitResult.RawScore);
			EDartsProjectileDisposition eDartsProjectileDisposition = dartsThrowJudgeResult.Result switch
			{
				EDartsThrowResult.Bust => EDartsProjectileDisposition.Bust, 
				EDartsThrowResult.Checkout => EDartsProjectileDisposition.Checkout, 
				_ => EDartsProjectileDisposition.Normal, 
			};
			EDartsHitMode hitMode = ((dartsHitResult.Region == EDartsRegion.Miss) ? EDartsHitMode.Miss : EDartsHitMode.Precise);
			DartsProjectilePlan item = new DartsProjectilePlan(0, (eDartsProjectileDisposition != EDartsProjectileDisposition.Checkout) ? EDartsAiStage.Normal : EDartsAiStage.Checkout, target, hitMode, target.CanonicalPoint, dartsHitResult.Region, dartsHitResult.RadialBand, dartsHitResult.SectorBaseScore, dartsHitResult.RawScore, dartsThrowJudgeResult.AppliedScore, eDartsProjectileDisposition, num, dartsThrowJudgeResult.NextRemain);
			list.Add(new DartsActionPlan($"{turnId}:{i}", EDartsSide.Opponent, EDartsActionKind.Single, simultaneous: false, consumeRemainingTurn: false, new _003C_003Ez__ReadOnlySingleElementList<DartsProjectilePlan>(item)));
			num = dartsThrowJudgeResult.NextRemain;
			if (eDartsProjectileDisposition == EDartsProjectileDisposition.Checkout)
			{
				break;
			}
		}
		return new DartsTurnPlan(turnId, EDartsSide.Opponent, matchState.Round, list, new DartsProjectedMatchState(matchState.PlayerRemain, num, (num == 0) ? new EDartsSide?(EDartsSide.Opponent) : ((EDartsSide?)null)));
	}

	private DartsTargetZone SelectBasicAiTarget(int remain, int availableProjectiles)
	{
		if (Context.Config.CheckoutSolver.TrySolve(remain, availableProjectiles, out DartsCheckoutRoute route) && route != null && route.Count > 0)
		{
			return route.Targets[0];
		}
		DartsTargetZone? dartsTargetZone = null;
		int num = 0;
		DartsTargetZone[] scoringZones = Context.Config.BoardLookup.ScoringZones;
		for (int i = 0; i < scoringZones.Length; i++)
		{
			DartsTargetZone value = scoringZones[i];
			DartsThrowJudgeResult dartsThrowJudgeResult = DartsScoreUtil.JudgeThrow(remain, value.RawScore);
			if (dartsThrowJudgeResult.Result != EDartsThrowResult.Bust && dartsThrowJudgeResult.AppliedScore > num)
			{
				dartsTargetZone = value;
				num = dartsThrowJudgeResult.AppliedScore;
			}
		}
		if (dartsTargetZone.HasValue)
		{
			return dartsTargetZone.Value;
		}
		DartsBoardLocal canonicalPoint = new DartsBoardLocal
		{
			Xmm = Context.Config.Rule.BoardGeometry.BoardRadiusMm + 10f,
			Ymm = 0f
		};
		return new DartsTargetZone(EDartsRegion.Miss, 0, 0, canonicalPoint);
	}

	[AsyncStateMachine(typeof(_003CWaitForAiThrowInterval_003Ed__50))]
	private UniTask<bool> WaitForAiThrowInterval()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForAiThrowInterval_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForAiThrowInterval_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForConfiguredDuration_003Ed__51))]
	private UniTask<bool> WaitForConfiguredDuration(float durationSeconds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForConfiguredDuration_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.durationSeconds = durationSeconds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForConfiguredDuration_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DartsPendingThrowResult BuildPending(DartsBoardLocal boardLocal, EDartsThrowGrade grade, DartsHitResult hit, EDartsSide side, DartsAsyncGuard guard)
	{
		DartsModel model = Context.Model;
		int num = ((side == EDartsSide.Player) ? model.MatchState.PlayerRemain : model.MatchState.OpponentRemain);
		int rawScore = hit.RawScore;
		bool flag = side == EDartsSide.Player && DartsScoreUtil.IsScoreBlocked(hit, model.MatchState.PlayerScoreBlockedRegions);
		DartsThrowJudgeResult dartsThrowJudgeResult = (flag ? DartsScoreUtil.JudgeBlockedThrow(num) : DartsScoreUtil.JudgeThrow(num, rawScore));
		string text = $"{guard.Generation}-{(int)side}-{model.MatchState.Round}-{model.TurnRecords.Count}-{++ThrowSequence}";
		DartsPendingThrowResult dartsPendingThrowResult = new DartsPendingThrowResult
		{
			ThrowId = text,
			ActionId = text,
			ProjectileIndex = 0,
			MatchGeneration = guard.Generation,
			Owner = side,
			Round = model.MatchState.Round,
			ThrowIndex = model.TurnRecords.Count,
			BoardLocal = new DartsBoardLocal
			{
				Xmm = boardLocal.Xmm,
				Ymm = boardLocal.Ymm
			},
			Region = hit.Region,
			RadialBand = hit.RadialBand,
			SectorBaseScore = hit.SectorBaseScore,
			RawScore = rawScore,
			AppliedScore = dartsThrowJudgeResult.AppliedScore,
			Result = dartsThrowJudgeResult.Result
		};
		DartsPendingThrowResult dartsPendingThrowResult2 = dartsPendingThrowResult;
		dartsPendingThrowResult2.Disposition = dartsThrowJudgeResult.Result switch
		{
			EDartsThrowResult.Bust => EDartsProjectileDisposition.Bust, 
			EDartsThrowResult.Checkout => EDartsProjectileDisposition.Checkout, 
			_ => EDartsProjectileDisposition.Normal, 
		};
		dartsPendingThrowResult.PlannedRemainBefore = num;
		dartsPendingThrowResult.PlannedRemainAfter = dartsThrowJudgeResult.NextRemain;
		dartsPendingThrowResult.ScoreBlockedByRegion = flag;
		dartsPendingThrowResult.Grade = grade;
		return dartsPendingThrowResult;
	}

	private static IReadOnlyList<DartsBoardLocal> CopyBlockedRegionLocations(IReadOnlyList<DartsBlockedRegion> blockedRegions)
	{
		if (blockedRegions.Count == 0)
		{
			return Array.Empty<DartsBoardLocal>();
		}
		DartsBoardLocal[] array = new DartsBoardLocal[blockedRegions.Count];
		for (int i = 0; i < blockedRegions.Count; i++)
		{
			DartsBoardLocal boardLocal = blockedRegions[i].BoardLocal;
			array[i] = new DartsBoardLocal
			{
				Xmm = boardLocal.Xmm,
				Ymm = boardLocal.Ymm
			};
		}
		return array;
	}

	[AsyncStateMachine(typeof(_003CFinishMatch_003Ed__54))]
	private UniTask FinishMatch(EDartsSide winner, EDartsSettlementReason reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishMatch_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.winner = winner;
		obj.reason = reason;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishMatch_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static DartsBoardLocal[] FindPlayerTurnBoardLocals(IReadOnlyList<DartsThrowRecord> records, int round)
	{
		int num = 0;
		foreach (DartsThrowRecord record in records)
		{
			if (record.Owner == EDartsSide.Player && record.Round == round)
			{
				num++;
			}
		}
		DartsBoardLocal[] array = new DartsBoardLocal[num];
		int num2 = 0;
		foreach (DartsThrowRecord record2 in records)
		{
			if (record2.Owner == EDartsSide.Player && record2.Round == round)
			{
				array[num2++] = new DartsBoardLocal
				{
					Xmm = record2.BoardLocal.Xmm,
					Ymm = record2.BoardLocal.Ymm
				};
			}
		}
		return array;
	}

	private void SetStage(EDartsStage stage)
	{
		DartsModel model = Context.Model;
		EDartsStage p = model.SetStage(stage);
		EventSystem.Instance.Emit(EEventName.DartsStageChanged, p, stage, model.MatchState.MatchGeneration);
		Presentation.RenderDebugSnapshot(model.MatchState);
	}

	private void UpdateBoardRemainingScore(bool playRefresh)
	{
		DartsMatchState matchState = Context.Model.MatchState;
		int num = ((matchState.ActingSide == EDartsSide.Player) ? matchState.PlayerRemain : matchState.OpponentRemain);
		bool oneShotEnabled = num > 0 && Context.Config.BoardLookup.CanScoreWithSingleDart(num);
		BoardEffects.SetRemainingScore(num, oneShotEnabled, playRefresh);
	}

	private DartsAsyncGuard CaptureAsyncGuard(EDartsStage stage)
	{
		DartsMatchState matchState = Context.Model.MatchState;
		return new DartsAsyncGuard
		{
			MatchId = matchState.MatchId,
			Generation = matchState.MatchGeneration,
			Stage = stage,
			Token = Context.Token
		};
	}

	private bool IsGuardCurrent(DartsAsyncGuard guard)
	{
		DartsMatchState matchState = Context.Model.MatchState;
		if (Stopped || guard.Token.IsCancelled || matchState.MatchGeneration != guard.Generation || matchState.MatchId != guard.MatchId || matchState.Stage != guard.Stage)
		{
			Log.Instance.Info((ELogModule)47, (ELogAuthor)105, "[DartsGameplaySession] Ignore stale async guard", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	private bool IsSessionCurrent()
	{
		if (!Stopped && !Context.Token.IsCancelled)
		{
			return Context.Model.MatchState.MatchGeneration == Context.Generation;
		}
		return false;
	}

	private void SetPlayerThrowInputEnabled(bool enabled)
	{
		InputAdapter.SetGameplayInputEnabled(enabled);
		Presentation.SetCanAcceptThrowInput(enabled);
	}

	private void ReportFatalError(string message)
	{
		if (!Stopped)
		{
			Context.OnFatalError(message);
		}
	}

	private string ToErrorMessage(object error)
	{
		if (!(error is Exception ex))
		{
			return error.ToString();
		}
		return ex.Message;
	}

	private void OnViewportChanged()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ViewportAdaptationInProgress = true;
		UniTaskExtensions.Forget(RebuildBoardGeometryAfterViewportChanged(++ViewportAdaptationGeneration));
	}

	private void ApplyBoardLayout(DartsBoardLayoutSnapshot layout)
	{
		if (BoardLayout == null || layout.Generation >= BoardLayout.Generation)
		{
			BoardLayout = layout;
			EventSystem.Instance.Emit(EEventName.DartsBoardLayoutChanged, layout);
		}
	}

	[AsyncStateMachine(typeof(_003CRebuildBoardGeometryAfterViewportChanged_003Ed__66))]
	private UniTask RebuildBoardGeometryAfterViewportChanged(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRebuildBoardGeometryAfterViewportChanged_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebuildBoardGeometryAfterViewportChanged_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
