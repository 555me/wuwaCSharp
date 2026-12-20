using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Goals;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreeGameplayView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		CaptionItem,
		PnlTile,
		PnlEffect,
		TileItem,
		MechanicsLayout,
		MechanicsLayoutItem,
		TextRemainTurn,
		PnlPopupTurn,
		TextPopupTurn,
		SprProgressFill,
		TextProgress,
		SprTargetIcon,
		SpineRole,
		TextRoleName,
		BtnRoleInfo,
		SprSkillBarFill,
		PnlHor,
		SmallSkillPoint,
		BigSkillPoint,
		PnlPop,
		SprProgressBg,
		PnlSkillChain,
		PnlRayMask,
		SpineRoleBack,
		BtnEnvInfo,
		NiaEnergy,
		PnlSkillXin,
		PnlBgNor,
		PnlBgEndless,
		TxtSkillEnergyNum,
		PnlRolePivotWaist,
		PnlRolePivotSuoming,
		TxtRecord,
		PnlRolePivotXin
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAcquirePieceAsync_003Ed__192 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MatchThreePieceView> _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public GridPosition pos;

		public EPieceType type;

		public bool boardRefresh;

		private MatchThreePieceView _003Cview_003E5__2;

		private Awaiter<MatchThreePieceView> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			MatchThreePieceView result2;
			try
			{
				Awaiter val;
				Awaiter<MatchThreePieceView> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_024d;
					}
					MatchThreePieceView piece = matchThreeGameplayView.GetPiece(pos);
					if (piece != null)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("Pos", $"({pos.Row},{pos.Col})");
						buffer[1] = ("旧Type", piece.Type);
						buffer[2] = ("新Type", type);
						instance.Error((ELogModule)349, (ELogAuthor)88, "[View.AcquirePieceAsync] 目标格已有单元，先回收再取新", (ReadOnlySpan<(string, object)>)buffer);
						matchThreeGameplayView.SetPiece(pos, null);
						matchThreeGameplayView.RecyclePiece(piece);
					}
					Stack<MatchThreePieceView> stack = matchThreeGameplayView.PoolOf(MatchThreeGameplayDefine.GetPieceRes(type).PrefabId);
					if (stack.Count > 0)
					{
						_003Cview_003E5__2 = stack.Pop();
						goto IL_01ca;
					}
					val2 = matchThreeGameplayView.BuildViewAsync(pos, type, boardRefresh).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreePieceView>, _003CAcquirePieceAsync_003Ed__192>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MatchThreePieceView result = val2.GetResult();
				_003Cview_003E5__2 = result;
				goto IL_01ca;
				IL_026d:
				matchThreeGameplayView.SetPiece(pos, _003Cview_003E5__2);
				result2 = _003Cview_003E5__2;
				goto end_IL_000e;
				IL_01ca:
				if (_003Cview_003E5__2 != null)
				{
					if (boardRefresh)
					{
						UniTask val3 = _003Cview_003E5__2.ResetForBoardRefreshAsync(pos, type);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAcquirePieceAsync_003Ed__192>(ref val, ref this);
							return;
						}
						goto IL_024d;
					}
					_003Cview_003E5__2.ResetForReuse(pos, type);
					goto IL_026d;
				}
				result2 = null;
				goto end_IL_000e;
				IL_024d:
				val.GetResult();
				goto IL_026d;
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
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CAcquireTrailAsync_003Ed__176 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MatchThreeTrailEffectView> _003C_003Et__builder;

		public Stack<MatchThreeTrailEffectView> pool;

		public MatchThreeGameplayView _003C_003E4__this;

		public string resourceId;

		public UCurveFloat curveX;

		public UCurveFloat curveY;

		private MatchThreeTrailEffectView _003Ctrail_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			MatchThreeTrailEffectView result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (pool.Count > 0)
					{
						_003Ctrail_003E5__2 = pool.Pop();
						goto IL_00ba;
					}
					UUIItem item = matchThreeGameplayView.GetItem(2);
					_003Ctrail_003E5__2 = new MatchThreeTrailEffectView();
					UniTask val = _003Ctrail_003E5__2.CreateThenShowByResourceIdAsync(resourceId, item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAcquireTrailAsync_003Ed__176>(ref val2, ref this);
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
				goto IL_00ba;
				IL_00ba:
				matchThreeGameplayView.BindTrailBoard(_003Ctrail_003E5__2);
				_003Ctrail_003E5__2.SetCurves(curveX, curveY);
				result = _003Ctrail_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctrail_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctrail_003E5__2 = null;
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
	private struct _003CBuildViewAsync_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MatchThreePieceView> _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public GridPosition pos;

		public EPieceType type;

		public bool skipInitialVisualReset;

		private MatchThreePieceView _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			MatchThreePieceView result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = matchThreeGameplayView.GetItem(1);
					UUIItem item2 = matchThreeGameplayView.GetItem(3);
					_003Cview_003E5__2 = new MatchThreePieceView();
					_003Cview_003E5__2.BindData(pos, type, skipInitialVisualReset);
					_003Cview_003E5__2.BindCellStep(matchThreeGameplayView.CellStepX, matchThreeGameplayView.CellStepY);
					_003Cview_003E5__2.SetFallCurve(matchThreeGameplayView.FallCurve, matchThreeGameplayView.FallCurveStart, matchThreeGameplayView.FallCurveLand, matchThreeGameplayView.FallCurveEnd);
					_003Cview_003E5__2.BindInput(matchThreeGameplayView.OnPiecePressed, matchThreeGameplayView.OnPieceEntered, matchThreeGameplayView.OnPieceReleased);
					AActor owner = ((UActorComponent)LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)item)).GetOwner();
					UniTask val = _003Cview_003E5__2.CreateThenShowByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBuildViewAsync_003Ed__73>(ref val2, ref this);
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
				result = _003Cview_003E5__2;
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
	private struct _003CClearPieceAsync_003Ed__117 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PieceClearEvent ev;

		public MatchThreeGameplayView _003C_003E4__this;

		public int delayMs;

		public Action onTrailLanded;

		public Action onVacated;

		public Action onUltimateFullUp;

		private MatchThreePieceView _003Cpiece_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				MatchThreePieceView matchThreePieceView;
				switch (num)
				{
				default:
					if (ev.TrailFrom.HasValue)
					{
						val2 = matchThreeGameplayView.PlayDirectedTrailAsync(ev.TrailFrom.Value, ev.Pos, ev.DirectedTrail, delayMs);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearPieceAsync_003Ed__117>(ref val, ref this);
							return;
						}
						goto IL_00b9;
					}
					val2 = DelayAsync(delayMs);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearPieceAsync_003Ed__117>(ref val, ref this);
						return;
					}
					goto IL_011f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b9;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011f;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0126:
					onTrailLanded?.Invoke();
					matchThreePieceView = matchThreeGameplayView.FindSpawn(ev.Pos);
					if (matchThreePieceView != null)
					{
						matchThreePieceView.SetVisible(visible: true);
						matchThreeGameplayView.PendingSpawns.Add(matchThreePieceView.PlaySpawnAsync());
					}
					onVacated?.Invoke();
					if (ev.EnergyTrail > 0)
					{
						matchThreeGameplayView.PendingEnergyTrails.Add(matchThreeGameplayView.PlayEnergyTrailAsync(ev.Pos, ev.EnergyTrail));
					}
					if (ev.RecycleTrail != ERecycleTrailType.None)
					{
						matchThreeGameplayView.PendingRecycleTrails.Add(matchThreeGameplayView.PlayRecycleTrailAsync(ev.Pos, ev.RecycleTrail));
					}
					_003Cpiece_003E5__2 = matchThreeGameplayView.ClearTargets[CellIdx(ev.Pos)];
					if (_003Cpiece_003E5__2 != null)
					{
						if (ev.PlayCrossClearAudio)
						{
							AudioSystem.Instance.PostEvent("play_ui_match3game_game_boom_cross");
						}
						val2 = _003Cpiece_003E5__2.PlayClearAsync(ev.Reason, onUltimateFullUp);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearPieceAsync_003Ed__117>(ref val, ref this);
							return;
						}
						break;
					}
					onUltimateFullUp?.Invoke();
					goto end_IL_000e;
					IL_011f:
					val.GetResult();
					goto IL_0126;
					IL_00b9:
					val.GetResult();
					goto IL_0126;
				}
				val.GetResult();
				matchThreeGameplayView.RecyclePiece(_003Cpiece_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpiece_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpiece_003E5__2 = null;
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
	private struct _003CCreatePieceAsync_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public GridPosition pos;

		public Piece piece;

		private Awaiter<MatchThreePieceView> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<MatchThreePieceView> val;
				if (num != 0)
				{
					val = matchThreeGameplayView.BuildViewAsync(pos, piece.Type).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreePieceView>, _003CCreatePieceAsync_003Ed__72>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MatchThreePieceView result = val.GetResult();
				if (result != null)
				{
					result.RefreshPieceState(piece);
					matchThreeGameplayView.Pieces[CellIdx(pos)] = result;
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
	private struct _003CDelayCoreAsync_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int ms;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Expected Obj, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						promise.TrySetResult();
					}), (float)ms, (Stat)null, (string)null, true, 1f);
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDelayCoreAsync_003Ed__121>(ref val, ref this);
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
	private struct _003CFlushEnergyTrailsAsync_003Ed__144 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private List<UniTask>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003C_003E7__wrap1 = matchThreeGameplayView.PendingEnergyTrails.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_008b;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
					IL_0084:
					val.GetResult();
					goto IL_008b;
					IL_008b:
					if (_003C_003E7__wrap1.MoveNext())
					{
						UniTask current = _003C_003E7__wrap1.Current;
						val = current.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFlushEnergyTrailsAsync_003Ed__144>(ref val, ref this);
							return;
						}
						goto IL_0084;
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
				matchThreeGameplayView.PendingEnergyTrails.Clear();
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
	private struct _003CFlushRecycleTrailsAsync_003Ed__145 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private int _003Ci_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Ci_003E5__2 = 0;
					goto IL_0095;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_007c;
				IL_007c:
				val.GetResult();
				_003Ci_003E5__2++;
				goto IL_0095;
				IL_0095:
				if (_003Ci_003E5__2 < matchThreeGameplayView.PendingRecycleTrails.Count)
				{
					UniTask val2 = matchThreeGameplayView.PendingRecycleTrails[_003Ci_003E5__2];
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFlushRecycleTrailsAsync_003Ed__145>(ref val, ref this);
						return;
					}
					goto IL_007c;
				}
				matchThreeGameplayView.PendingRecycleTrails.Clear();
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
	private struct _003CFlushSpawnsAsync_003Ed__123 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private List<UniTask>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003C_003E7__wrap1 = matchThreeGameplayView.PendingSpawns.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_008b;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
					IL_0084:
					val.GetResult();
					goto IL_008b;
					IL_008b:
					if (_003C_003E7__wrap1.MoveNext())
					{
						UniTask current = _003C_003E7__wrap1.Current;
						val = current.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFlushSpawnsAsync_003Ed__123>(ref val, ref this);
							return;
						}
						goto IL_0084;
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
				matchThreeGameplayView.PendingSpawns.Clear();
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
	private struct _003CHideEnvTipsAsync_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0072;
				}
				if (matchThreeGameplayView.EnvTipsView != null)
				{
					val = matchThreeGameplayView.EnvTipsView.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHideEnvTipsAsync_003Ed__87>(ref val, ref this);
						return;
					}
					goto IL_0072;
				}
				goto end_IL_000e;
				IL_0072:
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
	private struct _003CHideScoreAndGradeAsync_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private Nullable _003CgradeHideTask_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask value;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_018d;
					}
					matchThreeGameplayView.ScorePopShown = false;
					Nullable val2 = matchThreeGameplayView.ScorePopView?.HideAsync();
					Nullable val3 = (val2.HasValue ? new Nullable(UniTask<bool>.op_Implicit(val2.GetValueOrDefault())) : ((Nullable)null));
					val2 = matchThreeGameplayView.GradePopView?.HideAsync();
					_003CgradeHideTask_003E5__2 = (val2.HasValue ? new Nullable(UniTask<bool>.op_Implicit(val2.GetValueOrDefault())) : ((Nullable)null));
					if (!val3.HasValue)
					{
						goto IL_0123;
					}
					value = val3.Value;
					val = value.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideScoreAndGradeAsync_003Ed__96>(ref val, ref this);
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
				goto IL_0123;
				IL_018d:
				val.GetResult();
				goto end_IL_000e;
				IL_0123:
				if (_003CgradeHideTask_003E5__2.HasValue)
				{
					value = _003CgradeHideTask_003E5__2.Value;
					val = value.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideScoreAndGradeAsync_003Ed__96>(ref val, ref this);
						return;
					}
					goto IL_018d;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgradeHideTask_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgradeHideTask_003E5__2 = null;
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
	private struct _003CHideSkillTipsAsync_003Ed__90 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0072;
				}
				if (matchThreeGameplayView.SkillTipsView != null)
				{
					val = matchThreeGameplayView.SkillTipsView.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHideSkillTipsAsync_003Ed__90>(ref val, ref this);
						return;
					}
					goto IL_0072;
				}
				goto end_IL_000e;
				IL_0072:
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
	private struct _003CLoadCurveAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat> _003C_003Et__builder;

		public EMatchThreeResourceId resourceId;

		private Awaiter<UCurveFloat?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UCurveFloat result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				}
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId.ToEnumString());
				if (!string.IsNullOrEmpty(resourcePath))
				{
					CustomPromise<UCurveFloat?> promise = new CustomPromise<UCurveFloat>();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(resourcePath, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
					{
						promise.SetResult(curve);
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurveAsync_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_00bf;
				}
				result = null;
				goto end_IL_0007;
				IL_00bf:
				result = val.GetResult();
				end_IL_0007:;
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
	private struct _003CLoadTrailCurvesAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private Awaiter<(UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat)> _003C_003Eu__1;

		private Awaiter<UCurveFloat?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				Awaiter<(UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat)> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0190;
					}
					val2 = UniTask.WhenAll<UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat>(LoadCurveAsync(EMatchThreeResourceId.SkillTrailCurveX), LoadCurveAsync(EMatchThreeResourceId.SkillTrailCurveY), LoadCurveAsync(EMatchThreeResourceId.SkillTrailCurveX2), LoadCurveAsync(EMatchThreeResourceId.SkillTrailCurveY2), LoadCurveAsync(EMatchThreeResourceId.EnergyTrailCurveX), LoadCurveAsync(EMatchThreeResourceId.EnergyTrailCurveY), LoadCurveAsync(EMatchThreeResourceId.MechanicTrailCurveX), LoadCurveAsync(EMatchThreeResourceId.MechanicTrailCurveY), LoadCurveAsync(EMatchThreeResourceId.ChainSkillTrailCurve)).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat)>, _003CLoadTrailCurvesAsync_003Ed__30>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat, UCurveFloat) result = val2.GetResult();
				matchThreeGameplayView.SkillTrailCurveX[0] = result.Item1;
				matchThreeGameplayView.SkillTrailCurveY[0] = result.Item2;
				matchThreeGameplayView.SkillTrailCurveX[1] = result.Item3;
				matchThreeGameplayView.SkillTrailCurveY[1] = result.Item4;
				matchThreeGameplayView.EnergyTrailCurveX = result.Item5;
				matchThreeGameplayView.EnergyTrailCurveY = result.Item6;
				matchThreeGameplayView.MechanicTrailCurveX = result.Item7;
				matchThreeGameplayView.MechanicTrailCurveY = result.Item8;
				matchThreeGameplayView.ChainSkillTrailCurve = result.Item9;
				val = LoadCurveAsync(EMatchThreeResourceId.FallCurve).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadTrailCurvesAsync_003Ed__30>(ref val, ref this);
					return;
				}
				goto IL_0190;
				IL_0190:
				UCurveFloat result2 = val.GetResult();
				matchThreeGameplayView.FallCurve = result2;
				matchThreeGameplayView.ReadFallCurveRange();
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
	private struct _003CObserveSmallSkillSequenceCompletionAsync_003Ed__166 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UniTask sequenceTask;

		public int version;

		public MatchThreeGameplayView _003C_003E4__this;

		public UUIItem panel;

		public ESkillCastEffect effect;

		public string sequenceName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val;
					if (num != 0)
					{
						val = sequenceTask.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CObserveSmallSkillSequenceCompletionAsync_003Ed__166>(ref val, ref this);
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
				}
				finally
				{
					if (num < 0 && version == matchThreeGameplayView.RoleSkillSequenceVersion)
					{
						panel.SetUIActive(false);
						if (!matchThreeGameplayView.SmallSkillUpReceived)
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("Effect", effect);
							buffer[1] = ("Sequence", sequenceName);
							instance.Error((ELogModule)349, (ELogAuthor)118, "[ObserveSmallSkillSequenceCompletionAsync] Get2 动画未收到 Up 事件，兜底放行技能拖尾", (ReadOnlySpan<(string, object)>)buffer);
						}
						matchThreeGameplayView.ReleaseSmallSkillSequenceGate();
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
	private struct _003COnBeforeStartAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private UniTask _003CroleTask_003E5__2;

		private Board _003Cboard_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_041c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03da: Unknown result type (might be due to invalid IL or missing references)
			//IL_03df: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_0446: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				List<UniTask> list;
				switch (num)
				{
				default:
				{
					UUINiagara? uiNiagara = matchThreeGameplayView.GetUiNiagara(25);
					if (uiNiagara != null)
					{
						((UUIItem)uiNiagara).SetUIActive(false);
					}
					if (uiNiagara != null)
					{
						uiNiagara.DeactivateSystem();
					}
					matchThreeGameplayView.Caption = new PopupCaptionItem(matchThreeGameplayView.GetItem(0));
					matchThreeGameplayView.Caption.SetCloseCallBack(matchThreeGameplayView.OnClickClose);
					matchThreeGameplayView.Caption.SetHelpBtnActive(state: true);
					matchThreeGameplayView.Caption.SetHelpCallBack(matchThreeGameplayView.OnClickHelp);
					matchThreeGameplayView.InitializeRoleSkillPresentation();
					matchThreeGameplayView.SetRayMaskActive(active: false);
					UUIItem? item = matchThreeGameplayView.GetItem(21);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem? item2 = matchThreeGameplayView.GetItem(26);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
					_003CroleTask_003E5__2 = matchThreeGameplayView.RefreshRoleAsync();
					UniTask val2 = matchThreeGameplayView.LoadTrailCurvesAsync();
					matchThreeGameplayView.RefreshLevelStyle();
					matchThreeGameplayView.RefreshGoalProgress();
					matchThreeGameplayView.RefreshTurn();
					matchThreeGameplayView.SmallSkillPoint = new MatchThreeSkillPointView(matchThreeGameplayView.GetItem(17));
					matchThreeGameplayView.BigSkillPoint = new MatchThreeSkillPointView(matchThreeGameplayView.GetItem(18));
					matchThreeGameplayView.RefreshSkillEnergy();
					_003Cboard_003E5__3 = matchThreeGameplayView.Presenter?.Board;
					if (_003Cboard_003E5__3 == null)
					{
						val3 = UniTask.WhenAll(new UniTask[2] { _003CroleTask_003E5__2, val2 });
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__37>(ref val, ref this);
							return;
						}
						goto IL_01aa;
					}
					UUIItem item3 = matchThreeGameplayView.GetItem(3);
					if (item3 != null)
					{
						item3.SetUIActive(false);
						matchThreeGameplayView.CellStepX = item3.GetWidth() + 5f;
						matchThreeGameplayView.CellStepY = item3.GetHeight() + 3f;
					}
					int id = MatchThreeController.Instance.Context?.LevelId ?? 0;
					Nullable gameplayConfig = MatchThreeConfig.Instance.GetGameplayConfig(id);
					int pointerDownThresholdMs;
					MatchThreeGameplay valueOrDefault;
					if (!gameplayConfig.HasValue)
					{
						pointerDownThresholdMs = 500;
					}
					else
					{
						valueOrDefault = gameplayConfig.GetValueOrDefault();
						pointerDownThresholdMs = valueOrDefault.PointerDownTimeThreshold;
					}
					matchThreeGameplayView.PointerDownThresholdMs = pointerDownThresholdMs;
					gameplayConfig = MatchThreeConfig.Instance.GetGameplayConfig(id);
					int hintThresholdMs;
					if (!gameplayConfig.HasValue)
					{
						hintThresholdMs = 7000;
					}
					else
					{
						valueOrDefault = gameplayConfig.GetValueOrDefault();
						hintThresholdMs = valueOrDefault.ValidMoveTimeThreshold;
					}
					matchThreeGameplayView.HintThresholdMs = hintThresholdMs;
					matchThreeGameplayView.ResetHintCountdown();
					UUILayoutBase layoutBase = matchThreeGameplayView.GetLayoutBase(4);
					if (layoutBase != null)
					{
						Func<MatchThreeMechanicItemView> gridProxyCreateFunction = () => new MatchThreeMechanicItemView();
						UUIItem? item4 = matchThreeGameplayView.GetItem(5);
						AActor obj = ((item4 != null) ? ((UActorComponent)item4).GetOwner() : null);
						matchThreeGameplayView.MechanicsLayout = new GenericLayout<MatchThreeMechanicItemView, MechanicDisplayData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
						matchThreeGameplayView.RefreshMechanics();
					}
					matchThreeGameplayView.Pieces = new MatchThreePieceView[56];
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_032b;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01aa;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_032b;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01aa:
					val.GetResult();
					goto end_IL_000e;
					IL_032b:
					val.GetResult();
					list = new List<UniTask> { _003CroleTask_003E5__2 };
					for (int num2 = 0; num2 < 7; num2++)
					{
						for (int num3 = 0; num3 < 8; num3++)
						{
							Piece piece = _003Cboard_003E5__3.GetPiece(num2, num3);
							if (piece != null)
							{
								list.Add(matchThreeGameplayView.CreatePieceAsync(new GridPosition(num2, num3), piece));
							}
						}
					}
					matchThreeGameplayView.AppendNormalPrewarm(list);
					val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__37>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				matchThreeGameplayView.UpdateBoardDefaultListener();
				matchThreeGameplayView.ResumeHint();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleTask_003E5__2 = default;
				_003Cboard_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleTask_003E5__2 = default;
			_003Cboard_003E5__3 = null;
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
	private struct _003CPlayDirectedTrailAsync_003Ed__119 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EDirectedTrailType trailType;

		public MatchThreeGameplayView _003C_003E4__this;

		public GridPosition origin;

		public GridPosition target;

		public int arriveDelayMs;

		private Stack<MatchThreeTrailEffectView> _003Cpool_003E5__2;

		private MatchThreeTrailEffectView _003Ctrail_003E5__3;

		private Awaiter<MatchThreeTrailEffectView> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<MatchThreeTrailEffectView> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_015c;
					}
					UCurveFloat curveX = null;
					UCurveFloat curveY = null;
					EMatchThreeResourceId value;
					if (trailType == EDirectedTrailType.ChainDetonation)
					{
						_003Cpool_003E5__2 = matchThreeGameplayView.ChainDetonationTrailPool;
						value = EMatchThreeResourceId.ChainDetonationTrail;
						curveX = matchThreeGameplayView.ChainSkillTrailCurve;
						curveY = matchThreeGameplayView.ChainSkillTrailCurve;
					}
					else
					{
						_003Cpool_003E5__2 = matchThreeGameplayView.TrailPool;
						value = EMatchThreeResourceId.UltimateTrail;
					}
					val2 = matchThreeGameplayView.AcquireTrailAsync(_003Cpool_003E5__2, value.ToEnumString(), curveX, curveY).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreeTrailEffectView>, _003CPlayDirectedTrailAsync_003Ed__119>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MatchThreeTrailEffectView result = val2.GetResult();
				_003Ctrail_003E5__3 = result;
				if (_003Ctrail_003E5__3 != null)
				{
					_003Ctrail_003E5__3.ResetForReuse(origin);
					UniTask val3 = _003Ctrail_003E5__3.FlyToAsync(target, arriveDelayMs);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDirectedTrailAsync_003Ed__119>(ref val, ref this);
						return;
					}
					goto IL_015c;
				}
				goto end_IL_000e;
				IL_015c:
				val.GetResult();
				_003Ctrail_003E5__3.RecycleToPool();
				_003Cpool_003E5__2.Push(_003Ctrail_003E5__3);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpool_003E5__2 = null;
				_003Ctrail_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpool_003E5__2 = null;
			_003Ctrail_003E5__3 = null;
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
	private struct _003CPlayEnergyTrailAsync_003Ed__148 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public GridPosition origin;

		public int energy;

		private int _003Cgeneration_003E5__2;

		private UUIItem _003Cwaist_003E5__3;

		private MatchThreeTrailEffectView _003Ctrail_003E5__4;

		private Awaiter<MatchThreeTrailEffectView> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<MatchThreeTrailEffectView> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0150;
					}
					_003Cgeneration_003E5__2 = matchThreeGameplayView.TrailGeneration;
					matchThreeGameplayView.TrailsInFlight++;
					_003Cwaist_003E5__3 = matchThreeGameplayView.GetItem(30);
					if (_003Cwaist_003E5__3 == null)
					{
						goto IL_017a;
					}
					val2 = matchThreeGameplayView.AcquireTrailAsync(matchThreeGameplayView.EnergyTrailPool, EMatchThreeResourceId.EnergyTrail.ToEnumString(), matchThreeGameplayView.EnergyTrailCurveX, matchThreeGameplayView.EnergyTrailCurveY).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreeTrailEffectView>, _003CPlayEnergyTrailAsync_003Ed__148>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MatchThreeTrailEffectView result = val2.GetResult();
				_003Ctrail_003E5__4 = result;
				if (_003Ctrail_003E5__4 != null)
				{
					_003Ctrail_003E5__4.ResetForReuse(origin);
					UniTask val3 = _003Ctrail_003E5__4.FlyToAsync(_003Cwaist_003E5__3);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEnergyTrailAsync_003Ed__148>(ref val, ref this);
						return;
					}
					goto IL_0150;
				}
				goto IL_0173;
				IL_017a:
				if (_003Cgeneration_003E5__2 == matchThreeGameplayView.TrailGeneration)
				{
					matchThreeGameplayView.Presenter?.AddLandedTrailEnergy(energy);
					matchThreeGameplayView.RefreshSkillEnergy();
					matchThreeGameplayView.TrailsInFlight--;
					if (matchThreeGameplayView.TrailsInFlight == 0)
					{
						UUINiagara? uiNiagara = matchThreeGameplayView.GetUiNiagara(25);
						if (uiNiagara != null)
						{
							((UUIItem)uiNiagara).SetUIActive(true);
						}
						if (uiNiagara != null)
						{
							uiNiagara.ActivateSystem(true);
						}
					}
				}
				goto end_IL_000e;
				IL_0173:
				_003Ctrail_003E5__4 = null;
				goto IL_017a;
				IL_0150:
				val.GetResult();
				_003Ctrail_003E5__4.RecycleToPool();
				matchThreeGameplayView.EnergyTrailPool.Push(_003Ctrail_003E5__4);
				goto IL_0173;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cwaist_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cwaist_003E5__3 = null;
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
	private struct _003CPlayMechanicTrailAsync_003Ed__174 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int delayMs;

		public MatchThreeGameplayView _003C_003E4__this;

		public int envId;

		public GridPosition target;

		private UUIItem _003Cfrom_003E5__2;

		private MatchThreeTrailEffectView _003Ctrail_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<MatchThreeTrailEffectView> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<MatchThreeTrailEffectView> val2;
				MatchThreeTrailEffectView result;
				switch (num)
				{
				default:
					val3 = DelayAsync(delayMs);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayMechanicTrailAsync_003Ed__174>(ref val, ref this);
						return;
					}
					goto IL_007c;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007c;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0116;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0116:
					result = val2.GetResult();
					_003Ctrail_003E5__3 = result;
					if (_003Ctrail_003E5__3 != null)
					{
						_003Ctrail_003E5__3.ResetForReuseAt(_003Cfrom_003E5__2);
						val3 = _003Ctrail_003E5__3.FlyToAsync(target);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayMechanicTrailAsync_003Ed__174>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_007c:
					val.GetResult();
					_003Cfrom_003E5__2 = matchThreeGameplayView.FindMechanicItem(envId);
					if (_003Cfrom_003E5__2 != null)
					{
						val2 = matchThreeGameplayView.AcquireTrailAsync(matchThreeGameplayView.MechanicTrailPool, EMatchThreeResourceId.MechanicTrail.ToEnumString(), matchThreeGameplayView.MechanicTrailCurveX, matchThreeGameplayView.MechanicTrailCurveY).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreeTrailEffectView>, _003CPlayMechanicTrailAsync_003Ed__174>(ref val2, ref this);
							return;
						}
						goto IL_0116;
					}
					goto end_IL_000e;
				}
				val.GetResult();
				_003Ctrail_003E5__3.RecycleToPool();
				matchThreeGameplayView.MechanicTrailPool.Push(_003Ctrail_003E5__3);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cfrom_003E5__2 = null;
				_003Ctrail_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cfrom_003E5__2 = null;
			_003Ctrail_003E5__3 = null;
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
	private struct _003CPlayMoveTripAsync_003Ed__137 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<PieceMoveEvent> moves;

		public int start;

		public int count;

		public MatchThreeGameplayView _003C_003E4__this;

		public MatchThreePieceView view;

		public Action onFallStarted;

		private PieceMoveEvent _003Cfirst_003E5__2;

		private PieceMoveEvent _003Clast_003E5__3;

		private Awaiter<MatchThreePieceView?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<MatchThreePieceView> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01be;
					}
					_003Cfirst_003E5__2 = moves[start];
					_003Clast_003E5__3 = moves[start + count - 1];
					GridPosition pos = new GridPosition(_003Clast_003E5__3.ToRow, _003Clast_003E5__3.ToCol);
					if (_003Cfirst_003E5__2.FromRow >= 0)
					{
						matchThreeGameplayView.SetPiece(pos, view);
						goto IL_0127;
					}
					val2 = matchThreeGameplayView.AcquirePieceAsync(pos, _003Cfirst_003E5__2.Piece.Type).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreePieceView>, _003CPlayMoveTripAsync_003Ed__137>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MatchThreePieceView result = val2.GetResult();
				view = result;
				view?.RefreshPieceState(_003Cfirst_003E5__2.Piece);
				goto IL_0127;
				IL_0127:
				if (view != null)
				{
					UniTask val3 = view.PlayFallTripAsync(moves, start, count, matchThreeGameplayView.FallDurations[_003Clast_003E5__3.ToCol], onFallStarted);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayMoveTripAsync_003Ed__137>(ref val, ref this);
						return;
					}
					goto IL_01be;
				}
				goto end_IL_000e;
				IL_01be:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cfirst_003E5__2 = default;
				_003Clast_003E5__3 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cfirst_003E5__2 = default;
			_003Clast_003E5__3 = default;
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
	private struct _003CPlayPieceHitAsync_003Ed__118 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PieceHitEvent ev;

		public MatchThreeGameplayView _003C_003E4__this;

		public int trailArriveDelayMs;

		public Action onTrailLanded;

		public Action onStarted;

		public MatchThreePieceView piece;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (ev.TrailFrom.HasValue)
					{
						val2 = matchThreeGameplayView.PlayDirectedTrailAsync(ev.TrailFrom.Value, ev.Pos, ev.DirectedTrail, trailArriveDelayMs);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPieceHitAsync_003Ed__118>(ref val, ref this);
							return;
						}
						goto IL_00b8;
					}
					val2 = DelayAsync(ev.DelayMs);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPieceHitAsync_003Ed__118>(ref val, ref this);
						return;
					}
					goto IL_0122;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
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
						goto IL_01de;
					}
					IL_01de:
					val.GetResult();
					break;
					IL_0129:
					onTrailLanded?.Invoke();
					onStarted?.Invoke();
					if (piece != null)
					{
						if (ev.PlayCrossClearAudio)
						{
							AudioSystem.Instance.PostEvent("play_ui_match3game_game_boom_cross");
						}
						if (!ev.PlayAnim)
						{
							break;
						}
						val2 = piece.PlayHitAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPieceHitAsync_003Ed__118>(ref val, ref this);
							return;
						}
						goto IL_01de;
					}
					goto end_IL_000e;
					IL_00b8:
					val.GetResult();
					goto IL_0129;
					IL_0122:
					val.GetResult();
					goto IL_0129;
				}
				if (ev.Lives >= 0)
				{
					piece.RefreshLives(ev.Lives);
				}
				if (ev.StatePiece != null)
				{
					piece.RefreshPieceState(ev.StatePiece);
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
	private struct _003CPlayPieceRecolorAsync_003Ed__150 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public int delayMs;

		public PieceRecolorEvent recolorEvent;

		private int _003Cgeneration_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003Cgeneration_003E5__2 = matchThreeGameplayView.RecolorGeneration;
					val2 = DelayAsync(delayMs);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPieceRecolorAsync_003Ed__150>(ref val, ref this);
						return;
					}
					goto IL_008c;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0124;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012b:
					if (_003Cgeneration_003E5__2 == matchThreeGameplayView.RecolorGeneration && !matchThreeGameplayView.IsDestroyOrDestroying)
					{
						MatchThreePieceView piece = matchThreeGameplayView.GetPiece(recolorEvent.Pos);
						if (piece != null)
						{
							val2 = piece.PlayRecolorAsync(recolorEvent.Piece);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPieceRecolorAsync_003Ed__150>(ref val, ref this);
								return;
							}
							break;
						}
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("Pos", $"({recolorEvent.Pos.Row},{recolorEvent.Pos.Col})");
						buffer[1] = ("From", recolorEvent.FromType);
						buffer[2] = ("To", recolorEvent.ToType);
						buffer[3] = ("Presentation", recolorEvent.Presentation);
						instance.Error((ELogModule)349, (ELogAuthor)118, "[View.PlayPieceRecolorAsync] 心月狐改色目标格无棋子", (ReadOnlySpan<(string, object)>)buffer);
					}
					goto end_IL_000e;
					IL_008c:
					val.GetResult();
					if (_003Cgeneration_003E5__2 == matchThreeGameplayView.RecolorGeneration && !matchThreeGameplayView.IsDestroyOrDestroying)
					{
						if (recolorEvent.Presentation == ESkillRecolorPresentation.AllureSmall)
						{
							val2 = matchThreeGameplayView.PlaySkillTrailAsync(recolorEvent.Pos, ESkillTrailType.Allure, 0);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPieceRecolorAsync_003Ed__150>(ref val, ref this);
								return;
							}
							goto IL_0124;
						}
						goto IL_012b;
					}
					goto end_IL_000e;
					IL_0124:
					val.GetResult();
					goto IL_012b;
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
	private struct _003CPlayRecycleTrailAsync_003Ed__185 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public ERecycleTrailType trailType;

		public GridPosition origin;

		private int _003Cgeneration_003E5__2;

		private UUIItem _003Ctarget_003E5__3;

		private Stack<MatchThreeTrailEffectView> _003Cpool_003E5__4;

		private MatchThreeTrailEffectView _003Ctrail_003E5__5;

		private Awaiter<MatchThreeTrailEffectView> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<MatchThreeTrailEffectView> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0145;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01da;
				}
				_003Cgeneration_003E5__2 = matchThreeGameplayView.TrailGeneration;
				_003Ctarget_003E5__3 = matchThreeGameplayView.GetItem(30);
				if (trailType == ERecycleTrailType.Hourglass)
				{
					UUIText? text = matchThreeGameplayView.GetText(8);
					AActor obj = ((text != null) ? ((UActorComponent)text).GetOwner() : null);
					AUIBaseActor val3 = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
					_003Ctarget_003E5__3 = ((val3 != null) ? val3.GetUIItem() : null);
					if (_003Ctarget_003E5__3 == null)
					{
						_003Ctarget_003E5__3 = matchThreeGameplayView.GetItem(7);
					}
				}
				if (_003Ctarget_003E5__3 != null)
				{
					_003Cpool_003E5__4 = ((trailType == ERecycleTrailType.Charger) ? matchThreeGameplayView.RecycleChargerTrailPool : matchThreeGameplayView.RecycleHourglassTrailPool);
					EMatchThreeResourceId value = ((trailType == ERecycleTrailType.Charger) ? EMatchThreeResourceId.RecycleChargerTrail : EMatchThreeResourceId.RecycleHourglassTrail);
					int num2 = Random.Shared.Next(matchThreeGameplayView.SkillTrailCurveX.Length);
					val = matchThreeGameplayView.AcquireTrailAsync(_003Cpool_003E5__4, value.ToEnumString(), matchThreeGameplayView.SkillTrailCurveX[num2], matchThreeGameplayView.SkillTrailCurveY[num2]).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreeTrailEffectView>, _003CPlayRecycleTrailAsync_003Ed__185>(ref val, ref this);
						return;
					}
					goto IL_0145;
				}
				goto end_IL_000e;
				IL_01da:
				val2.GetResult();
				_003Ctrail_003E5__5.RecycleToPool();
				_003Cpool_003E5__4.Push(_003Ctrail_003E5__5);
				_ = _003Cgeneration_003E5__2;
				_ = matchThreeGameplayView.TrailGeneration;
				goto end_IL_000e;
				IL_0145:
				MatchThreeTrailEffectView result = val.GetResult();
				_003Ctrail_003E5__5 = result;
				if (_003Ctrail_003E5__5 != null)
				{
					_003Ctrail_003E5__5.ResetForReuse(origin);
					UniTask val4 = _003Ctrail_003E5__5.FlyToAsync(_003Ctarget_003E5__3);
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRecycleTrailAsync_003Ed__185>(ref val2, ref this);
						return;
					}
					goto IL_01da;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctarget_003E5__3 = null;
				_003Cpool_003E5__4 = null;
				_003Ctrail_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctarget_003E5__3 = null;
			_003Cpool_003E5__4 = null;
			_003Ctrail_003E5__5 = null;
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
	private struct _003CPlayReshuffleAsync_003Ed__178 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					matchThreeGameplayView.PrepareBoardRefresh(clearPendingNavigationRestore: false);
					val = matchThreeGameplayView.RefreshBoardAsync(showReshuffleTips: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayReshuffleAsync_003Ed__178>(ref val, ref this);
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
	private struct _003CPlayRestartCleanCellAsync_003Ed__184 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public GridPosition pos;

		public Piece piece;

		public int generation;

		public UniTask abortTask;

		private MatchThreePieceView _003Cview_003E5__2;

		private Awaiter<MatchThreePieceView?> _003C_003Eu__1;

		private Awaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<int> val;
				Awaiter<MatchThreePieceView> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0163;
					}
					_003Cview_003E5__2 = matchThreeGameplayView.GetPiece(pos);
					EPieceType type = piece?.Type ?? EPieceType.Red;
					if (_003Cview_003E5__2 != null)
					{
						goto IL_00b9;
					}
					val2 = matchThreeGameplayView.AcquirePieceAsync(pos, type, boardRefresh: true).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreePieceView>, _003CPlayRestartCleanCellAsync_003Ed__184>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MatchThreePieceView result = val2.GetResult();
				_003Cview_003E5__2 = result;
				goto IL_00b9;
				IL_00b9:
				if (_003Cview_003E5__2 != null && generation == matchThreeGameplayView.RestartCleanGeneration && !matchThreeGameplayView.IsDestroyOrDestroying)
				{
					UniTask val3 = _003Cview_003E5__2.PlayRestartCleanAsync(piece);
					val = UniTask.WhenAny(new UniTask[2] { val3, abortTask }).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPlayRestartCleanCellAsync_003Ed__184>(ref val, ref this);
						return;
					}
					goto IL_0163;
				}
				goto end_IL_000e;
				IL_0163:
				val.GetResult();
				if (piece == null && generation == matchThreeGameplayView.RestartCleanGeneration && !matchThreeGameplayView.IsDestroyOrDestroying && matchThreeGameplayView.GetPiece(pos) == _003Cview_003E5__2)
				{
					matchThreeGameplayView.SetPiece(pos, null);
					matchThreeGameplayView.RecyclePiece(_003Cview_003E5__2);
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
	private struct _003CPlaySkillTrailAsync_003Ed__149 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ESkillTrailType type;

		public MatchThreeGameplayView _003C_003E4__this;

		public GridPosition target;

		public int arriveDelayMs;

		private UUIItem _003Corigin_003E5__2;

		private Stack<MatchThreeTrailEffectView> _003Cpool_003E5__3;

		private MatchThreeTrailEffectView _003Ctrail_003E5__4;

		private Awaiter<MatchThreeTrailEffectView> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<MatchThreeTrailEffectView> val2;
				Awaiter val;
				MatchThreeTrailEffectView result;
				switch (num)
				{
				default:
				{
					bool flag = type == ESkillTrailType.Chain;
					_003Corigin_003E5__2 = (flag ? matchThreeGameplayView.GetItem(31) : matchThreeGameplayView.GetItem(33));
					if (_003Corigin_003E5__2 != null)
					{
						_003Cpool_003E5__3 = (flag ? matchThreeGameplayView.ChainTrailPool : matchThreeGameplayView.AllureTrailPool);
						EMatchThreeResourceId value = (flag ? EMatchThreeResourceId.ChainTrail : EMatchThreeResourceId.AllureTrail);
						if (flag)
						{
							val2 = matchThreeGameplayView.AcquireTrailAsync(_003Cpool_003E5__3, value.ToEnumString(), matchThreeGameplayView.ChainSkillTrailCurve, matchThreeGameplayView.ChainSkillTrailCurve).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreeTrailEffectView>, _003CPlaySkillTrailAsync_003Ed__149>(ref val2, ref this);
								return;
							}
							goto IL_00ec;
						}
						int num2 = Random.Shared.Next(matchThreeGameplayView.SkillTrailCurveX.Length);
						val2 = matchThreeGameplayView.AcquireTrailAsync(_003Cpool_003E5__3, value.ToEnumString(), matchThreeGameplayView.SkillTrailCurveX[num2], matchThreeGameplayView.SkillTrailCurveY[num2]).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreeTrailEffectView>, _003CPlaySkillTrailAsync_003Ed__149>(ref val2, ref this);
							return;
						}
						goto IL_018f;
					}
					goto end_IL_000e;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ec;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018f;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00ec:
					result = val2.GetResult();
					_003Ctrail_003E5__4 = result;
					goto IL_01a0;
					IL_01a0:
					if (_003Ctrail_003E5__4 != null)
					{
						_003Ctrail_003E5__4.ResetForReuseAt(_003Corigin_003E5__2);
						UniTask val3 = _003Ctrail_003E5__4.FlyToAsync(target, arriveDelayMs);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySkillTrailAsync_003Ed__149>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_018f:
					result = val2.GetResult();
					_003Ctrail_003E5__4 = result;
					goto IL_01a0;
				}
				val.GetResult();
				_003Ctrail_003E5__4.RecycleToPool();
				_003Cpool_003E5__3.Push(_003Ctrail_003E5__4);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Corigin_003E5__2 = null;
				_003Cpool_003E5__3 = null;
				_003Ctrail_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Corigin_003E5__2 = null;
			_003Cpool_003E5__3 = null;
			_003Ctrail_003E5__4 = null;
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
	private struct _003CPlaySmallSkillSequenceAsync_003Ed__165 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem panel;

		public MatchThreeGameplayView _003C_003E4__this;

		public ESkillCastEffect effect;

		public UiSequencePlayer player;

		public int version;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					panel.SetUIActive(false);
					UniTaskCompletionSource val = (matchThreeGameplayView.SmallSkillSequenceGate = new UniTaskCompletionSource());
					matchThreeGameplayView.ActiveSmallSkillEffect = effect;
					matchThreeGameplayView.SmallSkillUpReceived = false;
					string sequenceName = EMatchThreeSkillSequence.Small.ToEnumString();
					UniTask sequenceTask = player.PlaySequenceAsync(sequenceName, new CustomPromise<bool>());
					UniTaskExtensions.Forget(matchThreeGameplayView.ObserveSmallSkillSequenceCompletionAsync(effect, panel, sequenceName, version, sequenceTask));
					UniTask task = val.Task;
					val2 = task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySmallSkillSequenceAsync_003Ed__165>(ref val2, ref this);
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
	private struct _003CPlaySwapAsync_003Ed__115 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public GridPosition a;

		public GridPosition b;

		private UniTask _003Ctb_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cd;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0128;
				}
				MatchThreePieceView piece = matchThreeGameplayView.GetPiece(a);
				MatchThreePieceView piece2 = matchThreeGameplayView.GetPiece(b);
				if (piece != null && piece2 != null)
				{
					matchThreeGameplayView.SetPiece(a, piece2);
					matchThreeGameplayView.SetPiece(b, piece);
					UniTask val2 = piece.PlaySwapAsync(b);
					_003Ctb_003E5__2 = piece2.PlaySwapAsync(a);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySwapAsync_003Ed__115>(ref val, ref this);
						return;
					}
					goto IL_00cd;
				}
				goto end_IL_000e;
				IL_00cd:
				val.GetResult();
				val = _003Ctb_003E5__2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySwapAsync_003Ed__115>(ref val, ref this);
					return;
				}
				goto IL_0128;
				IL_0128:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctb_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctb_003E5__2 = default;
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
	private struct _003CPlaySwapFailAsync_003Ed__116 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public GridPosition a;

		public GridPosition b;

		private UniTask _003Ctb_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0117;
					}
					MatchThreePieceView piece = matchThreeGameplayView.GetPiece(a);
					MatchThreePieceView piece2 = matchThreeGameplayView.GetPiece(b);
					UniTask val2 = piece?.PlaySwapFailAsync(b) ?? UniTask.CompletedTask;
					_003Ctb_003E5__2 = piece2?.PlaySwapFailAsync(a) ?? UniTask.CompletedTask;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySwapFailAsync_003Ed__116>(ref val, ref this);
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
				val = _003Ctb_003E5__2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySwapFailAsync_003Ed__116>(ref val, ref this);
					return;
				}
				goto IL_0117;
				IL_0117:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctb_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctb_003E5__2 = default;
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
	private struct _003CPlayTurnDeltaAsync_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int delta;

		public MatchThreeGameplayView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0128;
				}
				if (delta != 0)
				{
					UUIText text = matchThreeGameplayView.GetText(8);
					if (text != null)
					{
						LguiUtil.Instance.TrySetLocalTextNew(text, EMatchThreeTextId.TurnDelta.ToEnumString(), new _003C_003Ez__ReadOnlySingleElementList<object>((delta > 0) ? $"+{delta}" : delta.ToString()));
						bool flag = delta < 0;
						Nullable val2 = ((UUIItem)text).changeColor;
						((UUIItem)text).SetChangeColor(flag, ref val2);
					}
					UUIItem item = matchThreeGameplayView.GetItem(7);
					if (item != null)
					{
						if (matchThreeGameplayView.TurnPopupPlayer == null)
						{
							matchThreeGameplayView.TurnPopupPlayer = new UiSequencePlayer(item);
						}
						val = matchThreeGameplayView.TurnPopupPlayer.LitePlayAsync("PopupTurn").GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayTurnDeltaAsync_003Ed__84>(ref val, ref this);
							return;
						}
						goto IL_0128;
					}
				}
				goto end_IL_000e;
				IL_0128:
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
	private struct _003CPlayUltimateSkillSequenceAsync_003Ed__164 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem panel;

		public UiSequencePlayer player;

		public int version;

		public MatchThreeGameplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				string sequenceName = default;
				if (num != 0)
				{
					sequenceName = EMatchThreeSkillSequence.Ultimate.ToEnumString();
					panel.SetUIActive(true);
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = player.PlaySequenceAsync(sequenceName, new CustomPromise<bool>());
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUltimateSkillSequenceAsync_003Ed__164>(ref val2, ref this);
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
					if (num < 0 && version == matchThreeGameplayView.RoleSkillSequenceVersion)
					{
						panel.SetUIActive(false);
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
	private struct _003CPrepareOneSpawnAsync_003Ed__131 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public PieceClearEvent ev;

		private Awaiter<MatchThreePieceView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<MatchThreePieceView> val;
				if (num != 0)
				{
					val = matchThreeGameplayView.AcquirePieceAsync(ev.Pos, ev.SpawnType.Value).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreePieceView>, _003CPrepareOneSpawnAsync_003Ed__131>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MatchThreePieceView result = val.GetResult();
				if (result != null)
				{
					result.RefreshPieceState(ev.SpawnPiece);
					result.SetVisible(visible: false);
					matchThreeGameplayView.SpawnTargets.Add((CellIdx(ev.Pos), result));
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
	private struct _003CPrepareSpawnsAsync_003Ed__130 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public IReadOnlyList<PieceClearEvent> clears;

		private List<UniTask>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					matchThreeGameplayView.SpawnTargets.Clear();
					matchThreeGameplayView.SpawnPrepares.Clear();
					for (int i = 0; i < clears.Count; i++)
					{
						if (clears[i].SpawnType.HasValue)
						{
							matchThreeGameplayView.SpawnPrepares.Add(matchThreeGameplayView.PrepareOneSpawnAsync(clears[i]));
						}
					}
					_003C_003E7__wrap1 = matchThreeGameplayView.SpawnPrepares.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_00f3;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ec;
					IL_00ec:
					val.GetResult();
					goto IL_00f3;
					IL_00f3:
					if (_003C_003E7__wrap1.MoveNext())
					{
						UniTask current = _003C_003E7__wrap1.Current;
						val = current.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareSpawnsAsync_003Ed__130>(ref val, ref this);
							return;
						}
						goto IL_00ec;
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
	private struct _003CPrewarmNormalAsync_003Ed__191 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private Awaiter<MatchThreePieceView> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<MatchThreePieceView> val;
				if (num != 0)
				{
					val = matchThreeGameplayView.BuildViewAsync(new GridPosition(0, 0), EPieceType.Red).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreePieceView>, _003CPrewarmNormalAsync_003Ed__191>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MatchThreePieceView result = val.GetResult();
				if (result != null)
				{
					matchThreeGameplayView.RecyclePiece(result);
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
	private struct _003CReconcileBoardAsync_003Ed__186 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private Board _003Cboard_003E5__2;

		private int _003Crow_003E5__3;

		private int _003Ccol_003E5__4;

		private Piece _003Cpiece_003E5__5;

		private Awaiter<MatchThreePieceView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter<MatchThreePieceView> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02ec;
				}
				_003Cboard_003E5__2 = matchThreeGameplayView.Presenter?.Board;
				if (_003Cboard_003E5__2 != null && matchThreeGameplayView.Pieces != null)
				{
					_003Crow_003E5__3 = 0;
					goto IL_033b;
				}
				goto end_IL_000e;
				IL_031d:
				if (_003Ccol_003E5__4 < 8)
				{
					GridPosition pos = new GridPosition(_003Crow_003E5__3, _003Ccol_003E5__4);
					_003Cpiece_003E5__5 = _003Cboard_003E5__2.GetPiece(_003Crow_003E5__3, _003Ccol_003E5__4);
					MatchThreePieceView piece = matchThreeGameplayView.GetPiece(pos);
					if (_003Cpiece_003E5__5 == null)
					{
						if (piece != null)
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("Pos", $"({_003Crow_003E5__3},{_003Ccol_003E5__4})");
							buffer[1] = ("Type", piece.Type);
							instance.Error((ELogModule)349, (ELogAuthor)88, "[View.ReconcileBoardAsync] 对账：空格残留单元，回收", (ReadOnlySpan<(string, object)>)buffer);
							matchThreeGameplayView.SetPiece(pos, null);
							matchThreeGameplayView.RecyclePiece(piece);
						}
					}
					else if (piece == null || piece.Type != _003Cpiece_003E5__5.Type)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
						buffer2[0] = ("Pos", $"({_003Crow_003E5__3},{_003Ccol_003E5__4})");
						buffer2[1] = ("逻辑", _003Cpiece_003E5__5.Type);
						buffer2[2] = ("表现", (piece == null) ? "无单元" : piece.Type.ToString());
						instance2.Error((ELogModule)349, (ELogAuthor)88, "[View.ReconcileBoardAsync] 对账：格位与逻辑棋盘不符，重建单元", (ReadOnlySpan<(string, object)>)buffer2);
						if (piece != null)
						{
							matchThreeGameplayView.SetPiece(pos, null);
							matchThreeGameplayView.RecyclePiece(piece);
						}
						val = matchThreeGameplayView.AcquirePieceAsync(pos, _003Cpiece_003E5__5.Type).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MatchThreePieceView>, _003CReconcileBoardAsync_003Ed__186>(ref val, ref this);
							return;
						}
						goto IL_02ec;
					}
					goto IL_030b;
				}
				_003Crow_003E5__3++;
				goto IL_033b;
				IL_030b:
				_003Ccol_003E5__4++;
				goto IL_031d;
				IL_02ec:
				val.GetResult()?.RefreshPieceState(_003Cpiece_003E5__5);
				_003Cpiece_003E5__5 = null;
				goto IL_030b;
				IL_033b:
				if (_003Crow_003E5__3 < 7)
				{
					_003Ccol_003E5__4 = 0;
					goto IL_031d;
				}
				matchThreeGameplayView.UpdateBoardDefaultListener();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cboard_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cboard_003E5__2 = null;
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
	private struct _003CRefreshBoardAsync_003Ed__183 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public bool showReshuffleTips;

		private Board _003Cboard_003E5__2;

		private UniTaskCompletionSource _003CabortSource_003E5__3;

		private UniTask _003CabortTask_003E5__4;

		private int _003Cgeneration_003E5__5;

		private int _003ClastWave_003E5__6;

		private List<UniTask> _003CcleanTasks_003E5__7;

		private int _003Cwave_003E5__8;

		private Awaiter _003C_003Eu__1;

		private List<UniTask>.Enumerator _003C_003E7__wrap8;

		private void MoveNext()
		{
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			bool result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_00ab;
				}
				_003Cboard_003E5__2 = matchThreeGameplayView.Presenter?.Board;
				if (_003Cboard_003E5__2 != null && matchThreeGameplayView.Pieces != null)
				{
					UniTaskCompletionSource? restartCleanAbortSource = matchThreeGameplayView.RestartCleanAbortSource;
					if (restartCleanAbortSource != null)
					{
						restartCleanAbortSource.TrySetResult();
					}
					_003CabortSource_003E5__3 = new UniTaskCompletionSource();
					matchThreeGameplayView.RestartCleanAbortSource = _003CabortSource_003E5__3;
					_003CabortTask_003E5__4 = _003CabortSource_003E5__3.Task;
					_003Cgeneration_003E5__5 = ++matchThreeGameplayView.RestartCleanGeneration;
					_003ClastWave_003E5__6 = 13;
					_003CcleanTasks_003E5__7 = new List<UniTask>(56);
					goto IL_00ab;
				}
				result = false;
				goto end_IL_000e;
				IL_00ab:
				try
				{
					if (num != 0)
					{
						if (num != 1)
						{
							_003Cwave_003E5__8 = 0;
							goto IL_01e8;
						}
						goto IL_020b;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d1;
					IL_01d1:
					val.GetResult();
					goto IL_01d8;
					IL_01d8:
					_003Cwave_003E5__8++;
					goto IL_01e8;
					IL_020b:
					try
					{
						if (num != 1)
						{
							goto IL_0278;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0271;
						IL_0271:
						val.GetResult();
						goto IL_0278;
						IL_0278:
						if (_003C_003E7__wrap8.MoveNext())
						{
							UniTask current = _003C_003E7__wrap8.Current;
							val = current.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBoardAsync_003Ed__183>(ref val, ref this);
								return;
							}
							goto IL_0271;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap8/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap8 = default;
					if (_003Cgeneration_003E5__5 != matchThreeGameplayView.RestartCleanGeneration || matchThreeGameplayView.IsDestroyOrDestroying)
					{
						result = false;
					}
					else
					{
						matchThreeGameplayView.UpdateBoardDefaultListener();
						result = true;
					}
					goto end_IL_00ab;
					IL_01e8:
					if (_003Cwave_003E5__8 > _003ClastWave_003E5__6)
					{
						_003C_003E7__wrap8 = _003CcleanTasks_003E5__7.GetEnumerator();
						goto IL_020b;
					}
					if (_003Cgeneration_003E5__5 == matchThreeGameplayView.RestartCleanGeneration && !matchThreeGameplayView.IsDestroyOrDestroying)
					{
						if (showReshuffleTips && _003Cwave_003E5__8 == 0)
						{
							ScrollingTipsController.Instance.ShowTipsByTextId("MatchThree_ReshuffleTips");
						}
						for (int i = 0; i < 7; i++)
						{
							int num2 = _003Cwave_003E5__8 - i;
							if (num2 >= 0 && num2 < 8)
							{
								GridPosition pos = new GridPosition(i, num2);
								Piece piece = _003Cboard_003E5__2.GetPiece(i, num2);
								_003CcleanTasks_003E5__7.Add(matchThreeGameplayView.PlayRestartCleanCellAsync(pos, piece, _003Cgeneration_003E5__5, _003CabortTask_003E5__4));
							}
						}
						if (_003Cwave_003E5__8 < _003ClastWave_003E5__6)
						{
							UniTask val2 = DelayAsync(20);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBoardAsync_003Ed__183>(ref val, ref this);
								return;
							}
							goto IL_01d1;
						}
						goto IL_01d8;
					}
					result = false;
					end_IL_00ab:;
				}
				finally
				{
					if (num < 0 && matchThreeGameplayView.RestartCleanAbortSource == _003CabortSource_003E5__3)
					{
						matchThreeGameplayView.RestartCleanAbortSource = null;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cboard_003E5__2 = null;
				_003CabortSource_003E5__3 = null;
				_003CabortTask_003E5__4 = default;
				_003CcleanTasks_003E5__7 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cboard_003E5__2 = null;
			_003CabortSource_003E5__3 = null;
			_003CabortTask_003E5__4 = default;
			_003CcleanTasks_003E5__7 = null;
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
	private struct _003CRefreshRoleAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private USpineSkeletonAnimationComponent _003Cspine_003E5__2;

		private string _003Catlas_003E5__3;

		private string _003Cskeleton_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0145;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c3;
				}
				Nullable roleConfig = MatchThreeConfig.Instance.GetRoleConfig(MatchThreeController.Instance.Context?.RoleId ?? 0);
				UniTask val2;
				if (roleConfig.HasValue)
				{
					MatchThreeRole value = roleConfig.Value;
					string name = value.Name;
					if (!string.IsNullOrEmpty(name))
					{
						UUIText? text = matchThreeGameplayView.GetText(13);
						if (text != null)
						{
							text.ShowTextNew(name);
						}
					}
					_003Cspine_003E5__2 = matchThreeGameplayView.GetSpine(12);
					value = roleConfig.Value;
					_003Catlas_003E5__3 = value.SpineAtlasPath;
					value = roleConfig.Value;
					_003Cskeleton_003E5__4 = value.SpineSkeletonDataPath;
					if (_003Cspine_003E5__2 != null && !string.IsNullOrEmpty(_003Catlas_003E5__3) && !string.IsNullOrEmpty(_003Cskeleton_003E5__4))
					{
						val2 = matchThreeGameplayView.SetSpineAssetByPath(_003Catlas_003E5__3, _003Cskeleton_003E5__4, _003Cspine_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleAsync_003Ed__42>(ref val, ref this);
							return;
						}
						goto IL_0145;
					}
				}
				goto end_IL_000e;
				IL_01c3:
				val.GetResult();
				goto IL_01ca;
				IL_01ca:
				_003Cspine_003E5__2.AnimationComplete.Add((Action<UTrackEntry>)matchThreeGameplayView.OnRoleAnimComplete);
				matchThreeGameplayView.RoleSpineReady = true;
				matchThreeGameplayView.PlayRoleAmbientAnim();
				goto end_IL_000e;
				IL_0145:
				val.GetResult();
				USpineSkeletonAnimationComponent spine = matchThreeGameplayView.GetSpine(23);
				if (spine != null)
				{
					val2 = matchThreeGameplayView.SetSpineAssetByPath(_003Catlas_003E5__3, _003Cskeleton_003E5__4, spine);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleAsync_003Ed__42>(ref val, ref this);
						return;
					}
					goto IL_01c3;
				}
				goto IL_01ca;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cspine_003E5__2 = null;
				_003Catlas_003E5__3 = null;
				_003Cskeleton_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cspine_003E5__2 = null;
			_003Catlas_003E5__3 = null;
			_003Cskeleton_003E5__4 = null;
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
	private struct _003CResetForRestartAsync_003Ed__179 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0144;
				}
				matchThreeGameplayView.PrepareBoardRefresh(clearPendingNavigationRestore: true);
				if (matchThreeGameplayView.Presenter?.Board != null && matchThreeGameplayView.Pieces != null)
				{
					MatchThreePresenter? presenter = matchThreeGameplayView.Presenter;
					matchThreeGameplayView.RefreshRecord(presenter != null && presenter.Goals.Count == 0);
					matchThreeGameplayView.ResetRoleSkillPresentation();
					matchThreeGameplayView.DiscardRecolorPresentation();
					matchThreeGameplayView.PressedPos = null;
					matchThreeGameplayView.GuideFocusedPiece = null;
					if (matchThreeGameplayView.ScorePopShown)
					{
						UniTask val3 = matchThreeGameplayView.HideScoreAndGradeAsync();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetForRestartAsync_003Ed__179>(ref val, ref this);
							return;
						}
						goto IL_00e4;
					}
					goto IL_00eb;
				}
				result = false;
				goto end_IL_000e;
				IL_0144:
				result = val2.GetResult();
				goto end_IL_000e;
				IL_00eb:
				val2 = matchThreeGameplayView.RefreshBoardAsync(showReshuffleTips: false).GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CResetForRestartAsync_003Ed__179>(ref val2, ref this);
					return;
				}
				goto IL_0144;
				IL_00e4:
				val.GetResult();
				goto IL_00eb;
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
	private struct _003CShowEnvTipsAsync_003Ed__86 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public string textId;

		public int remainingRounds;

		public int generateCount;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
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
						goto IL_0118;
					}
					if (matchThreeGameplayView.EnvTipsView != null)
					{
						goto IL_009e;
					}
					matchThreeGameplayView.EnvTipsView = new MatchThreeEnvTipsView();
					UniTask val2 = matchThreeGameplayView.EnvTipsView.CreateByResourceIdAsync(EMatchThreeResourceId.EnvTips.ToEnumString(), matchThreeGameplayView.GetItem(19));
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowEnvTipsAsync_003Ed__86>(ref val3, ref this);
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
				goto IL_009e;
				IL_0118:
				val.GetResult();
				goto end_IL_000e;
				IL_009e:
				matchThreeGameplayView.EnvTipsView.SetContent(textId, remainingRounds, generateCount);
				val = matchThreeGameplayView.EnvTipsView.ShowAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowEnvTipsAsync_003Ed__86>(ref val, ref this);
					return;
				}
				goto IL_0118;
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
	private struct _003CShowGradePopAsync_003Ed__95 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int score;

		public MatchThreeGameplayView _003C_003E4__this;

		private int _003CgradeLevel_003E5__2;

		private ScoreComment? _003Ccomment_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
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
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0217;
				}
				_003Ccomment_003E5__3 = MatchThreeConfig.Instance.GetCommentConfig(score, out _003CgradeLevel_003E5__2);
				if (_003Ccomment_003E5__3.HasValue)
				{
					if (matchThreeGameplayView.GradePopView == null)
					{
						matchThreeGameplayView.GradePopView = new MatchThreeGradePopView();
						UniTask val3 = matchThreeGameplayView.GradePopView.CreateByResourceIdAsync(EMatchThreeResourceId.GradePop.ToEnumString(), matchThreeGameplayView.GetItem(19));
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowGradePopAsync_003Ed__95>(ref val, ref this);
							return;
						}
						goto IL_00cf;
					}
					goto IL_00d6;
				}
				goto end_IL_000e;
				IL_00d6:
				if (!matchThreeGameplayView.IsDestroyOrDestroying)
				{
					matchThreeGameplayView.GradePopView.SetContent(_003Ccomment_003E5__3.Value);
					string text = null;
					switch (_003CgradeLevel_003E5__2)
					{
					case 1:
						text = "play_ui_match3game_game_playgrade_1";
						break;
					case 2:
						text = "play_ui_match3game_game_playgrade_2";
						break;
					case 3:
						text = "play_ui_match3game_game_playgrade_3";
						break;
					case 4:
						text = "play_ui_match3game_game_playgrade_4";
						break;
					default:
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("Score", score);
						buffer[1] = ("GradeLevel", _003CgradeLevel_003E5__2);
						instance.Error((ELogModule)349, (ELogAuthor)118, "[ShowGradePopAsync] 评价音效档位无效，跳过音效", (ReadOnlySpan<(string, object)>)buffer);
						break;
					}
					}
					if (text != null)
					{
						AudioSystem.Instance.PostEvent(text);
					}
					val2 = matchThreeGameplayView.GradePopView.ShowAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowGradePopAsync_003Ed__95>(ref val2, ref this);
						return;
					}
					goto IL_0217;
				}
				goto end_IL_000e;
				IL_0217:
				val2.GetResult();
				goto end_IL_000e;
				IL_00cf:
				val.GetResult();
				goto IL_00d6;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccomment_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccomment_003E5__3 = null;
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
	private struct _003CShowScorePopAsync_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int score;

		public MatchThreeGameplayView _003C_003E4__this;

		private int _003CgradeLevel_003E5__2;

		private ScoreComment? _003Ccomment_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				bool flag;
				switch (num)
				{
				default:
					_003Ccomment_003E5__3 = MatchThreeConfig.Instance.GetCommentConfig(score, out _003CgradeLevel_003E5__2);
					if (matchThreeGameplayView.ScorePopView == null)
					{
						matchThreeGameplayView.ScorePopView = new MatchThreeScorePopView();
						val3 = matchThreeGameplayView.ScorePopView.CreateByResourceIdAsync(EMatchThreeResourceId.ScorePop.ToEnumString(), matchThreeGameplayView.GetItem(19));
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowScorePopAsync_003Ed__94>(ref val, ref this);
							return;
						}
						goto IL_00bc;
					}
					goto IL_00c3;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bc;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00c3:
					flag = matchThreeGameplayView.ScorePopView.SetContent(score, _003Ccomment_003E5__3, _003CgradeLevel_003E5__2, matchThreeGameplayView.ScorePopShown);
					if (!matchThreeGameplayView.ScorePopShown)
					{
						matchThreeGameplayView.ScorePopShown = true;
						val2 = matchThreeGameplayView.ScorePopView.ShowAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowScorePopAsync_003Ed__94>(ref val2, ref this);
							return;
						}
						goto IL_0156;
					}
					if (flag)
					{
						val3 = matchThreeGameplayView.ScorePopView.PlayGradeSequenceAsync(_003CgradeLevel_003E5__2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowScorePopAsync_003Ed__94>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_0156:
					val2.GetResult();
					goto end_IL_000e;
					IL_00bc:
					val.GetResult();
					goto IL_00c3;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccomment_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccomment_003E5__3 = null;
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
	private struct _003CShowSkillTipsAsync_003Ed__89 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public string icon;

		public string nameKey;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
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
						goto IL_0112;
					}
					if (matchThreeGameplayView.SkillTipsView != null)
					{
						goto IL_009e;
					}
					matchThreeGameplayView.SkillTipsView = new MatchThreeSkillTipsView();
					UniTask val2 = matchThreeGameplayView.SkillTipsView.CreateByResourceIdAsync(EMatchThreeResourceId.SkillTips.ToEnumString(), matchThreeGameplayView.GetItem(19));
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowSkillTipsAsync_003Ed__89>(ref val3, ref this);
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
				goto IL_009e;
				IL_0112:
				val.GetResult();
				goto end_IL_000e;
				IL_009e:
				matchThreeGameplayView.SkillTipsView.SetContent(icon, nameKey);
				val = matchThreeGameplayView.SkillTipsView.ShowAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowSkillTipsAsync_003Ed__89>(ref val, ref this);
					return;
				}
				goto IL_0112;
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
	private struct _003CTransformPieceAsync_003Ed__132 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGameplayView _003C_003E4__this;

		public GridPosition pos;

		public EPieceType type;

		public Piece piece;

		private MatchThreePieceView _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGameplayView matchThreeGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0122;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0197;
				}
				_003Cview_003E5__2 = matchThreeGameplayView.GetPiece(pos);
				UniTask val2;
				if (_003Cview_003E5__2 != null)
				{
					val2 = _003Cview_003E5__2.SetTypeAsync(type);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTransformPieceAsync_003Ed__132>(ref val, ref this);
						return;
					}
					goto IL_0122;
				}
				Log.Instance.Error((ELogModule)349, (ELogAuthor)88, "[View.TransformPieceAsync] 变身目标格无单元", new ReadOnlySpan<(string, object)>(("Pos", (object)$"({pos.Row},{pos.Col})")));
				goto end_IL_000e;
				IL_0197:
				val.GetResult();
				goto end_IL_000e;
				IL_0122:
				val.GetResult();
				_003Cview_003E5__2.RefreshPieceState(piece);
				val2 = _003Cview_003E5__2.PlaySpawnAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTransformPieceAsync_003Ed__132>(ref val, ref this);
					return;
				}
				goto IL_0197;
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

	private const string BOARD_NAVIGATION_BLOCK_TAG = "MatchThreeGameplayBoard";

	private MatchThreePresenter? Presenter;

	private PopupCaptionItem? Caption;

	private MatchThreePieceView?[]? Pieces;

	private float CellStepX;

	private float CellStepY;

	private readonly float[] FallDurations = new float[8];

	private readonly Dictionary<string, Stack<MatchThreePieceView>> PiecePools = new Dictionary<string, Stack<MatchThreePieceView>>();

	private readonly Stack<MatchThreeTrailEffectView> TrailPool = new Stack<MatchThreeTrailEffectView>();

	private readonly Stack<MatchThreeTrailEffectView> EnergyTrailPool = new Stack<MatchThreeTrailEffectView>();

	private readonly Stack<MatchThreeTrailEffectView> AllureTrailPool = new Stack<MatchThreeTrailEffectView>();

	private readonly Stack<MatchThreeTrailEffectView> ChainTrailPool = new Stack<MatchThreeTrailEffectView>();

	private readonly Stack<MatchThreeTrailEffectView> ChainDetonationTrailPool = new Stack<MatchThreeTrailEffectView>();

	private readonly Stack<MatchThreeTrailEffectView> MechanicTrailPool = new Stack<MatchThreeTrailEffectView>();

	private readonly Stack<MatchThreeTrailEffectView> RecycleChargerTrailPool = new Stack<MatchThreeTrailEffectView>();

	private readonly Stack<MatchThreeTrailEffectView> RecycleHourglassTrailPool = new Stack<MatchThreeTrailEffectView>();

	private GenericLayout<MatchThreeMechanicItemView, MechanicDisplayData>? MechanicsLayout;

	private readonly UCurveFloat?[] SkillTrailCurveX = new UCurveFloat[2];

	private readonly UCurveFloat?[] SkillTrailCurveY = new UCurveFloat[2];

	private UCurveFloat? EnergyTrailCurveX;

	private UCurveFloat? EnergyTrailCurveY;

	private UCurveFloat? MechanicTrailCurveX;

	private UCurveFloat? MechanicTrailCurveY;

	private UCurveFloat? ChainSkillTrailCurve;

	private UCurveFloat? FallCurve;

	private float FallCurveStart;

	private float FallCurveLand = 1f;

	private float FallCurveEnd = 1f;

	private readonly EMatchThreeRoleSpineAnim[] RoleAmbientAnims = new EMatchThreeRoleSpineAnim[2]
	{
		EMatchThreeRoleSpineAnim.Idle,
		EMatchThreeRoleSpineAnim.Start
	};

	private readonly Random RoleAnimRandom = new Random();

	private AutoResetUniTaskCompletionSource? RoleSkillTcs;

	private bool RoleSpineReady;

	private bool BoardNavigationInputBlocked;

	private int HintThresholdMs;

	private double HintRemainMs;

	private double HintDeadlineMs;

	private TimerHandle? HintTimer;

	private MatchThreePieceView? HintPieceA;

	private MatchThreePieceView? HintPieceB;

	private ValidMove? HintMove;

	private MatchThreeSkillPointView? SmallSkillPoint;

	private MatchThreeSkillPointView? BigSkillPoint;

	private UiSequencePlayer? TurnPopupPlayer;

	private MatchThreeEnvTipsView? EnvTipsView;

	private MatchThreeSkillTipsView? SkillTipsView;

	private MatchThreeScorePopView? ScorePopView;

	private MatchThreeGradePopView? GradePopView;

	private bool ScorePopShown;

	private GridPosition? PendingNavigationRestoreSource;

	private GridPosition? PendingNavigationRestoreTarget;

	private GridPosition? PressedPos;

	private double PressedAtMs;

	private int PointerDownThresholdMs;

	private readonly List<UniTask> PendingSpawns = new List<UniTask>();

	private readonly MatchThreePieceView?[] ClearTargets = new MatchThreePieceView[56];

	private readonly List<(int Cell, MatchThreePieceView View)> SpawnTargets = new List<(int, MatchThreePieceView)>();

	private readonly List<UniTask> SpawnPrepares = new List<UniTask>();

	private readonly List<UniTask> PendingEnergyTrails = new List<UniTask>();

	private readonly List<UniTask> PendingRecycleTrails = new List<UniTask>();

	private int TrailGeneration;

	private int RecolorGeneration;

	private int TrailsInFlight;

	private UiSequencePlayer? AllureSkillPlayer;

	private UiSequencePlayer? ChainSkillPlayer;

	private AUIBaseActor? AllureSkillActor;

	private AUIBaseActor? ChainSkillActor;

	private UniTaskCompletionSource? SmallSkillSequenceGate;

	private ESkillCastEffect ActiveSmallSkillEffect;

	private bool SmallSkillUpReceived;

	private int RoleSkillSequenceVersion;

	private int RestartCleanGeneration;

	private UniTaskCompletionSource? RestartCleanAbortSource;

	private const int NORMAL_PREWARM_COUNT = 112;

	private MatchThreePieceView? GuideFocusedPiece;

	[AsyncStateMachine(typeof(_003CLoadTrailCurvesAsync_003Ed__30))]
	private UniTask LoadTrailCurvesAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTrailCurvesAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTrailCurvesAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ReadFallCurveRange()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		FallCurveStart = 0f;
		FallCurveLand = 1f;
		FallCurveEnd = 1f;
		UCurveFloat? fallCurve = FallCurve;
		TArray<FRichCurveKey> val = ((fallCurve != null) ? fallCurve.FloatCurve.Keys : null);
		if (val == null || val.Count == 0)
		{
			return;
		}
		float time = val[val.Count - 1].Time;
		float time2 = val[0].Time;
		if (time <= 0f || time <= time2)
		{
			return;
		}
		FallCurveStart = ((time2 < 0f) ? 0f : time2);
		FallCurveEnd = time;
		FallCurveLand = time;
		for (int i = 0; i < val.Count; i++)
		{
			if (val[i].Value >= 1f)
			{
				FallCurveLand = val[i].Time;
				break;
			}
		}
		if (FallCurveLand <= FallCurveStart)
		{
			FallCurveLand = time;
		}
	}

	[AsyncStateMachine(typeof(_003CLoadCurveAsync_003Ed__32))]
	private static UniTask<UCurveFloat?> LoadCurveAsync(EMatchThreeResourceId resourceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat>.Create();
		obj.resourceId = resourceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 34;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUILayoutBase));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUISprite));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (24, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (25, typeof(UUINiagara));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIText));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIText));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (14, new Action(OnClickRoleInfo));
		num++;
		span2[num] = (24, new Action(OnClickEnvInfo));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		Presenter = OpenParam as MatchThreePresenter;
		Presenter?.BindView(this);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<ELGUINavigationDirection>(EEventName.MatchThreeSwapPieceInput, OnSwapPieceInput);
		EventSystem.Instance.Add(EEventName.OnMatchThreeBoardSettled, (Action)RestoreSwapNavigationFocus);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<ELGUINavigationDirection>(EEventName.MatchThreeSwapPieceInput, OnSwapPieceInput);
		EventSystem.Instance.Remove(EEventName.OnMatchThreeBoardSettled, (Action)RestoreSwapNavigationFocus);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__37))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!ShowTargetPop())
		{
			MatchThreePresenter? presenter = Presenter;
			if (presenter != null)
			{
				UniTaskExtensions.Forget(presenter.TryPlayInitialGuideThenMechanicTipsAsync());
			}
		}
	}

	public bool ShowTargetPop()
	{
		if (Presenter == null)
		{
			return false;
		}
		MatchThreeTargetPopParam param = new MatchThreeTargetPopParam(Presenter.Goals, () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			MatchThreePresenter? presenter = Presenter;
			if (presenter != null)
			{
				UniTaskExtensions.Forget(presenter.TryPlayInitialGuideThenMechanicTipsAsync());
			}
		});
		UiManager.Instance.OpenView(EUiViewName.MatchThreeTargetPopView, param, (bool success, int _) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (!success)
			{
				MatchThreePresenter? presenter = Presenter;
				if (presenter != null)
				{
					UniTaskExtensions.Forget(presenter.TryPlayInitialGuideThenMechanicTipsAsync());
				}
			}
		});
		return true;
	}

	private void OnClickClose()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MatchThreeExitConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			MatchThreeController.Instance.Restart();
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			Presenter?.HandleExitConfirmed();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickHelp()
	{
		HelpController.Instance.OpenHelpById(683);
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleAsync_003Ed__42))]
	private UniTask RefreshRoleAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshLevelStyle()
	{
		IReadOnlyList<LevelGoal> readOnlyList = Presenter?.Goals;
		LevelGoal obj = ((readOnlyList != null && readOnlyList.Count > 0) ? readOnlyList[0] : null);
		bool flag = obj == null;
		string text = ((!(obj is ClearTypeCountGoal clearTypeCountGoal)) ? EMatchThreeResourceId.IconScore.ToEnumString() : MatchThreeGameplayDefine.GetPieceRes(clearTypeCountGoal.TargetType).Icon);
		string resourceId = text;
		TrySetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(resourceId), GetSprite(11), setSize: false);
		UUISprite sprite = GetSprite(20);
		if (sprite != null)
		{
			SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath((flag ? EMatchThreeResourceId.ProgressBgEndless : EMatchThreeResourceId.ProgressBgNormal).ToEnumString()), sprite, setSize: false);
		}
		UUIItem? item = GetItem(27);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(28);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		RefreshRecord(flag);
	}

	private void RefreshRecord(bool isEndless)
	{
		UUIText text = GetText(32);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(isEndless);
		}
		if (isEndless && text != null)
		{
			ActivityMatchThreeData? matchThreeData = ActivityMatchThreeController.Instance.GetMatchThreeData();
			int levelId = MatchThreeController.Instance.Context?.LevelId ?? 0;
			int num = matchThreeData?.GetEndlessBestScore(levelId) ?? 0;
			if (num > 0)
			{
				LguiUtil.Instance.TrySetLocalTextNew(text, "MatchThree_BestRecord", new _003C_003Ez__ReadOnlySingleElementList<object>(num.ToString()));
			}
			else
			{
				LguiUtil.Instance.TrySetLocalTextNew(text, "MatchThree_NoRecord");
			}
		}
	}

	private void OnClickRoleInfo()
	{
		ActivityMatchThreeController.Instance.OpenRoleInfo(MatchThreeController.Instance.Context?.RoleId ?? 0);
	}

	private void OnClickEnvInfo()
	{
		MatchThreeGameplayContext context = MatchThreeController.Instance.Context;
		if (context != null)
		{
			ActivityMatchThreeController.Instance.OpenPopupInfoByLevel(context.LevelId, context.RoleId);
		}
	}

	private void PlayRoleAmbientAnim()
	{
		SetRoleAnim(RoleAmbientAnims[RoleAnimRandom.Next(RoleAmbientAnims.Length)].ToEnumString());
	}

	private void SetRoleAnim(string anim)
	{
		USpineSkeletonAnimationComponent? spine = GetSpine(12);
		if (spine != null)
		{
			spine.SetAnimation(0, anim, false);
		}
		USpineSkeletonAnimationComponent? spine2 = GetSpine(23);
		if (spine2 != null)
		{
			spine2.SetAnimation(0, anim, false);
		}
	}

	private void OnRoleAnimComplete(UTrackEntry? entry)
	{
		if (entry != null)
		{
			AutoResetUniTaskCompletionSource? roleSkillTcs = RoleSkillTcs;
			RoleSkillTcs = null;
			if (roleSkillTcs != null)
			{
				roleSkillTcs.TrySetResult();
			}
			PlayRoleAmbientAnim();
		}
	}

	public UniTask PlayRoleSkillAnimAsync(bool isUltimate)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		USpineSkeletonAnimationComponent spine = GetSpine(12);
		if (!RoleSpineReady || spine == null)
		{
			return UniTask.CompletedTask;
		}
		AutoResetUniTaskCompletionSource? roleSkillTcs = RoleSkillTcs;
		RoleSkillTcs = null;
		if (roleSkillTcs != null)
		{
			roleSkillTcs.TrySetResult();
		}
		SetRoleAnim((isUltimate ? EMatchThreeRoleSpineAnim.Skill2 : EMatchThreeRoleSpineAnim.Skill1).ToEnumString());
		RoleSkillTcs = AutoResetUniTaskCompletionSource.Create();
		return RoleSkillTcs.Task;
	}

	private void ClearRoleSpine()
	{
		if (RoleSpineReady)
		{
			USpineSkeletonAnimationComponent? spine = GetSpine(12);
			if (spine != null)
			{
				spine.AnimationComplete.Remove((Action<UTrackEntry>)OnRoleAnimComplete);
			}
			RoleSpineReady = false;
		}
		AutoResetUniTaskCompletionSource? roleSkillTcs = RoleSkillTcs;
		RoleSkillTcs = null;
		if (roleSkillTcs != null)
		{
			roleSkillTcs.TrySetResult();
		}
	}

	public void SetRayMaskActive(bool active)
	{
		UUIItem? item = GetItem(22);
		if (item != null)
		{
			item.SetUIActive(active);
		}
		if (active)
		{
			PauseHint();
		}
		else
		{
			ResumeHint();
		}
	}

	public void SetBoardNavigationInputBlocked(bool blocked)
	{
		if (BoardNavigationInputBlocked != blocked)
		{
			BoardNavigationInputBlocked = blocked;
			if (blocked)
			{
				UiNavigationGlobalData.AddBlockListenerFocusTag("MatchThreeGameplayBoard");
				UiNavigationNewController.Instance.SwitchNavigationFocus(null);
			}
			else
			{
				UiNavigationGlobalData.DeleteBlockListenerFocusTag("MatchThreeGameplayBoard");
			}
		}
	}

	public void ResetHintCountdown()
	{
		HintRemainMs = HintThresholdMs;
		HintMove = null;
	}

	private void PauseHint()
	{
		if (HintTimer != null)
		{
			HintRemainMs = HintDeadlineMs - Time.Instance.Now;
			HintTimer.Remove();
			HintTimer = null;
		}
		StopHintPieces();
	}

	private void ResumeHint()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		if (HintThresholdMs <= 0 || HintTimer != null)
		{
			return;
		}
		MatchThreePresenter? presenter = Presenter;
		if (presenter != null && !presenter.IsGameOver)
		{
			if (HintRemainMs < 20.0)
			{
				ShowHint();
				return;
			}
			HintDeadlineMs = Time.Instance.Now + HintRemainMs;
			HintTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)OnHintTimeout, (float)HintRemainMs, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnHintTimeout(float delta)
	{
		HintTimer = null;
		HintRemainMs = 0.0;
		ShowHint();
	}

	private void ShowHint()
	{
		IReadOnlyList<ValidMove> readOnlyList = Presenter?.LastValidMoves;
		if (readOnlyList != null && readOnlyList.Count != 0)
		{
			ValidMove valueOrDefault = HintMove.GetValueOrDefault();
			if (!HintMove.HasValue)
			{
				valueOrDefault = readOnlyList[Random.Shared.Next(readOnlyList.Count)];
				HintMove = valueOrDefault;
			}
			ValidMove value = HintMove.Value;
			HintPieceA = GetPiece(value.A);
			HintPieceB = GetPiece(value.B);
			HintPieceA?.StartHint();
			HintPieceB?.StartHint();
		}
	}

	private void StopHintPieces()
	{
		HintPieceA?.StopHint();
		HintPieceB?.StopHint();
		HintPieceA = null;
		HintPieceB = null;
	}

	[AsyncStateMachine(typeof(_003CCreatePieceAsync_003Ed__72))]
	private UniTask CreatePieceAsync(GridPosition pos, Piece piece)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePieceAsync_003Ed__72 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pos = pos;
		obj.piece = piece;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePieceAsync_003Ed__72>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBuildViewAsync_003Ed__73))]
	private UniTask<MatchThreePieceView> BuildViewAsync(GridPosition pos, EPieceType type, bool skipInitialVisualReset = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CBuildViewAsync_003Ed__73 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MatchThreePieceView>.Create();
		obj._003C_003E4__this = this;
		obj.pos = pos;
		obj.type = type;
		obj.skipInitialVisualReset = skipInitialVisualReset;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBuildViewAsync_003Ed__73>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshMechanics()
	{
		if (MechanicsLayout != null && Presenter != null)
		{
			MechanicsLayout.RefreshByData(Presenter.CollectMechanicDisplays());
		}
	}

	public void RefreshGoalProgress()
	{
		if (Presenter == null)
		{
			return;
		}
		IReadOnlyList<LevelGoal> goals = Presenter.Goals;
		LevelGoal levelGoal = ((goals != null && goals.Count > 0) ? goals[0] : null);
		if (levelGoal == null)
		{
			UUISprite? sprite = GetSprite(9);
			if (sprite != null)
			{
				sprite.SetFillAmount(1f);
			}
			LguiUtil.Instance.TrySetLocalTextNew(GetText(10), EMatchThreeTextId.GameplayScoreEndless.ToEnumString(), new _003C_003Ez__ReadOnlySingleElementList<object>(Presenter.Score));
			return;
		}
		UUISprite? sprite2 = GetSprite(9);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount((levelGoal.Target > 0) ? ((float)levelGoal.Current / (float)levelGoal.Target) : 1f);
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(10), EMatchThreeTextId.GameplayScoreNormal.ToEnumString(), new _003C_003Ez__ReadOnlyArray<object>(new object[2] { levelGoal.Current, levelGoal.Target }));
	}

	public void RefreshSkillEnergy()
	{
		if (Presenter != null)
		{
			UUIText? text = GetText(29);
			if (text != null)
			{
				text.SetText(Presenter.Energy.ToString(), true);
			}
			int fullEnergy = Presenter.FullEnergy;
			float num = ((fullEnergy > 0) ? ((float)Presenter.Energy / (float)fullEnergy) : 0f);
			UUISprite? sprite = GetSprite(15);
			if (sprite != null)
			{
				sprite.SetFillAmount((num > 1f) ? 1f : num);
			}
			UUIItem? item = GetItem(16);
			float barWidth = ((item != null) ? item.GetWidth() : 0f);
			IReadOnlyList<SkillPointDisplayData> points = Presenter.CollectSkillPoints();
			RefreshSkillPoint(SmallSkillPoint, points, 0, fullEnergy, barWidth);
			RefreshSkillPoint(BigSkillPoint, points, 1, fullEnergy, barWidth);
		}
	}

	private static void RefreshSkillPoint(MatchThreeSkillPointView? view, IReadOnlyList<SkillPointDisplayData> points, int index, int full, float barWidth)
	{
		if (view == null)
		{
			return;
		}
		if (index >= points.Count)
		{
			view.SetUiActive(visibility: false);
			return;
		}
		view.SetUiActive(visibility: true);
		SkillPointDisplayData data = points[index];
		view.Refresh(data);
		if (full > 0)
		{
			view.SetOffsetX((float)data.EnergyNode / (float)full * barWidth);
		}
	}

	public void RefreshTurn()
	{
		if (Presenter != null)
		{
			RefreshTurn(Presenter.RemainingTurns);
		}
	}

	public void RefreshTurn(int remainingTurns)
	{
		if (Presenter != null)
		{
			EMatchThreeTextId value = EMatchThreeTextId.RemainingTurns;
			if (remainingTurns <= 5)
			{
				value = EMatchThreeTextId.RemainingTurnsWarning;
			}
			LguiUtil.Instance.TrySetLocalTextNew(GetText(6), value.ToEnumString(), new _003C_003Ez__ReadOnlyArray<object>(new object[2] { remainingTurns, Presenter.MaxTurns }));
		}
	}

	public void PlayTurnDelta(int delta)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PlayTurnDeltaAsync(delta));
	}

	[AsyncStateMachine(typeof(_003CPlayTurnDeltaAsync_003Ed__84))]
	public UniTask PlayTurnDeltaAsync(int delta)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTurnDeltaAsync_003Ed__84 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.delta = delta;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTurnDeltaAsync_003Ed__84>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowEnvTipsAsync_003Ed__86))]
	public UniTask ShowEnvTipsAsync(string textId, int remainingRounds, int generateCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CShowEnvTipsAsync_003Ed__86 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.textId = textId;
		obj.remainingRounds = remainingRounds;
		obj.generateCount = generateCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowEnvTipsAsync_003Ed__86>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideEnvTipsAsync_003Ed__87))]
	public UniTask HideEnvTipsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHideEnvTipsAsync_003Ed__87 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideEnvTipsAsync_003Ed__87>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowSkillTipsAsync_003Ed__89))]
	public UniTask ShowSkillTipsAsync(string? icon, string? nameKey)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowSkillTipsAsync_003Ed__89 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.icon = icon;
		obj.nameKey = nameKey;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowSkillTipsAsync_003Ed__89>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideSkillTipsAsync_003Ed__90))]
	public UniTask HideSkillTipsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHideSkillTipsAsync_003Ed__90 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideSkillTipsAsync_003Ed__90>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowScorePopAsync_003Ed__94))]
	public UniTask ShowScorePopAsync(int score)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowScorePopAsync_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.score = score;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowScorePopAsync_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowGradePopAsync_003Ed__95))]
	public UniTask ShowGradePopAsync(int score)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowGradePopAsync_003Ed__95 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.score = score;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowGradePopAsync_003Ed__95>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideScoreAndGradeAsync_003Ed__96))]
	public UniTask HideScoreAndGradeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHideScoreAndGradeAsync_003Ed__96 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideScoreAndGradeAsync_003Ed__96>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool RaiseSwap(GridPosition a, GridPosition b)
	{
		return Presenter?.RequestSwap(a, b) ?? false;
	}

	private void OnSwapPieceInput(ELGUINavigationDirection direction)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		TrySwapFocusedPiece(direction);
	}

	private bool TrySwapFocusedPiece(ELGUINavigationDirection direction)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected I4, but got Unknown
		if (!BoardNavigationInputBlocked)
		{
			MatchThreePresenter? presenter = Presenter;
			if (presenter != null && presenter.CanFocusBoard() && Pieces != null)
			{
				TsUiNavigationBehaviorListener? currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
				AActor val = ((currentNavigationFocusListener != null) ? ((UActorComponent)currentNavigationFocusListener).GetOwner() : null);
				if (val == null)
				{
					return false;
				}
				GridPosition gridPosition = default;
				bool flag = false;
				for (int i = 0; i < 7; i++)
				{
					if (flag)
					{
						break;
					}
					for (int j = 0; j < 8; j++)
					{
						if (Pieces[i * 8 + j]?.GetRootActor() == val)
						{
							gridPosition = new GridPosition(i, j);
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					return false;
				}
				int num = gridPosition.Row;
				int num2 = gridPosition.Col;
				switch (direction - 1)
				{
				case 2:
					num--;
					break;
				case 3:
					num++;
					break;
				case 0:
					num2--;
					break;
				case 1:
					num2++;
					break;
				default:
					return false;
				}
				if (!Presenter.Board.InBounds(num, num2))
				{
					return false;
				}
				GridPosition gridPosition2 = new GridPosition(num, num2);
				if (!CanSwap(gridPosition) || !CanSwap(gridPosition2))
				{
					return false;
				}
				if (!RaiseSwap(gridPosition, gridPosition2))
				{
					return false;
				}
				PendingNavigationRestoreSource = gridPosition;
				PendingNavigationRestoreTarget = gridPosition2;
				UiNavigationNewController.Instance.SwitchNavigationFocus(null);
				return true;
			}
		}
		return false;
	}

	private void RestoreSwapNavigationFocus()
	{
		GridPosition? pendingNavigationRestoreSource = PendingNavigationRestoreSource;
		GridPosition? pendingNavigationRestoreTarget = PendingNavigationRestoreTarget;
		ClearPendingNavigationRestore();
		if (pendingNavigationRestoreSource.HasValue && pendingNavigationRestoreTarget.HasValue && Presenter != null && !Presenter.IsGameOver && Pieces != null)
		{
			GridPosition pos = (Presenter.LastSwapAccepted ? pendingNavigationRestoreTarget.Value : pendingNavigationRestoreSource.Value);
			UUIItem val = GetPiece(pos)?.GetRootItem();
			if (val != null && ((UnrealObject)val).IsValid())
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(val, checkDirty: true, waitListenerActive: true, suppressDefaultFind: true);
			}
		}
	}

	private void ClearPendingNavigationRestore()
	{
		PendingNavigationRestoreSource = null;
		PendingNavigationRestoreTarget = null;
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (Info.Instance.IsInGamepad())
		{
			MatchThreePresenter? presenter = Presenter;
			if (presenter != null && presenter.CanFocusBoard())
			{
				FocusBoardDefaultListener();
			}
		}
	}

	private TsUiNavigationBehaviorListener? UpdateBoardDefaultListener()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (Pieces == null)
		{
			return null;
		}
		UUIItem val = Pieces[0]?.GetRootItem();
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		AActor owner = ((UActorComponent)val).GetOwner();
		if (!(((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener) || !((UnrealObject)tsUiNavigationBehaviorListener).IsValid())
		{
			return null;
		}
		NavigationGroup navigationGroup = tsUiNavigationBehaviorListener.GetNavigationGroup();
		if (navigationGroup == null)
		{
			return null;
		}
		navigationGroup.DefaultListener = tsUiNavigationBehaviorListener;
		if (navigationGroup.SelectableMemory)
		{
			navigationGroup.LastSelectListener = tsUiNavigationBehaviorListener;
		}
		return tsUiNavigationBehaviorListener;
	}

	public void FocusBoardDefaultListener()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (!BoardNavigationInputBlocked && !IsDestroyOrDestroying && Presenter != null && !Presenter.IsGameOver && Info.Instance.IsInGamepad())
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = UpdateBoardDefaultListener();
			UUIItem val = ((tsUiNavigationBehaviorListener != null) ? ((ULGUIBehaviour)tsUiNavigationBehaviorListener).RootUIComp.Get() : null);
			UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
			if (val != null && ((UnrealObject)val).IsValid() && tsUiNavigationBehaviorListener?.PanelConfig?.ViewHandle == currentViewHandle)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(val, checkDirty: false, waitListenerActive: true, suppressDefaultFind: true);
			}
		}
	}

	private void OnPiecePressed(GridPosition pos)
	{
		PressedPos = pos;
		PressedAtMs = Time.Instance.Now;
	}

	private void OnPieceEntered(GridPosition pos)
	{
		if (!PressedPos.HasValue)
		{
			return;
		}
		GridPosition value = PressedPos.Value;
		if (pos.Row != value.Row || pos.Col != value.Col)
		{
			PressedPos = null;
			if (Math.Abs(pos.Row - value.Row) + Math.Abs(pos.Col - value.Col) == 1 && CanSwap(value) && CanSwap(pos))
			{
				RaiseSwap(value, pos);
			}
		}
	}

	private bool CanSwap(GridPosition pos)
	{
		MatchThreePresenter? presenter = Presenter;
		if (presenter == null)
		{
			return false;
		}
		return presenter.Board.GetPiece(pos.Row, pos.Col)?.Has(EPieceCaps.Swappable) == true;
	}

	private void OnPieceReleased()
	{
		if (PressedPos.HasValue)
		{
			GridPosition value = PressedPos.Value;
			PressedPos = null;
			if (Time.Instance.Now - PressedAtMs <= (double)PointerDownThresholdMs)
			{
				OnPieceShortPress(value);
			}
		}
	}

	private void OnPieceShortPress(GridPosition pos)
	{
		Piece piece = Presenter?.Board.GetPiece(pos.Row, pos.Col);
		MatchThreePieceView piece2 = GetPiece(pos);
		if (piece != null && piece2 != null && piece2.Type == piece.Type && piece2.HasPopupInfo())
		{
			MatchThreeGameplayContext context = MatchThreeController.Instance.Context;
			if (context != null)
			{
				ActivityMatchThreeController.Instance.OpenPopupInfoByLevel(context.LevelId, context.RoleId, includeTiles: true, piece2.GetPopupFocusTileId());
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlaySwapAsync_003Ed__115))]
	public UniTask PlaySwapAsync(GridPosition a, GridPosition b)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySwapAsync_003Ed__115 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.a = a;
		obj.b = b;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySwapAsync_003Ed__115>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySwapFailAsync_003Ed__116))]
	public UniTask PlaySwapFailAsync(GridPosition a, GridPosition b)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySwapFailAsync_003Ed__116 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.a = a;
		obj.b = b;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySwapFailAsync_003Ed__116>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CClearPieceAsync_003Ed__117))]
	public UniTask ClearPieceAsync(PieceClearEvent ev, int delayMs, Action? onTrailLanded, Action? onVacated, Action? onUltimateFullUp = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CClearPieceAsync_003Ed__117 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ev = ev;
		obj.delayMs = delayMs;
		obj.onTrailLanded = onTrailLanded;
		obj.onVacated = onVacated;
		obj.onUltimateFullUp = onUltimateFullUp;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearPieceAsync_003Ed__117>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayPieceHitAsync_003Ed__118))]
	public UniTask PlayPieceHitAsync(MatchThreePieceView? piece, PieceHitEvent ev, Action? onStarted, Action? onTrailLanded = null, int trailArriveDelayMs = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPieceHitAsync_003Ed__118 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.piece = piece;
		obj.ev = ev;
		obj.onStarted = onStarted;
		obj.onTrailLanded = onTrailLanded;
		obj.trailArriveDelayMs = trailArriveDelayMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPieceHitAsync_003Ed__118>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayDirectedTrailAsync_003Ed__119))]
	private UniTask PlayDirectedTrailAsync(GridPosition origin, GridPosition target, EDirectedTrailType trailType, int arriveDelayMs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDirectedTrailAsync_003Ed__119 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.origin = origin;
		obj.target = target;
		obj.trailType = trailType;
		obj.arriveDelayMs = arriveDelayMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDirectedTrailAsync_003Ed__119>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static UniTask DelayAsync(int ms)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (ms > 0)
		{
			return DelayCoreAsync(ms);
		}
		return UniTask.CompletedTask;
	}

	[AsyncStateMachine(typeof(_003CDelayCoreAsync_003Ed__121))]
	private static UniTask DelayCoreAsync(int ms)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDelayCoreAsync_003Ed__121 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.ms = ms;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDelayCoreAsync_003Ed__121>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFlushSpawnsAsync_003Ed__123))]
	public UniTask FlushSpawnsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFlushSpawnsAsync_003Ed__123 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFlushSpawnsAsync_003Ed__123>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static int CellIdx(GridPosition pos)
	{
		return pos.Row * 8 + pos.Col;
	}

	private MatchThreePieceView? FindSpawn(GridPosition pos)
	{
		int num = CellIdx(pos);
		for (int i = 0; i < SpawnTargets.Count; i++)
		{
			if (SpawnTargets[i].Cell == num)
			{
				return SpawnTargets[i].View;
			}
		}
		return null;
	}

	public void CaptureClearTargets(IReadOnlyList<PieceClearEvent> clears)
	{
		Array.Clear(ClearTargets, 0, ClearTargets.Length);
		for (int i = 0; i < clears.Count; i++)
		{
			GridPosition pos = clears[i].Pos;
			MatchThreePieceView piece = GetPiece(pos);
			ClearTargets[CellIdx(pos)] = piece;
			SetPiece(pos, null);
			NotifyIfGuideFocusedCleared(piece);
		}
	}

	[AsyncStateMachine(typeof(_003CPrepareSpawnsAsync_003Ed__130))]
	public UniTask PrepareSpawnsAsync(IReadOnlyList<PieceClearEvent> clears)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareSpawnsAsync_003Ed__130 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.clears = clears;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareSpawnsAsync_003Ed__130>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareOneSpawnAsync_003Ed__131))]
	private UniTask PrepareOneSpawnAsync(PieceClearEvent ev)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareOneSpawnAsync_003Ed__131 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ev = ev;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareOneSpawnAsync_003Ed__131>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTransformPieceAsync_003Ed__132))]
	public UniTask TransformPieceAsync(GridPosition pos, EPieceType type, Piece piece)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CTransformPieceAsync_003Ed__132 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pos = pos;
		obj.type = type;
		obj.piece = piece;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTransformPieceAsync_003Ed__132>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask AttachPieceComponentsAsync(GridPosition pos, Piece piece)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		MatchThreePieceView piece2 = GetPiece(pos);
		if (piece2 == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("Pos", $"({pos.Row},{pos.Col})");
			instance.Error((ELogModule)349, (ELogAuthor)88, "[View.AttachPieceComponentsAsync] 挂组件目标格无单元", new ReadOnlySpan<(string, object)>(in reference));
			return UniTask.CompletedTask;
		}
		return piece2.RefreshPieceStateAsync(piece);
	}

	public MatchThreePieceView? DetachMovePiece(in PieceMoveEvent first)
	{
		if (first.FromRow < 0)
		{
			return null;
		}
		GridPosition pos = new GridPosition(first.FromRow, first.FromCol);
		MatchThreePieceView? piece = GetPiece(pos);
		SetPiece(pos, null);
		return piece;
	}

	public void BuildFallDurations(List<PieceMoveEvent> moves)
	{
		Array.Clear(FallDurations, 0, FallDurations.Length);
		int num = 0;
		for (int i = 1; i <= moves.Count; i++)
		{
			if (i >= moves.Count || moves[i].Piece != moves[num].Piece)
			{
				int toCol = moves[i - 1].ToCol;
				float num2 = MatchThreePieceView.FallFlightDuration(TripArcLength(moves, num, i - num), CellStepY);
				if (num2 > FallDurations[toCol])
				{
					FallDurations[toCol] = num2;
				}
				num = i;
			}
		}
	}

	private float TripArcLength(List<PieceMoveEvent> moves, int start, int count)
	{
		float num = 0f;
		for (int i = 0; i < count; i++)
		{
			PieceMoveEvent pieceMoveEvent = moves[start + i];
			float num2 = (float)(pieceMoveEvent.ToCol - pieceMoveEvent.FromCol) * CellStepX;
			float num3 = (float)(pieceMoveEvent.ToRow - pieceMoveEvent.FromRow) * CellStepY;
			num += (float)Math.Sqrt(num2 * num2 + num3 * num3);
		}
		return num;
	}

	[AsyncStateMachine(typeof(_003CPlayMoveTripAsync_003Ed__137))]
	public UniTask PlayMoveTripAsync(List<PieceMoveEvent> moves, int start, int count, MatchThreePieceView? view, Action? onFallStarted)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMoveTripAsync_003Ed__137 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.moves = moves;
		obj.start = start;
		obj.count = count;
		obj.view = view;
		obj.onFallStarted = onFallStarted;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMoveTripAsync_003Ed__137>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CaptureHitTargets(List<PieceHitEvent> hits, List<MatchThreePieceView?> targets)
	{
		targets.Clear();
		for (int i = 0; i < hits.Count; i++)
		{
			targets.Add(GetPiece(hits[i].Pos));
		}
	}

	[AsyncStateMachine(typeof(_003CFlushEnergyTrailsAsync_003Ed__144))]
	public UniTask FlushEnergyTrailsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFlushEnergyTrailsAsync_003Ed__144 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFlushEnergyTrailsAsync_003Ed__144>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFlushRecycleTrailsAsync_003Ed__145))]
	public UniTask FlushRecycleTrailsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFlushRecycleTrailsAsync_003Ed__145 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFlushRecycleTrailsAsync_003Ed__145>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void DiscardEnergyTrails()
	{
		TrailGeneration++;
		PendingEnergyTrails.Clear();
		PendingRecycleTrails.Clear();
		TrailsInFlight = 0;
	}

	private void DiscardRecolorPresentation()
	{
		RecolorGeneration++;
	}

	[AsyncStateMachine(typeof(_003CPlayEnergyTrailAsync_003Ed__148))]
	private UniTask PlayEnergyTrailAsync(GridPosition origin, int energy)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEnergyTrailAsync_003Ed__148 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.origin = origin;
		obj.energy = energy;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEnergyTrailAsync_003Ed__148>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySkillTrailAsync_003Ed__149))]
	public UniTask PlaySkillTrailAsync(GridPosition target, ESkillTrailType type, int arriveDelayMs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySkillTrailAsync_003Ed__149 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.target = target;
		obj.type = type;
		obj.arriveDelayMs = arriveDelayMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySkillTrailAsync_003Ed__149>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayPieceRecolorAsync_003Ed__150))]
	public UniTask PlayPieceRecolorAsync(PieceRecolorEvent recolorEvent, int delayMs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPieceRecolorAsync_003Ed__150 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.recolorEvent = recolorEvent;
		obj.delayMs = delayMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPieceRecolorAsync_003Ed__150>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitializeRoleSkillPresentation()
	{
		UUIItem item = GetItem(26);
		if (item != null)
		{
			AllureSkillPlayer = new UiSequencePlayer(item);
			AActor owner = ((UActorComponent)item).GetOwner();
			AllureSkillActor = (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
			AUIBaseActor? allureSkillActor = AllureSkillActor;
			if (allureSkillActor != null)
			{
				allureSkillActor.OnSequencePlayEvent.Bind((Action<string, string>)OnAllureSkillSequenceEvent);
			}
		}
		UUIItem item2 = GetItem(21);
		if (item2 != null)
		{
			ChainSkillPlayer = new UiSequencePlayer(item2);
			AActor owner2 = ((UActorComponent)item2).GetOwner();
			ChainSkillActor = (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null);
			AUIBaseActor? chainSkillActor = ChainSkillActor;
			if (chainSkillActor != null)
			{
				chainSkillActor.OnSequencePlayEvent.Bind((Action<string, string>)OnChainSkillSequenceEvent);
			}
		}
	}

	private void OnAllureSkillSequenceEvent(string sequenceName, string eventName)
	{
		OnRoleSkillSequenceEvent(ESkillCastEffect.Allure, sequenceName, eventName);
	}

	private void OnChainSkillSequenceEvent(string sequenceName, string eventName)
	{
		OnRoleSkillSequenceEvent(ESkillCastEffect.Chain, sequenceName, eventName);
	}

	private void OnRoleSkillSequenceEvent(ESkillCastEffect effect, string sequenceName, string eventName)
	{
		if (effect == ActiveSmallSkillEffect && SmallSkillSequenceGate != null && !(sequenceName != EMatchThreeSkillSequence.Small.ToEnumString()) && !(eventName != EMatchThreeSkillSequenceEvent.Up.ToEnumString()))
		{
			SmallSkillUpReceived = true;
			SmallSkillSequenceGate.TrySetResult();
		}
	}

	public UniTask PlaySkillCastEffectAsync(ESkillCastEffect effect, bool isUltimate)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		UiSequencePlayer roleSkillPlayer = GetRoleSkillPlayer(effect);
		UUIItem roleSkillPanel = GetRoleSkillPanel(effect);
		if (roleSkillPlayer == null || roleSkillPanel == null)
		{
			if (effect != ESkillCastEffect.None)
			{
				EMatchThreeSkillSequence value = ((!isUltimate) ? EMatchThreeSkillSequence.Small : EMatchThreeSkillSequence.Ultimate);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Effect", effect);
				buffer[1] = ("Sequence", value.ToEnumString());
				instance.Error((ELogModule)349, (ELogAuthor)118, "[PlaySkillCastEffectAsync] 角色技能表现节点未初始化，兜底放行后续技能表现", (ReadOnlySpan<(string, object)>)buffer);
			}
			return UniTask.CompletedTask;
		}
		RoleSkillSequenceVersion++;
		int roleSkillSequenceVersion = RoleSkillSequenceVersion;
		ReleaseSmallSkillSequenceGate();
		StopRoleSkillSequences();
		HideOtherRoleSkillPanel(effect);
		if (isUltimate)
		{
			return PlayUltimateSkillSequenceAsync(roleSkillPlayer, roleSkillPanel, roleSkillSequenceVersion);
		}
		return PlaySmallSkillSequenceAsync(effect, roleSkillPlayer, roleSkillPanel, roleSkillSequenceVersion);
	}

	[AsyncStateMachine(typeof(_003CPlayUltimateSkillSequenceAsync_003Ed__164))]
	private UniTask PlayUltimateSkillSequenceAsync(UiSequencePlayer player, UUIItem panel, int version)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUltimateSkillSequenceAsync_003Ed__164 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.player = player;
		obj.panel = panel;
		obj.version = version;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUltimateSkillSequenceAsync_003Ed__164>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySmallSkillSequenceAsync_003Ed__165))]
	private UniTask PlaySmallSkillSequenceAsync(ESkillCastEffect effect, UiSequencePlayer player, UUIItem panel, int version)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySmallSkillSequenceAsync_003Ed__165 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.effect = effect;
		obj.player = player;
		obj.panel = panel;
		obj.version = version;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySmallSkillSequenceAsync_003Ed__165>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CObserveSmallSkillSequenceCompletionAsync_003Ed__166))]
	private UniTask ObserveSmallSkillSequenceCompletionAsync(ESkillCastEffect effect, UUIItem panel, string sequenceName, int version, UniTask sequenceTask)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CObserveSmallSkillSequenceCompletionAsync_003Ed__166 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.effect = effect;
		obj.panel = panel;
		obj.sequenceName = sequenceName;
		obj.version = version;
		obj.sequenceTask = sequenceTask;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CObserveSmallSkillSequenceCompletionAsync_003Ed__166>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UiSequencePlayer? GetRoleSkillPlayer(ESkillCastEffect effect)
	{
		return effect switch
		{
			ESkillCastEffect.Allure => AllureSkillPlayer, 
			ESkillCastEffect.Chain => ChainSkillPlayer, 
			_ => null, 
		};
	}

	private UUIItem? GetRoleSkillPanel(ESkillCastEffect effect)
	{
		return effect switch
		{
			ESkillCastEffect.Allure => GetItem(26), 
			ESkillCastEffect.Chain => GetItem(21), 
			_ => (UUIItem?)null, 
		};
	}

	private void HideOtherRoleSkillPanel(ESkillCastEffect effect)
	{
		if (effect != ESkillCastEffect.Allure)
		{
			UUIItem? item = GetItem(26);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		if (effect != ESkillCastEffect.Chain)
		{
			UUIItem? item2 = GetItem(21);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	private void ReleaseSmallSkillSequenceGate()
	{
		UniTaskCompletionSource? smallSkillSequenceGate = SmallSkillSequenceGate;
		SmallSkillSequenceGate = null;
		ActiveSmallSkillEffect = ESkillCastEffect.None;
		if (smallSkillSequenceGate != null)
		{
			smallSkillSequenceGate.TrySetResult();
		}
	}

	private void StopRoleSkillSequences()
	{
		UiSequencePlayer? allureSkillPlayer = AllureSkillPlayer;
		if (allureSkillPlayer != null && allureSkillPlayer.IsInSequence())
		{
			AllureSkillPlayer.StopPrevSequence(needEvent: false);
		}
		UiSequencePlayer? chainSkillPlayer = ChainSkillPlayer;
		if (chainSkillPlayer != null && chainSkillPlayer.IsInSequence())
		{
			ChainSkillPlayer.StopPrevSequence(needEvent: false);
		}
	}

	private void ResetRoleSkillPresentation()
	{
		RoleSkillSequenceVersion++;
		ReleaseSmallSkillSequenceGate();
		StopRoleSkillSequences();
		UUIItem? item = GetItem(26);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(21);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void ClearRoleSkillPresentation()
	{
		ResetRoleSkillPresentation();
		AUIBaseActor? allureSkillActor = AllureSkillActor;
		if (allureSkillActor != null)
		{
			((FScriptDelegate)allureSkillActor.OnSequencePlayEvent).Unbind();
		}
		AUIBaseActor? chainSkillActor = ChainSkillActor;
		if (chainSkillActor != null)
		{
			((FScriptDelegate)chainSkillActor.OnSequencePlayEvent).Unbind();
		}
		AllureSkillActor = null;
		ChainSkillActor = null;
		AllureSkillPlayer?.Clear();
		ChainSkillPlayer?.Clear();
		AllureSkillPlayer = null;
		ChainSkillPlayer = null;
	}

	[AsyncStateMachine(typeof(_003CPlayMechanicTrailAsync_003Ed__174))]
	public UniTask PlayMechanicTrailAsync(int envId, GridPosition target, EPieceType mechanicType, int delayMs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMechanicTrailAsync_003Ed__174 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.envId = envId;
		obj.target = target;
		obj.delayMs = delayMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMechanicTrailAsync_003Ed__174>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UUIItem? FindMechanicItem(int envId)
	{
		if (MechanicsLayout == null)
		{
			return null;
		}
		IReadOnlyList<MechanicDisplayData> datas = MechanicsLayout.GetDatas();
		for (int i = 0; i < datas.Count; i++)
		{
			if (datas[i].EnvId == envId)
			{
				return MechanicsLayout.GetItemByIndex(i);
			}
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CAcquireTrailAsync_003Ed__176))]
	private UniTask<MatchThreeTrailEffectView> AcquireTrailAsync(Stack<MatchThreeTrailEffectView> pool, string resourceId, UCurveFloat? curveX = null, UCurveFloat? curveY = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CAcquireTrailAsync_003Ed__176 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MatchThreeTrailEffectView>.Create();
		obj._003C_003E4__this = this;
		obj.pool = pool;
		obj.resourceId = resourceId;
		obj.curveX = curveX;
		obj.curveY = curveY;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAcquireTrailAsync_003Ed__176>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void BindTrailBoard(MatchThreeTrailEffectView trail)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(3);
		UUIItem val = ((item != null) ? item.GetParentAsUIItem() : null);
		if (item != null && val != null)
		{
			FVector lGUISpaceAbsolutePosition = val.GetLGUISpaceAbsolutePosition();
			FVector relativeLocation = ((USceneComponent)item).RelativeLocation;
			FVector2D pivot = item.GetPivot();
			trail.BindBoard(lGUISpaceAbsolutePosition.X + relativeLocation.X - item.GetAnchorOffsetX() + (0.5f - pivot.X) * item.GetWidth(), lGUISpaceAbsolutePosition.Y + relativeLocation.Y - item.GetAnchorOffsetY() + (0.5f - pivot.Y) * item.GetHeight(), CellStepX, CellStepY);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayReshuffleAsync_003Ed__178))]
	public UniTask PlayReshuffleAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayReshuffleAsync_003Ed__178 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayReshuffleAsync_003Ed__178>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CResetForRestartAsync_003Ed__179))]
	public UniTask<bool> ResetForRestartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CResetForRestartAsync_003Ed__179 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetForRestartAsync_003Ed__179>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PrepareBoardRefresh(bool clearPendingNavigationRestore)
	{
		if (clearPendingNavigationRestore)
		{
			ClearPendingNavigationRestore();
		}
		SetBoardNavigationInputBlocked(blocked: true);
	}

	[AsyncStateMachine(typeof(_003CRefreshBoardAsync_003Ed__183))]
	private UniTask<bool> RefreshBoardAsync(bool showReshuffleTips)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBoardAsync_003Ed__183 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.showReshuffleTips = showReshuffleTips;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBoardAsync_003Ed__183>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayRestartCleanCellAsync_003Ed__184))]
	private UniTask PlayRestartCleanCellAsync(GridPosition pos, Piece? piece, int generation, UniTask abortTask)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRestartCleanCellAsync_003Ed__184 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pos = pos;
		obj.piece = piece;
		obj.generation = generation;
		obj.abortTask = abortTask;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRestartCleanCellAsync_003Ed__184>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayRecycleTrailAsync_003Ed__185))]
	private UniTask PlayRecycleTrailAsync(GridPosition origin, ERecycleTrailType trailType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRecycleTrailAsync_003Ed__185 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.origin = origin;
		obj.trailType = trailType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRecycleTrailAsync_003Ed__185>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CReconcileBoardAsync_003Ed__186))]
	public UniTask ReconcileBoardAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CReconcileBoardAsync_003Ed__186 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReconcileBoardAsync_003Ed__186>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private MatchThreePieceView? GetPiece(GridPosition pos)
	{
		MatchThreePieceView?[]? pieces = Pieces;
		if (pieces == null)
		{
			return null;
		}
		return pieces[CellIdx(pos)];
	}

	private void SetPiece(GridPosition pos, MatchThreePieceView? piece)
	{
		if (Pieces != null)
		{
			Pieces[CellIdx(pos)] = piece;
		}
	}

	private void AppendNormalPrewarm(List<UniTask> promises)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 112; i++)
		{
			promises.Add(PrewarmNormalAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CPrewarmNormalAsync_003Ed__191))]
	private UniTask PrewarmNormalAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrewarmNormalAsync_003Ed__191 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrewarmNormalAsync_003Ed__191>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAcquirePieceAsync_003Ed__192))]
	private UniTask<MatchThreePieceView?> AcquirePieceAsync(GridPosition pos, EPieceType type, bool boardRefresh = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CAcquirePieceAsync_003Ed__192 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MatchThreePieceView>.Create();
		obj._003C_003E4__this = this;
		obj.pos = pos;
		obj.type = type;
		obj.boardRefresh = boardRefresh;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAcquirePieceAsync_003Ed__192>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RecyclePiece(MatchThreePieceView view)
	{
		if (GuideFocusedPiece == view)
		{
			GuideFocusedPiece = null;
		}
		view.RecycleToPool();
		PoolOf(view.PrefabId).Push(view);
	}

	private Stack<MatchThreePieceView> PoolOf(string prefabId)
	{
		if (!PiecePools.TryGetValue(prefabId, out Stack<MatchThreePieceView> value))
		{
			value = new Stack<MatchThreePieceView>();
			PiecePools[prefabId] = value;
		}
		return value;
	}

	protected override void OnBeforeDestroy()
	{
		SetBoardNavigationInputBlocked(blocked: false);
		ClearPendingNavigationRestore();
		RestartCleanGeneration++;
		UniTaskCompletionSource? restartCleanAbortSource = RestartCleanAbortSource;
		if (restartCleanAbortSource != null)
		{
			restartCleanAbortSource.TrySetResult();
		}
		RestartCleanAbortSource = null;
		PauseHint();
		DiscardEnergyTrails();
		TurnPopupPlayer?.Clear();
		TurnPopupPlayer = null;
		DiscardRecolorPresentation();
		ClearRoleSkillPresentation();
		ClearRoleSpine();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		EPieceComponentType[] array = ParseComponentTypes(configParams);
		if (array.Length == 0 || Presenter == null)
		{
			return null;
		}
		GridPosition? gridPosition = Presenter.Board.FindFirstPieceWithComponentTypes(array);
		if (!gridPosition.HasValue)
		{
			return null;
		}
		MatchThreePieceView piece = GetPiece(gridPosition.Value);
		UUIItem val = piece?.GetRootItem();
		if (val == null)
		{
			return null;
		}
		GuideFocusedPiece = piece;
		return new UUIItem[2] { val, val };
	}

	private void NotifyIfGuideFocusedCleared(MatchThreePieceView? piece)
	{
		if (piece != null && GuideFocusedPiece == piece)
		{
			GuideFocusedPiece = null;
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "MatchThreeGuideFocusPieceCleared");
		}
	}

	private static EPieceComponentType[] ParseComponentTypes(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return Array.Empty<EPieceComponentType>();
		}
		List<EPieceComponentType> list = new List<EPieceComponentType>(configParams.Length);
		for (int i = 0; i < configParams.Length; i++)
		{
			if (int.TryParse(configParams[i], out var result))
			{
				list.Add((EPieceComponentType)result);
			}
		}
		return list.ToArray();
	}
}
