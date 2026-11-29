using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoMonopolyMainView : DangoMonopolyViewBase
{
	private enum EChildType
	{
		ItemCaption,
		BtnSpeed,
		TxtSpeedTitle,
		TxtCurrentRound,
		TxtTotalRound,
		VLayoutProperty,
		ItemProperty,
		ItemAllBoardFinish,
		BtnRoundRecord,
		BtnDiceTask,
		BtnUseDice,
		SpriteDiceMask,
		TxtFinishedRound,
		TxtTotalRound2,
		LoopViewRoundReward,
		ItemRoundReward,
		ItemFinalReward,
		ItemLeftTopRoot,
		ItemBottomRoot,
		ItemDiceTaskRedDot,
		ItemRollDiceRedDot,
		ItemBoardLockTipsRoot,
		TxtBoardLockTips,
		ToggleAngleOfView
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CDangoMonopolyMoveEnd_003Eb__65_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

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
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				}
				UiManager.Instance.OpenView(EUiViewName.DangoMonopolyResultView, new DangoMonopolyResultViewParams
				{
					ShowType = EDangoMonopolyResultType.Result,
					BoardId = (dangoMonopolyMainView.ShowBoardData?.Id ?? 0),
					IsShowAllRound = false,
					ClosePromise = dangoMonopolyMainView.ResultClosePromise,
					ShowPromise = dangoMonopolyMainView.ResultShowPromise
				});
				if (dangoMonopolyMainView.ResultShowPromise != null)
				{
					UniTask promise = dangoMonopolyMainView.ResultShowPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CDangoMonopolyMoveEnd_003Eb__65_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_00c8;
				}
				goto end_IL_000e;
				IL_00c8:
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
	private struct _003C_003COnClickBtnRoundRecord_003Eb__42_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected Obj, but got Unknown
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise val = new CustomPromise();
					UiManager.Instance.OpenView(EUiViewName.DangoMonopolyResultView, new DangoMonopolyResultViewParams
					{
						ShowType = EDangoMonopolyResultType.Record,
						BoardId = (dangoMonopolyMainView.ShowBoardData?.Id ?? 0),
						IsShowAllRound = true,
						ShowPromise = val
					});
					UniTask promise = val.Promise;
					val2 = promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnClickBtnRoundRecord_003Eb__42_0_003Ed>(ref val2, ref this);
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass61_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CMoveDangoOneStepAsync_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass61_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_006a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass61_0 obj = _003C_003E4__this;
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
							goto IL_0106;
						}
						val2 = ChessController.Instance.MoveItemToPointAsync(obj.itemId, obj.targetPointId);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CMoveDangoOneStepAsync_003Eb__0_003Ed>(ref val, ref this);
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
					DangoMonopolyBoardData? currentBoardData = obj._003C_003E4__this.ActivityData.CurrentBoardData;
					if (currentBoardData != null && currentBoardData.IsMoveToTarget() && obj.gridInfoPanel != null)
					{
						val2 = obj.gridInfoPanel.EnterEndGirdUpdate();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CMoveDangoOneStepAsync_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0106;
					}
					goto end_IL_000e;
					IL_0106:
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

		public int itemId;

		public int targetPointId;

		public DangoMonopolyMainView _003C_003E4__this;

		public DangoMonopolyGridInfoPanel gridInfoPanel;

		[AsyncStateMachine(typeof(_003C_003CMoveDangoOneStepAsync_003Eb__0_003Ed))]
		internal UniTask _003CMoveDangoOneStepAsync_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CMoveDangoOneStepAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CMoveDangoOneStepAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAwaitRewardShowClose_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected Obj, but got Unknown
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
				}
				if (UiManager.Instance.GetViewByName(EUiViewName.CommonRewardView) != null)
				{
					dangoMonopolyMainView.RewardViewClosePromise = new CustomPromise();
					UniTask promise = dangoMonopolyMainView.RewardViewClosePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAwaitRewardShowClose_003Ed__68>(ref val, ref this);
						return;
					}
					goto IL_008b;
				}
				goto end_IL_000e;
				IL_008b:
				val.GetResult();
				dangoMonopolyMainView.RewardViewClosePromise = null;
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
	private struct _003CCheckEnterNextRound_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
					val2 = dangoMonopolyMainView.ActivityData.CheckEnterNextRound().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckEnterNextRound_003Ed__66>(ref val2, ref this);
						return;
					}
					goto IL_007c;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007c;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011a;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_011a:
					val.GetResult();
					goto IL_0121;
					IL_007c:
					if (val2.GetResult())
					{
						EventSystem.Instance.Emit(EEventName.DangoMonopolyViewShowProcessStartOrEnd, p1: true);
						dangoMonopolyMainView.UpdateShowBoardData(dangoMonopolyMainView.ActivityData.CurrentBoardData);
						dangoMonopolyMainView.UpdateData();
						if (dangoMonopolyMainView.ResultClosePromise != null)
						{
							val3 = dangoMonopolyMainView.ResultClosePromise.Promise;
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckEnterNextRound_003Ed__66>(ref val, ref this);
								return;
							}
							goto IL_011a;
						}
						goto IL_0121;
					}
					goto end_IL_000e;
					IL_0121:
					val3 = dangoMonopolyMainView.CheckWelcome(dangoPosShow: true);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckEnterNextRound_003Ed__66>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				EventSystem.Instance.Emit(EEventName.DangoMonopolyViewShowProcessStartOrEnd, p1: false);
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
	private struct _003CCheckGridIsActiveDouble_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyGridData gridData;

		public DangoMonopolyMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0101;
				}
				DangoMonopolyGridData dangoMonopolyGridData = gridData;
				if (dangoMonopolyGridData != null && dangoMonopolyGridData.PropertyIsDouble())
				{
					dangoMonopolyMainView.CheckBuffIsWhenMoveFire(gridData.AddPropertyId);
					List<UniTask> list = new List<UniTask>();
					int index = gridData.Index;
					List<DangoMonopolyGridData> gridList = gridData.BelongBoard.GridList;
					for (int i = index; i < gridList.Count; i++)
					{
						DangoMonopolyGridData dangoMonopolyGridData2 = gridList[i];
						if (dangoMonopolyMainView.ActivityData.BoardGridUiInfoMap.TryGetValue(dangoMonopolyGridData2.Id, out DangoMonopolyGridInfoPanel value))
						{
							list.Add(value.PlayActiveSequence());
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckGridIsActiveDouble_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_0101;
				}
				goto end_IL_000e;
				IL_0101:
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
	private struct _003CCheckShowInfo_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00df;
				}
				UniTask val2;
				if (!dangoMonopolyMainView.IsCheckShow)
				{
					dangoMonopolyMainView.IsCheckShow = true;
					val2 = dangoMonopolyMainView.CheckWelcome();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckShowInfo_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				goto end_IL_000e;
				IL_00df:
				val.GetResult();
				goto end_IL_000e;
				IL_0084:
				val.GetResult();
				val2 = dangoMonopolyMainView.CheckEnterNextRound();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckShowInfo_003Ed__34>(ref val, ref this);
					return;
				}
				goto IL_00df;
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
	private struct _003CCheckShowProcess_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = GuideController.Instance.WaitForCurrentTutorialFinish();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckShowProcess_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_007f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0120;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0199;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0120:
					val.GetResult();
					goto IL_0127;
					IL_007f:
					val.GetResult();
					UiLayer.Instance.SetShowMaskLayer(EUiViewName.DangoMonopolyMainView.ToString(), show: true);
					EventSystem.Instance.Emit(EEventName.DangoMonopolyViewShowProcessStartOrEnd, p1: true);
					if (dangoMonopolyMainView.ActivityData.BoardInitPromise != null)
					{
						val2 = dangoMonopolyMainView.ActivityData.BoardInitPromise.Promise;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckShowProcess_003Ed__32>(ref val, ref this);
							return;
						}
						goto IL_0120;
					}
					goto IL_0127;
					IL_0127:
					UiLayer.Instance.SetShowMaskLayer(EUiViewName.DangoMonopolyMainView.ToString(), show: false);
					val2 = dangoMonopolyMainView.CheckShowInfo();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckShowProcess_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_0199;
					IL_0199:
					val.GetResult();
					val2 = dangoMonopolyMainView.CheckUpdateDangoPosition();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckShowProcess_003Ed__32>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				EventSystem.Instance.Emit(EEventName.DangoMonopolyViewShowProcessStartOrEnd, p1: false);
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
	private struct _003CCheckTriggerBuffAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		private DangoMonopolyGridData _003CgridData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected Obj, but got Unknown
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				switch (num)
				{
				default:
					_003CgridData_003E5__2 = dangoMonopolyMainView.ActivityData.RunningGridData;
					if (_003CgridData_003E5__2 != null)
					{
						if (_003CgridData_003E5__2.IsExistDango())
						{
							CustomPromise val2 = new CustomPromise();
							UiManager.Instance.OpenView(EUiViewName.DangoMonopolyBuffActiveView, new DangoMonopolyBuffActiveViewParam
							{
								BoardId = (dangoMonopolyMainView.ShowBoardData?.Id ?? 0),
								GridData = _003CgridData_003E5__2,
								Promise = val2
							});
							val3 = val2.Promise;
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckTriggerBuffAsync_003Ed__62>(ref val, ref this);
								return;
							}
							goto IL_00ec;
						}
						goto IL_015c;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ec;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0155;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_015c:
					_ = _003CgridData_003E5__2.MoveFinishBuffId;
					if (_003CgridData_003E5__2.MoveFinishBuffId != 0)
					{
						dangoMonopolyMainView.ActivityData.OpenViewDangoTips(_003CgridData_003E5__2.MoveFinishBuffId);
					}
					val3 = dangoMonopolyMainView.CheckGridIsActiveDouble(_003CgridData_003E5__2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckTriggerBuffAsync_003Ed__62>(ref val, ref this);
						return;
					}
					break;
					IL_0155:
					val.GetResult();
					goto IL_015c;
					IL_00ec:
					val.GetResult();
					val3 = TimerSystem.GameplayTimeInstance.Wait(500f, (Stat)null);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckTriggerBuffAsync_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_0155;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgridData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgridData_003E5__2 = null;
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
	private struct _003CCheckUpdateDangoPosition_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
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
						goto IL_00d5;
					}
					val2 = TimerSystem.RealTimeInstance.Wait(40f, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckUpdateDangoPosition_003Ed__33>(ref val, ref this);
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
				val2 = dangoMonopolyMainView.UpdateDangoPosition();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckUpdateDangoPosition_003Ed__33>(ref val, ref this);
					return;
				}
				goto IL_00d5;
				IL_00d5:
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
	private struct _003CCheckWelcome_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		public bool dangoPosShow;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				ActivityDangoMonopolyData activityData;
				switch (num)
				{
				default:
					if (dangoMonopolyMainView.ActivityData.BoardInitPromise != null)
					{
						val3 = dangoMonopolyMainView.ActivityData.BoardInitPromise.Promise;
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckWelcome_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_0092;
					}
					goto IL_0099;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0101;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0193;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0193:
					val.GetResult();
					val3 = dangoMonopolyMainView.AwaitRewardShowClose();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckWelcome_003Ed__35>(ref val, ref this);
						return;
					}
					break;
					IL_0101:
					val2.GetResult();
					goto IL_0109;
					IL_0092:
					val.GetResult();
					goto IL_0099;
					IL_0099:
					if (dangoMonopolyMainView.ActivityData != null)
					{
						val2 = dangoMonopolyMainView.ActivityData.CheckShowRoundWelcomeProcess().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckWelcome_003Ed__35>(ref val2, ref this);
							return;
						}
						goto IL_0101;
					}
					goto IL_0109;
					IL_0109:
					dangoMonopolyMainView.DangoPosition?.SetActive(dangoPosShow);
					activityData = dangoMonopolyMainView.ActivityData;
					if (activityData != null && activityData.IsExistGridReward())
					{
						val3 = dangoMonopolyMainView.ActivityData.RequestReceiveGrid();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckWelcome_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_0193;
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
	private struct _003CDangoMonopolyMoveEnd_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Expected Obj, but got Unknown
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Expected Obj, but got Unknown
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView CS_0024_003C_003E8__locals16 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				DangoMonopolyBoardData? currentBoardData;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals16.SetMoveDangoUiState(visible: true);
					CS_0024_003C_003E8__locals16.ActivityData.ResetSpeed();
					CS_0024_003C_003E8__locals16.UpdateData();
					val2 = CS_0024_003C_003E8__locals16.AwaitRewardShowClose();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDangoMonopolyMoveEnd_003Ed__65>(ref val, ref this);
						return;
					}
					goto IL_0097;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011e;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0189;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0221;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0125:
					if (CS_0024_003C_003E8__locals16.ResultShowPromise != null)
					{
						val2 = CS_0024_003C_003E8__locals16.ResultShowPromise.Promise;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDangoMonopolyMoveEnd_003Ed__65>(ref val, ref this);
							return;
						}
						goto IL_0189;
					}
					goto IL_0190;
					IL_0097:
					val.GetResult();
					currentBoardData = CS_0024_003C_003E8__locals16.ActivityData.CurrentBoardData;
					if (currentBoardData != null && currentBoardData.IsFinish())
					{
						if (CS_0024_003C_003E8__locals16.ResultClosePromise != null)
						{
							val2 = CS_0024_003C_003E8__locals16.ResultClosePromise.Promise;
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDangoMonopolyMoveEnd_003Ed__65>(ref val, ref this);
								return;
							}
							goto IL_011e;
						}
						goto IL_0125;
					}
					goto end_IL_000e;
					IL_0221:
					val.GetResult();
					goto IL_0228;
					IL_0228:
					val2 = CS_0024_003C_003E8__locals16.CheckEnterNextRound();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDangoMonopolyMoveEnd_003Ed__65>(ref val, ref this);
						return;
					}
					break;
					IL_0189:
					val.GetResult();
					goto IL_0190;
					IL_0190:
					CS_0024_003C_003E8__locals16.ResultClosePromise = new CustomPromise();
					CS_0024_003C_003E8__locals16.ResultShowPromise = new CustomPromise();
					CS_0024_003C_003E8__locals16.ActivityData.OpenViewDangoMonopolyTransition([AsyncStateMachine(typeof(_003C_003CDangoMonopolyMoveEnd_003Eb__65_0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003CDangoMonopolyMoveEnd_003Eb__65_0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals16;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003CDangoMonopolyMoveEnd_003Eb__65_0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					});
					if (CS_0024_003C_003E8__locals16.ResultShowPromise != null)
					{
						val2 = CS_0024_003C_003E8__locals16.ResultShowPromise.Promise;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDangoMonopolyMoveEnd_003Ed__65>(ref val, ref this);
							return;
						}
						goto IL_0221;
					}
					goto IL_0228;
					IL_011e:
					val.GetResult();
					goto IL_0125;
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
	private struct _003CMoveDangoOneStepAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		public bool isFirst;

		private _003C_003Ec__DisplayClass61_0 _003C_003E8__1;

		private DangoMonopolyGridInfoPanel _003ColdInfoPanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_0463: Unknown result type (might be due to invalid IL or missing references)
			//IL_0468: Unknown result type (might be due to invalid IL or missing references)
			//IL_0470: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0488: Unknown result type (might be due to invalid IL or missing references)
			//IL_048d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0491: Unknown result type (might be due to invalid IL or missing references)
			//IL_0496: Unknown result type (might be due to invalid IL or missing references)
			//IL_0425: Unknown result type (might be due to invalid IL or missing references)
			//IL_042a: Unknown result type (might be due to invalid IL or missing references)
			//IL_042e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0433: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0448: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0362: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				Func<UniTask> func;
				List<UniTask> list;
				switch (num)
				{
				default:
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass61_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					DangoMonopolyBoardData? currentBoardData = dangoMonopolyMainView.ActivityData.CurrentBoardData;
					if (currentBoardData == null || !currentBoardData.IsMoveToTarget())
					{
						dangoMonopolyMainView.DangoPosition?.SetActive(visibility: false);
						_003C_003E8__1.itemId = dangoMonopolyMainView.ActivityData.GetMoveDangoId();
						int key = dangoMonopolyMainView.ActivityData.RunningGridData?.Id ?? 0;
						if (!dangoMonopolyMainView.ActivityData.BoardGridUiInfoMap.TryGetValue(key, out _003ColdInfoPanel_003E5__2))
						{
							_003ColdInfoPanel_003E5__2 = null;
						}
						if (isFirst && _003ColdInfoPanel_003E5__2 != null)
						{
							val2 = _003ColdInfoPanel_003E5__2.OutBeforeGridUpdate();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveDangoOneStepAsync_003Ed__61>(ref val, ref this);
								return;
							}
							goto IL_027a;
						}
						goto IL_0281;
					}
					if (!dangoMonopolyMainView.CheckActivityClose())
					{
						val2 = dangoMonopolyMainView.ActivityData.MoveDangoEnd();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveDangoOneStepAsync_003Ed__61>(ref val, ref this);
							return;
						}
						goto IL_00d9;
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d9;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013b;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019e;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_027a;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03ae;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0410;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_047f;
				case 7:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_027a:
					val.GetResult();
					goto IL_0281;
					IL_0410:
					val.GetResult();
					if (dangoMonopolyMainView.ResultShowPromise != null)
					{
						val2 = dangoMonopolyMainView.ResultShowPromise.Promise;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveDangoOneStepAsync_003Ed__61>(ref val, ref this);
							return;
						}
						goto IL_047f;
					}
					goto IL_0486;
					IL_0281:
					dangoMonopolyMainView.ActivityData.CurrentBoardData?.MoveDangoOneStep();
					_003C_003E8__1.targetPointId = dangoMonopolyMainView.ActivityData.RunningGridData?.Id ?? 0;
					if (!dangoMonopolyMainView.ActivityData.BoardGridUiInfoMap.TryGetValue(_003C_003E8__1.targetPointId, out _003C_003E8__1.gridInfoPanel))
					{
						_003C_003E8__1.gridInfoPanel = null;
					}
					func = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass61_0._003C_003CMoveDangoOneStepAsync_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass61_0._003C_003CMoveDangoOneStepAsync_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass61_0._003C_003CMoveDangoOneStepAsync_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					};
					list = new List<UniTask> { func() };
					if (_003C_003E8__1.gridInfoPanel != null)
					{
						list.Add(_003C_003E8__1.gridInfoPanel.EnterStartGridUpdate());
					}
					if (_003ColdInfoPanel_003E5__2 != null)
					{
						list.Add(_003ColdInfoPanel_003E5__2.OutStartGridUpdate());
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveDangoOneStepAsync_003Ed__61>(ref val, ref this);
						return;
					}
					goto IL_03ae;
					IL_0486:
					val2 = dangoMonopolyMainView.MoveDangoOneStepAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveDangoOneStepAsync_003Ed__61>(ref val, ref this);
						return;
					}
					break;
					IL_00d9:
					val.GetResult();
					val2 = dangoMonopolyMainView.DangoMonopolyMoveEnd();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveDangoOneStepAsync_003Ed__61>(ref val, ref this);
						return;
					}
					goto IL_013b;
					IL_03ae:
					val.GetResult();
					val2 = dangoMonopolyMainView.CheckTriggerBuffAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveDangoOneStepAsync_003Ed__61>(ref val, ref this);
						return;
					}
					goto IL_0410;
					IL_013b:
					val.GetResult();
					val2 = dangoMonopolyMainView.UpdateDangoPosition();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveDangoOneStepAsync_003Ed__61>(ref val, ref this);
						return;
					}
					goto IL_019e;
					IL_047f:
					val.GetResult();
					goto IL_0486;
					IL_019e:
					val.GetResult();
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003ColdInfoPanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003ColdInfoPanel_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIVerticalLayout? verticalLayout;
				Func<DangoMonopolyBuffStateItem> gridProxyCreateFunction;
				AActor owner;
				UUILoopScrollViewComponent loopScrollViewComponent;
				AActor owner2;
				AUIBaseActor gridActor;
				UUIItem item;
				switch (num)
				{
				default:
					dangoMonopolyMainView.InitDataParam();
					val2 = ((UiPanelBase)dangoMonopolyMainView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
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
					goto IL_00fe;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0222;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00fe:
					val.GetResult();
					dangoMonopolyMainView.PopupCaption.OnCloseCallback = dangoMonopolyMainView.CloseCallBack;
					dangoMonopolyMainView.PopupCaption.SetBtnHelpVisible(state: true);
					dangoMonopolyMainView.PopupCaption.OnHelpCallback = dangoMonopolyMainView.HelpCallback;
					verticalLayout = dangoMonopolyMainView.GetVerticalLayout(5);
					gridProxyCreateFunction = dangoMonopolyMainView.CreateBuffItem;
					owner = ((UActorComponent)dangoMonopolyMainView.GetItem(6)).GetOwner();
					dangoMonopolyMainView.BuffLayoutView = new GenericLayout<DangoMonopolyBuffStateItem, IDangoMonopolyRoundBuffData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					loopScrollViewComponent = dangoMonopolyMainView.GetLoopScrollViewComponent(14);
					owner2 = ((UActorComponent)dangoMonopolyMainView.GetItem(15)).GetOwner();
					gridActor = (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
					dangoMonopolyMainView.RewardLayout = new LoopScrollView<DangoMonopolyRoundRewardItem, IDangoMonopolyRoundRewardItemData>(loopScrollViewComponent, gridActor, dangoMonopolyMainView.CreateRewardItemGrid, isAsync: true);
					item = dangoMonopolyMainView.GetItem(16);
					dangoMonopolyMainView.EndRoundReward = new DangoMonopolyRoundRewardItem();
					val2 = dangoMonopolyMainView.EndRoundReward.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0222;
					IL_0085:
					val.GetResult();
					dangoMonopolyMainView.PopupCaption = new DangoMonopolyMainCaption();
					val2 = dangoMonopolyMainView.PopupCaption.Init(dangoMonopolyMainView.GetItem(0));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00fe;
					IL_0222:
					val.GetResult();
					dangoMonopolyMainView.EndRoundReward.ClickCallBack = dangoMonopolyMainView.OnClickReward;
					dangoMonopolyMainView.DangoPosition = new DangoMonopolyPosition();
					val2 = dangoMonopolyMainView.DangoPosition.Init(dangoMonopolyMainView.RootItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					break;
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
	private struct _003CSetBattleFloatVisible_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		public bool visible;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				}
				if (ActivityDangoMonopolyConfig.Instance.GetIsOpenHintShow())
				{
					if (dangoMonopolyMainView.ActivityData?.BoardInitPromise != null)
					{
						UniTask promise = dangoMonopolyMainView.ActivityData.BoardInitPromise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBattleFloatVisible_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_0097;
					}
					goto IL_009e;
				}
				goto end_IL_000e;
				IL_0097:
				val.GetResult();
				goto IL_009e;
				IL_009e:
				if (visible)
				{
					EventSystem.Instance.Emit(EEventName.ActiveBattleView);
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.DisActiveBattleView);
				}
				UiLayer.Instance.GetFloatUnit(ELayerType.BattleFloat, 0).SetUIActive(visible);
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
	private struct _003CUpdateAngleOfView_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (dangoMonopolyMainView.ActivityData.MoveCameraPromise != null)
					{
						val2 = dangoMonopolyMainView.ActivityData.MoveCameraPromise.Promise;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateAngleOfView_003Ed__75>(ref val, ref this);
							return;
						}
						goto IL_0092;
					}
					goto IL_0099;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011e;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0186;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0186:
					val.GetResult();
					val2 = dangoMonopolyMainView.UpdateDangoPosition();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateAngleOfView_003Ed__75>(ref val, ref this);
						return;
					}
					break;
					IL_011e:
					val.GetResult();
					goto end_IL_000e;
					IL_0092:
					val.GetResult();
					goto IL_0099;
					IL_0099:
					dangoMonopolyMainView.IsOverView = !dangoMonopolyMainView.IsOverView;
					dangoMonopolyMainView.DangoPosition?.SetActive(visibility: false);
					if (dangoMonopolyMainView.IsOverView)
					{
						val2 = dangoMonopolyMainView.ActivityData.MoveCameraToOverview();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateAngleOfView_003Ed__75>(ref val, ref this);
							return;
						}
						goto IL_011e;
					}
					val2 = dangoMonopolyMainView.ActivityData.MoveCameraToMainDango();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateAngleOfView_003Ed__75>(ref val, ref this);
						return;
					}
					goto IL_0186;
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
	private struct _003CUpdateDangoPosition_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoMonopolyMainView _003C_003E4__this;

		public bool show;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoMonopolyMainView dangoMonopolyMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (dangoMonopolyMainView.ActivityData.BoardInitPromise == null)
					{
						goto IL_0084;
					}
					UniTask promise = dangoMonopolyMainView.ActivityData.BoardInitPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDangoPosition_003Ed__70>(ref val, ref this);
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
				goto IL_0084;
				IL_0084:
				FVector2D dangoCursorPosition = dangoMonopolyMainView.GetDangoCursorPosition();
				dangoMonopolyMainView.DangoPosition?.UpdatePosition(dangoCursorPosition, show);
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

	private DangoMonopolyMainCaption? PopupCaption;

	private GenericLayout<DangoMonopolyBuffStateItem, IDangoMonopolyRoundBuffData>? BuffLayoutView;

	private LoopScrollView<DangoMonopolyRoundRewardItem, IDangoMonopolyRoundRewardItemData>? RewardLayout;

	private DangoMonopolyRoundRewardItem? EndRoundReward;

	public DangoMonopolyBoardData? ShowBoardData;

	public bool IsCheckShow;

	public const int WaitTimeActiveClose = 500;

	public CustomPromise? RewardViewClosePromise;

	public CustomPromise? ResultClosePromise;

	public CustomPromise? ResultShowPromise;

	public TimerHandle? RefreshTimerHandle;

	public bool IsBoardLock;

	public DangoMonopolyPosition? DangoPosition;

	public bool IsOverView;

	public new DangoMonopolyMainViewParam? OpenParam => base.OpenParam as DangoMonopolyMainViewParam;

	public DangoMonopolyMainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIVerticalLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUISprite)),
			(12, typeof(UUIText)),
			(13, typeof(UUIText)),
			(14, typeof(UUILoopScrollViewComponent)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIText)),
			(23, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickBtnSpeed)),
			(8, new Action(OnClickBtnRoundRecord)),
			(9, new Action(OnClickBtnDiceTask)),
			(10, new Action(OnClickBtnUseDice)),
			(23, new Action<EToggleState>(OnClickAngleOfView))
		};
	}

	private void InitDataParam()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityData == null)
		{
			ActivityHide();
			return;
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UpdateAngleOfViewBtnState();
		EventSystem.Instance.Emit(EEventName.DangoMonopolyViewStart);
		UniTaskExtensions.Forget(CheckShowProcess());
		EventSystem.Instance.Add(EEventName.DangoMonopolyMoveStart, (Action)EventDangoMonopolyMoveStart);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.DangoMonopolyBoardRewardUpdate, (Action)EventDangoMonopolyBoardRewardUpdate);
		EventSystem.Instance.Add(EEventName.OnCloseRewardView, (Action)EventOnCloseRewardView);
		EventSystem.Instance.Add(EEventName.DangoMonopolyStartShowProcess, (Action)EventDangoMonopolyStartShowProcess);
		EventSystem.Instance.Add(EEventName.DangoMonopolyEndShowProcess, (Action)EventDangoMonopolyEndShowProcess);
		RedDotController.Instance.BindRedDot(ERedDotName.DangoMonopolyTask, GetItem(19));
		RedDotController.Instance.BindRedDot(ERedDotName.DangoMonopolyDiceNum, GetItem(20), UpdateDiceUseState);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.DangoMonopolyBoardRewardUpdate, (Action)EventDangoMonopolyBoardRewardUpdate);
		EventSystem.Instance.Remove(EEventName.OnCloseRewardView, (Action)EventOnCloseRewardView);
		EventSystem.Instance.Remove(EEventName.DangoMonopolyStartShowProcess, (Action)EventDangoMonopolyStartShowProcess);
		EventSystem.Instance.Remove(EEventName.DangoMonopolyEndShowProcess, (Action)EventDangoMonopolyEndShowProcess);
		RedDotController.Instance.UnBindRedDot(ERedDotName.DangoMonopolyTask);
		RedDotController.Instance.UnBindRedDot(ERedDotName.DangoMonopolyDiceNum);
	}

	protected override void OnBeforeShow()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		if (!UpdateActivityData())
		{
			ActivityHide();
			return;
		}
		UniTaskExtensions.Forget(PopupCaption.SetCurrencyItemList(new int[1] { ActivityData.DiceItemId }));
		UpdateShowBoardData(ActivityData.CurrentBoardData);
		UpdateData();
		int num = 500;
		RefreshTimerHandle = TimerSystem.RealTimeInstance.Forever((TTimerAction)OnTimerRefresh, (float)num, 1f, (Stat)null, (string)null, true);
	}

	public void OnTimerRefresh(float _)
	{
		CheckBoardUnlockTime();
	}

	public void CheckBoardUnlockTime()
	{
		if (ActivityData.IsRunningBoardLock() != IsBoardLock)
		{
			UpdateData();
		}
		UpdateBoardRemainTime();
	}

	public bool CheckActivityClose()
	{
		if (!ActivityData.CheckIfClose())
		{
			return false;
		}
		ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		return true;
	}

	public void ClearTimer()
	{
		if (RefreshTimerHandle != null && TimerSystem.RealTimeInstance.Has(RefreshTimerHandle))
		{
			TimerSystem.RealTimeInstance.Remove(RefreshTimerHandle);
			RefreshTimerHandle = null;
		}
	}

	protected override void OnBeforeHide()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ClearTimer();
		UniTaskExtensions.Forget(SetBattleFloatVisible(visible: false));
	}

	protected override void OnAfterShow()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(SetBattleFloatVisible(visible: true));
	}

	[AsyncStateMachine(typeof(_003CSetBattleFloatVisible_003Ed__31))]
	public UniTask SetBattleFloatVisible(bool visible)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetBattleFloatVisible_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.visible = visible;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetBattleFloatVisible_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckShowProcess_003Ed__32))]
	public UniTask CheckShowProcess()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckShowProcess_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckShowProcess_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckUpdateDangoPosition_003Ed__33))]
	public UniTask CheckUpdateDangoPosition()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckUpdateDangoPosition_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckUpdateDangoPosition_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckShowInfo_003Ed__34))]
	public UniTask CheckShowInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckShowInfo_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckShowInfo_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckWelcome_003Ed__35))]
	public UniTask CheckWelcome(bool dangoPosShow = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckWelcome_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dangoPosShow = dangoPosShow;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckWelcome_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ActivityHide()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIButtonComponent? button2 = GetButton(8);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(23);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(18);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	public void UpdateShowBoardData(DangoMonopolyBoardData? boardData)
	{
		ShowBoardData = boardData ?? ActivityData.BoardList[0];
	}

	protected override void OnBeforeDestroy()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		ClearTimer();
		EndRoundReward?.Destroy();
		DangoPosition?.Destroy();
		ActivityData?.GameplayExit();
		UiLayer.Instance.SetShowMaskLayer(EUiViewName.DangoMonopolyMainView.ToString(), show: false);
		UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0));
		EventSystem.Instance.Remove(EEventName.DangoMonopolyMoveStart, (Action)EventDangoMonopolyMoveStart);
		EventSystem.Instance.Emit(EEventName.LeaveInstanceDungeonConfirm);
		EventSystem.Instance.Emit(EEventName.LeaveInstanceExternalConfirm);
	}

	private void CloseCallBack()
	{
		ActivityDangoMonopolyData activityData = ActivityData;
		if (activityData == null || !activityData.IsDangoMoveProcess)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BattleViewLeaveInstance);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap.Add(1, () =>
			{
				EventSystem.Instance.Emit(EEventName.LeaveInstanceExternalCancel);
			});
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				CloseMe();
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void HelpCallback()
	{
		HelpController.Instance.OpenHelpById(290);
	}

	private void OnClickBtnSpeed()
	{
		ActivityData.SetActivitySpeed();
		UpdateSpeed();
	}

	private void OnClickBtnRoundRecord()
	{
		ActivityData.OpenViewDangoMonopolyTransition([AsyncStateMachine(typeof(_003C_003COnClickBtnRoundRecord_003Eb__42_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnClickBtnRoundRecord_003Eb__42_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnClickBtnRoundRecord_003Eb__42_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	public void UpdateBtnRoundRecord()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = ActivityData.GetFinishedRoundNum() > 0;
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	private void OnClickBtnDiceTask()
	{
		if (!CheckActivityClose())
		{
			ActivityData.OpenViewDiceTask();
		}
	}

	private void OnClickBtnUseDice()
	{
		if (CheckActivityClose())
		{
			return;
		}
		ActivityDangoMonopolyData activityData = ActivityData;
		if ((activityData == null || !activityData.IsExistGridReward()) && !ActivityData.RequestUseDice())
		{
			if (ActivityData.IsRunningBoardLock())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("DangoMonopoly_title_17");
			}
			else
			{
				OnClickBtnDiceTask();
			}
		}
	}

	private DangoMonopolyBuffStateItem CreateBuffItem()
	{
		return new DangoMonopolyBuffStateItem();
	}

	public void UpdateData()
	{
		ActivityDangoMonopolyData activityData = ActivityData;
		int value = ShowBoardData?.GetPosition() ?? 1;
		int totalRoundNum = activityData.GetTotalRoundNum();
		int finishedRoundNum = activityData.GetFinishedRoundNum();
		string text = $"/{totalRoundNum}";
		string text2 = $"{value}";
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			text3.SetText(text2, true);
		}
		UUIText? text4 = GetText(12);
		if (text4 != null)
		{
			text4.SetText(finishedRoundNum.ToString(), true);
		}
		UUIText? text5 = GetText(4);
		if (text5 != null)
		{
			text5.SetText(text, true);
		}
		UUIText? text6 = GetText(13);
		if (text6 != null)
		{
			text6.SetText(text, true);
		}
		List<IDangoMonopolyRoundBuffData> buffItemData = GetBuffItemData();
		BuffLayoutView?.RefreshByData(buffItemData, null, playGridAnim: true);
		UpdateReward();
		UpdateProgress();
		UpdateSpeed();
		UpdateBtnRoundRecord();
		UpdateDiceUseState(_1: false, 0);
		UpdateBoardLockTips();
	}

	public List<IDangoMonopolyRoundBuffData> GetBuffItemData()
	{
		return ShowBoardData?.GetDangoBuffShowList() ?? new List<IDangoMonopolyRoundBuffData>();
	}

	public void UpdateBoardLockTips()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		IsBoardLock = ActivityData.IsRunningBoardLock();
		UUIItem item = GetItem(21);
		bool flag = ActivityData.IsFinishAllRound();
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag);
		}
		if (flag)
		{
			UUIText? text = GetText(22);
			if (text != null)
			{
				text.ShowTextNew("DangoMonopoly_title_18");
			}
		}
		else
		{
			if (item != null)
			{
				item.SetUIActive(IsBoardLock);
			}
			UpdateBoardRemainTime();
		}
	}

	public void UpdateBoardRemainTime()
	{
		if (IsBoardLock)
		{
			UUIText? text = GetText(22);
			if (text != null)
			{
				text.SetText(ActivityData.GetBoardRemainTimeStr(), true);
			}
		}
	}

	public void UpdateDiceUseState(bool _1, int _2)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(11);
		bool uIActive = !ActivityData.IsCanUseDice();
		((UUIItem)sprite).SetUIActive(uIActive);
		DangoMonopolyBoardData? showBoardData = ShowBoardData;
		bool? flag = ((showBoardData != null) ? new bool?(!showBoardData.IsFinish()) : ((bool?)null));
		UUIButtonComponent? button = GetButton(10);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag == true);
		}
	}

	public void UpdateReward(bool resetNavigation = false)
	{
		List<DangoMonopolyBoardData> boardList = ActivityData.BoardList;
		List<IDangoMonopolyRoundRewardItemData> rewardList = new List<IDangoMonopolyRoundRewardItemData>();
		foreach (DangoMonopolyBoardData item2 in boardList)
		{
			DangoMonopolyRoundRewardItemData item = new DangoMonopolyRoundRewardItemData
			{
				IsReceived = item2.IsRewarded,
				IsCanReceived = item2.IsCanReceiveReward(),
				ItemId = item2.RewardItemId,
				Count = item2.RewardItemCount,
				BoardId = item2.Id,
				IsCurrent = item2.IsRunning(),
				Position = item2.GetPosition()
			};
			rewardList.Add(item);
		}
		IDangoMonopolyRoundRewardItemData data = rewardList[rewardList.Count - 1];
		rewardList.RemoveAt(rewardList.Count - 1);
		RewardLayout?.RefreshByData(rewardList, keepContentPosition: true, () =>
		{
			UpdateRewardPos(rewardList, resetNavigation);
		});
		EndRoundReward?.Refresh(data, isSelected: false, 0);
	}

	public void UpdateRewardPos(List<IDangoMonopolyRoundRewardItemData> rewardList, bool resetNavigation = false)
	{
		int rewardPos = GetRewardPos(rewardList);
		RewardLayout?.ScrollToGridIndex(rewardPos);
		if (resetNavigation)
		{
			int gridIndex = Math.Min(rewardPos + 1, rewardList.Count - 1);
			DangoMonopolyRoundRewardItem dangoMonopolyRoundRewardItem = RewardLayout?.UnsafeGetGridProxy(gridIndex);
			if (dangoMonopolyRoundRewardItem != null)
			{
				UUIItem rootItem = dangoMonopolyRoundRewardItem.RewardItem.GetRootItem();
				UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirtyByItem(rootItem);
			}
		}
	}

	public int GetRewardPos(List<IDangoMonopolyRoundRewardItemData> rewardList)
	{
		int num = -1;
		for (int i = 0; i < rewardList.Count; i++)
		{
			if (rewardList[i].IsCanReceived)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			return Math.Max(0, num - 1);
		}
		int num2 = -1;
		for (int j = 0; j < rewardList.Count; j++)
		{
			if (rewardList[j].IsCurrent)
			{
				num2 = j;
				break;
			}
		}
		return Math.Max(0, num2 - 1);
	}

	private DangoMonopolyRoundRewardItem CreateRewardItemGrid()
	{
		return new DangoMonopolyRoundRewardItem
		{
			ClickCallBack = OnClickReward
		};
	}

	public void UpdateProgress()
	{
	}

	private void OnClickReward(IDangoMonopolyRoundRewardItemData data)
	{
		if (!CheckActivityClose())
		{
			if (data.IsCanReceived)
			{
				ActivityData.RequestReceiveBoard(data.BoardId, isAll: true);
			}
			else
			{
				ItemController.Instance.OpenItemTipsByItemId(data.ItemId);
			}
		}
	}

	public void UpdateSpeed()
	{
		string speedStr = ActivityData.GetSpeedStr();
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(speedStr, true);
		}
	}

	public void SetMoveDangoUiState(bool visible)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(visible);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(23);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(visible);
		}
		PopupCaption?.SetBtnCloseVisible(visible);
		PopupCaption?.SetBtnHelpVisible(visible);
		PopupCaption?.SetCurrencyVisible(visible);
	}

	private void EventDangoMonopolyMoveStart()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UpdateSpeed();
		UpdateDiceUseState(_1: false, 0);
		ResetAngleOfView();
		SetMoveDangoUiState(visible: false);
		UniTaskExtensions.Forget(MoveDangoOneStepAsync(isFirst: true));
	}

	[AsyncStateMachine(typeof(_003CMoveDangoOneStepAsync_003Ed__61))]
	public UniTask MoveDangoOneStepAsync(bool isFirst = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveDangoOneStepAsync_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isFirst = isFirst;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveDangoOneStepAsync_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckTriggerBuffAsync_003Ed__62))]
	public UniTask CheckTriggerBuffAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckTriggerBuffAsync_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckTriggerBuffAsync_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CheckBuffIsWhenMoveFire(int id)
	{
		if (ActivityData.BuffIsWhenMoveFire(id))
		{
			ActivityData.OpenViewDangoTips(id);
			ShowBoardData?.AddRecordTriggerBuff(id);
		}
	}

	[AsyncStateMachine(typeof(_003CCheckGridIsActiveDouble_003Ed__64))]
	public UniTask CheckGridIsActiveDouble(DangoMonopolyGridData gridData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckGridIsActiveDouble_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gridData = gridData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckGridIsActiveDouble_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDangoMonopolyMoveEnd_003Ed__65))]
	public UniTask DangoMonopolyMoveEnd()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDangoMonopolyMoveEnd_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDangoMonopolyMoveEnd_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckEnterNextRound_003Ed__66))]
	public UniTask CheckEnterNextRound()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckEnterNextRound_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckEnterNextRound_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void EventDangoMonopolyBoardRewardUpdate()
	{
		UpdateReward(resetNavigation: true);
	}

	[AsyncStateMachine(typeof(_003CAwaitRewardShowClose_003Ed__68))]
	public UniTask AwaitRewardShowClose()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAwaitRewardShowClose_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAwaitRewardShowClose_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void EventOnCloseRewardView()
	{
		CustomPromise? rewardViewClosePromise = RewardViewClosePromise;
		if (rewardViewClosePromise != null)
		{
			rewardViewClosePromise.SetResult();
		}
	}

	[AsyncStateMachine(typeof(_003CUpdateDangoPosition_003Ed__70))]
	public UniTask UpdateDangoPosition(bool show = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateDangoPosition_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.show = show;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateDangoPosition_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public FVector2D GetDangoCursorPosition()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		int runningGridId = ActivityData.GetRunningGridId();
		if (ActivityData.BoardGridUiInfoMap.TryGetValue(runningGridId, out DangoMonopolyGridInfoPanel value))
		{
			return value.GetCursorPosition();
		}
		long mainRoleDangoEntityId = ActivityData.MainRoleDangoEntityId;
		EntityHandle entity = CreatureModel.Instance.GetEntity(mainRoleDangoEntityId);
		if (entity != null && entity.Valid && entity.IsInit && entity.Entity != null)
		{
			BaseActorComponent component = ((Entity)entity.Entity).GetComponent<BaseActorComponent>();
			if (component?.SkeletalMesh != null)
			{
				float num = ((USceneComponent)component.SkeletalMesh).Bounds.BoxExtent.Z * 2f;
				return UiModelUtil.Instance.GetActorLguiPos(component.Owner, Vector.Create(0.0, 0.0, (double)num));
			}
		}
		return new FVector2D();
	}

	private void EventDangoMonopolyStartShowProcess()
	{
		DangoPosition?.SetActive(visibility: false);
	}

	private void EventDangoMonopolyEndShowProcess()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UpdateDangoPosition());
	}

	private void OnClickAngleOfView(EToggleState toggleState)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UpdateAngleOfView());
	}

	[AsyncStateMachine(typeof(_003CUpdateAngleOfView_003Ed__75))]
	public UniTask UpdateAngleOfView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateAngleOfView_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateAngleOfView_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateAngleOfViewBtnState()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(IsOverView ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(23);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	public void ResetAngleOfView()
	{
		if (IsOverView)
		{
			IsOverView = false;
			UpdateAngleOfViewBtnState();
		}
	}
}
