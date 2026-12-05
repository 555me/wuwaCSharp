using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreePieceView : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApplyRestartCleanPieceAsync_003Ed__102 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePieceView _003C_003E4__this;

		public Piece piece;

		public int version;

		public UniTaskCompletionSource gate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceView matchThreePieceView = _003C_003E4__this;
			try
			{
				_ = 1;
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_009a;
					}
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0116;
					}
					matchThreePieceView.SetPieceContentVisible(visible: false);
					UniTask val2;
					if (piece != null)
					{
						val2 = matchThreePieceView.SetTypeForBoardRefreshAsync(piece.Type);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyRestartCleanPieceAsync_003Ed__102>(ref val, ref this);
							return;
						}
						goto IL_009a;
					}
					matchThreePieceView.RefreshPieceState(null);
					goto end_IL_0013;
					IL_0116:
					val.GetResult();
					if (version == matchThreePieceView.RestartCleanVersion && !matchThreePieceView.IsDestroyOrDestroying)
					{
					}
					goto end_IL_0013;
					IL_009a:
					val.GetResult();
					if (version == matchThreePieceView.RestartCleanVersion && !matchThreePieceView.IsDestroyOrDestroying)
					{
						val2 = matchThreePieceView.RefreshPieceStateAsync(piece);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyRestartCleanPieceAsync_003Ed__102>(ref val, ref this);
							return;
						}
						goto IL_0116;
					}
					end_IL_0013:;
				}
				finally
				{
					if (num < 0)
					{
						gate.TrySetResult();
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
	private struct _003CMountAdditionAsync_003Ed__89 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePieceAdditionView panel;

		public EMatchThreeResourceId prefabId;

		public MatchThreePieceView _003C_003E4__this;

		public EPieceViewComponent uiParent;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceView matchThreePieceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = panel.CreateThenShowByResourceIdAsync(prefabId.ToEnumString(), matchThreePieceView.GetItem((int)uiParent));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMountAdditionAsync_003Ed__89>(ref val2, ref this);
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
				if (!matchThreePieceView.ActiveAdditions.Contains(prefabId))
				{
					HideAddition(panel);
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
	private struct _003CMountItemViewAsync_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePieceItemView itemView;

		public string prefabId;

		public MatchThreePieceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceView matchThreePieceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = itemView.CreateThenShowByResourceIdAsync(prefabId, matchThreePieceView.GetItem(1));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMountItemViewAsync_003Ed__75>(ref val2, ref this);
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
				if (matchThreePieceView.ItemView != itemView)
				{
					UUIItem? rootItem = itemView.GetRootItem();
					if (rootItem != null)
					{
						rootItem.SetUIActive(false);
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
	private struct _003COnBeforeStartAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePieceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceView matchThreePieceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					matchThreePieceView.SequencePlayer = new UiSequencePlayer(matchThreePieceView.RootItem);
					matchThreePieceView.SequencePlayer.BindOnEndSequenceEvent(matchThreePieceView.OnSequenceEnd);
					AActor owner = ((UActorComponent)matchThreePieceView.RootItem).GetOwner();
					matchThreePieceView.SequenceActor = (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
					AUIBaseActor? sequenceActor = matchThreePieceView.SequenceActor;
					if (sequenceActor != null)
					{
						sequenceActor.OnSequencePlayEvent.Bind((Action<string, string>)matchThreePieceView.OnRootSequencePlayEvent);
					}
					matchThreePieceView.SetLocationByRowCol(matchThreePieceView.Pos.Row, matchThreePieceView.Pos.Col);
					if (matchThreePieceView.SkipInitialVisualReset)
					{
						matchThreePieceView.SetPieceContentVisible(visible: false);
					}
					UniTask val = matchThreePieceView.RefreshAppearanceAsync(matchThreePieceView.SkipInitialVisualReset);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__51>(ref val2, ref this);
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
				if (matchThreePieceView.SkipInitialVisualReset)
				{
					matchThreePieceView.SkipInitialVisualReset = false;
					matchThreePieceView.ResetPieceShellVisualState();
				}
				else
				{
					matchThreePieceView.ResetVisualState();
				}
				matchThreePieceView.BindButtonInput();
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
	private struct _003CPlayClearIceAsync_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EPieceClearReason reason;

		public MatchThreePieceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceView matchThreePieceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				switch (num)
				{
				default:
				{
					EPieceClearReason ePieceClearReason = reason;
					UniTask val2;
					if (ePieceClearReason != EPieceClearReason.SplashedByBomb)
					{
						if (ePieceClearReason == EPieceClearReason.SplashedByCross)
						{
							val2 = matchThreePieceView.PlaySelfAnimAsync("ClearCross");
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearIceAsync_003Ed__94>(ref val, ref this);
								return;
							}
							goto IL_00fa;
						}
						val2 = matchThreePieceView.PlayItemAnimAsync("Close");
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearIceAsync_003Ed__94>(ref val, ref this);
							return;
						}
						break;
					}
					val2 = matchThreePieceView.PlaySelfAnimAsync("ClearBomb");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearIceAsync_003Ed__94>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fa;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00fa:
					val.GetResult();
					goto end_IL_000e;
					IL_0091:
					val.GetResult();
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
	private struct _003CPlayClearNormalAsync_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EPieceClearReason reason;

		public MatchThreePieceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceView matchThreePieceView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					switch (reason)
					{
					case EPieceClearReason.SplashedByBomb:
						break;
					case EPieceClearReason.SplashedByCross:
						goto IL_00b1;
					case EPieceClearReason.BombSelf:
						goto IL_011a;
					default:
						goto IL_0180;
					}
					val2 = matchThreePieceView.PlaySelfAnimAsync("ClearBomb");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearNormalAsync_003Ed__93>(ref val, ref this);
						return;
					}
					goto IL_00a5;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a5;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0177;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0180:
					val2 = matchThreePieceView.PlayItemAnimAsync("Remove");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearNormalAsync_003Ed__93>(ref val, ref this);
						return;
					}
					break;
					IL_00a5:
					val.GetResult();
					goto end_IL_000e;
					IL_011a:
					val2 = matchThreePieceView.PlayItemAnimAsync("Bomb");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearNormalAsync_003Ed__93>(ref val, ref this);
						return;
					}
					goto IL_0177;
					IL_010e:
					val.GetResult();
					goto end_IL_000e;
					IL_0177:
					val.GetResult();
					goto end_IL_000e;
					IL_00b1:
					val2 = matchThreePieceView.PlaySelfAnimAsync("ClearCross");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearNormalAsync_003Ed__93>(ref val, ref this);
						return;
					}
					goto IL_010e;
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
	private struct _003CPlayClearUltimateAsync_003Ed__97 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EPieceClearReason reason;

		public MatchThreePieceView _003C_003E4__this;

		public Action onUltimateFullUp;

		private UniTask _003Cclear_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceView matchThreePieceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
				{
					switch (reason)
					{
					case EPieceClearReason.SplashedByBomb:
					case EPieceClearReason.SplashedByCross:
						break;
					case EPieceClearReason.UltimateAllPassive:
						goto IL_012b;
					case EPieceClearReason.UltimateAllManual:
						goto IL_0197;
					default:
						goto IL_0295;
					}
					UniTask val2 = matchThreePieceView.PlayHitAsync();
					_003Cclear_003E5__2 = matchThreePieceView.PlayItemAnimAsync("Get");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearUltimateAsync_003Ed__97>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011f;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018b;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_020f;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_028c;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02f2;
					}
					IL_0295:
					val3 = matchThreePieceView.PlayItemAnimAsync("Get");
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearUltimateAsync_003Ed__97>(ref val, ref this);
						return;
					}
					goto IL_02f2;
					IL_00c1:
					val.GetResult();
					val = _003Cclear_003E5__2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearUltimateAsync_003Ed__97>(ref val, ref this);
						return;
					}
					goto IL_011f;
					IL_02f2:
					val.GetResult();
					break;
					IL_0197:
					if (matchThreePieceView.ItemView is MatchThreeUltimatePieceItemView matchThreeUltimatePieceItemView && onUltimateFullUp != null)
					{
						val3 = matchThreeUltimatePieceItemView.PlayFullAsync(onUltimateFullUp);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearUltimateAsync_003Ed__97>(ref val, ref this);
							return;
						}
						goto IL_020f;
					}
					onUltimateFullUp?.Invoke();
					val3 = matchThreePieceView.PlayItemAnimAsync("Full");
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearUltimateAsync_003Ed__97>(ref val, ref this);
						return;
					}
					goto IL_028c;
					IL_012b:
					val3 = matchThreePieceView.PlayItemAnimAsync("GetClear");
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClearUltimateAsync_003Ed__97>(ref val, ref this);
						return;
					}
					goto IL_018b;
					IL_011f:
					val.GetResult();
					break;
					IL_018b:
					val.GetResult();
					break;
					IL_020f:
					val.GetResult();
					break;
					IL_028c:
					val.GetResult();
					break;
				}
				_003Cclear_003E5__2 = default;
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
	private struct _003CPlayRecolorAsync_003Ed__105 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePieceView _003C_003E4__this;

		public Piece piece;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceView matchThreePieceView = _003C_003E4__this;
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
						goto IL_00db;
					}
					val2 = matchThreePieceView.PlayItemAnimAsync(EMatchThreePieceSequence.Recolor.ToEnumString());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRecolorAsync_003Ed__105>(ref val, ref this);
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
				val2 = matchThreePieceView.SetTypeAsync(piece.Type);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRecolorAsync_003Ed__105>(ref val, ref this);
					return;
				}
				goto IL_00db;
				IL_00db:
				val.GetResult();
				matchThreePieceView.RefreshPieceState(piece);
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
	private struct _003CPlayRestartCleanAsync_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePieceView _003C_003E4__this;

		public Piece piece;

		private int _003Cversion_003E5__2;

		private UniTaskCompletionSource _003Cgate_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected Obj, but got Unknown
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceView matchThreePieceView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					matchThreePieceView.KillTween();
					matchThreePieceView.StopHint();
					matchThreePieceView.ReleaseRestartCleanRefreshGate();
					_003Cversion_003E5__2 = matchThreePieceView.RestartCleanVersion;
					_003Cgate_003E5__3 = new UniTaskCompletionSource();
					matchThreePieceView.RestartCleanRefreshGate = _003Cgate_003E5__3;
					matchThreePieceView.RestartCleanTargetPiece = piece;
					matchThreePieceView.RestartCleanOnReceived = false;
					string sequence = EMatchThreePieceSequence.Clean.ToEnumString();
					val2 = matchThreePieceView.PlaySelfAnimAsync(sequence);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRestartCleanAsync_003Ed__100>(ref val, ref this);
						return;
					}
					goto IL_00c8;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ad;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0246;
					}
					IL_0246:
					val.GetResult();
					break;
					IL_00c8:
					val.GetResult();
					if (_003Cversion_003E5__2 == matchThreePieceView.RestartCleanVersion && !matchThreePieceView.IsDestroyOrDestroying)
					{
						if (!matchThreePieceView.RestartCleanOnReceived)
						{
							if (matchThreePieceView.Pos.Row == 0 && matchThreePieceView.Pos.Col == 0)
							{
								Log.Instance.Error((ELogModule)346, (ELogAuthor)118, "[PlayRestartCleanAsync] Clean 动画未收到 On 事件，动画结束后兜底刷新棋子", default(ReadOnlySpan<(string, object)>));
							}
							matchThreePieceView.RestartCleanOnReceived = true;
							UniTaskExtensions.Forget(matchThreePieceView.ApplyRestartCleanPieceAsync(piece, _003Cversion_003E5__2, _003Cgate_003E5__3));
						}
						val2 = _003Cgate_003E5__3.Task;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRestartCleanAsync_003Ed__100>(ref val, ref this);
							return;
						}
						goto IL_01ad;
					}
					goto end_IL_000e;
					IL_01ad:
					val.GetResult();
					if (_003Cversion_003E5__2 == matchThreePieceView.RestartCleanVersion && !matchThreePieceView.IsDestroyOrDestroying)
					{
						matchThreePieceView.ResetPieceShellVisualState();
						if (piece == null || matchThreePieceView.ItemView == null)
						{
							break;
						}
						UniTask val3 = matchThreePieceView.ItemView.PlayBoardRefreshAsync();
						matchThreePieceView.SetPieceContentVisible(visible: true);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRestartCleanAsync_003Ed__100>(ref val, ref this);
							return;
						}
						goto IL_0246;
					}
					goto end_IL_000e;
				}
				if (_003Cversion_003E5__2 == matchThreePieceView.RestartCleanVersion)
				{
					matchThreePieceView.RestartCleanRefreshGate = null;
					matchThreePieceView.RestartCleanTargetPiece = null;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cgate_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cgate_003E5__3 = null;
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
	private struct _003CPlaySwapFailAsync_003Ed__113 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePieceView _003C_003E4__this;

		public GridPosition other;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceView matchThreePieceView = _003C_003E4__this;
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
						goto IL_0104;
					}
					val2 = matchThreePieceView.TweenToCellAsync(other.Row, other.Col, 0.2f, (LTweenEase)12);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySwapFailAsync_003Ed__113>(ref val, ref this);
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
				val2 = matchThreePieceView.TweenToCellAsync(matchThreePieceView.Pos.Row, matchThreePieceView.Pos.Col, 0.2f, (LTweenEase)12);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySwapFailAsync_003Ed__113>(ref val, ref this);
					return;
				}
				goto IL_0104;
				IL_0104:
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
	private struct _003CRefreshPieceStateAsync_003Ed__81 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePieceView _003C_003E4__this;

		public Piece piece;

		private List<UniTask>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceView matchThreePieceView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					matchThreePieceView.AdditionShowTasks.Clear();
					matchThreePieceView.RefreshPieceStateCore(piece, matchThreePieceView.AdditionShowTasks);
					_003C_003E7__wrap1 = matchThreePieceView.AdditionShowTasks.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_00a8;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
					IL_00a1:
					val.GetResult();
					goto IL_00a8;
					IL_00a8:
					if (_003C_003E7__wrap1.MoveNext())
					{
						UniTask current = _003C_003E7__wrap1.Current;
						val = current.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPieceStateAsync_003Ed__81>(ref val, ref this);
							return;
						}
						goto IL_00a1;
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
	private struct _003CResetForBoardRefreshAsync_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePieceView _003C_003E4__this;

		public GridPosition pos;

		public EPieceType type;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreePieceView matchThreePieceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					matchThreePieceView.KillTween();
					matchThreePieceView.StopHint();
					matchThreePieceView.Pos = pos;
					matchThreePieceView.Type = type;
					matchThreePieceView.SetLocationByRowCol(pos.Row, pos.Col);
					matchThreePieceView.SetPieceContentVisible(visible: false);
					UUIItem? rootItem = matchThreePieceView.RootItem;
					if (rootItem != null)
					{
						rootItem.SetUIActive(true);
					}
					matchThreePieceView.ResetPieceShellVisualState();
					UniTask val = matchThreePieceView.RefreshAppearanceAsync(skipInitialVisualReset: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetForBoardRefreshAsync_003Ed__70>(ref val2, ref this);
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
	private struct _003CShowAdditionAsync_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreePieceAdditionView panel;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0070;
				}
				if (!panel.IsShowOrShowing)
				{
					val = panel.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowAdditionAsync_003Ed__84>(ref val, ref this);
						return;
					}
					goto IL_0070;
				}
				goto end_IL_0007;
				IL_0070:
				val.GetResult();
				end_IL_0007:;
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

	private GridPosition Pos;

	private MatchThreePieceItemView? ItemView;

	private readonly Dictionary<string, MatchThreePieceItemView> ItemViewCache = new Dictionary<string, MatchThreePieceItemView>();

	private readonly Dictionary<EMatchThreeResourceId, MatchThreePieceAdditionView> AdditionCache = new Dictionary<EMatchThreeResourceId, MatchThreePieceAdditionView>();

	private readonly HashSet<EMatchThreeResourceId> ActiveAdditions = new HashSet<EMatchThreeResourceId>();

	private readonly List<UniTask> AdditionShowTasks = new List<UniTask>();

	private const float SwapDuration = 0.2f;

	private const float FallDurationBase = 0.13f;

	private ULTweener? Tweener;

	private AutoResetUniTaskCompletionSource? Tcs;

	private FLTweenVector2SetterDynamic? MoveSetter;

	private FLTweenFloatSetterDynamic? FallSetter;

	private Action? CompleteAction;

	private Action? FallStarted;

	private UCurveFloat? FallCurve;

	private float FallCurveStart;

	private float FallCurveLand = 1f;

	private float FallCurveEnd = 1f;

	private readonly List<float> WayX = new List<float>();

	private readonly List<float> WayY = new List<float>();

	private readonly List<float> WayDist = new List<float>();

	private float WayTotal;

	private readonly Vector2D TempLocation = Vector2D.Create();

	private float HoldDuration;

	private float FlightDuration = 1f;

	private float BounceDuration;

	private float CellStepX;

	private float CellStepY;

	private UiSequencePlayer? SequencePlayer;

	private AUIBaseActor? SequenceActor;

	private UniTaskCompletionSource? RestartCleanRefreshGate;

	private Piece? RestartCleanTargetPiece;

	private bool RestartCleanOnReceived;

	private int RestartCleanVersion;

	private bool SkipInitialVisualReset;

	private bool Hinting;

	private bool PlayingHint;

	private Action<GridPosition>? PressedCallback;

	private Action<GridPosition>? EnteredCallback;

	private Action? ReleasedCallback;

	public EPieceType Type { get; private set; }

	public string PrefabId { get; private set; } = string.Empty;

	public static float FallFlightDuration(float arcLength, float cellStepY)
	{
		float val = ((cellStepY <= 0f) ? 1f : (arcLength / cellStepY));
		return 0.13f * (float)Math.Sqrt(Math.Max(val, 1f));
	}

	public void SetFallCurve(UCurveFloat? curve, float startTime, float landTime, float endTime)
	{
		FallCurve = curve;
		FallCurveStart = startTime;
		FallCurveLand = landTime;
		FallCurveEnd = endTime;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private void ResetPieceShellVisualState()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetAlpha(1f);
		}
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetAlpha(1f);
		}
		UUIItem? item4 = GetItem(4);
		if (item4 != null)
		{
			item4.SetAlpha(0f);
		}
		UUIItem? item5 = GetItem(5);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
	}

	private void ResetVisualState()
	{
		ResetPieceShellVisualState();
		ItemView?.ResetVisualState();
	}

	public void BindData(GridPosition pos, EPieceType type, bool skipInitialVisualReset = false)
	{
		Pos = pos;
		Type = type;
		SkipInitialVisualReset = skipInitialVisualReset;
	}

	public void BindCellStep(float stepX, float stepY)
	{
		CellStepX = stepX;
		CellStepY = stepY;
	}

	public void BindInput(Action<GridPosition> pressed, Action<GridPosition> entered, Action released)
	{
		PressedCallback = pressed;
		EnteredCallback = entered;
		ReleasedCallback = released;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__51))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StartHint()
	{
		if (!Hinting)
		{
			Hinting = true;
			PlayHintOnce();
		}
	}

	public void StopHint()
	{
		if (Hinting)
		{
			Hinting = false;
			SequencePlayer?.StopSequenceByKey("Tip", needEvent: false, toLastFrame: true);
		}
	}

	private void PlayHintOnce()
	{
		PlayingHint = true;
		SequencePlayer?.PlaySequencePurely("Tip");
		PlayingHint = false;
	}

	private void OnSequenceEnd(string sequenceName)
	{
		if (Hinting && !(sequenceName != "Tip"))
		{
			if (PlayingHint)
			{
				Hinting = false;
				Log.Instance.Error((ELogModule)346, (ELogAuthor)88, "[StartHint] 棋子单元模板上没配 Tip 序列，交换提示不播", new ReadOnlySpan<(string, object)>(("Type", (object)Type)));
			}
			else
			{
				PlayHintOnce();
			}
		}
	}

	private void BindButtonInput()
	{
		UUIButtonComponent button = GetButton(0);
		if (button != null && ((UnrealObject)button).IsValid())
		{
			button.OnPointDownCallBack.Bind((Action)OnPointDown);
			button.OnPointEnterCallBack.Bind((Action)OnPointEnter);
			button.OnPointUpCallBack.Bind((Action)OnPointUp);
			button.OnPointCancelCallBack.Bind((Action)OnPointUp);
		}
	}

	private void OnPointDown()
	{
		PressedCallback?.Invoke(Pos);
	}

	private void OnPointEnter()
	{
		EnteredCallback?.Invoke(Pos);
	}

	private void OnPointUp()
	{
		ReleasedCallback?.Invoke();
	}

	public void SetLocationByRowCol(int row, int col)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(new FVector2D((float)col * CellStepX, (float)(-row) * CellStepY));
		}
	}

	public void SetType(EPieceType type)
	{
		Type = type;
		RefreshAppearance();
	}

	public UniTask SetTypeAsync(EPieceType type)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Type = type;
		return RefreshAppearanceAsync();
	}

	private UniTask SetTypeForBoardRefreshAsync(EPieceType type)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Type = type;
		return RefreshAppearanceAsync(skipInitialVisualReset: true);
	}

	public void ResetForReuse(GridPosition pos, EPieceType type)
	{
		KillTween();
		StopHint();
		Pos = pos;
		Type = type;
		SetLocationByRowCol(pos.Row, pos.Col);
		RefreshAppearance();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		SetPieceContentVisible(visible: true);
		ResetVisualState();
	}

	[AsyncStateMachine(typeof(_003CResetForBoardRefreshAsync_003Ed__70))]
	public UniTask ResetForBoardRefreshAsync(GridPosition pos, EPieceType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CResetForBoardRefreshAsync_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pos = pos;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetForBoardRefreshAsync_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetVisible(bool visible)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(visible);
		}
	}

	public void RecycleToPool()
	{
		KillTween();
		StopHint();
		RefreshPieceState(null);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
	}

	private void RefreshAppearance()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshAppearanceAsync());
	}

	private UniTask RefreshAppearanceAsync(bool skipInitialVisualReset = false)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		string item = MatchThreeGameplayDefine.GetPieceRes(Type).PrefabId;
		if (ItemView != null && PrefabId == item)
		{
			ItemView.SetType(Type);
			return UniTask.CompletedTask;
		}
		MatchThreePieceItemView? itemView = ItemView;
		if (itemView != null)
		{
			UUIItem? rootItem = itemView.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
		}
		PrefabId = item;
		if (ItemViewCache.TryGetValue(item, out MatchThreePieceItemView value))
		{
			ItemView = value;
			UUIItem? rootItem2 = value.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(true);
			}
			value.SetType(Type);
			return UniTask.CompletedTask;
		}
		MatchThreePieceItemView matchThreePieceItemView = CreateItemView(Type);
		matchThreePieceItemView.BindData(Type, skipInitialVisualReset);
		ItemView = matchThreePieceItemView;
		ItemViewCache[item] = matchThreePieceItemView;
		return MountItemViewAsync(matchThreePieceItemView, item);
	}

	[AsyncStateMachine(typeof(_003CMountItemViewAsync_003Ed__75))]
	private UniTask MountItemViewAsync(MatchThreePieceItemView itemView, string prefabId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CMountItemViewAsync_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemView = itemView;
		obj.prefabId = prefabId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMountItemViewAsync_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static MatchThreePieceItemView CreateItemView(EPieceType type)
	{
		switch (type)
		{
		case EPieceType.Charger:
			return new MatchThreeChargerPieceItemView();
		case EPieceType.Ultimate:
			return new MatchThreeUltimatePieceItemView();
		case EPieceType.Hourglass:
		case EPieceType.Ice:
			return new MatchThreePieceItemView();
		default:
			return new MatchThreeNormalPieceItemView();
		}
	}

	public void RefreshPieceState(Piece? piece)
	{
		RefreshPieceStateCore(piece, null);
	}

	public void RefreshLives(int lives)
	{
		ItemView?.RefreshLives(lives);
	}

	public bool HasPopupInfo()
	{
		if (MatchThreeGameplayDefine.NormalPieceTypes.Contains(Type))
		{
			return ActiveAdditions.Count > 0;
		}
		return true;
	}

	public int GetPopupFocusTileId()
	{
		if (ActiveAdditions.Contains(EMatchThreeResourceId.AdditionChain))
		{
			return 1004;
		}
		if (ActiveAdditions.Contains(EMatchThreeResourceId.AdditionCrossClear))
		{
			return 1002;
		}
		if (ActiveAdditions.Contains(EMatchThreeResourceId.AdditionBomb))
		{
			return 1001;
		}
		return Type switch
		{
			EPieceType.Ultimate => 2001, 
			EPieceType.Ice => 2002, 
			EPieceType.Charger => 2003, 
			EPieceType.Hourglass => 2004, 
			_ => 0, 
		};
	}

	[AsyncStateMachine(typeof(_003CRefreshPieceStateAsync_003Ed__81))]
	public UniTask RefreshPieceStateAsync(Piece? piece)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPieceStateAsync_003Ed__81 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.piece = piece;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPieceStateAsync_003Ed__81>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshPieceStateCore(Piece? piece, List<UniTask>? showWaits)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		ActiveAdditions.Clear();
		if (piece != null)
		{
			foreach (IPieceComponent component in piece.Components)
			{
				EPieceComponentType additionType = GetAdditionType(component);
				var (eMatchThreeResourceId, uiParent) = MatchThreeGameplayDefine.GetComponentRes(additionType);
				if (eMatchThreeResourceId.HasValue)
				{
					ActiveAdditions.Add(eMatchThreeResourceId.Value);
					if (AdditionCache.TryGetValue(eMatchThreeResourceId.Value, out MatchThreePieceAdditionView value))
					{
						Collect(ShowAdditionAsync(value), showWaits);
						value.Refresh(piece, component);
						continue;
					}
					MatchThreePieceAdditionView matchThreePieceAdditionView = CreateAdditionView(additionType);
					matchThreePieceAdditionView.Refresh(piece, component);
					AdditionCache[eMatchThreeResourceId.Value] = matchThreePieceAdditionView;
					Collect(MountAdditionAsync(matchThreePieceAdditionView, eMatchThreeResourceId.Value, uiParent), showWaits);
				}
			}
		}
		foreach (KeyValuePair<EMatchThreeResourceId, MatchThreePieceAdditionView> item in AdditionCache)
		{
			if (!ActiveAdditions.Contains(item.Key))
			{
				HideAddition(item.Value);
			}
		}
		ItemView?.RefreshState(piece);
	}

	private static void Collect(UniTask task, List<UniTask>? showWaits)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (showWaits == null)
		{
			UniTaskExtensions.Forget(task);
		}
		else
		{
			showWaits.Add(task);
		}
	}

	[AsyncStateMachine(typeof(_003CShowAdditionAsync_003Ed__84))]
	private static UniTask ShowAdditionAsync(MatchThreePieceAdditionView panel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowAdditionAsync_003Ed__84 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.panel = panel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowAdditionAsync_003Ed__84>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void HideAddition(MatchThreePieceAdditionView panel)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (!panel.IsHideOrHiding)
		{
			UniTaskExtensions.Forget<bool>(panel.HideAsync());
		}
	}

	private void HideAdditionsOnClear()
	{
		foreach (MatchThreePieceAdditionView value in AdditionCache.Values)
		{
			HideAddition(value);
		}
	}

	private static EPieceComponentType GetAdditionType(IPieceComponent comp)
	{
		if (!(comp is BombComponent))
		{
			if (!(comp is CrossClearComponent))
			{
				if (comp is ChainComponent)
				{
					return EPieceComponentType.Chain;
				}
				return (EPieceComponentType)0;
			}
			return EPieceComponentType.CrossClear;
		}
		return EPieceComponentType.Bomb;
	}

	private static MatchThreePieceAdditionView CreateAdditionView(EPieceComponentType type)
	{
		return type switch
		{
			EPieceComponentType.Bomb => new MatchThreeBombAdditionView(), 
			EPieceComponentType.CrossClear => new MatchThreeCrossClearAdditionView(), 
			EPieceComponentType.Chain => new MatchThreeChainAdditionView(), 
			_ => new MatchThreePieceAdditionView(), 
		};
	}

	[AsyncStateMachine(typeof(_003CMountAdditionAsync_003Ed__89))]
	private UniTask MountAdditionAsync(MatchThreePieceAdditionView panel, EMatchThreeResourceId prefabId, EPieceViewComponent uiParent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CMountAdditionAsync_003Ed__89 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.panel = panel;
		obj.prefabId = prefabId;
		obj.uiParent = uiParent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMountAdditionAsync_003Ed__89>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyItemViews()
	{
		foreach (MatchThreePieceItemView value in ItemViewCache.Values)
		{
			value.Destroy();
		}
		ItemViewCache.Clear();
		ItemView = null;
		foreach (MatchThreePieceAdditionView value2 in AdditionCache.Values)
		{
			value2.Destroy();
		}
		AdditionCache.Clear();
	}

	public UniTask PlayClearAsync(EPieceClearReason reason, Action? onUltimateFullUp = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		HideAdditionsOnClear();
		return PlayClearItemAsyncOf(Type, reason, onUltimateFullUp);
	}

	private UniTask PlayClearItemAsyncOf(EPieceType type, EPieceClearReason reason, Action? onUltimateFullUp)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		return type switch
		{
			EPieceType.Ultimate => PlayClearUltimateAsync(reason, onUltimateFullUp), 
			EPieceType.Hourglass => PlayClearHourglassAsync(reason), 
			EPieceType.Charger => PlayClearChargerAsync(reason), 
			EPieceType.Ice => PlayClearIceAsync(reason), 
			_ => PlayClearNormalAsync(reason), 
		};
	}

	[AsyncStateMachine(typeof(_003CPlayClearNormalAsync_003Ed__93))]
	private UniTask PlayClearNormalAsync(EPieceClearReason reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayClearNormalAsync_003Ed__93 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reason = reason;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayClearNormalAsync_003Ed__93>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayClearIceAsync_003Ed__94))]
	private UniTask PlayClearIceAsync(EPieceClearReason reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayClearIceAsync_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reason = reason;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayClearIceAsync_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask PlayClearChargerAsync(EPieceClearReason _)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return PlayItemAnimAsync("Close");
	}

	private UniTask PlayClearHourglassAsync(EPieceClearReason _)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return PlayItemAnimAsync("Close");
	}

	[AsyncStateMachine(typeof(_003CPlayClearUltimateAsync_003Ed__97))]
	private UniTask PlayClearUltimateAsync(EPieceClearReason reason, Action? onUltimateFullUp)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayClearUltimateAsync_003Ed__97 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reason = reason;
		obj.onUltimateFullUp = onUltimateFullUp;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayClearUltimateAsync_003Ed__97>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask PlayHitAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return PlaySelfAnimAsync("ClearClose");
	}

	public UniTask PlaySpawnAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return PlayItemAnimAsync("Start");
	}

	[AsyncStateMachine(typeof(_003CPlayRestartCleanAsync_003Ed__100))]
	public UniTask PlayRestartCleanAsync(Piece? piece)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRestartCleanAsync_003Ed__100 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.piece = piece;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRestartCleanAsync_003Ed__100>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRootSequencePlayEvent(string sequenceName, string eventName)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!(sequenceName != EMatchThreePieceSequence.Clean.ToEnumString()) && !(eventName != "On") && RestartCleanRefreshGate != null && !RestartCleanOnReceived)
		{
			RestartCleanOnReceived = true;
			UniTaskExtensions.Forget(ApplyRestartCleanPieceAsync(RestartCleanTargetPiece, RestartCleanVersion, RestartCleanRefreshGate));
		}
	}

	[AsyncStateMachine(typeof(_003CApplyRestartCleanPieceAsync_003Ed__102))]
	private UniTask ApplyRestartCleanPieceAsync(Piece? piece, int version, UniTaskCompletionSource gate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyRestartCleanPieceAsync_003Ed__102 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.piece = piece;
		obj.version = version;
		obj.gate = gate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyRestartCleanPieceAsync_003Ed__102>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ReleaseRestartCleanRefreshGate()
	{
		RestartCleanVersion++;
		RestartCleanTargetPiece = null;
		RestartCleanOnReceived = false;
		UniTaskCompletionSource? restartCleanRefreshGate = RestartCleanRefreshGate;
		RestartCleanRefreshGate = null;
		if (restartCleanRefreshGate != null)
		{
			restartCleanRefreshGate.TrySetResult();
		}
	}

	private void SetPieceContentVisible(bool visible)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(visible);
		}
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(visible);
		}
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetRaycastTarget(visible);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayRecolorAsync_003Ed__105))]
	public UniTask PlayRecolorAsync(Piece piece)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRecolorAsync_003Ed__105 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.piece = piece;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRecolorAsync_003Ed__105>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask PlaySelfAnimAsync(string sequence)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return SequencePlayer?.PlaySequenceAsync(sequence, new CustomPromise<bool>()) ?? UniTask.CompletedTask;
	}

	private UniTask PlayItemAnimAsync(string sequence)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (ItemView == null)
		{
			return UniTask.CompletedTask;
		}
		return ItemView.PlayAnimAsync(sequence);
	}

	public UniTask PlayFallTripAsync(List<PieceMoveEvent> moves, int start, int count, float flightDuration, Action? onFallStarted)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		PieceMoveEvent pieceMoveEvent = moves[start + count - 1];
		Pos = new GridPosition(pieceMoveEvent.ToRow, pieceMoveEvent.ToCol);
		BuildWaypoints(moves, start, count);
		if (RootItem == null || WayTotal <= 0f)
		{
			SetLocationByRowCol(pieceMoveEvent.ToRow, pieceMoveEvent.ToCol);
			return UniTask.CompletedTask;
		}
		KillTween();
		FallStarted = onFallStarted;
		FlightDuration = ((flightDuration > 0f) ? flightDuration : FallFlightDuration(WayTotal, CellStepY));
		HoldDuration = ((FallCurve != null) ? FallCurveStart : 0f);
		BounceDuration = ((FallCurve != null) ? (FallCurveEnd - FallCurveLand) : 0f);
		float num = HoldDuration + FlightDuration + BounceDuration;
		PieceMoveEvent pieceMoveEvent2 = moves[start];
		SetLocationByRowCol(pieceMoveEvent2.FromRow, pieceMoveEvent2.FromCol);
		if (FallSetter == null)
		{
			FallSetter = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(OnFallProgress));
		}
		Tweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, FallSetter, 0f, 1f, num, 0f, (LTweenEase)0);
		if (Tweener == null)
		{
			FallStarted = null;
			SetLocationByRowCol(pieceMoveEvent.ToRow, pieceMoveEvent.ToCol);
			return UniTask.CompletedTask;
		}
		Tcs = AutoResetUniTaskCompletionSource.Create();
		Tweener.OnCompleteCallBack.Bind((Action)OnTweenComplete);
		return Tcs.Task;
	}

	private void BuildWaypoints(List<PieceMoveEvent> moves, int start, int count)
	{
		WayX.Clear();
		WayY.Clear();
		WayDist.Clear();
		PieceMoveEvent pieceMoveEvent = moves[start];
		WayX.Add((float)pieceMoveEvent.FromCol * CellStepX);
		WayY.Add((float)(-pieceMoveEvent.FromRow) * CellStepY);
		WayDist.Add(0f);
		float num = 0f;
		for (int i = 0; i < count; i++)
		{
			PieceMoveEvent pieceMoveEvent2 = moves[start + i];
			float num2 = (float)pieceMoveEvent2.ToCol * CellStepX;
			float num3 = (float)(-pieceMoveEvent2.ToRow) * CellStepY;
			float num4 = num2 - WayX[i];
			float num5 = num3 - WayY[i];
			num += (float)Math.Sqrt(num4 * num4 + num5 * num5);
			WayX.Add(num2);
			WayY.Add(num3);
			WayDist.Add(num);
		}
		WayTotal = num;
	}

	private float SampleFall(float t)
	{
		if (FallCurve == null)
		{
			return t * t;
		}
		float num = t * (HoldDuration + FlightDuration + BounceDuration);
		if (num <= HoldDuration)
		{
			return 0f;
		}
		num -= HoldDuration;
		if (num < FlightDuration)
		{
			float num2 = num / FlightDuration;
			return FallCurve.GetFloatValue(FallCurveStart + (FallCurveLand - FallCurveStart) * num2);
		}
		if (BounceDuration <= 0f)
		{
			return FallCurve.GetFloatValue(FallCurveLand);
		}
		float num3 = (num - FlightDuration) / BounceDuration;
		return FallCurve.GetFloatValue(FallCurveLand + (FallCurveEnd - FallCurveLand) * ((num3 < 1f) ? num3 : 1f));
	}

	private void OnFallProgress(float t)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		float num = SampleFall(t);
		float num2 = ((num < 1f) ? num : 1f) * WayTotal;
		int num3 = WayDist.Count - 1;
		for (int i = 1; i < WayDist.Count; i++)
		{
			if (num2 <= WayDist[i])
			{
				num3 = i;
				break;
			}
		}
		float num4 = WayDist[num3] - WayDist[num3 - 1];
		float num5 = ((num4 <= 0f) ? 1f : ((num2 - WayDist[num3 - 1]) / num4));
		float num6 = ((num > 1f) ? ((num - 1f) * CellStepY) : 0f);
		TempLocation.Set((double)(WayX[num3 - 1] + (WayX[num3] - WayX[num3 - 1]) * num5), (double)(WayY[num3 - 1] + (WayY[num3] - WayY[num3 - 1]) * num5 - num6));
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(TempLocation.ToUeVector2D(true));
		}
		if (num2 > 0f && FallStarted != null)
		{
			Action? fallStarted = FallStarted;
			FallStarted = null;
			fallStarted();
		}
	}

	public UniTask PlaySwapAsync(GridPosition to)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Pos = to;
		return TweenToCellAsync(to.Row, to.Col, 0.2f, (LTweenEase)12);
	}

	[AsyncStateMachine(typeof(_003CPlaySwapFailAsync_003Ed__113))]
	public UniTask PlaySwapFailAsync(GridPosition other)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySwapFailAsync_003Ed__113 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.other = other;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySwapFailAsync_003Ed__113>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask TweenToCellAsync(int row, int col, float duration, LTweenEase ease)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		KillTween();
		if (RootItem == null)
		{
			SetLocationByRowCol(row, col);
			return UniTask.CompletedTask;
		}
		if (MoveSetter == null)
		{
			MoveSetter = DelegateUtils.ToManualReleaseDelegate<FLTweenVector2SetterDynamic>((Delegate)new Action<FVector2D>(OnTweenLocation));
		}
		Tweener = ULTweenBPLibrary.Vector2To((UObject)(object)GlobalData.World, MoveSetter, new FVector2D(RootItem.GetAnchorOffsetX(), RootItem.GetAnchorOffsetY()), new FVector2D((float)col * CellStepX, (float)(-row) * CellStepY), duration, 0f, ease);
		if (Tweener == null)
		{
			SetLocationByRowCol(row, col);
			return UniTask.CompletedTask;
		}
		Tcs = AutoResetUniTaskCompletionSource.Create();
		Tweener.OnCompleteCallBack.Bind((Action)OnTweenComplete);
		return Tcs.Task;
	}

	private void OnTweenLocation(FVector2D value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(value);
		}
	}

	private void OnTweenComplete()
	{
		FallStarted = null;
		Tweener = null;
		AutoResetUniTaskCompletionSource? tcs = Tcs;
		Tcs = null;
		if (tcs != null)
		{
			tcs.TrySetResult();
		}
	}

	private void KillTween()
	{
		FallStarted = null;
		ULTweener? tweener = Tweener;
		if (tweener != null && ((UnrealObject)tweener).IsValid())
		{
			Tweener.Kill(false);
		}
		Tweener = null;
		AutoResetUniTaskCompletionSource? tcs = Tcs;
		Tcs = null;
		if (tcs != null)
		{
			tcs.TrySetResult();
		}
	}

	protected override void OnBeforeDestroy()
	{
		Hinting = false;
		ReleaseRestartCleanRefreshGate();
		AUIBaseActor? sequenceActor = SequenceActor;
		if (sequenceActor != null)
		{
			((FScriptDelegate)sequenceActor.OnSequencePlayEvent).Unbind();
		}
		SequenceActor = null;
		SequencePlayer?.Clear();
		SequencePlayer = null;
		DestroyItemViews();
		KillTween();
		FLTweenVector2SetterDynamic? moveSetter = MoveSetter;
		if (moveSetter != null && ((FScriptDelegate)moveSetter).IsBound())
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FVector2D>(OnTweenLocation));
		}
		MoveSetter = null;
		FLTweenFloatSetterDynamic? fallSetter = FallSetter;
		if (fallSetter != null && ((FScriptDelegate)fallSetter).IsBound())
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnFallProgress));
		}
		FallSetter = null;
	}
}
