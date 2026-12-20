using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Guide.GroupInfo;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Goals;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public class MatchThreePresenter : IMatchThreePresentation
{
	private readonly struct DirectedStrikeTarget(bool isHit, int eventIndex)
	{
		public readonly bool IsHit = isHit;

		public readonly int EventIndex = eventIndex;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass124_0
	{
		public PieceHitEvent ev;

		public MatchThreePresenter _003C_003E4__this;

		internal void _003CPlayCellHitsAsync_003Eb__0()
		{
			if (ev.OpensDetonation)
			{
				_003C_003E4__this.OpenDetonationGate(ev.Pos);
			}
			if (ev.OpensDirectedTrails)
			{
				_003C_003E4__this.OpenStrikes(ev.Pos);
			}
		}

		internal void _003CPlayCellHitsAsync_003Eb__1()
		{
			_003C_003E4__this.OpenLandGate(ev.Pos);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass125_0
	{
		public PieceClearEvent ev;

		public MatchThreePresenter _003C_003E4__this;

		public bool vacateAfterClear;

		internal void _003CPlayClearAndOpenStrikesAsync_003Eb__0()
		{
			if (ev.OpensDetonation)
			{
				_003C_003E4__this.OpenDetonationGate(ev.Pos);
			}
			vacateAfterClear = _003C_003E4__this.OpenStrikes(ev.Pos) | vacateAfterClear;
			if (!vacateAfterClear)
			{
				_003C_003E4__this.OnColumnCellVacated(ev.Pos.Col);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass127_0
	{
		public MatchThreePresenter _003C_003E4__this;

		public PieceClearEvent ev;

		public bool vacateAfterClear;

		internal void _003CPlayStrikeClearAsync_003Eb__0()
		{
			_003C_003E4__this.OpenLandGate(ev.Pos);
			if (ev.OpensDirectedTrails)
			{
				_003C_003E4__this.OpenStrikes(ev.Pos);
			}
		}

		internal void _003CPlayStrikeClearAsync_003Eb__1()
		{
			if (ev.OpensDetonation)
			{
				_003C_003E4__this.OpenDetonationGate(ev.Pos);
			}
			if (!vacateAfterClear)
			{
				_003C_003E4__this.OnColumnCellVacated(ev.Pos.Col);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAbortRunningResolveAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0080;
				}
				UniTaskCompletionSource resolveFinished = matchThreePresenter.ResolveFinished;
				if (resolveFinished != null)
				{
					matchThreePresenter.Game.AbortResolve();
					UniTask task = resolveFinished.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAbortRunningResolveAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_0080;
				}
				goto end_IL_000e;
				IL_0080:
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
	private struct _003CPlayBoardAsync_003Ed__95 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public BoardSegment board;

		private MatchThreeGameplayView _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private List<UniTask>.Enumerator _003C_003E7__wrap2;

		private void MoveNext()
		{
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0535: Unknown result type (might be due to invalid IL or missing references)
			//IL_053a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0541: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			//IL_046c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0470: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0489: Unknown result type (might be due to invalid IL or missing references)
			//IL_048a: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0501: Unknown result type (might be due to invalid IL or missing references)
			//IL_0505: Unknown result type (might be due to invalid IL or missing references)
			//IL_050a: Unknown result type (might be due to invalid IL or missing references)
			//IL_051e: Unknown result type (might be due to invalid IL or missing references)
			//IL_051f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0381: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003Cview_003E5__2 = matchThreePresenter.View;
					if (_003Cview_003E5__2 != null)
					{
						matchThreePresenter.BuildCellIndex(board);
						matchThreePresenter.BuildStrikeGates(board.Clears, board.Hits);
						matchThreePresenter.BuildLandGates(board.Clears, board.Hits);
						matchThreePresenter.BuildDetonationGates(board.Clears, board.Hits);
						matchThreePresenter.BuildColumnGates(board.Clears);
						matchThreePresenter.BuildUltimateFullUpGate(board.Clears);
						for (int i = 0; i < 8; i++)
						{
							matchThreePresenter.ColClearTasks[i].Clear();
						}
						_003Cview_003E5__2.CaptureHitTargets(board.Hits, matchThreePresenter.HitTargets);
						_003Cview_003E5__2.CaptureClearTargets(board.Clears);
						val2 = _003Cview_003E5__2.PrepareSpawnsAsync(board.Clears);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBoardAsync_003Ed__95>(ref val, ref this);
							return;
						}
						goto IL_0172;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0172;
				case 1:
					try
					{
						if (num != 1)
						{
							goto IL_0412;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_040b;
						IL_040b:
						val.GetResult();
						goto IL_0412;
						IL_0412:
						if (_003C_003E7__wrap2.MoveNext())
						{
							UniTask current2 = _003C_003E7__wrap2.Current;
							val = current2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBoardAsync_003Ed__95>(ref val, ref this);
								return;
							}
							goto IL_040b;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap2 = default;
					matchThreePresenter.ReportUnlitColumnGates();
					_003C_003E7__wrap2 = matchThreePresenter.MoveTasks.GetEnumerator();
					goto case 2;
				case 2:
					try
					{
						if (num != 2)
						{
							goto IL_04c5;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04be;
						IL_04be:
						val.GetResult();
						goto IL_04c5;
						IL_04c5:
						if (_003C_003E7__wrap2.MoveNext())
						{
							UniTask current = _003C_003E7__wrap2.Current;
							val = current.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBoardAsync_003Ed__95>(ref val, ref this);
								return;
							}
							goto IL_04be;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap2 = default;
					val2 = _003Cview_003E5__2.FlushSpawnsAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBoardAsync_003Ed__95>(ref val, ref this);
						return;
					}
					break;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0172:
					val.GetResult();
					for (int j = 0; j < board.Clears.Count; j++)
					{
						matchThreePresenter.ColClearTasks[board.Clears[j].Pos.Col].Add(matchThreePresenter.PlayCellAsync(_003Cview_003E5__2, board, j));
					}
					for (int k = 0; k < board.Hits.Count; k++)
					{
						GridPosition pos = board.Hits[k].Pos;
						if (matchThreePresenter.CellFirstHitIdx[CellIdx(pos)] == k && matchThreePresenter.CellClearIdx[CellIdx(pos)] < 0)
						{
							matchThreePresenter.ColClearTasks[pos.Col].Add(matchThreePresenter.PlayCellHitsAsync(_003Cview_003E5__2, board.Hits, k, waitUltimateFullUp: true));
						}
					}
					matchThreePresenter.BuildMoveTrips(board.Moves);
					_003Cview_003E5__2.BuildFallDurations(board.Moves);
					matchThreePresenter.TileAddAudioPlayed = false;
					matchThreePresenter.MoveTasks.Clear();
					matchThreePresenter.MovePieces.Clear();
					for (int l = 0; l < matchThreePresenter.MoveTrips.Count; l++)
					{
						matchThreePresenter.MovePieces.Add(_003Cview_003E5__2.DetachMovePiece(board.Moves[matchThreePresenter.MoveTrips[l].Start]));
					}
					for (int m = 0; m < matchThreePresenter.MoveTrips.Count; m++)
					{
						var (start, count) = matchThreePresenter.MoveTrips[m];
						matchThreePresenter.MoveTasks.Add(matchThreePresenter.PlayTripAsync(_003Cview_003E5__2, board.Moves, start, count, matchThreePresenter.MovePieces[m]));
					}
					matchThreePresenter.ColumnTasks.Clear();
					for (int n = 0; n < 8; n++)
					{
						matchThreePresenter.ColumnTasks.Add(matchThreePresenter.PlayColumnAsync(board, n));
					}
					_003C_003E7__wrap2 = matchThreePresenter.ColumnTasks.GetEnumerator();
					goto case 1;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cview_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cview_003E5__2 = null;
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
	private struct _003CPlayCellAsync_003Ed__123 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BoardSegment board;

		public int clearIdx;

		public MatchThreePresenter _003C_003E4__this;

		public MatchThreeGameplayView view;

		private PieceClearEvent _003Cev_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UniTaskCompletionSource<int> val3;
				int num2;
				switch (num)
				{
				default:
					_003Cev_003E5__2 = board.Clears[clearIdx];
					val2 = matchThreePresenter.WaitUltimateFullUpAsync(_003Cev_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCellAsync_003Ed__123>(ref val, ref this);
						return;
					}
					goto IL_009d;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009d;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012e;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0135:
					val3 = matchThreePresenter.ClearStrikeGates[clearIdx];
					val2 = ((val3 == null) ? matchThreePresenter.PlayClearAndOpenStrikesAsync(view, _003Cev_003E5__2) : matchThreePresenter.PlayStrikeClearAsync(view, _003Cev_003E5__2, val3));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCellAsync_003Ed__123>(ref val, ref this);
						return;
					}
					break;
					IL_009d:
					val.GetResult();
					num2 = matchThreePresenter.CellFirstHitIdx[CellIdx(_003Cev_003E5__2.Pos)];
					if (num2 >= 0)
					{
						val2 = matchThreePresenter.PlayCellHitsAsync(view, board.Hits, num2, waitUltimateFullUp: false);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCellAsync_003Ed__123>(ref val, ref this);
							return;
						}
						goto IL_012e;
					}
					goto IL_0135;
					IL_012e:
					val.GetResult();
					goto IL_0135;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cev_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cev_003E5__2 = default;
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
	private struct _003CPlayCellHitsAsync_003Ed__124 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool waitUltimateFullUp;

		public MatchThreePresenter _003C_003E4__this;

		public int firstIdx;

		public List<PieceHitEvent> hits;

		private _003C_003Ec__DisplayClass124_0 _003C_003E8__1;

		public MatchThreeGameplayView view;

		private Awaiter _003C_003Eu__1;

		private int _003Ci_003E5__2;

		private Action _003ConStarted_003E5__3;

		private Awaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0378: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_035e: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<int> val2;
				UniTaskCompletionSource<int> val4;
				int result;
				switch (num)
				{
				default:
					if (waitUltimateFullUp)
					{
						val3 = matchThreePresenter.WaitUltimateFullUpAsync();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCellHitsAsync_003Ed__124>(ref val, ref this);
							return;
						}
						goto IL_008b;
					}
					goto IL_0092;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013d;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ab;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_028e;
				case 4:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02f6;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0393;
					}
					IL_01ab:
					val.GetResult();
					val4 = matchThreePresenter.HitStrikeGates[_003Ci_003E5__2];
					_003ConStarted_003E5__3 = null;
					if (_003C_003E8__1.ev.OpensDetonation || _003C_003E8__1.ev.OpensDirectedTrails)
					{
						_003ConStarted_003E5__3 = () =>
						{
							if (_003C_003E8__1.ev.OpensDetonation)
							{
								_003C_003E8__1._003C_003E4__this.OpenDetonationGate(_003C_003E8__1.ev.Pos);
							}
							if (_003C_003E8__1.ev.OpensDirectedTrails)
							{
								_003C_003E8__1._003C_003E4__this.OpenStrikes(_003C_003E8__1.ev.Pos);
							}
						};
					}
					if (val4 == null)
					{
						val3 = view.PlayPieceHitAsync(matchThreePresenter.HitTargets[_003Ci_003E5__2], _003C_003E8__1.ev, _003ConStarted_003E5__3);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCellHitsAsync_003Ed__124>(ref val, ref this);
							return;
						}
						goto IL_028e;
					}
					val2 = val4.Task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPlayCellHitsAsync_003Ed__124>(ref val2, ref this);
						return;
					}
					goto IL_02f6;
					IL_02f6:
					result = val2.GetResult();
					val3 = view.PlayPieceHitAsync(matchThreePresenter.HitTargets[_003Ci_003E5__2], _003C_003E8__1.ev, _003ConStarted_003E5__3, () =>
					{
						_003C_003E8__1._003C_003E4__this.OpenLandGate(_003C_003E8__1.ev.Pos);
					}, result * 40);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCellHitsAsync_003Ed__124>(ref val, ref this);
						return;
					}
					goto IL_0393;
					IL_008b:
					val.GetResult();
					goto IL_0092;
					IL_0092:
					_003Ci_003E5__2 = firstIdx;
					goto IL_03bf;
					IL_03bf:
					if (_003Ci_003E5__2 >= 0)
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass124_0();
						_003C_003E8__1._003C_003E4__this = matchThreePresenter;
						_003C_003E8__1.ev = hits[_003Ci_003E5__2];
						val3 = matchThreePresenter.WaitLandAsync(_003C_003E8__1.ev.WaitLandAt);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCellHitsAsync_003Ed__124>(ref val, ref this);
							return;
						}
						goto IL_013d;
					}
					break;
					IL_028e:
					val.GetResult();
					goto IL_039a;
					IL_039a:
					_003C_003E8__1 = null;
					_003ConStarted_003E5__3 = null;
					_003Ci_003E5__2 = matchThreePresenter.HitNext[_003Ci_003E5__2];
					goto IL_03bf;
					IL_013d:
					val.GetResult();
					val3 = matchThreePresenter.WaitDetonationAsync(_003C_003E8__1.ev.WaitDetonationAt);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCellHitsAsync_003Ed__124>(ref val, ref this);
						return;
					}
					goto IL_01ab;
					IL_0393:
					val.GetResult();
					goto IL_039a;
				}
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
	private struct _003CPlayClearAndOpenStrikesAsync_003Ed__125 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PieceClearEvent ev;

		public MatchThreePresenter _003C_003E4__this;

		private _003C_003Ec__DisplayClass125_0 _003C_003E8__1;

		public MatchThreeGameplayView view;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass125_0();
					_003C_003E8__1.ev = ev;
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					val2 = matchThreePresenter.WaitLandAsync(_003C_003E8__1.ev.WaitLandAt);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearAndOpenStrikesAsync_003Ed__125>(ref val, ref this);
						return;
					}
					goto IL_00b4;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b4;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0122;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0122:
					val.GetResult();
					_003C_003E8__1.vacateAfterClear = _003C_003E8__1.ev.Type == EPieceType.Ultimate;
					val2 = view.ClearPieceAsync(_003C_003E8__1.ev, _003C_003E8__1.ev.DelayMs, null, () =>
					{
						if (_003C_003E8__1.ev.OpensDetonation)
						{
							_003C_003E8__1._003C_003E4__this.OpenDetonationGate(_003C_003E8__1.ev.Pos);
						}
						_003C_003E8__1.vacateAfterClear = _003C_003E8__1._003C_003E4__this.OpenStrikes(_003C_003E8__1.ev.Pos) | _003C_003E8__1.vacateAfterClear;
						if (!_003C_003E8__1.vacateAfterClear)
						{
							_003C_003E8__1._003C_003E4__this.OnColumnCellVacated(_003C_003E8__1.ev.Pos.Col);
						}
					}, (_003C_003E8__1.ev.Reason == EPieceClearReason.UltimateAllManual) ? new Action(matchThreePresenter.OpenUltimateFullUpGate) : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearAndOpenStrikesAsync_003Ed__125>(ref val, ref this);
						return;
					}
					break;
					IL_00b4:
					val.GetResult();
					val2 = matchThreePresenter.WaitDetonationAsync(_003C_003E8__1.ev.WaitDetonationAt);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearAndOpenStrikesAsync_003Ed__125>(ref val, ref this);
						return;
					}
					goto IL_0122;
				}
				val.GetResult();
				if (_003C_003E8__1.vacateAfterClear)
				{
					matchThreePresenter.OnColumnCellVacated(_003C_003E8__1.ev.Pos.Col);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlayColumnAsync_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public int col;

		private List<UniTask>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003C_003E7__wrap1 = matchThreePresenter.ColClearTasks[col].GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_0092;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
					IL_008b:
					val.GetResult();
					goto IL_0092;
					IL_0092:
					if (_003C_003E7__wrap1.MoveNext())
					{
						UniTask current = _003C_003E7__wrap1.Current;
						val = current.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayColumnAsync_003Ed__96>(ref val, ref this);
							return;
						}
						goto IL_008b;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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
	private struct _003CPlayInitialMechanicTipsAsync_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		private MatchThreeGameplayView _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_006f;
				}
				if (!matchThreePresenter.InitialMechanicTipsPlayed)
				{
					matchThreePresenter.InitialMechanicTipsPlayed = true;
					matchThreePresenter.PrepareInitialMechanicTips();
					_003Cview_003E5__2 = matchThreePresenter.View;
					if (_003Cview_003E5__2 != null)
					{
						_003Cview_003E5__2.SetBoardNavigationInputBlocked(blocked: true);
						_003Cview_003E5__2.SetRayMaskActive(active: true);
						matchThreePresenter.InitialMechanicTipsPlaying = true;
						goto IL_006f;
					}
					matchThreePresenter.PendingMechanicTips.Clear();
				}
				goto end_IL_000e;
				IL_006f:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						_003Cview_003E5__2.RefreshMechanics();
						UniTask val = matchThreePresenter.PlayPendingMechanicTipsAsync(_003Cview_003E5__2);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayInitialMechanicTipsAsync_003Ed__64>(ref val2, ref this);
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
				}
				finally
				{
					if (num < 0)
					{
						matchThreePresenter.InitialMechanicTipsPlaying = false;
						if (matchThreePresenter.View == _003Cview_003E5__2 && !matchThreePresenter.IsGameOver)
						{
							_003Cview_003E5__2.SetRayMaskActive(active: false);
							_003Cview_003E5__2.SetBoardNavigationInputBlocked(blocked: false);
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cview_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cview_003E5__2 = null;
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
	private struct _003CPlayMechanicTrailAsync_003Ed__140 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public IReadOnlyList<MechanicTrailEvent> trails;

		private List<UniTask>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00a1;
				}
				if (matchThreePresenter.View != null)
				{
					matchThreePresenter.MechanicTrailTasks.Clear();
					for (int i = 0; i < trails.Count; i++)
					{
						matchThreePresenter.MechanicTrailTasks.Add(matchThreePresenter.View.PlayMechanicTrailAsync(trails[i].EnvId, trails[i].Target, trails[i].MechanicType, i * 40));
					}
					_003C_003E7__wrap1 = matchThreePresenter.MechanicTrailTasks.GetEnumerator();
					goto IL_00a1;
				}
				goto end_IL_000e;
				IL_00a1:
				try
				{
					if (num != 0)
					{
						goto IL_010c;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0105;
					IL_0105:
					val.GetResult();
					goto IL_010c;
					IL_010c:
					if (_003C_003E7__wrap1.MoveNext())
					{
						UniTask current = _003C_003E7__wrap1.Current;
						val = current.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayMechanicTrailAsync_003Ed__140>(ref val, ref this);
							return;
						}
						goto IL_0105;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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
	private struct _003CPlayPendingMechanicTipsAsync_003Ed__130 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public MatchThreeGameplayView view;

		private int _003Ci_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_003d;
				}
				if (matchThreePresenter.PendingMechanicTips.Count != 0)
				{
					if (!matchThreePresenter.IsGameOver)
					{
						goto IL_003d;
					}
					matchThreePresenter.PendingMechanicTips.Clear();
				}
				goto end_IL_000e;
				IL_003d:
				try
				{
					Awaiter val;
					if (num != 0)
					{
						if (num != 1)
						{
							_003Ci_003E5__2 = 0;
							goto IL_0151;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0138;
					}
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d4;
					IL_0151:
					UniTask val2;
					if (_003Ci_003E5__2 < matchThreePresenter.PendingMechanicTips.Count)
					{
						MechanicTipEvent mechanicTipEvent = matchThreePresenter.PendingMechanicTips[_003Ci_003E5__2];
						val2 = view.ShowEnvTipsAsync(mechanicTipEvent.TextId, mechanicTipEvent.RemainingRounds, mechanicTipEvent.GenerateCount);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPendingMechanicTipsAsync_003Ed__130>(ref val, ref this);
							return;
						}
						goto IL_00d4;
					}
					EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "MatchThreeEnvTipFinished");
					goto end_IL_003d;
					IL_0138:
					val.GetResult();
					_003Ci_003E5__2++;
					goto IL_0151;
					IL_00d4:
					val.GetResult();
					val2 = view.HideEnvTipsAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPendingMechanicTipsAsync_003Ed__130>(ref val, ref this);
						return;
					}
					goto IL_0138;
					end_IL_003d:;
				}
				finally
				{
					if (num < 0)
					{
						matchThreePresenter.PendingMechanicTips.Clear();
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
	private struct _003CPlayPieceAttachAsync_003Ed__135 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public IReadOnlyList<PieceAttachEvent> attaches;

		private List<UniTask>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0086;
				}
				MatchThreeGameplayView view = matchThreePresenter.View;
				if (view != null)
				{
					matchThreePresenter.AttachTasks.Clear();
					for (int i = 0; i < attaches.Count; i++)
					{
						matchThreePresenter.AttachTasks.Add(view.AttachPieceComponentsAsync(attaches[i].Pos, attaches[i].Piece));
					}
					_003C_003E7__wrap1 = matchThreePresenter.AttachTasks.GetEnumerator();
					goto IL_0086;
				}
				goto end_IL_000e;
				IL_0086:
				try
				{
					if (num != 0)
					{
						goto IL_00f2;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00eb;
					IL_00eb:
					val.GetResult();
					goto IL_00f2;
					IL_00f2:
					if (_003C_003E7__wrap1.MoveNext())
					{
						UniTask current = _003C_003E7__wrap1.Current;
						val = current.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPieceAttachAsync_003Ed__135>(ref val, ref this);
							return;
						}
						goto IL_00eb;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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
	private struct _003CPlayPieceRecolorAsync_003Ed__136 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public IReadOnlyList<PieceRecolorEvent> recolors;

		private List<UniTask>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0086;
				}
				MatchThreeGameplayView view = matchThreePresenter.View;
				if (view != null)
				{
					matchThreePresenter.RecolorTasks.Clear();
					for (int i = 0; i < recolors.Count; i++)
					{
						int pieceRecolorDelayMs = GetPieceRecolorDelayMs(recolors[i], i);
						matchThreePresenter.RecolorTasks.Add(view.PlayPieceRecolorAsync(recolors[i], pieceRecolorDelayMs));
					}
					_003C_003E7__wrap1 = matchThreePresenter.RecolorTasks.GetEnumerator();
					goto IL_0086;
				}
				goto end_IL_000e;
				IL_0086:
				try
				{
					if (num != 0)
					{
						goto IL_00f2;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00eb;
					IL_00eb:
					val.GetResult();
					goto IL_00f2;
					IL_00f2:
					if (_003C_003E7__wrap1.MoveNext())
					{
						UniTask current = _003C_003E7__wrap1.Current;
						val = current.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPieceRecolorAsync_003Ed__136>(ref val, ref this);
							return;
						}
						goto IL_00eb;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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
	private struct _003CPlayPieceTransformAsync_003Ed__134 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public IReadOnlyList<PieceTransformEvent> transforms;

		private List<UniTask>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_009a;
				}
				MatchThreeGameplayView view = matchThreePresenter.View;
				if (view != null)
				{
					matchThreePresenter.TransformTasks.Clear();
					for (int i = 0; i < transforms.Count; i++)
					{
						matchThreePresenter.TransformTasks.Add(view.TransformPieceAsync(transforms[i].Pos, transforms[i].Type, transforms[i].Piece));
					}
					_003C_003E7__wrap1 = matchThreePresenter.TransformTasks.GetEnumerator();
					goto IL_009a;
				}
				goto end_IL_000e;
				IL_009a:
				try
				{
					if (num != 0)
					{
						goto IL_0106;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ff;
					IL_00ff:
					val.GetResult();
					goto IL_0106;
					IL_0106:
					if (_003C_003E7__wrap1.MoveNext())
					{
						UniTask current = _003C_003E7__wrap1.Current;
						val = current.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPieceTransformAsync_003Ed__134>(ref val, ref this);
							return;
						}
						goto IL_00ff;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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
	private struct _003CPlayRecycleTrailSettleAsync_003Ed__141 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public IReadOnlyList<RecycleTrailSettleEvent> settles;

		private MatchThreeGameplayView _003Cview_003E5__2;

		private int _003CturnGain_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0102;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017b;
				}
				_003Cview_003E5__2 = matchThreePresenter.View;
				UniTask val2;
				if (_003Cview_003E5__2 != null)
				{
					int num2 = 0;
					int num3 = 0;
					_003CturnGain_003E5__3 = 0;
					for (int i = 0; i < settles.Count; i++)
					{
						num2 += settles[i].ChargerCount;
						num3 += settles[i].HourglassCount;
						_003CturnGain_003E5__3 += settles[i].TurnGain;
					}
					val2 = _003Cview_003E5__2.FlushRecycleTrailsAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRecycleTrailSettleAsync_003Ed__141>(ref val, ref this);
						return;
					}
					goto IL_0102;
				}
				goto end_IL_000e;
				IL_017b:
				val.GetResult();
				matchThreePresenter.TurnGainPresentedDuringResolve += _003CturnGain_003E5__3;
				_003Cview_003E5__2.RefreshTurn(matchThreePresenter.Game.RemainingTurns + matchThreePresenter.TurnGainPresentedDuringResolve);
				goto end_IL_000e;
				IL_0102:
				val.GetResult();
				if (_003CturnGain_003E5__3 > 0)
				{
					val2 = _003Cview_003E5__2.PlayTurnDeltaAsync(_003CturnGain_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRecycleTrailSettleAsync_003Ed__141>(ref val, ref this);
						return;
					}
					goto IL_017b;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cview_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cview_003E5__2 = null;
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
	private struct _003CPlaySkillTipAsync_003Ed__131 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public IReadOnlyList<SkillTipEvent> tips;

		private MatchThreeGameplayView _003Cview_003E5__2;

		private int _003Ci_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0148;
				}
				_003Cview_003E5__2 = matchThreePresenter.View;
				if (_003Cview_003E5__2 != null)
				{
					_003Ci_003E5__3 = 0;
					goto IL_0161;
				}
				goto end_IL_000e;
				IL_0161:
				if (_003Ci_003E5__3 < tips.Count)
				{
					UniTask val2 = matchThreePresenter.ShowThenHideSkillTipAsync(tips[_003Ci_003E5__3]);
					UniTask val3 = _003Cview_003E5__2.PlayRoleSkillAnimAsync(tips[_003Ci_003E5__3].IsUltimate);
					UniTask val4 = _003Cview_003E5__2.PlaySkillCastEffectAsync(tips[_003Ci_003E5__3].CastEffect, tips[_003Ci_003E5__3].IsUltimate);
					UniTaskExtensions.Forget(val2, (Action<Exception>)((Exception item) =>
					{
						Log.Instance.Error((ELogModule)349, (ELogAuthor)118, "[PlaySkillTipAsync] 技能招式横幅独立播放失败", new ReadOnlySpan<(string, object)>(("Exception", (object)item)));
					}), true);
					UniTaskExtensions.Forget(val3, (Action<Exception>)((Exception item) =>
					{
						Log.Instance.Error((ELogModule)349, (ELogAuthor)118, "[PlaySkillTipAsync] 角色 Spine 独立播放失败", new ReadOnlySpan<(string, object)>(("Exception", (object)item)));
					}), true);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySkillTipAsync_003Ed__131>(ref val, ref this);
						return;
					}
					goto IL_0148;
				}
				goto end_IL_000e;
				IL_0148:
				val.GetResult();
				_003Ci_003E5__3++;
				goto IL_0161;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cview_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cview_003E5__2 = null;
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
	private struct _003CPlaySkillTrailAndAttachAsync_003Ed__139 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView view;

		public SkillTrailEvent trail;

		public int arriveDelayMs;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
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
						goto IL_00ff;
					}
					val2 = view.PlaySkillTrailAsync(trail.Target, trail.Type, arriveDelayMs);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySkillTrailAndAttachAsync_003Ed__139>(ref val, ref this);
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
				val2 = view.AttachPieceComponentsAsync(trail.Target, trail.Piece);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySkillTrailAndAttachAsync_003Ed__139>(ref val, ref this);
					return;
				}
				goto IL_00ff;
				IL_00ff:
				val.GetResult();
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
	private struct _003CPlaySkillTrailAsync_003Ed__138 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public IReadOnlyList<SkillTrailEvent> trails;

		private List<UniTask>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0075;
				}
				MatchThreeGameplayView view = matchThreePresenter.View;
				if (view != null)
				{
					matchThreePresenter.SkillTrailTasks.Clear();
					for (int i = 0; i < trails.Count; i++)
					{
						matchThreePresenter.SkillTrailTasks.Add(matchThreePresenter.PlaySkillTrailAndAttachAsync(view, trails[i], i * 40));
					}
					_003C_003E7__wrap1 = matchThreePresenter.SkillTrailTasks.GetEnumerator();
					goto IL_0075;
				}
				goto end_IL_000e;
				IL_0075:
				try
				{
					if (num != 0)
					{
						goto IL_00e1;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
					IL_00da:
					val.GetResult();
					goto IL_00e1;
					IL_00e1:
					if (_003C_003E7__wrap1.MoveNext())
					{
						UniTask current = _003C_003E7__wrap1.Current;
						val = current.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySkillTrailAsync_003Ed__138>(ref val, ref this);
							return;
						}
						goto IL_00da;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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
	private struct _003CPlayStrikeClearAsync_003Ed__127 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public PieceClearEvent ev;

		public UniTaskCompletionSource<int> gate;

		private _003C_003Ec__DisplayClass127_0 _003C_003E8__1;

		public MatchThreeGameplayView view;

		private int _003ClaunchOrder_003E5__2;

		private Awaiter<int> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				Awaiter<int> val2;
				Awaiter val;
				UniTask val3;
				int result;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass127_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.ev = ev;
					val2 = gate.Task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPlayStrikeClearAsync_003Ed__127>(ref val2, ref this);
						return;
					}
					goto IL_00aa;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0124;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0124:
					val.GetResult();
					_003C_003E8__1.vacateAfterClear = _003C_003E8__1.ev.Type == EPieceType.Ultimate;
					val3 = view.ClearPieceAsync(_003C_003E8__1.ev, _003ClaunchOrder_003E5__2 * 40, () =>
					{
						_003C_003E8__1._003C_003E4__this.OpenLandGate(_003C_003E8__1.ev.Pos);
						if (_003C_003E8__1.ev.OpensDirectedTrails)
						{
							_003C_003E8__1._003C_003E4__this.OpenStrikes(_003C_003E8__1.ev.Pos);
						}
					}, () =>
					{
						if (_003C_003E8__1.ev.OpensDetonation)
						{
							_003C_003E8__1._003C_003E4__this.OpenDetonationGate(_003C_003E8__1.ev.Pos);
						}
						if (!_003C_003E8__1.vacateAfterClear)
						{
							_003C_003E8__1._003C_003E4__this.OnColumnCellVacated(_003C_003E8__1.ev.Pos.Col);
						}
					});
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStrikeClearAsync_003Ed__127>(ref val, ref this);
						return;
					}
					break;
					IL_00aa:
					result = val2.GetResult();
					_003ClaunchOrder_003E5__2 = result;
					val3 = matchThreePresenter.WaitDetonationAsync(_003C_003E8__1.ev.WaitDetonationAt);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStrikeClearAsync_003Ed__127>(ref val, ref this);
						return;
					}
					goto IL_0124;
				}
				val.GetResult();
				if (_003C_003E8__1.vacateAfterClear)
				{
					matchThreePresenter.OnColumnCellVacated(_003C_003E8__1.ev.Pos.Col);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlaySwapAsync_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public GridPosition a;

		public GridPosition b;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				MatchThreeGameplayView view = matchThreePresenter.View;
				if (view != null)
				{
					AudioSystem.Instance.PostEvent("play_ui_match3game_game_move_success");
					UniTask val2 = view.PlaySwapAsync(a, b);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySwapAsync_003Ed__66>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
				val.GetResult();
				matchThreePresenter.View?.RefreshSkillEnergy();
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
	private struct _003CPlayTripAsync_003Ed__103 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<PieceMoveEvent> moves;

		public int start;

		public MatchThreePresenter _003C_003E4__this;

		public int count;

		public MatchThreeGameplayView view;

		public MatchThreePieceView piece;

		private int _003Ci_003E5__2;

		private PieceMoveEvent _003Cm_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val3;
				Action onFallStarted;
				UniTaskCompletionSource val2;
				switch (num)
				{
				default:
					_003Ci_003E5__2 = 0;
					goto IL_0158;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0158:
					if (_003Ci_003E5__2 < count)
					{
						_003Cm_003E5__3 = moves[start + _003Ci_003E5__2];
						val2 = matchThreePresenter.ColumnGates[_003Cm_003E5__3.FromCol];
						if (val2 != null)
						{
							val3 = val2.Task;
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTripAsync_003Ed__103>(ref val, ref this);
								return;
							}
							goto IL_00bb;
						}
						goto IL_00c2;
					}
					onFallStarted = null;
					if (moves[start].FromRow < 0)
					{
						onFallStarted = matchThreePresenter.PlayTileAddAudio;
					}
					val3 = view.PlayMoveTripAsync(moves, start, count, piece, onFallStarted);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTripAsync_003Ed__103>(ref val, ref this);
						return;
					}
					break;
					IL_0133:
					val.GetResult();
					goto IL_013a;
					IL_00bb:
					val.GetResult();
					goto IL_00c2;
					IL_013a:
					_003Cm_003E5__3 = default;
					_003Ci_003E5__2++;
					goto IL_0158;
					IL_00c2:
					val2 = matchThreePresenter.ColumnGates[_003Cm_003E5__3.ToCol];
					if (val2 != null)
					{
						val3 = val2.Task;
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTripAsync_003Ed__103>(ref val, ref this);
							return;
						}
						goto IL_0133;
					}
					goto IL_013a;
				}
				val.GetResult();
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
	private struct _003CRestartAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public bool lowerDifficulty;

		private MatchThreeGameplayView _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			bool result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0029;
				}
				if (!matchThreePresenter.Restarting)
				{
					matchThreePresenter.Restarting = true;
					goto IL_0029;
				}
				result = false;
				goto end_IL_000e;
				IL_0029:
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
							goto IL_0187;
						}
						matchThreePresenter.View?.SetBoardNavigationInputBlocked(blocked: true);
						matchThreePresenter.View?.SetRayMaskActive(active: true);
						UniTask val2 = matchThreePresenter.AbortRunningResolveAsync();
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRestartAsync_003Ed__35>(ref val3, ref this);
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
					if (lowerDifficulty)
					{
						matchThreePresenter.Game.LowerGoalDifficulty();
					}
					if (!matchThreePresenter.Game.Reset())
					{
						result = false;
					}
					else
					{
						matchThreePresenter.TurnScore = 0;
						matchThreePresenter.View?.DiscardEnergyTrails();
						matchThreePresenter.SyncEnergyDisplay();
						_003Cview_003E5__2 = matchThreePresenter.View;
						if (_003Cview_003E5__2 != null)
						{
							AudioSystem.Instance.PostEvent("play_ui_match3game_game_refresh");
							val = _003Cview_003E5__2.ResetForRestartAsync().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRestartAsync_003Ed__35>(ref val, ref this);
								return;
							}
							goto IL_0187;
						}
						result = false;
					}
					goto end_IL_0029;
					IL_0187:
					if (!val.GetResult())
					{
						result = false;
					}
					else
					{
						_003Cview_003E5__2.RefreshGoalProgress();
						_003Cview_003E5__2.RefreshMechanics();
						_003Cview_003E5__2.RefreshTurn();
						_003Cview_003E5__2.RefreshSkillEnergy();
						_003Cview_003E5__2.ResetHintCountdown();
						_003Cview_003E5__2.SetRayMaskActive(active: false);
						_003Cview_003E5__2.SetBoardNavigationInputBlocked(blocked: false);
						if (lowerDifficulty)
						{
							matchThreePresenter.InitialMechanicTipsPlayed = false;
							_003Cview_003E5__2.ShowTargetPop();
						}
						else
						{
							_003Cview_003E5__2.FocusBoardDefaultListener();
						}
						matchThreePresenter.SettlementStarted = false;
						matchThreePresenter.LevelStartTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
						result = true;
					}
					end_IL_0029:;
				}
				finally
				{
					if (num < 0)
					{
						matchThreePresenter.View?.SetBoardNavigationInputBlocked(blocked: false);
						matchThreePresenter.Restarting = false;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRewindAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public int turns;

		private MatchThreeGameplayView _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_0034;
				}
				if (!matchThreePresenter.Restarting && matchThreePresenter.Game.CanRewind)
				{
					matchThreePresenter.Restarting = true;
					goto IL_0034;
				}
				goto end_IL_000e;
				IL_0034:
				try
				{
					Awaiter val2;
					Awaiter<bool> val;
					switch (num)
					{
					default:
					{
						matchThreePresenter.View?.SetBoardNavigationInputBlocked(blocked: true);
						matchThreePresenter.View?.SetRayMaskActive(active: true);
						UniTask val3 = matchThreePresenter.AbortRunningResolveAsync();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRewindAsync_003Ed__36>(ref val2, ref this);
							return;
						}
						goto IL_00c1;
					}
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00c1;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_012e;
					case 2:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_012e:
						if (val.GetResult())
						{
							matchThreePresenter.TurnScore = 0;
							matchThreePresenter.View?.DiscardEnergyTrails();
							matchThreePresenter.SyncEnergyDisplay();
							_003Cview_003E5__2 = matchThreePresenter.View;
							if (_003Cview_003E5__2 != null)
							{
								val = _003Cview_003E5__2.ResetForRestartAsync().GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__2 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRewindAsync_003Ed__36>(ref val, ref this);
									return;
								}
								break;
							}
						}
						goto end_IL_0034;
						IL_00c1:
						val2.GetResult();
						val = matchThreePresenter.Game.RewindAsync(turns).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRewindAsync_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_012e;
					}
					if (val.GetResult())
					{
						_003Cview_003E5__2.RefreshGoalProgress();
						_003Cview_003E5__2.RefreshMechanics();
						_003Cview_003E5__2.RefreshTurn();
						_003Cview_003E5__2.RefreshSkillEnergy();
						_003Cview_003E5__2.ResetHintCountdown();
						_003Cview_003E5__2.SetRayMaskActive(active: false);
						_003Cview_003E5__2.SetBoardNavigationInputBlocked(blocked: false);
						_003Cview_003E5__2.FocusBoardDefaultListener();
						_003Cview_003E5__2 = null;
					}
					end_IL_0034:;
				}
				finally
				{
					if (num < 0)
					{
						matchThreePresenter.View?.SetBoardNavigationInputBlocked(blocked: false);
						matchThreePresenter.Restarting = false;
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
	private struct _003CShowThenHideSkillTipAsync_003Ed__132 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public SkillTipEvent tip;

		private MatchThreeGameplayView _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				}
				_003Cview_003E5__2 = matchThreePresenter.View;
				UniTask val2;
				if (_003Cview_003E5__2 != null)
				{
					val2 = _003Cview_003E5__2.ShowSkillTipsAsync(tip.Icon, tip.NameKey);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowThenHideSkillTipAsync_003Ed__132>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				goto end_IL_000e;
				IL_010e:
				val.GetResult();
				goto end_IL_000e;
				IL_00a3:
				val.GetResult();
				_003Cview_003E5__2.RefreshSkillEnergy();
				val2 = _003Cview_003E5__2.HideSkillTipsAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowThenHideSkillTipAsync_003Ed__132>(ref val, ref this);
					return;
				}
				goto IL_010e;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cview_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cview_003E5__2 = null;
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
	private struct _003CSwapThenRefreshAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public GridPosition a;

		public GridPosition b;

		public UniTaskCompletionSource finished;

		private MatchThreeGameplayView _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_0290: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				_ = 5;
				try
				{
					UniTask val2;
					Awaiter val;
					int num2;
					switch (num)
					{
					default:
						matchThreePresenter.View?.SetBoardNavigationInputBlocked(blocked: true);
						matchThreePresenter.View?.SetRayMaskActive(active: true);
						matchThreePresenter.TurnScore = 0;
						matchThreePresenter.PendingMechanicTips.Clear();
						matchThreePresenter.TurnGainPresentedDuringResolve = 0;
						val2 = matchThreePresenter.Game.OnPlayerSwapInput(a, b);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwapThenRefreshAsync_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_00d7;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d7;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0155;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01fb;
					case 3:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_029f;
					case 4:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0303;
					case 5:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_037b;
						}
						IL_015c:
						matchThreePresenter.View?.RefreshTurn();
						num2 = -matchThreePresenter.Game.LastTurnCostDelta - matchThreePresenter.TurnGainPresentedDuringResolve;
						if (num2 != 0)
						{
							matchThreePresenter.View?.PlayTurnDelta(num2);
						}
						if (matchThreePresenter.View != null)
						{
							val2 = matchThreePresenter.View.FlushEnergyTrailsAsync();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwapThenRefreshAsync_003Ed__40>(ref val, ref this);
								return;
							}
							goto IL_01fb;
						}
						goto IL_0202;
						IL_0155:
						val.GetResult();
						goto IL_015c;
						IL_0303:
						val.GetResult();
						goto IL_030a;
						IL_01fb:
						val.GetResult();
						goto IL_0202;
						IL_029f:
						val.GetResult();
						val2 = _003Cview_003E5__2.HideScoreAndGradeAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwapThenRefreshAsync_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_0303;
						IL_00d7:
						val.GetResult();
						if (!matchThreePresenter.Game.IsResolveAborted)
						{
							if (matchThreePresenter.View != null)
							{
								val2 = matchThreePresenter.View.ReconcileBoardAsync();
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwapThenRefreshAsync_003Ed__40>(ref val, ref this);
									return;
								}
								goto IL_0155;
							}
							goto IL_015c;
						}
						goto end_IL_0013;
						IL_030a:
						if (_003Cview_003E5__2 == null)
						{
							break;
						}
						_003Cview_003E5__2.RefreshMechanics();
						val2 = matchThreePresenter.PlayPendingMechanicTipsAsync(_003Cview_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwapThenRefreshAsync_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_037b;
						IL_0202:
						matchThreePresenter.SyncEnergyDisplay();
						matchThreePresenter.View?.RefreshSkillEnergy();
						_003Cview_003E5__2 = matchThreePresenter.View;
						if (matchThreePresenter.TurnScore > 0 && _003Cview_003E5__2 != null)
						{
							val2 = _003Cview_003E5__2.ShowGradePopAsync(matchThreePresenter.TurnScore);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwapThenRefreshAsync_003Ed__40>(ref val, ref this);
								return;
							}
							goto IL_029f;
						}
						goto IL_030a;
						IL_037b:
						val.GetResult();
						break;
					}
					if (matchThreePresenter.Game.LastSwapAccepted)
					{
						_003Cview_003E5__2?.ResetHintCountdown();
					}
					_003Cview_003E5__2?.SetRayMaskActive(active: false);
					_003Cview_003E5__2?.SetBoardNavigationInputBlocked(blocked: false);
					EventSystem.Instance.Emit(EEventName.OnMatchThreeBoardSettled);
					_003Cview_003E5__2 = null;
					end_IL_0013:;
				}
				finally
				{
					if (num < 0)
					{
						if (matchThreePresenter.ResolveFinished == finished)
						{
							matchThreePresenter.ResolveFinished = null;
						}
						finished.TrySetResult();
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
	private struct _003CTryPlayInitialGuideAsync_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		public int guideGroupId;

		public UniTaskCompletionSource abortSource;

		private GuideGroupInfo _003CgroupInfo_003E5__2;

		private CustomPromise _003CguideFinishPromise_003E5__3;

		private bool _003Caborted_003E5__4;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				YieldAwaitable val3;
				bool result2;
				switch (num)
				{
				default:
					matchThreePresenter.InitialGuideGroupId = guideGroupId;
					matchThreePresenter.InitialTutorialViewId = 0;
					matchThreePresenter.InitialTutorialCloseSource = new UniTaskCompletionSource();
					matchThreePresenter.BindInitialGuideViewEvents();
					if (!GuideController.Instance.TryStartGuide(guideGroupId))
					{
						result = false;
					}
					else
					{
						Dictionary<int, GuideGroupInfo> currentGroupMap = GuideModel.Instance.CurrentGroupMap;
						_003CgroupInfo_003E5__2 = null;
						currentGroupMap?.TryGetValue(guideGroupId, out _003CgroupInfo_003E5__2);
						_003CguideFinishPromise_003E5__3 = _003CgroupInfo_003E5__2?.FinishPromise;
						if (_003CgroupInfo_003E5__2 != null && _003CguideFinishPromise_003E5__3 != null && ContainsTutorialStep(_003CgroupInfo_003E5__2))
						{
							goto IL_0175;
						}
						result = false;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016e;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021e;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0299;
					}
					IL_0175:
					if (matchThreePresenter.InitialTutorialViewId == 0 && !_003CguideFinishPromise_003E5__3.IsFulfilled)
					{
						if (matchThreePresenter.InitialPresentationAborted)
						{
							result = true;
						}
						else
						{
							if (_003CgroupInfo_003E5__2.StateMachine?.CurrentState != EGuideGroupState.Init)
							{
								val3 = UniTask.Yield();
								val = val3.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryPlayInitialGuideAsync_003Ed__56>(ref val, ref this);
									return;
								}
								goto IL_016e;
							}
							result = false;
						}
					}
					else if (matchThreePresenter.InitialPresentationAborted)
					{
						result = true;
					}
					else
					{
						UniTaskCompletionSource initialTutorialCloseSource = matchThreePresenter.InitialTutorialCloseSource;
						if (matchThreePresenter.InitialTutorialViewId != 0 && initialTutorialCloseSource != null)
						{
							val2 = WaitInitialPresentationOrAbortAsync(initialTutorialCloseSource.Task, abortSource).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryPlayInitialGuideAsync_003Ed__56>(ref val2, ref this);
								return;
							}
							goto IL_021e;
						}
						result = false;
					}
					goto end_IL_000e;
					IL_016e:
					val.GetResult();
					goto IL_0175;
					IL_021e:
					result2 = val2.GetResult();
					_003Caborted_003E5__4 = result2;
					if (_003Caborted_003E5__4 || matchThreePresenter.InitialPresentationAborted)
					{
						break;
					}
					val3 = UniTask.Yield();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryPlayInitialGuideAsync_003Ed__56>(ref val, ref this);
						return;
					}
					goto IL_0299;
					IL_0299:
					val.GetResult();
					break;
				}
				result = _003Caborted_003E5__4 || matchThreePresenter.InitialPresentationAborted;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgroupInfo_003E5__2 = null;
				_003CguideFinishPromise_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgroupInfo_003E5__2 = null;
			_003CguideFinishPromise_003E5__3 = null;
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
	private struct _003CTryPlayInitialGuideThenMechanicTipsAsync_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePresenter _003C_003E4__this;

		private MatchThreeGameplayView _003Cview_003E5__2;

		private UniTaskCompletionSource _003CabortSource_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePresenter matchThreePresenter = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0072;
				}
				if (!matchThreePresenter.InitialMechanicTipsPlayed && !matchThreePresenter.InitialPresentationFlowRunning)
				{
					_003Cview_003E5__2 = matchThreePresenter.View;
					if (_003Cview_003E5__2 != null)
					{
						matchThreePresenter.InitialPresentationFlowRunning = true;
						matchThreePresenter.InitialPresentationAborted = false;
						_003CabortSource_003E5__3 = new UniTaskCompletionSource();
						matchThreePresenter.InitialPresentationAbortSource = _003CabortSource_003E5__3;
						_003Cview_003E5__2.SetRayMaskActive(active: true);
						goto IL_0072;
					}
				}
				goto end_IL_000e;
				IL_0072:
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
							goto IL_0182;
						}
						int levelId = MatchThreeController.Instance.Context?.LevelId ?? 0;
						if (!MatchThreeDefine.TryGetInitialGuideGroupId(levelId, out var guideGroupId))
						{
							goto IL_0127;
						}
						val2 = matchThreePresenter.TryPlayInitialGuideAsync(levelId, guideGroupId, _003CabortSource_003E5__3).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryPlayInitialGuideThenMechanicTipsAsync_003Ed__55>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (!val2.GetResult() && !matchThreePresenter.InitialPresentationAborted && matchThreePresenter.View == _003Cview_003E5__2)
					{
						goto IL_0127;
					}
					goto end_IL_0072;
					IL_0182:
					val.GetResult();
					goto end_IL_0072;
					IL_0127:
					UniTask val3 = matchThreePresenter.PlayInitialMechanicTipsAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryPlayInitialGuideThenMechanicTipsAsync_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_0182;
					end_IL_0072:;
				}
				finally
				{
					if (num < 0)
					{
						if (matchThreePresenter.InitialPresentationAbortSource == _003CabortSource_003E5__3)
						{
							matchThreePresenter.UnbindInitialGuideViewEvents();
							matchThreePresenter.InitialPresentationAbortSource = null;
							matchThreePresenter.InitialTutorialCloseSource = null;
							matchThreePresenter.InitialGuideGroupId = 0;
							matchThreePresenter.InitialTutorialViewId = 0;
							matchThreePresenter.InitialPresentationFlowRunning = false;
						}
						if (!matchThreePresenter.InitialPresentationAborted && matchThreePresenter.View == _003Cview_003E5__2 && !matchThreePresenter.InitialMechanicTipsPlaying && !matchThreePresenter.IsGameOver)
						{
							_003Cview_003E5__2.SetRayMaskActive(active: false);
							_003Cview_003E5__2.FocusBoardDefaultListener();
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cview_003E5__2 = null;
				_003CabortSource_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cview_003E5__2 = null;
			_003CabortSource_003E5__3 = null;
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
	private struct _003CWaitInitialPresentationOrAbortAsync_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UniTask presentationTask;

		public UniTaskCompletionSource abortSource;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int> val;
				if (num != 0)
				{
					val = UniTask.WhenAny(new UniTask[2] { presentationTask, abortSource.Task }).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CWaitInitialPresentationOrAbortAsync_003Ed__58>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult() == 1;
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

	private readonly MatchThreeGame Game;

	private MatchThreeGameplayView? View;

	private readonly List<SkillPointDisplayData> SkillPoints = new List<SkillPointDisplayData>();

	private int EnergyDisplay;

	private int PoolWatermark;

	private bool Restarting;

	private UniTaskCompletionSource? ResolveFinished;

	private int TurnScore;

	private readonly List<MechanicTipEvent> PendingMechanicTips = new List<MechanicTipEvent>();

	private bool InitialMechanicTipsPlayed;

	private bool InitialMechanicTipsPlaying;

	private bool InitialPresentationFlowRunning;

	private bool InitialGuideViewEventsBound;

	private int InitialGuideGroupId;

	private int InitialTutorialViewId;

	private UniTaskCompletionSource? InitialTutorialCloseSource;

	private UniTaskCompletionSource? InitialPresentationAbortSource;

	private bool InitialPresentationAborted;

	private int TurnGainPresentedDuringResolve;

	private readonly List<UniTask> TransformTasks = new List<UniTask>();

	private readonly List<UniTask> AttachTasks = new List<UniTask>();

	private readonly List<UniTask> RecolorTasks = new List<UniTask>();

	private readonly List<UniTask> SkillTrailTasks = new List<UniTask>();

	private readonly List<UniTask> MechanicTrailTasks = new List<UniTask>();

	private readonly List<UniTask>[] ColClearTasks = new List<UniTask>[8];

	private readonly List<UniTask> ColumnTasks = new List<UniTask>();

	private readonly UniTaskCompletionSource?[] ColumnGates = new UniTaskCompletionSource[8];

	private readonly int[] ColumnClearPending = new int[8];

	private readonly List<MatchThreePieceView?> HitTargets = new List<MatchThreePieceView>();

	private readonly List<(int Start, int Count)> MoveTrips = new List<(int, int)>();

	private readonly List<UniTask> MoveTasks = new List<UniTask>();

	private bool TileAddAudioPlayed;

	private readonly List<MatchThreePieceView?> MovePieces = new List<MatchThreePieceView>();

	private readonly int[] CellClearIdx = new int[56];

	private readonly int[] CellFirstHitIdx = new int[56];

	private readonly List<int> HitNext = new List<int>();

	private readonly int[] CellLastIdx = new int[56];

	private readonly List<UniTaskCompletionSource<int>?> ClearStrikeGates = new List<UniTaskCompletionSource<int>>();

	private readonly List<UniTaskCompletionSource<int>?> HitStrikeGates = new List<UniTaskCompletionSource<int>>();

	private readonly int[] CellFirstStrikeIdx = new int[56];

	private readonly List<int> StrikeNext = new List<int>();

	private readonly List<DirectedStrikeTarget> StrikeTargets = new List<DirectedStrikeTarget>();

	private readonly UniTaskCompletionSource?[] LandGates = new UniTaskCompletionSource[56];

	private readonly UniTaskCompletionSource?[] DetonationGates = new UniTaskCompletionSource[56];

	private UniTaskCompletionSource? UltimateFullUpGate;

	private const int LowerDifficultyFailCount = 2;

	private bool SettlementStarted;

	private int FailsSinceLowerDifficulty;

	private long LevelStartTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

	public Board Board => Game.Board;

	public IReadOnlyList<LevelGoal> Goals => Game.Goals;

	public int RemainingTurns => Game.RemainingTurns;

	public int MaxTurns => Game.MaxTurns;

	public int LastTurnCostDelta => Game.LastTurnCostDelta;

	public int Score => Game.Score;

	public IReadOnlyList<ValidMove> LastValidMoves => Game.LastValidMoves;

	public bool LastSwapAccepted => Game.LastSwapAccepted;

	public bool IsGameOver
	{
		get
		{
			EMatchThreeGameState state = Game.State;
			if ((uint)(state - 3) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public int Energy
	{
		get
		{
			if (EnergyDisplay <= 0)
			{
				return 0;
			}
			return EnergyDisplay;
		}
	}

	public int FullEnergy => Game.FullEnergy;

	public MatchThreePresenter(MatchThreeGame game)
	{
		Game = game;
		Game.BindPresenter(this);
		Game.OnWin = OnGameWin;
		Game.OnLose = OnGameLose;
		Game.OnSegmentPlay = OnSegmentPlay;
		for (int i = 0; i < 8; i++)
		{
			ColClearTasks[i] = new List<UniTask>();
		}
		SyncEnergyDisplay();
	}

	public void BindView(MatchThreeGameplayView view)
	{
		View = view;
	}

	public bool CanFocusBoard()
	{
		if (!InitialPresentationFlowRunning && !InitialMechanicTipsPlaying && !Game.InputLocked && Game.State == EMatchThreeGameState.WaitingInput && ResolveFinished == null && !Restarting && !IsGameOver)
		{
			return View != null;
		}
		return false;
	}

	public IReadOnlyList<SkillPointDisplayData> CollectSkillPoints()
	{
		return SkillPoints;
	}

	private void SyncEnergyDisplay()
	{
		PoolWatermark = Game.Energy;
		EnergyDisplay = PoolWatermark;
		Game.CollectSkillPoints(SkillPoints, Energy);
	}

	private void OnSegmentPlay(int trailCharge)
	{
		int energy = Game.Energy;
		EnergyDisplay += energy - PoolWatermark - trailCharge;
		PoolWatermark = energy;
		Game.CollectSkillPoints(SkillPoints, Energy);
		View?.RefreshGoalProgress();
	}

	public void AddLandedTrailEnergy(int energy)
	{
		EnergyDisplay += energy;
		int energy2 = Energy;
		for (int i = 0; i < SkillPoints.Count; i++)
		{
			SkillPointDisplayData skillPointDisplayData = SkillPoints[i];
			SkillPoints[i] = new SkillPointDisplayData(skillPointDisplayData.EnergyNode, skillPointDisplayData.Icon, energy2 >= skillPointDisplayData.EnergyNode, skillPointDisplayData.Released);
		}
	}

	public bool RequestSwap(GridPosition a, GridPosition b)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (InitialPresentationFlowRunning || InitialMechanicTipsPlaying || Game.InputLocked || ResolveFinished != null || Restarting || IsGameOver || View == null)
		{
			return false;
		}
		UniTaskExtensions.Forget(SwapThenRefreshAsync(a, b, ResolveFinished = new UniTaskCompletionSource()));
		return true;
	}

	[AsyncStateMachine(typeof(_003CRestartAsync_003Ed__35))]
	public UniTask<bool> RestartAsync(bool lowerDifficulty = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRestartAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.lowerDifficulty = lowerDifficulty;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRestartAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRewindAsync_003Ed__36))]
	public UniTask RewindAsync(int turns = 1)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRewindAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.turns = turns;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRewindAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAbortRunningResolveAsync_003Ed__37))]
	private UniTask AbortRunningResolveAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAbortRunningResolveAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAbortRunningResolveAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSwapThenRefreshAsync_003Ed__40))]
	private UniTask SwapThenRefreshAsync(GridPosition a, GridPosition b, UniTaskCompletionSource finished)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSwapThenRefreshAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.a = a;
		obj.b = b;
		obj.finished = finished;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwapThenRefreshAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public IReadOnlyList<MechanicDisplayData> CollectMechanicDisplays()
	{
		List<MechanicDisplayData> list = new List<MechanicDisplayData>();
		List<int> mountRounds = new List<int>();
		foreach (LevelMechanic mechanic in Game.Mechanics)
		{
			if (mechanic is GenerateSpecialPieceMechanic generateSpecialPieceMechanic)
			{
				if (Game.Round >= generateSpecialPieceMechanic.MountRound)
				{
					MechanicDisplayData display = new MechanicDisplayData(generateSpecialPieceMechanic.EnvId, generateSpecialPieceMechanic.TargetType, generateSpecialPieceMechanic.RoundsUntilFire(Game.Round), generateSpecialPieceMechanic.GenerateCount, showRemainTime: true);
					InsertMechanicDisplayByMountRound(list, mountRounds, display, generateSpecialPieceMechanic.MountRound);
				}
			}
			else if (mechanic is RecycleSpecialPieceMechanic recycleSpecialPieceMechanic && Game.Round >= recycleSpecialPieceMechanic.MountRound)
			{
				MechanicDisplayData display2 = new MechanicDisplayData(recycleSpecialPieceMechanic.EnvId, recycleSpecialPieceMechanic.TargetType, 0, 0, showRemainTime: false);
				InsertMechanicDisplayByMountRound(list, mountRounds, display2, recycleSpecialPieceMechanic.MountRound);
			}
		}
		return list;
	}

	private static void InsertMechanicDisplayByMountRound(List<MechanicDisplayData> displays, List<int> mountRounds, MechanicDisplayData display, int mountRound)
	{
		int i;
		for (i = 0; i < mountRounds.Count && mountRounds[i] <= mountRound; i++)
		{
		}
		displays.Insert(i, display);
		mountRounds.Insert(i, mountRound);
	}

	[AsyncStateMachine(typeof(_003CTryPlayInitialGuideThenMechanicTipsAsync_003Ed__55))]
	public UniTask TryPlayInitialGuideThenMechanicTipsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryPlayInitialGuideThenMechanicTipsAsync_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryPlayInitialGuideThenMechanicTipsAsync_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryPlayInitialGuideAsync_003Ed__56))]
	private UniTask<bool> TryPlayInitialGuideAsync(int levelId, int guideGroupId, UniTaskCompletionSource abortSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTryPlayInitialGuideAsync_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.guideGroupId = guideGroupId;
		obj.abortSource = abortSource;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryPlayInitialGuideAsync_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static bool ContainsTutorialStep(GuideGroupInfo groupInfo)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < groupInfo.StepInfoList.Count; i++)
		{
			GuideStep config = groupInfo.StepInfoList[i].Config;
			if (config.ContentType == 3)
			{
				return true;
			}
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CWaitInitialPresentationOrAbortAsync_003Ed__58))]
	private static UniTask<bool> WaitInitialPresentationOrAbortAsync(UniTask presentationTask, UniTaskCompletionSource abortSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitInitialPresentationOrAbortAsync_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.presentationTask = presentationTask;
		obj.abortSource = abortSource;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitInitialPresentationOrAbortAsync_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void BindInitialGuideViewEvents()
	{
		if (!InitialGuideViewEventsBound)
		{
			EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnInitialTutorialViewOpened);
			EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnInitialTutorialViewClosed);
			InitialGuideViewEventsBound = true;
		}
	}

	private void UnbindInitialGuideViewEvents()
	{
		if (InitialGuideViewEventsBound)
		{
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnInitialTutorialViewOpened);
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnInitialTutorialViewClosed);
			InitialGuideViewEventsBound = false;
		}
	}

	private void OnInitialTutorialViewOpened(EUiViewName viewName, int viewId)
	{
		if (InitialGuideGroupId != 0 && (!(viewName != EUiViewName.GuideTutorialView) || !(viewName != EUiViewName.GuideTutorialPopView)))
		{
			GuideTutorialView guideTutorialView = UiManager.Instance.GetView(viewId) as GuideTutorialView;
			if (((guideTutorialView?.TutorialInfo ?? (guideTutorialView?.OpenParam as TutorialListInfo))?.OwnerStep?.OwnerGroup?.Id).GetValueOrDefault() == InitialGuideGroupId)
			{
				InitialTutorialViewId = viewId;
			}
		}
	}

	private void OnInitialTutorialViewClosed(EUiViewName viewName, int viewId)
	{
		if ((!(viewName != EUiViewName.GuideTutorialView) || !(viewName != EUiViewName.GuideTutorialPopView)) && viewId == InitialTutorialViewId)
		{
			UniTaskCompletionSource? initialTutorialCloseSource = InitialTutorialCloseSource;
			if (initialTutorialCloseSource != null)
			{
				initialTutorialCloseSource.TrySetResult();
			}
		}
	}

	private void AbortInitialPresentationFlow()
	{
		InitialPresentationAborted = true;
		UniTaskCompletionSource? initialPresentationAbortSource = InitialPresentationAbortSource;
		if (initialPresentationAbortSource != null)
		{
			initialPresentationAbortSource.TrySetResult();
		}
		UniTaskCompletionSource? initialTutorialCloseSource = InitialTutorialCloseSource;
		if (initialTutorialCloseSource != null)
		{
			initialTutorialCloseSource.TrySetResult();
		}
		UnbindInitialGuideViewEvents();
		InitialGuideGroupId = 0;
		InitialTutorialViewId = 0;
	}

	[AsyncStateMachine(typeof(_003CPlayInitialMechanicTipsAsync_003Ed__64))]
	public UniTask PlayInitialMechanicTipsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayInitialMechanicTipsAsync_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayInitialMechanicTipsAsync_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PrepareInitialMechanicTips()
	{
		for (int i = 0; i < Game.Mechanics.Count; i++)
		{
			MechanicTipEvent? mechanicTipEvent = Game.Mechanics[i].CreateMountTip(Game.Round);
			if (mechanicTipEvent.HasValue)
			{
				PendingMechanicTips.Add(mechanicTipEvent.Value);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlaySwapAsync_003Ed__66))]
	public UniTask PlaySwapAsync(GridPosition a, GridPosition b)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySwapAsync_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.a = a;
		obj.b = b;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySwapAsync_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask PlaySwapFailAsync(GridPosition a, GridPosition b)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		MatchThreeGameplayView view = View;
		if (view == null)
		{
			return UniTask.CompletedTask;
		}
		AudioSystem.Instance.PostEvent("play_ui_match3game_game_move_fail");
		return view.PlaySwapFailAsync(a, b);
	}

	public UniTask PlayReshuffleAsync()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		MatchThreeGameplayView view = View;
		if (view == null)
		{
			return UniTask.CompletedTask;
		}
		AudioSystem.Instance.PostEvent("play_ui_match3game_game_refresh");
		return view.PlayReshuffleAsync();
	}

	[AsyncStateMachine(typeof(_003CPlayBoardAsync_003Ed__95))]
	public UniTask PlayBoardAsync(BoardSegment board)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBoardAsync_003Ed__95 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.board = board;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBoardAsync_003Ed__95>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayColumnAsync_003Ed__96))]
	private UniTask PlayColumnAsync(BoardSegment board, int col)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayColumnAsync_003Ed__96 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.col = col;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayColumnAsync_003Ed__96>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static int CellIdx(GridPosition pos)
	{
		return pos.Row * 8 + pos.Col;
	}

	private void BuildCellIndex(BoardSegment board)
	{
		Array.Fill(CellClearIdx, -1);
		Array.Fill(CellFirstHitIdx, -1);
		Array.Fill(CellLastIdx, -1);
		HitNext.Clear();
		for (int i = 0; i < board.Clears.Count; i++)
		{
			CellClearIdx[CellIdx(board.Clears[i].Pos)] = i;
		}
		for (int j = 0; j < board.Hits.Count; j++)
		{
			int num = CellIdx(board.Hits[j].Pos);
			HitNext.Add(-1);
			int num2 = CellLastIdx[num];
			if (num2 < 0)
			{
				CellFirstHitIdx[num] = j;
			}
			else
			{
				HitNext[num2] = j;
			}
			CellLastIdx[num] = j;
		}
	}

	private void BuildColumnGates(IReadOnlyList<PieceClearEvent> clears)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		Array.Clear(ColumnClearPending, 0, ColumnClearPending.Length);
		for (int i = 0; i < clears.Count; i++)
		{
			ColumnClearPending[clears[i].Pos.Col]++;
		}
		for (int j = 0; j < 8; j++)
		{
			UniTaskCompletionSource val = new UniTaskCompletionSource();
			ColumnGates[j] = val;
			if (ColumnClearPending[j] == 0)
			{
				val.TrySetResult();
			}
		}
	}

	private void OnColumnCellVacated(int col)
	{
		if (--ColumnClearPending[col] <= 0)
		{
			UniTaskCompletionSource? obj = ColumnGates[col];
			if (obj != null)
			{
				obj.TrySetResult();
			}
		}
	}

	private void ReportUnlitColumnGates()
	{
		for (int i = 0; i < 8; i++)
		{
			if (ColumnClearPending[i] > 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Col", i);
				buffer[1] = ("未报数", ColumnClearPending[i]);
				instance.Error((ELogModule)349, (ELogAuthor)88, "[PlayBoardAsync] 列任务已收工但该列未报满腾空数，下落将卡死（已强行放行）", (ReadOnlySpan<(string, object)>)buffer);
				ColumnClearPending[i] = 0;
				UniTaskCompletionSource? obj = ColumnGates[i];
				if (obj != null)
				{
					obj.TrySetResult();
				}
			}
		}
	}

	private void BuildMoveTrips(List<PieceMoveEvent> moves)
	{
		MoveTrips.Clear();
		int num = 0;
		for (int i = 1; i <= moves.Count; i++)
		{
			if (i >= moves.Count || moves[i].Piece != moves[num].Piece)
			{
				MoveTrips.Add((num, i - num));
				num = i;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTripAsync_003Ed__103))]
	private UniTask PlayTripAsync(MatchThreeGameplayView view, List<PieceMoveEvent> moves, int start, int count, MatchThreePieceView? piece)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTripAsync_003Ed__103 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj.moves = moves;
		obj.start = start;
		obj.count = count;
		obj.piece = piece;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTripAsync_003Ed__103>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayTileAddAudio()
	{
		if (!TileAddAudioPlayed)
		{
			TileAddAudioPlayed = true;
			AudioSystem.Instance.PostEvent("play_ui_match3game_game_tile_add");
		}
	}

	private void BuildStrikeGates(IReadOnlyList<PieceClearEvent> clears, IReadOnlyList<PieceHitEvent> hits)
	{
		ClearStrikeGates.Clear();
		HitStrikeGates.Clear();
		Array.Fill(CellFirstStrikeIdx, -1);
		Array.Fill(CellLastIdx, -1);
		StrikeNext.Clear();
		StrikeTargets.Clear();
		for (int i = 0; i < clears.Count; i++)
		{
			GridPosition? trailFrom = clears[i].TrailFrom;
			if (!trailFrom.HasValue)
			{
				ClearStrikeGates.Add(null);
				continue;
			}
			UniTaskCompletionSource<int> item = CreateStrikeGate(clears, hits, trailFrom.Value);
			ClearStrikeGates.Add(item);
			AddStrikeTarget(trailFrom.Value, new DirectedStrikeTarget(isHit: false, i));
		}
		for (int j = 0; j < hits.Count; j++)
		{
			GridPosition? trailFrom2 = hits[j].TrailFrom;
			if (!trailFrom2.HasValue)
			{
				HitStrikeGates.Add(null);
				continue;
			}
			UniTaskCompletionSource<int> item2 = CreateStrikeGate(clears, hits, trailFrom2.Value);
			HitStrikeGates.Add(item2);
			AddStrikeTarget(trailFrom2.Value, new DirectedStrikeTarget(isHit: true, j));
		}
	}

	private UniTaskCompletionSource<int> CreateStrikeGate(IReadOnlyList<PieceClearEvent> clears, IReadOnlyList<PieceHitEvent> hits, GridPosition origin)
	{
		UniTaskCompletionSource<int> val = new UniTaskCompletionSource<int>();
		if (!HasSourceEventAt(clears, hits, origin))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Origin", $"({origin.Row},{origin.Col})");
			buffer[1] = ("ClearCount", clears.Count);
			buffer[2] = ("HitCount", hits.Count);
			instance.Error((ELogModule)349, (ELogAuthor)118, "[CreateStrikeGate] 拖尾源格本段无可放行事件，立即放行目标表现", (ReadOnlySpan<(string, object)>)buffer);
			val.TrySetResult(0);
		}
		return val;
	}

	private bool HasSourceEventAt(IReadOnlyList<PieceClearEvent> clears, IReadOnlyList<PieceHitEvent> hits, GridPosition pos)
	{
		int num = CellIdx(pos);
		int num2 = CellClearIdx[num];
		if (num2 >= 0 && num2 < clears.Count)
		{
			PieceClearEvent pieceClearEvent = clears[num2];
			if (!pieceClearEvent.TrailFrom.HasValue || pieceClearEvent.OpensDirectedTrails)
			{
				return true;
			}
		}
		int num3 = CellFirstHitIdx[num];
		while (num3 >= 0 && num3 < hits.Count)
		{
			if (hits[num3].OpensDirectedTrails)
			{
				return true;
			}
			num3 = HitNext[num3];
		}
		return false;
	}

	private void AddStrikeTarget(GridPosition origin, DirectedStrikeTarget target)
	{
		int count = StrikeTargets.Count;
		StrikeTargets.Add(target);
		StrikeNext.Add(-1);
		int num = CellIdx(origin);
		int num2 = CellLastIdx[num];
		if (num2 < 0)
		{
			CellFirstStrikeIdx[num] = count;
		}
		else
		{
			StrikeNext[num2] = count;
		}
		CellLastIdx[num] = count;
	}

	private void BuildLandGates(IReadOnlyList<PieceClearEvent> clears, IReadOnlyList<PieceHitEvent> hits)
	{
		Array.Clear(LandGates, 0, LandGates.Length);
		for (int i = 0; i < clears.Count; i++)
		{
			EnsureLandGate(clears, hits, clears[i].WaitLandAt);
		}
		for (int j = 0; j < hits.Count; j++)
		{
			EnsureLandGate(clears, hits, hits[j].WaitLandAt);
		}
	}

	private void EnsureLandGate(IReadOnlyList<PieceClearEvent> clears, IReadOnlyList<PieceHitEvent> hits, GridPosition? anchor)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		if (!anchor.HasValue)
		{
			return;
		}
		int num = CellIdx(anchor.Value);
		if (LandGates[num] == null)
		{
			int num2 = CellClearIdx[num];
			bool num3 = num2 >= 0 && clears[num2].TrailFrom.HasValue;
			bool flag = HasHitTrailAt(hits, anchor.Value);
			if (!num3 && !flag)
			{
				Log instance = Log.Instance;
				(string, object) reference = ("Anchor", $"({anchor.Value.Row},{anchor.Value.Col})");
				instance.Error((ELogModule)349, (ELogAuthor)88, "[BuildLandGates] 落地锚点本段无带拖尾的消除，等灯格将立刻起播", new ReadOnlySpan<(string, object)>(in reference));
			}
			else
			{
				LandGates[num] = new UniTaskCompletionSource();
			}
		}
	}

	private bool HasHitTrailAt(IReadOnlyList<PieceHitEvent> hits, GridPosition pos)
	{
		for (int i = 0; i < hits.Count; i++)
		{
			if (hits[i].Pos.Row == pos.Row && hits[i].Pos.Col == pos.Col && hits[i].TrailFrom.HasValue)
			{
				return true;
			}
		}
		return false;
	}

	private UniTask WaitLandAsync(GridPosition? anchor)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!anchor.HasValue)
		{
			return UniTask.CompletedTask;
		}
		UniTaskCompletionSource? obj = LandGates[CellIdx(anchor.Value)];
		if (obj == null)
		{
			return UniTask.CompletedTask;
		}
		return obj.Task;
	}

	private void OpenLandGate(GridPosition pos)
	{
		UniTaskCompletionSource? obj = LandGates[CellIdx(pos)];
		if (obj != null)
		{
			obj.TrySetResult();
		}
	}

	private void BuildDetonationGates(IReadOnlyList<PieceClearEvent> clears, IReadOnlyList<PieceHitEvent> hits)
	{
		Array.Clear(DetonationGates, 0, DetonationGates.Length);
		for (int i = 0; i < clears.Count; i++)
		{
			EnsureDetonationGate(clears, hits, clears[i].WaitDetonationAt);
		}
		for (int j = 0; j < hits.Count; j++)
		{
			EnsureDetonationGate(clears, hits, hits[j].WaitDetonationAt);
		}
	}

	private void EnsureDetonationGate(IReadOnlyList<PieceClearEvent> clears, IReadOnlyList<PieceHitEvent> hits, GridPosition? source)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		if (!source.HasValue)
		{
			return;
		}
		int num = CellIdx(source.Value);
		if (DetonationGates[num] == null)
		{
			if (!HasDetonationSourceAt(clears, hits, source.Value))
			{
				Log instance = Log.Instance;
				(string, object) reference = ("Source", $"({source.Value.Row},{source.Value.Col})");
				instance.Error((ELogModule)349, (ELogAuthor)118, "[BuildDetonationGates] 引爆源本段无消除或受击事件，波及格将立刻起播", new ReadOnlySpan<(string, object)>(in reference));
			}
			else
			{
				DetonationGates[num] = new UniTaskCompletionSource();
			}
		}
	}

	private bool HasDetonationSourceAt(IReadOnlyList<PieceClearEvent> clears, IReadOnlyList<PieceHitEvent> hits, GridPosition source)
	{
		int num = CellClearIdx[CellIdx(source)];
		if (num >= 0 && clears[num].OpensDetonation)
		{
			return true;
		}
		for (int num2 = CellFirstHitIdx[CellIdx(source)]; num2 >= 0; num2 = HitNext[num2])
		{
			if (hits[num2].OpensDetonation)
			{
				return true;
			}
		}
		return false;
	}

	private UniTask WaitDetonationAsync(GridPosition? source)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!source.HasValue)
		{
			return UniTask.CompletedTask;
		}
		UniTaskCompletionSource? obj = DetonationGates[CellIdx(source.Value)];
		if (obj == null)
		{
			return UniTask.CompletedTask;
		}
		return obj.Task;
	}

	private void OpenDetonationGate(GridPosition source)
	{
		UniTaskCompletionSource? obj = DetonationGates[CellIdx(source)];
		if (obj != null)
		{
			obj.TrySetResult();
		}
	}

	private void BuildUltimateFullUpGate(IReadOnlyList<PieceClearEvent> clears)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		UltimateFullUpGate = null;
		for (int i = 0; i < clears.Count; i++)
		{
			if (clears[i].Reason == EPieceClearReason.UltimateAllManual)
			{
				UltimateFullUpGate = new UniTaskCompletionSource();
				break;
			}
		}
	}

	private UniTask WaitUltimateFullUpAsync(PieceClearEvent ev)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (UltimateFullUpGate == null || ev.Reason == EPieceClearReason.UltimateAllManual || ev.Reason == EPieceClearReason.UltimateAllPassive)
		{
			return UniTask.CompletedTask;
		}
		return WaitUltimateFullUpAsync();
	}

	private UniTask WaitUltimateFullUpAsync()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource? ultimateFullUpGate = UltimateFullUpGate;
		if (ultimateFullUpGate == null)
		{
			return UniTask.CompletedTask;
		}
		return ultimateFullUpGate.Task;
	}

	private void OpenUltimateFullUpGate()
	{
		UniTaskCompletionSource? ultimateFullUpGate = UltimateFullUpGate;
		if (ultimateFullUpGate != null)
		{
			ultimateFullUpGate.TrySetResult();
		}
	}

	[AsyncStateMachine(typeof(_003CPlayCellAsync_003Ed__123))]
	private UniTask PlayCellAsync(MatchThreeGameplayView view, BoardSegment board, int clearIdx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCellAsync_003Ed__123 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj.board = board;
		obj.clearIdx = clearIdx;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCellAsync_003Ed__123>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCellHitsAsync_003Ed__124))]
	private UniTask PlayCellHitsAsync(MatchThreeGameplayView view, List<PieceHitEvent> hits, int firstIdx, bool waitUltimateFullUp)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCellHitsAsync_003Ed__124 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj.hits = hits;
		obj.firstIdx = firstIdx;
		obj.waitUltimateFullUp = waitUltimateFullUp;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCellHitsAsync_003Ed__124>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayClearAndOpenStrikesAsync_003Ed__125))]
	private UniTask PlayClearAndOpenStrikesAsync(MatchThreeGameplayView view, PieceClearEvent ev)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayClearAndOpenStrikesAsync_003Ed__125 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj.ev = ev;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayClearAndOpenStrikesAsync_003Ed__125>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool OpenStrikes(GridPosition origin)
	{
		int num = 0;
		for (int num2 = CellFirstStrikeIdx[CellIdx(origin)]; num2 >= 0; num2 = StrikeNext[num2])
		{
			DirectedStrikeTarget directedStrikeTarget = StrikeTargets[num2];
			if (directedStrikeTarget.IsHit)
			{
				HitStrikeGates[directedStrikeTarget.EventIndex]?.TrySetResult(num);
			}
			else
			{
				ClearStrikeGates[directedStrikeTarget.EventIndex]?.TrySetResult(num);
			}
			num++;
		}
		return num > 0;
	}

	[AsyncStateMachine(typeof(_003CPlayStrikeClearAsync_003Ed__127))]
	private UniTask PlayStrikeClearAsync(MatchThreeGameplayView view, PieceClearEvent ev, UniTaskCompletionSource<int> gate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStrikeClearAsync_003Ed__127 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj.ev = ev;
		obj.gate = gate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStrikeClearAsync_003Ed__127>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask PlayMechanicTipAsync(IReadOnlyList<MechanicTipEvent> tips)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (View == null)
		{
			return UniTask.CompletedTask;
		}
		for (int i = 0; i < tips.Count; i++)
		{
			PendingMechanicTips.Add(tips[i]);
		}
		return UniTask.CompletedTask;
	}

	[AsyncStateMachine(typeof(_003CPlayPendingMechanicTipsAsync_003Ed__130))]
	private UniTask PlayPendingMechanicTipsAsync(MatchThreeGameplayView view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPendingMechanicTipsAsync_003Ed__130 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPendingMechanicTipsAsync_003Ed__130>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySkillTipAsync_003Ed__131))]
	public UniTask PlaySkillTipAsync(IReadOnlyList<SkillTipEvent> tips)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySkillTipAsync_003Ed__131 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tips = tips;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySkillTipAsync_003Ed__131>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowThenHideSkillTipAsync_003Ed__132))]
	private UniTask ShowThenHideSkillTipAsync(SkillTipEvent tip)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowThenHideSkillTipAsync_003Ed__132 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tip = tip;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowThenHideSkillTipAsync_003Ed__132>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask PlayScorePopAsync(IReadOnlyList<ScorePopEvent> pops)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (View == null)
		{
			return UniTask.CompletedTask;
		}
		for (int i = 0; i < pops.Count; i++)
		{
			TurnScore += pops[i].SegmentScore;
		}
		return View.ShowScorePopAsync(TurnScore);
	}

	[AsyncStateMachine(typeof(_003CPlayPieceTransformAsync_003Ed__134))]
	public UniTask PlayPieceTransformAsync(IReadOnlyList<PieceTransformEvent> transforms)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPieceTransformAsync_003Ed__134 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.transforms = transforms;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPieceTransformAsync_003Ed__134>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayPieceAttachAsync_003Ed__135))]
	public UniTask PlayPieceAttachAsync(IReadOnlyList<PieceAttachEvent> attaches)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPieceAttachAsync_003Ed__135 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.attaches = attaches;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPieceAttachAsync_003Ed__135>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayPieceRecolorAsync_003Ed__136))]
	public UniTask PlayPieceRecolorAsync(IReadOnlyList<PieceRecolorEvent> recolors)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPieceRecolorAsync_003Ed__136 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.recolors = recolors;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPieceRecolorAsync_003Ed__136>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static int GetPieceRecolorDelayMs(PieceRecolorEvent recolor, int index)
	{
		if (recolor.Presentation == ESkillRecolorPresentation.AllureUltimate)
		{
			return index * 20;
		}
		return index * 40;
	}

	[AsyncStateMachine(typeof(_003CPlaySkillTrailAsync_003Ed__138))]
	public UniTask PlaySkillTrailAsync(IReadOnlyList<SkillTrailEvent> trails)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySkillTrailAsync_003Ed__138 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.trails = trails;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySkillTrailAsync_003Ed__138>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySkillTrailAndAttachAsync_003Ed__139))]
	private UniTask PlaySkillTrailAndAttachAsync(MatchThreeGameplayView view, SkillTrailEvent trail, int arriveDelayMs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySkillTrailAndAttachAsync_003Ed__139 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.view = view;
		obj.trail = trail;
		obj.arriveDelayMs = arriveDelayMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySkillTrailAndAttachAsync_003Ed__139>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayMechanicTrailAsync_003Ed__140))]
	public UniTask PlayMechanicTrailAsync(IReadOnlyList<MechanicTrailEvent> trails)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMechanicTrailAsync_003Ed__140 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.trails = trails;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMechanicTrailAsync_003Ed__140>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayRecycleTrailSettleAsync_003Ed__141))]
	public UniTask PlayRecycleTrailSettleAsync(IReadOnlyList<RecycleTrailSettleEvent> settles)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRecycleTrailSettleAsync_003Ed__141 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.settles = settles;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRecycleTrailSettleAsync_003Ed__141>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnGameWin()
	{
		if (TryBeginSettlement())
		{
			OpenSuccessSettlement(1, 1);
		}
	}

	public void HandleExitConfirmed()
	{
		if (!TryBeginSettlement())
		{
			return;
		}
		if (!IsEndlessLevel())
		{
			ReportSettleLog(0, 2);
			EndGame();
			return;
		}
		Dictionary<EGoalCondType, int> results = PackResults();
		if (Game.Score <= 0)
		{
			ReportSettleLog(0, 2);
			MatchThreeController.Instance.SubmitResult(results);
			EndGame();
		}
		else
		{
			OpenSuccessSettlement(1, 2);
		}
	}

	private bool TryBeginSettlement()
	{
		if (SettlementStarted)
		{
			return false;
		}
		SettlementStarted = true;
		return true;
	}

	private void OpenSuccessSettlement(int result, int reason)
	{
		MatchThreeSuccessPopParams param = PackSuccessParams();
		ReportSettleLog(result, reason);
		MatchThreeController.Instance.SubmitResult(PackResults());
		UiManager.Instance.OpenView(EUiViewName.MatchThreeSuccessPopView, param);
	}

	private void OnGameLose()
	{
		if (TryBeginSettlement())
		{
			ReportSettleLog(0, 1);
		}
		UiManager.Instance.OpenView(EUiViewName.MatchThreeFailPopView, new Action(OnFailPopClosed));
	}

	private void OnFailPopClosed()
	{
		FailsSinceLowerDifficulty++;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MatchThreeRestartConfirm);
		confirmBoxDataNew.FunctionMap[1] = GiveUpAfterLose;
		confirmBoxDataNew.FunctionMap[2] = OnRestartConfirmed;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void GiveUpAfterLose()
	{
		MatchThreeController.Instance.SubmitResult(PackResults());
		EndGame();
	}

	private void OnRestartConfirmed()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (FailsSinceLowerDifficulty < 2 || !Game.CanLowerGoalDifficulty)
		{
			UniTaskExtensions.Forget<bool>(RestartAsync());
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MatchThreeLowerDifficultyConfirm);
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(RestartAsync());
		};
		confirmBoxDataNew.FunctionMap[2] = OnLowerDifficultyConfirmed;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnLowerDifficultyConfirmed()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		FailsSinceLowerDifficulty = 0;
		UniTaskExtensions.Forget<bool>(RestartAsync(lowerDifficulty: true));
	}

	private static void EndGame()
	{
		MatchThreeController.Instance.End();
	}

	private static void EndGameAfterWin()
	{
		if (IsHardLevel(MatchThreeController.Instance.Context?.LevelId ?? 0))
		{
			UiManager.Instance.CloseView(EUiViewName.MatchThreeLevelDetailView);
		}
		MatchThreeController.Instance.End();
	}

	private static bool IsHardLevel(int levelId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (levelId <= 0)
		{
			return false;
		}
		Nullable levelConfig = ActivityMatchThreeConfig.Instance.GetLevelConfig(levelId);
		if (levelConfig.HasValue)
		{
			MatchThreeLevel valueOrDefault = levelConfig.GetValueOrDefault();
			if (valueOrDefault.Difficulty > 0)
			{
				return true;
			}
		}
		foreach (MatchThreeChapterSelectData allLevelSelectDatum in ActivityMatchThreeController.Instance.GetAllLevelSelectData())
		{
			if (allLevelSelectDatum.HardLevelId == levelId)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsEndlessLevel()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		int levelId = MatchThreeController.Instance.Context?.LevelId ?? 0;
		Nullable val = ActivityMatchThreeController.Instance.GetMatchThreeData()?.GetLevelConfig(levelId);
		if (!val.HasValue)
		{
			val = ActivityMatchThreeConfig.Instance.GetLevelConfig(levelId);
		}
		if (val.HasValue)
		{
			MatchThreeLevel value = val.Value;
			return value.EndLess;
		}
		return Goals.Count == 0;
	}

	private MatchThreeSuccessPopParams PackSuccessParams()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		int num = MatchThreeController.Instance.Context?.LevelId ?? 0;
		ActivityMatchThreeData? matchThreeData = ActivityMatchThreeController.Instance.GetMatchThreeData();
		MatchThreeLevelInfo val = matchThreeData?.GetLevelInfo(num);
		Nullable val2 = matchThreeData?.GetLevelConfig(num) ?? ActivityMatchThreeConfig.Instance.GetLevelConfig(num);
		bool flag = IsEndlessLevel();
		bool num2 = val == null || !val.FirstPass;
		int num3 = ((val != null && val.HasScore) ? val.Score : 0);
		List<TItem> list = new List<TItem>();
		if (num2 && val2.HasValue)
		{
			MatchThreeLevel value = val2.Value;
			if (value.RewardDrop > 0 && (!flag || Game.Score > 0))
			{
				RewardConfig instance = RewardConfig.Instance;
				value = val2.Value;
				list.AddRange(instance.GetDropPackagePreviewItemList(value.RewardDrop));
			}
		}
		MatchThreeSuccessPopParams matchThreeSuccessPopParams = new MatchThreeSuccessPopParams
		{
			IsEndless = flag,
			Score = Game.Score,
			IsNewRecord = (flag && Game.Score > num3),
			Rewards = list,
			OnExit = EndGameAfterWin
		};
		if (flag)
		{
			matchThreeSuccessPopParams.OnPrepareRetry = MatchThreeController.Instance.PrepareRetryAfterWinAsync;
			matchThreeSuccessPopParams.OnRetryAfterClose = MatchThreeController.Instance.RetryAfterWinAfterClose;
		}
		return matchThreeSuccessPopParams;
	}

	private Dictionary<EGoalCondType, int> PackResults()
	{
		Dictionary<EGoalCondType, int> dictionary = new Dictionary<EGoalCondType, int> { [EGoalCondType.Score] = Game.Score };
		foreach (LevelGoal goal in Goals)
		{
			if (goal is ClearTypeCountGoal clearTypeCountGoal)
			{
				dictionary[clearTypeCountGoal.CondType] = Game.ClearedCountOf(clearTypeCountGoal.TargetType);
			}
		}
		return dictionary;
	}

	private void ReportSettleLog(int result, int reason)
	{
		MatchThreeGameplayContext context = MatchThreeController.Instance.Context;
		if (context != null)
		{
			bool flag = ActivityMatchThreeController.Instance.GetMatchThreeData()?.CheckChallengeComplete(context.LevelId) ?? false;
			MatchThreeLevelSettleLogData matchThreeLevelSettleLogData = new MatchThreeLevelSettleLogData
			{
				i_activity_id = ActivityMatchThreeController.Instance.ActivityId,
				i_activity_type = 116,
				i_level_id = context.LevelId,
				i_inst_diff = ActivityMatchThreeConfig.Instance.GetReportDifficulty(context.LevelId),
				s_trace_id = context.TraceId,
				i_role_id = context.RoleId,
				i_result = result,
				i_reason = reason,
				i_score = Game.Score,
				i_score_limit = ResolveScoreLimit(),
				i_round = Game.RemainingTurns,
				i_count = Game.Round,
				i_first_pass = ((result == 1 && !flag) ? 1 : 0),
				i_cost_time = ResolveCostTimeSeconds(),
				s_tag = PackAchievedGoalTag()
			};
			matchThreeLevelSettleLogData.o_target_detail.Add(PackTargetDetail());
			LogReportController.Instance.LogReport(matchThreeLevelSettleLogData);
		}
	}

	private int ResolveScoreLimit()
	{
		int num = 0;
		foreach (LevelGoal goal in Goals)
		{
			if (goal.CondType == EGoalCondType.Score)
			{
				return goal.Target;
			}
			if (num == 0 && goal is ClearTypeCountGoal)
			{
				num = goal.Target;
			}
		}
		return num;
	}

	private int ResolveCostTimeSeconds()
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - LevelStartTime;
		if (num > 0)
		{
			return (int)Math.Round((double)num / 1000.0);
		}
		return 0;
	}

	private string PackAchievedGoalTag()
	{
		List<string> list = new List<string>();
		foreach (LevelGoal goal in Goals)
		{
			if (goal.IsAchieved)
			{
				list.Add(((int)goal.CondType).ToString());
			}
		}
		return string.Join(",", list);
	}

	private MatchThreeTargetDetailData PackTargetDetail()
	{
		MatchThreeStatsKeeper stats = Game.Stats;
		MatchThreeTargetDetailData matchThreeTargetDetailData = new MatchThreeTargetDetailData();
		matchThreeTargetDetailData.i_big_skill = stats.BigSkillCount;
		matchThreeTargetDetailData.i_small_skill = stats.SmallSkillCount;
		matchThreeTargetDetailData.i_gen_bomb = stats.GeneratedBombCount;
		matchThreeTargetDetailData.i_gen_cross = stats.GeneratedCrossCount;
		matchThreeTargetDetailData.i_gen_ulti = stats.GeneratedUltimateCount;
		matchThreeTargetDetailData.i_del_bomb = stats.ClearedBombCount;
		matchThreeTargetDetailData.i_del_cross = stats.ClearedCrossCount;
		matchThreeTargetDetailData.i_del_ulti = stats.ClearedUltimateCount;
		matchThreeTargetDetailData.i_max_score = stats.MaxSegmentScore;
		matchThreeTargetDetailData.i_gen_round = stats.HourglassTurnGain;
		matchThreeTargetDetailData.i_del_glass = Game.ClearedCountOf(EPieceType.Hourglass);
		matchThreeTargetDetailData.i_del_bott = Game.ClearedCountOf(EPieceType.Charger);
		matchThreeTargetDetailData.o_round_count.AddRange(stats.RoundCountByGrade);
		return matchThreeTargetDetailData;
	}

	public void Dispose()
	{
		AbortInitialPresentationFlow();
		Game.AbortResolve();
		PendingMechanicTips.Clear();
		Game.OnWin = null;
		Game.OnLose = null;
		Game.OnSegmentPlay = null;
		Game.Dispose();
		View = null;
	}
}
