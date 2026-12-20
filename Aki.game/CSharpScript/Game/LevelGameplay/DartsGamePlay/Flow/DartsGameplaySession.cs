using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Input;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Player;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Statistics;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Flow;

public class DartsGameplaySession
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeginInitialPlayerTurn_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00cf;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013c;
				}
				DartsResult dartsResult = dartsGameplaySession.Context.Model.BeginTurn(EDartsSide.Player);
				UniTask val2;
				if (dartsResult.Success)
				{
					dartsGameplaySession.BeginHoldBreathPlayerTurn();
					dartsGameplaySession.BubbleController.BeginTurn(EDartsSide.Player);
					dartsGameplaySession.UpdateBoardRemainingScore(playRefresh: false);
					dartsGameplaySession.SetStage(EDartsStage.RoundStart);
					val2 = dartsGameplaySession.Presentation.PlayTurnReady(EDartsSide.Player, dartsGameplaySession.Context.Token);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeginInitialPlayerTurn_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_00cf;
				}
				dartsGameplaySession.ReportFatalError(dartsResult.Message);
				goto end_IL_000e;
				IL_013c:
				val.GetResult();
				goto end_IL_000e;
				IL_00cf:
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeginInitialPlayerTurn_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_013c;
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
	private struct _003CContinueAfterCommittedThrow_003Ed__47 : IAsyncStateMachine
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
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CContinueAfterCommittedThrow_003Ed__47>(ref val, ref this);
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CContinueAfterCommittedThrow_003Ed__47>(ref val, ref this);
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CContinueAfterCommittedThrow_003Ed__47>(ref val, ref this);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CContinueAfterCommittedThrow_003Ed__47>(ref val, ref this);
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
	private struct _003CEnterPlay_003Ed__43 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterPlay_003Ed__43>(ref val2, ref this);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterPlay_003Ed__43>(ref val, ref this);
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
	private struct _003CFinishMatch_003Ed__62 : IAsyncStateMachine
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
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_0257;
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFinishMatch_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_00a6;
				}
				goto end_IL_000e;
				IL_0257:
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
					if (!dartsGameplaySession.FinishLogReported)
					{
						dartsGameplaySession.FinishLogReported = true;
						DartsLogReporter.ReportGameFinish(dartsGameplaySession.Context.ChallengeId, _003Cpayload_003E5__2);
					}
					dartsGameplaySession.SetStage(EDartsStage.Settlement);
					EventSystem.Instance.Emit(EEventName.DartsMatchFinished, winner, reason, _003Cpayload_003E5__2);
					dartsGameplaySession.Context.FinishMatch(_003Cpayload_003E5__2, dartsGameplaySession.Context.Token);
					UniTask val3 = dartsGameplaySession.Presentation.PlaySettlement(_003Cpayload_003E5__2, dartsGameplaySession.Context.Token);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishMatch_003Ed__62>(ref val2, ref this);
						return;
					}
					goto IL_0257;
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
	private struct _003CFinishOpponentTurn_003Ed__53 : IAsyncStateMachine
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
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0431: Unknown result type (might be due to invalid IL or missing references)
			//IL_0436: Unknown result type (might be due to invalid IL or missing references)
			//IL_043e: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_0469: Unknown result type (might be due to invalid IL or missing references)
			//IL_046e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0472: Unknown result type (might be due to invalid IL or missing references)
			//IL_0477: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_037a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0416: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Unknown result type (might be due to invalid IL or missing references)
			//IL_048c: Unknown result type (might be due to invalid IL or missing references)
			//IL_048e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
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
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishOpponentTurn_003Ed__53>(ref val, ref this);
								return;
							}
							goto IL_0109;
						}
						val2 = dartsGameplaySession.WaitForConfiguredDuration(dartsGameplaySession.Context.Config.ExchangeTurnDuration).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFinishOpponentTurn_003Ed__53>(ref val2, ref this);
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
					goto IL_0314;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03c6;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_044d;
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
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishOpponentTurn_003Ed__53>(ref val, ref this);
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
							dartsGameplaySession.BeginHoldBreathPlayerTurn();
							dartsGameplaySession.BubbleController.BeginTurn(EDartsSide.Player);
							dartsGameplaySession.BoardEffects.ApplyForbidHitRegionNextPlayerTurn(CopyBlockedRegionLocations(_003Cmodel_003E5__2.MatchState.PlayerScoreBlockedRegions));
							dartsGameplaySession.UpdateBoardRemainingScore(playRefresh: true);
							val2 = dartsGameplaySession.BoardEffects.WaitForRefreshCompleted(dartsGameplaySession.Context.Token).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFinishOpponentTurn_003Ed__53>(ref val2, ref this);
								return;
							}
							goto IL_0314;
						}
						dartsGameplaySession.ReportFatalError(dartsResult2.Message);
					}
					goto end_IL_000e;
					IL_03c6:
					val.GetResult();
					if (dartsGameplaySession.IsSessionCurrent())
					{
						goto IL_03da;
					}
					goto end_IL_000e;
					IL_03da:
					dartsGameplaySession.SetStage(EDartsStage.RoundStart);
					val3 = dartsGameplaySession.Presentation.PlayTurnReady(EDartsSide.Player, dartsGameplaySession.Context.Token);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishOpponentTurn_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_044d;
					IL_0314:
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
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishOpponentTurn_003Ed__53>(ref val, ref this);
								return;
							}
							goto IL_03c6;
						}
						goto IL_03da;
					}
					goto end_IL_000e;
					IL_044d:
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishOpponentTurn_003Ed__53>(ref val, ref this);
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
	private struct _003CFinishPlayerTurn_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private DartsModel _003Cmodel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0381: Unknown result type (might be due to invalid IL or missing references)
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_034f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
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
					dartsGameplaySession.HoldBreathSkill.EndPlayerTurn();
					val2 = dartsGameplaySession.WaitForConfiguredDuration(dartsGameplaySession.Context.Config.ExchangeTurnDuration).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFinishPlayerTurn_003Ed__52>(ref val2, ref this);
						return;
					}
					goto IL_00b0;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b0;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013e;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_020a;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02a5;
				case 4:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0325;
				case 5:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0325:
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishPlayerTurn_003Ed__52>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_00b0:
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishPlayerTurn_003Ed__52>(ref val, ref this);
							return;
						}
						goto IL_013e;
					}
					goto end_IL_000e;
					IL_020a:
					if (val2.GetResult())
					{
						EventSystem.Instance.Emit(EEventName.DartsTurnChanged, EDartsSide.Player, EDartsSide.Opponent, _003Cmodel_003E5__2.MatchState.Round);
						val3 = dartsGameplaySession.Presentation.PlayOpponentEntrance(dartsGameplaySession.Context.Token);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishPlayerTurn_003Ed__52>(ref val, ref this);
							return;
						}
						goto IL_02a5;
					}
					goto end_IL_000e;
					IL_02a5:
					val.GetResult();
					if (dartsGameplaySession.IsSessionCurrent())
					{
						val3 = dartsGameplaySession.Presentation.PlayTurnReady(EDartsSide.Opponent, dartsGameplaySession.Context.Token);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishPlayerTurn_003Ed__52>(ref val, ref this);
							return;
						}
						goto IL_0325;
					}
					goto end_IL_000e;
					IL_013e:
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
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFinishPlayerTurn_003Ed__52>(ref val2, ref this);
								return;
							}
							goto IL_020a;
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
	private struct _003CFinishTurn_003Ed__49 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishTurn_003Ed__49>(ref val, ref this);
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
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishTurn_003Ed__49>(ref val, ref this);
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishTurn_003Ed__49>(ref val, ref this);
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
	private struct _003CPlayTurnSummary_003Ed__50 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTurnSummary_003Ed__50>(ref val2, ref this);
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
	private struct _003CPrepareNextPlayerThrow_003Ed__48 : IAsyncStateMachine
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareNextPlayerThrow_003Ed__48>(ref val, ref this);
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
						int count = model.TurnRecords.Count;
						if (!dartsGameplaySession.Context.Config.ResolvedDartsById.TryGetValue(model.MatchState.SelectedDartId, out var value))
						{
							dartsGameplaySession.ReportFatalError($"Resolved dart config is missing for DartItem {model.MatchState.SelectedDartId}");
						}
						else
						{
							if (dartsGameplaySession.HoldBreathSkill.TryActivateBubbleForThrow(model.MatchState.Round, count))
							{
								dartsGameplaySession.PlayPlayerSkillEffect();
								dartsGameplaySession.BubbleController.TryShowPlayerSkillBubble(dartsGameplaySession.Context.Config.HoldBreathSkill?.Bubble, count);
							}
							dartsGameplaySession.RealtimeThrowState = new DartsRealtimeThrowState(DartsAimSimulator.CreateInitialState(randomState, dartsGameplaySession.InputAdapter.GetCurrentDevice(), dartsGameplaySession.Context.Config.MotionQte, dartsGameplaySession.Context.Config.BoardLayout.LogicalBoardRadiusMm), DartsQteSimulator.CreateInitialState(), in value);
							model.SetThrowSimulationState(dartsGameplaySession.RealtimeThrowState.Aim, dartsGameplaySession.RealtimeThrowState.Qte);
							dartsGameplaySession.PlayerThrowReady = true;
							dartsGameplaySession.Presentation.SetPlayerThrowUiVisible(visible: true);
							if (dartsGameplaySession.PlayerInputPauseReasons == EDartsPlayerInputPauseReason.None && !dartsGameplaySession.ViewportAdaptationInProgress)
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
	private struct _003CRebuildBoardGeometryAfterViewportChanged_003Ed__74 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRebuildBoardGeometryAfterViewportChanged_003Ed__74>(ref val3, ref this);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRebuildBoardGeometryAfterViewportChanged_003Ed__74>(ref val, ref this);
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
						if (dartsGameplaySession.PlayerThrowReady && dartsGameplaySession.PlayerInputPauseReasons == EDartsPlayerInputPauseReason.None && dartsGameplaySession.Context.Model.Stage == EDartsStage.PlayerThrow)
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
	private struct _003CRequestThrow_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private DartsModel _003Cmodel_003E5__2;

		private Awaiter<DartsValueResult<DartsCommitResult>> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0085;
				}
				_003Cmodel_003E5__2 = dartsGameplaySession.Context.Model;
				DartsAsyncGuard guard = default;
				if (!dartsGameplaySession.Stopped && _003Cmodel_003E5__2.Stage == EDartsStage.PlayerThrow && !dartsGameplaySession.ThrowRequestLocked && _003Cmodel_003E5__2.PendingThrow == null && dartsGameplaySession.Presentation.CanAcceptThrowInput())
				{
					dartsGameplaySession.ThrowRequestLocked = true;
					dartsGameplaySession.PlayerThrowReady = false;
					dartsGameplaySession.SetPlayerThrowInputEnabled(enabled: false);
					dartsGameplaySession.StopPlayerSkillEffect(immediately: false);
					guard = dartsGameplaySession.CaptureAsyncGuard(EDartsStage.PlayerThrow);
					goto IL_0085;
				}
				goto end_IL_000e;
				IL_0085:
				try
				{
					Awaiter<DartsValueResult<DartsCommitResult>> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0101;
					}
					Awaiter val2;
					if (num == 1)
					{
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01b7;
					}
					DartsPendingThrowResult dartsPendingThrowResult = dartsGameplaySession.CreatePlayerPendingThrow(guard);
					if (dartsPendingThrowResult != null)
					{
						val = dartsGameplaySession.ThrowPipeline.Submit(dartsPendingThrowResult, guard).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<DartsCommitResult>>, _003CRequestThrow_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_0101;
					}
					goto end_IL_0085;
					IL_01b7:
					val2.GetResult();
					goto end_IL_0085;
					IL_0101:
					DartsValueResult<DartsCommitResult> result = val.GetResult();
					if (result.Success && result.Value.Status == EDartsCommitStatus.Committed)
					{
						DartsThrowRecord record = result.Value.Record;
						DartsLogReporter.ReportPlayerThrow(dartsGameplaySession.Context.ChallengeId, _003Cmodel_003E5__2.MatchState, record);
						UniTask val3 = dartsGameplaySession.ContinueAfterCommittedThrow(record);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestThrow_003Ed__35>(ref val2, ref this);
							return;
						}
						goto IL_01b7;
					}
					end_IL_0085:;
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
	private struct _003CRunAiTurn_003Ed__54 : IAsyncStateMachine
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
			//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0465: Unknown result type (might be due to invalid IL or missing references)
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0472: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_042c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0430: Unknown result type (might be due to invalid IL or missing references)
			//IL_0435: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsGameplaySession dartsGameplaySession = _003C_003E4__this;
			try
			{
				Awaiter<DartsValueResult<bool>> val3;
				Awaiter val;
				Awaiter<bool> val2;
				DartsValueResult<bool> result;
				UniTask val4;
				bool flag;
				switch (num)
				{
				default:
				{
					_003Cmodel_003E5__2 = dartsGameplaySession.Context.Model;
					DartsCompiledAbilitySet value2;
					DartsStrategyRuntimeConfig value3;
					if (!dartsGameplaySession.Context.Config.CompetitorsById.TryGetValue(_003Cmodel_003E5__2.MatchState.SelectedCompetitorId, out DartsOpponentRuntimeConfig value))
					{
						dartsGameplaySession.ReportFatalError($"Darts competitor missing: {_003Cmodel_003E5__2.MatchState.SelectedCompetitorId}");
					}
					else if (!value.AbilitiesByMode.TryGetValue(_003Cmodel_003E5__2.MatchState.Mode, out value2))
					{
						dartsGameplaySession.ReportFatalError($"Darts ability set missing: {_003Cmodel_003E5__2.MatchState.SelectedCompetitorId}/{_003Cmodel_003E5__2.MatchState.Mode}");
					}
					else if (!value.StrategiesByMode.TryGetValue(_003Cmodel_003E5__2.MatchState.Mode, out value3))
					{
						dartsGameplaySession.ReportFatalError($"Darts strategy missing: {_003Cmodel_003E5__2.MatchState.SelectedCompetitorId}/{_003Cmodel_003E5__2.MatchState.Mode}");
					}
					else
					{
						string turnId = $"{_003Cmodel_003E5__2.MatchState.MatchGeneration}:{_003Cmodel_003E5__2.MatchState.Round}:{1}";
						DartsBoardLocal[] playerPreviousTurnBoardLocals = FindPlayerTurnBoardLocals(_003Cmodel_003E5__2.MatchState.AllRecords, _003Cmodel_003E5__2.MatchState.Round, out var appliedScore);
						DartsValueResult<DartsTurnPlan> dartsValueResult = dartsGameplaySession.AiTurnPlanner.PlanTurn(new DartsTurnPlanningRequest
						{
							TurnId = turnId,
							Round = _003Cmodel_003E5__2.MatchState.Round,
							RoundLimit = _003Cmodel_003E5__2.MatchState.RoundLimit,
							ActingSide = EDartsSide.Opponent,
							PlayerRemain = _003Cmodel_003E5__2.MatchState.PlayerRemain,
							OpponentRemain = _003Cmodel_003E5__2.MatchState.OpponentRemain,
							RemainingProjectiles = dartsGameplaySession.Context.Config.Rule.DartsPerTurn,
							RuntimeConfig = dartsGameplaySession.Context.Config,
							Strategy = value3,
							Abilities = value2,
							PlayerPreviousTurnBoardLocals = playerPreviousTurnBoardLocals,
							PlayerPreviousTurnScore = appliedScore
						});
						if (dartsValueResult.Success && dartsValueResult.Value != null)
						{
							_003Cplan_003E5__3 = dartsValueResult.Value;
							dartsGameplaySession.Presentation.RenderOpponentAiPlan(_003Cplan_003E5__3);
							_003CactionIndex_003E5__4 = 0;
							goto IL_052f;
						}
						dartsGameplaySession.ReportFatalError(dartsValueResult.Message);
					}
					goto end_IL_000e;
				}
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03dc;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0481;
				case 2:
					val2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0508;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_03dc:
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
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunAiTurn_003Ed__54>(ref val, ref this);
								return;
							}
							goto IL_0481;
						}
						flag = _003CactionIndex_003E5__4 + 1 < _003Cplan_003E5__3.Actions.Count;
						if (flag)
						{
							val2 = dartsGameplaySession.WaitForAiThrowInterval().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRunAiTurn_003Ed__54>(ref val2, ref this);
								return;
							}
							goto IL_0508;
						}
						goto IL_0514;
					}
					goto end_IL_000e;
					IL_0514:
					if (!flag)
					{
						int num2 = _003CactionIndex_003E5__4 + 1;
						_003CactionIndex_003E5__4 = num2;
						goto IL_052f;
					}
					goto end_IL_000e;
					IL_0481:
					val.GetResult();
					goto end_IL_000e;
					IL_052f:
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
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<bool>>, _003CRunAiTurn_003Ed__54>(ref val3, ref this);
								return;
							}
							goto IL_03dc;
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
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunAiTurn_003Ed__54>(ref val, ref this);
								return;
							}
							break;
						}
						dartsGameplaySession.ReportFatalError("Darts AI executed state does not match the frozen turn plan");
					}
					goto end_IL_000e;
					IL_0508:
					flag = !val2.GetResult();
					goto IL_0514;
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
	private struct _003CStartFormal_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsGameplaySession _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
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
						goto IL_0144;
					}
					DartsLogReporter.ReportGameStart(dartsGameplaySession.Context.ChallengeId, dartsGameplaySession.Context.Model.MatchState);
					dartsGameplaySession.StartLogReported = true;
					dartsGameplaySession.Context.Model.SetLaunchStage(EDartsLaunchStage.Greeting);
					val2 = dartsGameplaySession.Presentation.PlayGreeting(dartsGameplaySession.Context.Token);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartFormal_003Ed__33>(ref val, ref this);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartFormal_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_0144;
				}
				goto end_IL_000e;
				IL_0144:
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
	private struct _003CWaitForAiThrowInterval_003Ed__55 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitForAiThrowInterval_003Ed__55>(ref val, ref this);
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
	private struct _003CWaitForConfiguredDuration_003Ed__56 : IAsyncStateMachine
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
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitForConfiguredDuration_003Ed__56>(ref val, ref this);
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitForConfiguredDuration_003Ed__56>(ref val, ref this);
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

	private const int INVALID_EFFECT_HANDLE = 0;

	private const string PLAYER_SKILL_EFFECT_REASON = "[DartsGameplaySession.PlayPlayerSkillEffect]";

	private const string PLAYER_SKILL_EFFECT_STOP_REASON = "[DartsGameplaySession.StopPlayerSkillEffect]";

	private readonly DartsInputAdapter InputAdapter = new DartsInputAdapter();

	private readonly DartsBoardEffectController BoardEffects = new DartsBoardEffectController();

	private readonly DartsPresentationCoordinator Presentation;

	private readonly DartsThrowPipeline ThrowPipeline;

	private readonly DartsActionExecutor ActionExecutor;

	private readonly DartsAiTurnPlanner AiTurnPlanner = new DartsAiTurnPlanner();

	private readonly DartsHoldBreathSkill HoldBreathSkill = new DartsHoldBreathSkill();

	private readonly DartsBubbleController BubbleController;

	private bool ThrowRequestLocked;

	private bool FinishFlowStarted;

	private bool StartLogReported;

	private bool FinishLogReported;

	private bool PlayerThrowReady;

	private EDartsPlayerInputPauseReason PlayerInputPauseReasons;

	private bool ViewportAdaptationInProgress;

	private int ThrowSequence;

	private int ViewportAdaptationGeneration;

	private int PlayerSkillEffectHandle;

	private EffectContext? PlayerSkillEffectContext;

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

	[AsyncStateMachine(typeof(_003CStartFormal_003Ed__33))]
	public UniTask StartFormal()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartFormal_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartFormal_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Tick(float deltaMilliseconds)
	{
		if (Stopped)
		{
			return;
		}
		float deltaSeconds = Math.Max(0f, deltaMilliseconds) * 0.001f;
		Presentation.Tick(deltaSeconds);
		BoardEffects.Tick(deltaSeconds);
		DartsModel model = Context.Model;
		if (model.Stage == EDartsStage.PlayerThrow && model.PendingThrow == null && Presentation.CanAcceptThrowInput())
		{
			DartsRealtimeThrowState realtimeThrowState = RealtimeThrowState;
			if (realtimeThrowState != null)
			{
				DartsAimInputFrame input = InputAdapter.ConsumeFrame();
				DartsAimSimulator.TickInPlace(deltaSeconds, input, realtimeThrowState.Aim, Context.Config.MotionQte, realtimeThrowState.DartConfig, Context.Config.BoardLayout.LogicalBoardRadiusMm);
				DartsQteSimulator.TickInPlace(deltaSeconds, realtimeThrowState.Qte, Context.Config.MotionQte.QteCycleDurationSeconds, HoldBreathSkill.GetQteSpeedScale(model.MatchState.Round, model.TurnRecords.Count));
				EventSystem.Instance.Emit(EEventName.DartsAimUpdated, realtimeThrowState.Aim, input.Device);
				Presentation.RenderDebugSnapshot(model.MatchState);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRequestThrow_003Ed__35))]
	public UniTask RequestThrow()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestThrow_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestThrow_003Ed__35>(ref obj);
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
			HoldBreathSkill.EndPlayerTurn();
			StopPlayerSkillEffect(immediately: true);
			PlayerSkillEffectContext = null;
			BubbleController.Cancel();
			ThrowRequestLocked = false;
			FinishFlowStarted = false;
			PlayerThrowReady = false;
			PlayerInputPauseReasons = EDartsPlayerInputPauseReason.None;
			ViewportAdaptationInProgress = false;
			RealtimeThrowState = null;
		}
	}

	public void ReportPlayerExit()
	{
		DartsMatchState matchState = Context.Model.MatchState;
		if (!Stopped && StartLogReported && !FinishLogReported && matchState.FinishState == EDartsFinishState.None)
		{
			FinishLogReported = true;
			DartsLogReporter.ReportPlayerExit(Context.ChallengeId, matchState);
		}
	}

	public void PausePlayerInput(EDartsPlayerInputPauseReason reason)
	{
		PlayerInputPauseReasons |= reason;
		SetPlayerThrowInputEnabled(enabled: false);
	}

	public void ResumePlayerInput(EDartsPlayerInputPauseReason reason)
	{
		PlayerInputPauseReasons &= ~reason;
		if (PlayerInputPauseReasons == EDartsPlayerInputPauseReason.None && !Stopped && PlayerThrowReady && !ViewportAdaptationInProgress && Context.Model.Stage == EDartsStage.PlayerThrow)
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

	[AsyncStateMachine(typeof(_003CEnterPlay_003Ed__43))]
	private UniTask EnterPlay()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterPlay_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterPlay_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InstallPresentationAdapter()
	{
		DartsRolePreviewCameraController prepareRoleCamera = Context.PrepareRoleCamera;
		Context.PrepareRoleCamera = null;
		DartsPresentationAdapter adapter = new DartsFormalPresentationAdapter(Context.Config, () => Context.Model.MatchState, Context.BoardCamera, prepareRoleCamera, Context.PreparedResources, ApplyBoardLayout);
		Presentation.SetAdapter(adapter);
	}

	[AsyncStateMachine(typeof(_003CBeginInitialPlayerTurn_003Ed__45))]
	private UniTask BeginInitialPlayerTurn()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBeginInitialPlayerTurn_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeginInitialPlayerTurn_003Ed__45>(ref obj);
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

	[AsyncStateMachine(typeof(_003CContinueAfterCommittedThrow_003Ed__47))]
	private UniTask ContinueAfterCommittedThrow(DartsThrowRecord record)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CContinueAfterCommittedThrow_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.record = record;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CContinueAfterCommittedThrow_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareNextPlayerThrow_003Ed__48))]
	private UniTask PrepareNextPlayerThrow()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareNextPlayerThrow_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareNextPlayerThrow_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFinishTurn_003Ed__49))]
	private UniTask FinishTurn()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishTurn_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishTurn_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTurnSummary_003Ed__50))]
	private UniTask PlayTurnSummary()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTurnSummary_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTurnSummary_003Ed__50>(ref obj);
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

	[AsyncStateMachine(typeof(_003CFinishPlayerTurn_003Ed__52))]
	private UniTask FinishPlayerTurn()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishPlayerTurn_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishPlayerTurn_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFinishOpponentTurn_003Ed__53))]
	private UniTask FinishOpponentTurn()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishOpponentTurn_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishOpponentTurn_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunAiTurn_003Ed__54))]
	private UniTask RunAiTurn()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunAiTurn_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunAiTurn_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForAiThrowInterval_003Ed__55))]
	private UniTask<bool> WaitForAiThrowInterval()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForAiThrowInterval_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForAiThrowInterval_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForConfiguredDuration_003Ed__56))]
	private UniTask<bool> WaitForConfiguredDuration(float durationSeconds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForConfiguredDuration_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.durationSeconds = durationSeconds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForConfiguredDuration_003Ed__56>(ref obj);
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

	private void BeginHoldBreathPlayerTurn()
	{
		HoldBreathSkill.BeginPlayerTurn(Context.Model.MatchState.Round, Context.Config.Rule.DartsPerTurn, Context.Config.HoldBreathSkill, DartsRuntimeRandomSource.Shared);
	}

	private void PlayPlayerSkillEffect()
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		string playerSkillEffectPath = Context.Config.PlayerSkillEffectPath;
		if (string.IsNullOrWhiteSpace(playerSkillEffectPath))
		{
			return;
		}
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(Context.Model.MatchState.MachineEntityId)?.Entity;
		SceneItemActorComponent sceneItemActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<SceneItemActorComponent>() : null);
		if (worldEntity == null || sceneItemActorComponent == null)
		{
			Log.Instance.Warn((ELogModule)47, (ELogAuthor)105, "[DartsGameplaySession] Player skill effect owner is unavailable", new ReadOnlySpan<(string, object)>(("machineEntityId", (object)Context.Model.MatchState.MachineEntityId)));
			return;
		}
		StopPlayerSkillEffect(immediately: true);
		if (PlayerSkillEffectContext == null)
		{
			PlayerSkillEffectContext = new EffectContext(((ObjectBase)worldEntity).Id);
		}
		PlayerSkillEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(sceneItemActorComponent.ActorTransform), playerSkillEffectPath, "[DartsGameplaySession.PlayPlayerSkillEffect]", PlayerSkillEffectContext);
	}

	private void StopPlayerSkillEffect(bool immediately)
	{
		if (PlayerSkillEffectHandle != 0)
		{
			EffectSystem instance = EffectSystem.Instance;
			if (instance.IsValid(PlayerSkillEffectHandle))
			{
				instance.StopEffectById(PlayerSkillEffectHandle, "[DartsGameplaySession.StopPlayerSkillEffect]", immediately);
			}
			PlayerSkillEffectHandle = 0;
		}
	}

	[AsyncStateMachine(typeof(_003CFinishMatch_003Ed__62))]
	private UniTask FinishMatch(EDartsSide winner, EDartsSettlementReason reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishMatch_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.winner = winner;
		obj.reason = reason;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishMatch_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static DartsBoardLocal[] FindPlayerTurnBoardLocals(IReadOnlyList<DartsThrowRecord> records, int round, out int appliedScore)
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
		appliedScore = 0;
		foreach (DartsThrowRecord record2 in records)
		{
			if (record2.Owner == EDartsSide.Player && record2.Round == round)
			{
				appliedScore += record2.AppliedScore;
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

	[AsyncStateMachine(typeof(_003CRebuildBoardGeometryAfterViewportChanged_003Ed__74))]
	private UniTask RebuildBoardGeometryAfterViewportChanged(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRebuildBoardGeometryAfterViewportChanged_003Ed__74 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebuildBoardGeometryAfterViewportChanged_003Ed__74>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
