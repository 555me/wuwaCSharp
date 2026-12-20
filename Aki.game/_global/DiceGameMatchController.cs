using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

[Controller(0)]
public class DiceGameMatchController : ControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass103_0
	{
		public UniTaskCompletionSource worldReady;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteProtocolAsync_003Ed__90 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchController _003C_003E4__this;

		public DiceGameMatchStageType stageType;

		public IReadOnlyList<DiceGameMatchActionMsg> actions;

		public int generation;

		public IMessage protocol;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = diceGameMatchController.GetFsm().DispatchAsync(stageType, actions, generation, protocol);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteProtocolAsync_003Ed__90>(ref val2, ref this);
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
					if (generation == diceGameMatchController.GetMatchVersion())
					{
						diceGameMatchController.OnActionsQueueDone();
					}
				}
				catch (OperationCanceledException)
				{
					if (stageType == DiceGameMatchStageType.Select && generation == diceGameMatchController.GetMatchVersion())
					{
						diceGameMatchController.ClearBufferedDiceSelection();
					}
				}
				catch (Exception ex2)
				{
					DiceGameActionAbortReason diceGameActionAbortReason = DiceGameActionAbortReason.PlaybackError;
					if (ex2 is DiceGameActionExecutionException ex3)
					{
						diceGameActionAbortReason = ex3.Reason;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] protocol execution failed Stage={stageType} Reason={diceGameActionAbortReason} MatchVersion={generation} Error={ex2}", default(ReadOnlySpan<(string, object)>));
					if (stageType == DiceGameMatchStageType.Select)
					{
						diceGameMatchController.OnPreviewActionsAborted(diceGameActionAbortReason, generation);
					}
					else
					{
						diceGameMatchController.OnActionsAborted(diceGameActionAbortReason, generation);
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
	private struct _003CLeaveAfterSettlementAsync_003Ed__105 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiceGameMatchController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				if (!DiceGameMatchModel.Instance.SettleLeaveRequested)
				{
					DiceGameMatchModel.Instance.SettleLeaveRequested = true;
					val = diceGameMatchController.LeaveInstanceAsync("settlement").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLeaveAfterSettlementAsync_003Ed__105>(ref val, ref this);
						return;
					}
					goto IL_0089;
				}
				result = false;
				goto end_IL_000e;
				IL_0089:
				result = val.GetResult();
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
	private struct _003CLeaveInstanceAsync_003Ed__108 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string reason;

		public DiceGameMatchController _003C_003E4__this;

		private Awaiter<(bool hasResultLeft, bool result)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			bool result;
			try
			{
				try
				{
					Awaiter<(bool, bool)> val;
					if (num != 0)
					{
						val = UniTask.WhenAny<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon(), UniTaskEx.Delay(15000, true, (PlayerLoopTiming)0, default(CancellationToken), false)).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, bool)>, _003CLeaveInstanceAsync_003Ed__108>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					var (flag, flag2) = val.GetResult();
					if (!flag)
					{
						DiceGameMatchModel.Instance.SettleLeaveRequested = false;
						Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] leave instance timed out Reason={reason} Timeout={15000}", default(ReadOnlySpan<(string, object)>));
						diceGameMatchController.ShowRequestTimeout(ConfigMultiTextLang.GetLocalTextNew("DiceGame_LeaveTimeout", (string)null) ?? string.Empty);
						result = false;
					}
					else
					{
						if (!flag2)
						{
							DiceGameMatchModel.Instance.SettleLeaveRequested = false;
							Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] leave instance failed Reason=" + reason, default(ReadOnlySpan<(string, object)>));
							diceGameMatchController.ShowRequestTimeout(ConfigMultiTextLang.GetLocalTextNew("DiceGame_LeaveFailed", (string)null) ?? string.Empty);
						}
						result = flag2;
					}
				}
				catch (Exception ex)
				{
					DiceGameMatchModel.Instance.SettleLeaveRequested = false;
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] leave instance exception Reason=" + reason + " Error=" + ex.Message, default(ReadOnlySpan<(string, object)>));
					diceGameMatchController.ShowRequestTimeout(ConfigMultiTextLang.GetLocalTextNew("DiceGame_LeaveFailed", (string)null) ?? string.Empty);
					result = false;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLeaveSettlementAsync_003Ed__103 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiceGameMatchController _003C_003E4__this;

		private _003C_003Ec__DisplayClass103_0 _003C_003E8__1;

		public DiceGameSettlementDestination destination;

		private CancellationTokenSource _003Cnavigation_003E5__2;

		private CancellationToken _003Ctoken_003E5__3;

		private DiceGameEntryContext _003Ccontext_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			bool result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0091;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass103_0();
				if (diceGameMatchController.SettlementNavigationCancellation == null)
				{
					_003Cnavigation_003E5__2 = new CancellationTokenSource();
					diceGameMatchController.SettlementNavigationCancellation = _003Cnavigation_003E5__2;
					_003Ctoken_003E5__3 = _003Cnavigation_003E5__2.Token;
					_003Ccontext_003E5__4 = DiceGameEntryState.Current;
					_003C_003E8__1.worldReady = new UniTaskCompletionSource();
					EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnNavigationWorldDone);
					goto IL_0091;
				}
				result = false;
				goto end_IL_000e;
				IL_0091:
				try
				{
					Awaiter<int> val;
					Awaiter<bool> val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01ae;
						}
						val2 = UniTaskExtensions.AttachExternalCancellation<bool>(diceGameMatchController.LeaveAfterSettlementAsync(), _003Ctoken_003E5__3).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLeaveSettlementAsync_003Ed__103>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (val2.GetResult())
					{
						val = UniTaskExtensions.AttachExternalCancellation<int>(UniTask.WhenAny(new UniTask[2]
						{
							_003C_003E8__1.worldReady.Task,
							UniTaskEx.Delay(30000, true, (PlayerLoopTiming)0, default(CancellationToken), false)
						}), _003Ctoken_003E5__3).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CLeaveSettlementAsync_003Ed__103>(ref val, ref this);
							return;
						}
						goto IL_01ae;
					}
					result = false;
					goto end_IL_0091;
					IL_01ae:
					if (val.GetResult() != 0)
					{
						throw new TimeoutException("DiceGame settlement navigation world loading timed out.");
					}
					_003Ctoken_003E5__3.ThrowIfCancellationRequested();
					if (diceGameMatchController.SettlementNavigationCancellation != _003Cnavigation_003E5__2)
					{
						result = false;
					}
					else if (_003Ccontext_003E5__4 == null || DiceGameEntryState.Current != _003Ccontext_003E5__4)
					{
						result = true;
					}
					else if (DiceGameModel.Instance.GetViewData(_003Ccontext_003E5__4.ActivityId) == null)
					{
						result = true;
					}
					else
					{
						if (destination == DiceGameSettlementDestination.Activity)
						{
							UiManager.Instance.OpenView(EUiViewName.DiceGameMainView, _003Ccontext_003E5__4.ActivityId);
						}
						result = true;
					}
					end_IL_0091:;
				}
				catch (OperationCanceledException)
				{
					result = false;
				}
				catch (Exception ex2)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] settlement navigation failed: " + ex2.Message, default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				finally
				{
					if (num < 0)
					{
						EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnNavigationWorldDone);
						if (diceGameMatchController.SettlementNavigationCancellation == _003Cnavigation_003E5__2)
						{
							diceGameMatchController.SettlementNavigationCancellation = null;
						}
						_003Cnavigation_003E5__2.Dispose();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cnavigation_003E5__2 = null;
				_003Ctoken_003E5__3 = default;
				_003Ccontext_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cnavigation_003E5__2 = null;
			_003Ctoken_003E5__3 = default;
			_003Ccontext_003E5__4 = null;
			_003C_003Et__builder.SetResult(result);
			void OnNavigationWorldDone()
			{
				((_003C_003Ec__DisplayClass103_0)(object)this).worldReady.TrySetResult();
			}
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
	private struct _003COpenAfterBattleReportAsync_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiceGameMatchController _003C_003E4__this;

		public DiceGameMatchSettleNotify notify;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Invalid comparison between Unknown and I4
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				}
				Awaiter<int?> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018c;
				}
				if (diceGameMatchController.LastSettleNotify == notify)
				{
					DiceGameEntryContext? current = DiceGameEntryState.Current;
					bool flag = current != null && (int)current.ChallengeType == 2;
					bool flag2 = false;
					IEnumerator<int> enumerator = notify.ShowDropIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current > 0)
							{
								flag2 = true;
								break;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					if (!notify.IsRankUp && !flag && !flag2)
					{
						val = diceGameMatchController.LeaveSettlementAsync(DiceGameSettlementDestination.World).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenAfterBattleReportAsync_003Ed__100>(ref val, ref this);
							return;
						}
						goto IL_00f6;
					}
					EUiViewName view;
					if (notify.IsRankUp)
					{
						view = EUiViewName.DiceGameRankPromotionView;
					}
					else
					{
						view = ((!flag) ? EUiViewName.DiceGameRewardSettlementView : EUiViewName.DiceGameBetSettlementView);
					}
					val2 = diceGameMatchController.OpenAttachedToNormalAsync(view, notify).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenAfterBattleReportAsync_003Ed__100>(ref val2, ref this);
						return;
					}
					goto IL_018c;
				}
				result = false;
				goto end_IL_000e;
				IL_018c:
				result = val2.GetResult().HasValue;
				goto end_IL_000e;
				IL_00f6:
				result = val.GetResult();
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
	private struct _003COpenAttachedToNormalAsync_003Ed__101 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int?> _003C_003Et__builder;

		public EUiViewName view;

		public object param;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			int? result2;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					val = UiManager.Instance.OpenViewAsync(view, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenAttachedToNormalAsync_003Ed__101>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				int? result = val.GetResult();
				if (result.HasValue)
				{
					UiModel.Instance.NormalStack.Peek()?.AddChildViewById(result.Value);
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CPrepareBattlePresentationAsync_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchController _003C_003E4__this;

		public int generation;

		public CancellationToken token;

		private DiceGameMatchModel _003Cruntime_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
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
						goto IL_01be;
					}
					_003Cruntime_003E5__2 = diceGameMatchController.GetCurrentMatch();
					if (_003Cruntime_003E5__2 == null)
					{
						throw new InvalidOperationException("Battle runtime is unavailable.");
					}
					diceGameMatchController.CheckInitializationCurrent(generation, token);
					diceGameMatchController.TryStartMainViewPreparation();
					if (BattleUiControl.Instance.GetMainViewName() != EUiViewName.DiceGameBattleMainView)
					{
						throw new InvalidOperationException("DiceGame main view is not registered for the current dungeon.");
					}
					val2 = BattleUiControl.Instance.OpenBattleViewFromLoading().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareBattlePresentationAsync_003Ed__58>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val2.GetResult() || diceGameMatchController.BattleMainView == null)
				{
					throw new InvalidOperationException("DiceGame main view failed to open through the framework.");
				}
				diceGameMatchController.CheckInitializationCurrent(generation, token);
				DiceGameBattleMainView? battleMainView = diceGameMatchController.BattleMainView;
				if (battleMainView == null || !battleMainView.EnsureDefaultBattleCameraReady())
				{
					throw new InvalidOperationException("DiceGame UI camera is unavailable.");
				}
				diceGameMatchController.FreezePlayerMovement();
				diceGameMatchController.BattleMainView?.RefreshSession();
				diceGameMatchController.BattleMainView?.PrepareInitialEntityViews(_003Cruntime_003E5__2);
				if (diceGameMatchController.BattleMainView != null)
				{
					UniTask val3 = diceGameMatchController.BattleMainView.BindWeatherViewsAsync(_003Cruntime_003E5__2, token);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareBattlePresentationAsync_003Ed__58>(ref val, ref this);
						return;
					}
					goto IL_01be;
				}
				goto end_IL_000e;
				IL_01be:
				val.GetResult();
				diceGameMatchController.CheckInitializationCurrent(generation, token);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cruntime_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cruntime_003E5__2 = null;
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
	private struct _003CPrepareDicePresentationAsync_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchController _003C_003E4__this;

		public int generation;

		public CancellationToken token;

		private DiceGameMatchModel _003Cruntime_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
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
						goto IL_0181;
					}
					diceGameMatchController.CheckInitializationCurrent(generation, token);
					_003Cruntime_003E5__2 = diceGameMatchController.GetCurrentMatch();
					if (_003Cruntime_003E5__2 == null)
					{
						throw new InvalidOperationException("Battle runtime is unavailable.");
					}
					diceGameMatchController.SetupFlowPresentation();
					val2 = (diceGameMatchController.BoardPresentation ?? throw new InvalidOperationException("Battle board failed to initialize.")).UpdateDiceVisualsAsync(_003Cruntime_003E5__2.EntitiesByIncId, token);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareDicePresentationAsync_003Ed__59>(ref val, ref this);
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
				diceGameMatchController.CheckInitializationCurrent(generation, token);
				diceGameMatchController.FreezePlayerMovement();
				diceGameMatchController.BattleMainView?.RefreshSession();
				diceGameMatchController.BattleMainView?.PrepareInitialEntityViews(_003Cruntime_003E5__2);
				if (diceGameMatchController.BattleMainView != null)
				{
					val2 = diceGameMatchController.BattleMainView.BindWeatherViewsAsync(_003Cruntime_003E5__2, token);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareDicePresentationAsync_003Ed__59>(ref val, ref this);
						return;
					}
					goto IL_0181;
				}
				goto end_IL_000e;
				IL_0181:
				val.GetResult();
				diceGameMatchController.CheckInitializationCurrent(generation, token);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cruntime_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cruntime_003E5__2 = null;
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
	private struct _003CPresentSettlementAsync_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchController _003C_003E4__this;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				DiceGameMatchSettleNotify lastSettleNotify = diceGameMatchController.LastSettleNotify;
				if (lastSettleNotify == null)
				{
					throw new InvalidOperationException("Settlement protocol is unavailable.");
				}
				if (diceGameMatchController.BattleMainView != null)
				{
					CloseBattlePopups();
					val = diceGameMatchController.OpenAttachedToNormalAsync(EUiViewName.DiceGameSettlementView, lastSettleNotify).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CPresentSettlementAsync_003Ed__65>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
				if (!val.GetResult().HasValue)
				{
					throw new InvalidOperationException("DiceGame settlement view failed to open.");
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
	private struct _003CPresentSettlementStageAsync_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchController _003C_003E4__this;

		public int generation;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = diceGameMatchController.GetFsm().DispatchStageOperationAsync(DiceGameMatchStageType.Settle, diceGameMatchController.PresentSettlementAsync, generation);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPresentSettlementStageAsync_003Ed__64>(ref val2, ref this);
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
					if (generation == diceGameMatchController.GetMatchVersion())
					{
						diceGameMatchController.RefreshInput();
					}
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] settlement presentation failed MatchVersion={generation} Error={value}", default(ReadOnlySpan<(string, object)>));
					diceGameMatchController.OnActionsAborted(DiceGameActionAbortReason.PlaybackError, generation);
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
	private struct _003CQueueInitializationAsync_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchController _003C_003E4__this;

		public Func<UniTask> operation;

		public int generation;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = diceGameMatchController.GetFsm().DispatchStageOperationAsync(DiceGameMatchStageType.Init, operation, generation);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CQueueInitializationAsync_003Ed__57>(ref val2, ref this);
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
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex2)
				{
					if (generation == diceGameMatchController.GetMatchVersion())
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] initialization failed MatchVersion={generation} Error={ex2}", default(ReadOnlySpan<(string, object)>));
						diceGameMatchController.FailBattleInitialization(generation, ex2.Message);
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
	private struct _003CReleaseGameplayPendingAfterTimeout_003Ed__130 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int serial;

		public DiceGameMatchController _003C_003E4__this;

		public int generation;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.Delay(10000, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReleaseGameplayPendingAfterTimeout_003Ed__130>(ref val2, ref this);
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
				if (serial == diceGameMatchController.GameplayRequestSerial && generation == diceGameMatchController.GetMatchVersion() && diceGameMatchController.RequestPending)
				{
					diceGameMatchController.GameplayRequestSerial++;
					diceGameMatchController.RequestPending = false;
					if (DiceGameMatchModel.Instance.QuitProgress == DiceGameQuitProgress.InFlight)
					{
						DiceGameMatchModel.Instance.QuitProgress = DiceGameQuitProgress.None;
					}
					diceGameMatchController.RefreshInput();
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] gameplay request timeout Serial={serial}", default(ReadOnlySpan<(string, object)>));
					if (DiceGameMatchModel.Instance.ActionGateClosed && !diceGameMatchController.QuitRequested)
					{
						diceGameMatchController.ShowSafeExit(ConfigMultiTextLang.GetLocalTextNew("DiceGame_PlaybackFailed", (string)null) ?? string.Empty);
					}
					diceGameMatchController.ContinueAfterRequestFailure();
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
	private struct _003CReleaseSelectPendingAfterTimeout_003Ed__132 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int serial;

		public DiceGameMatchController _003C_003E4__this;

		public int generation;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.Delay(10000, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReleaseSelectPendingAfterTimeout_003Ed__132>(ref val2, ref this);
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
				if (serial == diceGameMatchController.SelectRequestSerial && generation == diceGameMatchController.GetMatchVersion() && diceGameMatchController.RequestPending)
				{
					diceGameMatchController.SelectRequestSerial++;
					diceGameMatchController.RequestPending = false;
					diceGameMatchController.RollbackPendingSelection();
					diceGameMatchController.RefreshInput();
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] select dice request timeout Serial={serial}", default(ReadOnlySpan<(string, object)>));
					diceGameMatchController.ShowRequestTimeout(ConfigMultiTextLang.GetLocalTextNew("DiceGame_SelectTimeout", (string)null) ?? string.Empty);
					diceGameMatchController.ContinueAfterRequestFailure();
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
	private struct _003CSendEmoji_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiceGameMatchController _003C_003E4__this;

		public int emojiId;

		private int _003Cgeneration_003E5__2;

		private UniTask<IMessage> _003Crequest_003E5__3;

		private long _003Cstart_003E5__4;

		private Awaiter _003C_003Eu__1;

		private Awaiter<IMessage> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Expected Obj, but got Unknown
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			bool result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0064;
				}
				DiceGameMatchModel currentMatch = diceGameMatchController.GetCurrentMatch();
				if (currentMatch != null && !diceGameMatchController.QuitRequested && diceGameMatchController.LastSettleNotify == null && !DiceGameMatchModel.Instance.EmojiPending && !(diceGameMatchController.GetEmojiCooldownRemaining() > 0f))
				{
					_003Cgeneration_003E5__2 = diceGameMatchController.GetMatchVersion();
					DiceGameMatchModel.Instance.EmojiPending = true;
					goto IL_0064;
				}
				result = false;
				goto end_IL_000e;
				IL_0064:
				try
				{
					Awaiter<IMessage> val;
					if (num != 0)
					{
						if (num != 1)
						{
							_003Crequest_003E5__3 = Net.Instance.CallAsync((ERequestMessageId)22273, (IMessage)new DiceGameMatchEmojiSendRequest
							{
								MatchId = currentMatch.MatchId,
								EmojiId = emojiId
							}, 10000);
							_003Cstart_003E5__4 = Environment.TickCount64;
							goto IL_018e;
						}
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01f5;
					}
					Awaiter val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0187;
					IL_018e:
					if ((int)_003Crequest_003E5__3.Status != 0)
					{
						val = _003Crequest_003E5__3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendEmoji_003Ed__56>(ref val, ref this);
							return;
						}
						goto IL_01f5;
					}
					if (_003Cgeneration_003E5__2 != diceGameMatchController.GetMatchVersion())
					{
						UniTaskExtensions.Forget<IMessage>(_003Crequest_003E5__3);
						result = false;
					}
					else
					{
						if (Environment.TickCount64 - _003Cstart_003E5__4 <= 10000)
						{
							UniTask val3 = UniTaskEx.Delay(50, true, (PlayerLoopTiming)0, default(CancellationToken), false);
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSendEmoji_003Ed__56>(ref val2, ref this);
								return;
							}
							goto IL_0187;
						}
						UniTaskExtensions.Forget<IMessage>(_003Crequest_003E5__3);
						Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] emote request timed out", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
					goto end_IL_0064;
					IL_0187:
					val2.GetResult();
					goto IL_018e;
					IL_01f5:
					IMessage result2 = val.GetResult();
					DiceGameMatchEmojiSendResponse val4 = (DiceGameMatchEmojiSendResponse)(object)((result2 is DiceGameMatchEmojiSendResponse) ? result2 : null);
					if (_003Cgeneration_003E5__2 != diceGameMatchController.GetMatchVersion())
					{
						result = false;
					}
					else if (val4 == null)
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGame] emote request timed out", default(ReadOnlySpan<(string, object)>));
						result = false;
					}
					else if ((int)val4.ErrorCode != 0)
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] emote request failed code={val4.ErrorCode}", default(ReadOnlySpan<(string, object)>));
						diceGameMatchController.ShowResponseError(val4.ErrorCode, (EResponseMessageId)19495);
						result = false;
					}
					else
					{
						DiceGameMatchModel.Instance.NextEmojiTime = Environment.TickCount64 + 3000;
						diceGameMatchController.BattleMainView?.PlayEmoteAnim(self: true, emojiId);
						result = true;
					}
					end_IL_0064:;
				}
				finally
				{
					if (num < 0 && _003Cgeneration_003E5__2 == diceGameMatchController.GetMatchVersion())
					{
						DiceGameMatchModel.Instance.EmojiPending = false;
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
	private struct _003CWatchQuitSettlementAsync_003Ed__114 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int generation;

		public DiceGameMatchController _003C_003E4__this;

		public long matchId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.Delay(15000, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWatchQuitSettlementAsync_003Ed__114>(ref val2, ref this);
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
				if (generation == diceGameMatchController.GetMatchVersion() && diceGameMatchController.LastSettleNotify == null && DiceGameMatchModel.Instance.QuitRequested && diceGameMatchController.IsCurrentMatch(matchId))
				{
					DiceGameMatchModel.Instance.ActionGateClosed = true;
					diceGameMatchController.RefreshInput();
					Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] quit succeeded but settle notify timed out MatchId={matchId}", default(ReadOnlySpan<(string, object)>));
					diceGameMatchController.ShowSafeExit(ConfigMultiTextLang.GetLocalTextNew("DiceGame_QuitSettleTimeout", (string)null) ?? string.Empty, forceLeave: true);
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
	private struct _003CWatchTurnResolutionAsync_003Ed__145 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationTokenSource cancellation;

		public DiceGameMatchController _003C_003E4__this;

		public int generation;

		public long matchId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchController diceGameMatchController = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(15000, true, (PlayerLoopTiming)0, default(CancellationToken), false), cancellation.Token);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWatchTurnResolutionAsync_003Ed__145>(ref val2, ref this);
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
					cancellation.Token.ThrowIfCancellationRequested();
					DiceGameMatchModel currentMatch = diceGameMatchController.GetCurrentMatch();
					if (diceGameMatchController.TurnResolutionCancellation == cancellation && generation == diceGameMatchController.GetMatchVersion() && currentMatch != null && currentMatch.MatchId == matchId && currentMatch.Fsm.DicePhase == DiceGameDicePhase.AwaitTurnResolution && !currentMatch.Fsm.IsBusy() && !currentMatch.QuitRequested && diceGameMatchController.LastSettleNotify == null)
					{
						currentMatch.ActionGateClosed = true;
						diceGameMatchController.RefreshInput();
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] turn resolution timed out MatchId={matchId}", default(ReadOnlySpan<(string, object)>));
						diceGameMatchController.ShowSafeExit(ConfigMultiTextLang.GetLocalTextNew("DiceGame_TurnResolutionTimeout", (string)null) ?? string.Empty);
					}
				}
				catch (OperationCanceledException)
				{
				}
				finally
				{
					if (num < 0)
					{
						if (diceGameMatchController.TurnResolutionCancellation == cancellation)
						{
							diceGameMatchController.TurnResolutionCancellation = null;
						}
						cancellation.Dispose();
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

	internal bool Enabled;

	internal bool MainViewPreparing;

	internal int MainViewGeneration = -1;

	internal int MainViewPrepareCount;

	internal int AcceptedNotifyCount;

	internal bool RequestPending;

	internal DiceGameBoardPresentation? BoardPresentation;

	internal BaseMoveComponent? FrozenPlayerMoveComponent;

	internal int SettleHandledCount;

	internal int LastBoardInputBlockers = -1;

	internal DiceGameMainView? MainView;

	internal DiceGameBattleMainView? BattleMainView;

	internal DiceGamePrepareView? PrepareState;

	internal int SelectRequestSerial;

	private readonly List<int> BufferedDiceSelectionChanges = new List<int>();

	internal int GameplayRequestSerial;

	private readonly List<DiceGameBoardPresentation> RetiringPresenters = new List<DiceGameBoardPresentation>();

	private CancellationTokenSource? TurnResolutionCancellation;

	private const int GameplayRequestTimeoutMs = 10000;

	private const int QuitSettleTimeoutMs = 15000;

	private const int TurnResolutionTimeoutMs = 15000;

	private const int LeaveInstanceTimeoutMs = 15000;

	private const string EmptyScoreSelectionTipsTextId = "FateDice_Ingame_SettleConfirm";

	private CancellationTokenSource? SettlementNavigationCancellation;

	private static DiceGameMatchController? _Instance;

	internal DiceGameMatchSettleNotify? LastSettleNotify => DiceGameMatchModel.Instance.Fsm.GetSettleStage().SettleNotify;

	internal bool QuitRequested => DiceGameMatchModel.Instance.QuitRequested;

	public static DiceGameMatchController Instance => _Instance;

	internal int GetMatchVersion()
	{
		if (this != Instance)
		{
			return -1;
		}
		return DiceGameMatchModel.Instance?.MatchVersion ?? (-1);
	}

	internal DiceGameMatchModel? GetCurrentMatch()
	{
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		if (instance == null || !instance.HasMatch)
		{
			return null;
		}
		return instance;
	}

	internal DiceGameMatchState GetMatchStatus()
	{
		if (DiceGameMatchModel.Instance.Exiting)
		{
			return DiceGameMatchState.Exiting;
		}
		if (DiceGameMatchModel.Instance.SettlementPresented)
		{
			return DiceGameMatchState.Settling;
		}
		if (DiceGameMatchModel.Instance.Fsm.IsBusy())
		{
			return DiceGameMatchState.PlayingActions;
		}
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		bool flag = currentMatch == null || !currentMatch.IsSelfTurn;
		if (!flag)
		{
			DiceGameDicePhase dicePhase = currentMatch.Fsm.DicePhase;
			bool flag2 = ((dicePhase == DiceGameDicePhase.PreparingRoll || dicePhase == DiceGameDicePhase.Selecting) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return DiceGameMatchState.AwaitTurn;
		}
		return DiceGameMatchState.Operable;
	}

	internal bool CanOperateMatch()
	{
		if (GetMatchStatus() == DiceGameMatchState.Operable && !RequestPending && !DiceGameMatchModel.Instance.ActionGateClosed && !DiceGameMatchModel.Instance.QuitRequested && LastSettleNotify == null && DiceGameMatchModel.Instance.HasMatch)
		{
			if (!DiceGameMatchModel.Instance.PresentationReady)
			{
				return GlobalData.GameInstance == null;
			}
			return true;
		}
		return false;
	}

	internal bool CanRollDice()
	{
		if (DiceGameMatchModel.Instance.Fsm.DicePhase == DiceGameDicePhase.PreparingRoll)
		{
			return CanOperateMatch();
		}
		return false;
	}

	internal bool CanDecideDice()
	{
		if (DiceGameMatchModel.Instance.Fsm.DicePhase == DiceGameDicePhase.Selecting)
		{
			return CanOperateMatch();
		}
		return false;
	}

	internal bool IsGrabbedDice(long incId)
	{
		if (incId < int.MinValue || incId > int.MaxValue)
		{
			return false;
		}
		DiceGameMatchModel? currentMatch = GetCurrentMatch();
		if (currentMatch == null)
		{
			return false;
		}
		return currentMatch.GetDicePresentation((int)incId)?.State == DiceGameDiceState.Grabbed;
	}

	internal DiceGameDiceInteraction GetDiceInteraction(long incId)
	{
		if (incId < int.MinValue || incId > int.MaxValue)
		{
			return DiceGameDiceInteraction.None;
		}
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (currentMatch == null)
		{
			return DiceGameDiceInteraction.None;
		}
		DiceGameDiceDataComponent diceGameDiceDataComponent = currentMatch.GetEntity((int)incId)?.GetComponent<DiceGameDiceDataComponent>();
		if (diceGameDiceDataComponent == null)
		{
			return DiceGameDiceInteraction.None;
		}
		if (diceGameDiceDataComponent.State == DiceGameDiceState.Grabbed)
		{
			return DiceGameDiceInteraction.Inspect;
		}
		switch (currentMatch.Fsm.DicePhase)
		{
		case DiceGameDicePhase.PreparingRoll:
			return DiceGameDiceInteraction.Inspect;
		case DiceGameDicePhase.Selecting:
			if (diceGameDiceDataComponent.State == DiceGameDiceState.OnTable && currentMatch.IsSelfTurn && diceGameDiceDataComponent.OwnerPlayer == currentMatch.SelfPlayer && NoLinq.Contains<int>((IEnumerable<int>)currentMatch.GetDiceThrowIncIds(), diceGameDiceDataComponent.IncId))
			{
				return DiceGameDiceInteraction.Select;
			}
			return DiceGameDiceInteraction.None;
		default:
			return DiceGameDiceInteraction.None;
		}
	}

	internal bool IsSelectionRequestInFlight()
	{
		if (RequestPending)
		{
			return DiceGameMatchModel.Instance.PendingSelectionRollback != null;
		}
		return false;
	}

	private bool CanBufferDiceSelection()
	{
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (currentMatch == null || !currentMatch.IsSelfTurn || currentMatch.Fsm.DicePhase != DiceGameDicePhase.Selecting || !currentMatch.PresentationReady || currentMatch.Exiting || currentMatch.ActionGateClosed || currentMatch.QuitRequested || BattleMainView == null || LastSettleNotify != null)
		{
			return false;
		}
		DiceGameMatchStageFsm fsm = currentMatch.Fsm;
		if (RequestPending)
		{
			bool flag = IsSelectionRequestInFlight();
			bool flag2 = fsm.IsBusy();
			if (flag)
			{
				return !flag2;
			}
			return false;
		}
		return fsm.IsSelectPreviewBusy();
	}

	internal bool CanSwipeSelectDice()
	{
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (currentMatch == null || !currentMatch.IsSelfTurn || currentMatch.Fsm.DicePhase != DiceGameDicePhase.Selecting)
		{
			return false;
		}
		DiceGameBoardPresentation boardPresentation = BoardPresentation;
		if (boardPresentation == null || !boardPresentation.FlowEnabled)
		{
			return false;
		}
		bool flag = boardPresentation.IsInputEnabled();
		bool flag2 = boardPresentation.IsDiceMotionRunning();
		bool flag3 = boardPresentation.IsSelectionReady();
		if ((!flag | flag2) || !flag3)
		{
			return false;
		}
		if (CanDecideDice())
		{
			return true;
		}
		return CanBufferDiceSelection();
	}

	internal bool IsDicePendingOrSelected(int diceEntityIncId)
	{
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (currentMatch == null)
		{
			return false;
		}
		IReadOnlyList<int> pendingDiceSelection = currentMatch.PendingDiceSelection;
		bool flag = NoLinq.Contains<int>((IEnumerable<int>)(pendingDiceSelection ?? currentMatch.SelectionState.Snapshot()), diceEntityIncId);
		if (NoLinq.Contains<int>((IEnumerable<int>)BufferedDiceSelectionChanges, diceEntityIncId))
		{
			flag = !flag;
		}
		return flag;
	}

	internal bool CanAddDiceToSwipe(int diceEntityIncId)
	{
		if (GetDiceInteraction(diceEntityIncId) != DiceGameDiceInteraction.Select)
		{
			return false;
		}
		if (!CanSwipeSelectDice())
		{
			return false;
		}
		return !IsDicePendingOrSelected(diceEntityIncId);
	}

	internal int SubmitSwipeDiceSelection(IReadOnlyList<int> swipedDiceIncIds)
	{
		if (swipedDiceIncIds.Count == 0)
		{
			return 0;
		}
		if (!CanSwipeSelectDice())
		{
			return 0;
		}
		List<int> list = new List<int>(swipedDiceIncIds.Count);
		foreach (int swipedDiceIncId in swipedDiceIncIds)
		{
			if (GetDiceInteraction(swipedDiceIncId) == DiceGameDiceInteraction.Select)
			{
				bool flag = IsDicePendingOrSelected(swipedDiceIncId);
				bool flag2 = NoLinq.Contains<int>((IEnumerable<int>)list, swipedDiceIncId);
				if (!(flag | flag2))
				{
					list.Add(swipedDiceIncId);
				}
			}
		}
		if (list.Count == 0)
		{
			return 0;
		}
		if (CanBufferDiceSelection())
		{
			foreach (int item in list)
			{
				AddOrRemoveDiceIncId(BufferedDiceSelectionChanges, item);
			}
			return list.Count;
		}
		if (!CanDecideDice())
		{
			return 0;
		}
		IReadOnlyList<int> readOnlyList = DiceGameMatchModel.Instance.SelectionState.Snapshot();
		List<int> list2 = new List<int>(readOnlyList.Count + list.Count);
		list2.AddRange(readOnlyList);
		foreach (int item2 in list)
		{
			AddOrRemoveDiceIncId(list2, item2);
		}
		SendSelectDiceRequest(list2, readOnlyList);
		RefreshInput();
		return list.Count;
	}

	internal bool CanSubmitSelection()
	{
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (currentMatch == null || currentMatch.Fsm.DicePhase != DiceGameDicePhase.Selecting || !currentMatch.PreviewConfirmed || currentMatch.PendingDiceSelection != null)
		{
			return false;
		}
		IReadOnlyList<int> readOnlyList = currentMatch.SelectionState.Snapshot();
		bool flag = AreSelectionTargetsAvailable(currentMatch, readOnlyList);
		return (readOnlyList.Count > 0) & flag;
	}

	private static bool AreSelectionTargetsAvailable(DiceGameMatchModel model, IReadOnlyList<int> selectedIncIds)
	{
		HashSet<int> hashSet = new HashSet<int>();
		IReadOnlyList<int> diceThrowIncIds = model.GetDiceThrowIncIds();
		foreach (int selectedIncId in selectedIncIds)
		{
			DiceGameDiceDataComponent dicePresentation = model.GetDicePresentation(selectedIncId);
			if (!hashSet.Add(selectedIncId) || !NoLinq.Contains<int>((IEnumerable<int>)diceThrowIncIds, selectedIncId) || dicePresentation == null || dicePresentation.State != DiceGameDiceState.OnTable || dicePresentation.OwnerPlayer == null || dicePresentation.OwnerPlayer != model.SelfPlayer)
			{
				return false;
			}
		}
		return true;
	}

	internal bool CanContinueSelection()
	{
		return CanSubmitSelection();
	}

	internal bool ShouldShowHotDiceHint()
	{
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (currentMatch == null || !currentMatch.IsSelfTurn || currentMatch.Fsm.DicePhase != DiceGameDicePhase.Selecting || !currentMatch.PreviewConfirmed || currentMatch.QuitRequested || currentMatch.Exiting || currentMatch.ActionGateClosed)
		{
			return false;
		}
		bool flag = IsSelectionRequestInFlight();
		if (RequestPending && !flag)
		{
			return false;
		}
		bool flag2 = currentMatch.Fsm.IsBusy();
		bool flag3 = currentMatch.Fsm.IsSelectPreviewBusy();
		if (flag2 && !flag3)
		{
			return false;
		}
		IReadOnlyList<int> readOnlyList = currentMatch.SelectionState.Snapshot();
		if (AreSelectionTargetsAvailable(currentMatch, readOnlyList) && readOnlyList.Count > 0)
		{
			return readOnlyList.Count == currentMatch.GetDiceThrowCount();
		}
		return false;
	}

	internal void OnPlaybackSpeedClicked()
	{
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (currentMatch == null || currentMatch.QuitRequested || currentMatch.Exiting)
		{
			return;
		}
		currentMatch.SetPlaybackSpeed(DiceGameMatchDefine.GetNextPlaybackSpeed(currentMatch.PlaybackSpeed));
		if (LocalStorage.HasPlayerId())
		{
			int value = NoLinq.IndexOf<float>(DiceGameMatchDefine.SpeedList, currentMatch.PlaybackSpeed) + 1;
			if (!LocalStorage.SetPlayer(ELocalStoragePlayerKey.DiceGamePlaybackSpeed, value))
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] failed to save playback speed Speed={currentMatch.PlaybackSpeed}", default(ReadOnlySpan<(string, object)>));
			}
		}
		BattleMainView?.RefreshPlaybackSpeed();
	}

	internal float GetEmojiCooldownRemaining()
	{
		return Math.Max(0f, (float)(DiceGameMatchModel.Instance.NextEmojiTime - Environment.TickCount64) / 1000f);
	}

	private void ResetPresentationState()
	{
		CancelTurnResolutionWatch();
		DiceGameMatchModel.Instance.PresentationReady = false;
		LastBoardInputBlockers = -1;
		DiceGameMatchModel.Instance.SettlementPresented = false;
		DiceGameMatchModel.Instance.EmojiPending = false;
		DiceGameMatchModel.Instance.NextEmojiTime = 0L;
		DiceGameMatchModel.Instance.FailureDialogShown = false;
	}

	internal void OnFsmIdle(DiceGameMatchStageFsm fsm)
	{
		if (this != Instance)
		{
			return;
		}
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		if (instance != null && fsm == instance.Fsm)
		{
			ReleaseStoppedPresenters();
			FlushBufferedDiceSelection();
			RefreshInput();
			if (fsm.DicePhase == DiceGameDicePhase.AwaitTurnResolution)
			{
				StartTurnResolutionWatch();
			}
			else
			{
				CancelTurnResolutionWatch();
			}
			TryPresentSettlement();
		}
	}

	private void RefreshInput()
	{
		try
		{
			BattleMainView?.RefreshFlowState();
		}
		catch (Exception value)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] controller presentation failed Operation=RefreshFlowState Stage={DiceGameMatchModel.Instance.Fsm.GetCurrentState()?.GetType().Name} MatchId={DiceGameMatchModel.Instance.MatchId} MatchVersion={DiceGameMatchModel.Instance.MatchVersion} Error={value}", default(ReadOnlySpan<(string, object)>));
		}
		RefreshBoardInput();
	}

	internal void RefreshBoardInput()
	{
		int num = 0;
		if (!DiceGameMatchModel.Instance.PresentationReady)
		{
			num |= 1;
		}
		if (RequestPending)
		{
			num |= 4;
		}
		if (BattleMainView == null)
		{
			num |= 8;
		}
		if (DiceGameMatchModel.Instance.Fsm.GetPendingProtocolCount() != 0)
		{
			num |= 0x10;
		}
		if (LastSettleNotify != null)
		{
			num |= 0x20;
		}
		if (DiceGameMatchModel.Instance.ActionGateClosed)
		{
			num |= 0x40;
		}
		if (DiceGameMatchModel.Instance.QuitRequested)
		{
			num |= 0x80;
		}
		bool flag;
		switch (DiceGameMatchModel.Instance.Fsm.DicePhase)
		{
		case DiceGameDicePhase.None:
		case DiceGameDicePhase.Rolling:
		case DiceGameDicePhase.AwaitTurnResolution:
		case DiceGameDicePhase.WaitingRoundStart:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			num |= 0x100;
		}
		DiceGameMatchStageFsm fsm = DiceGameMatchModel.Instance.Fsm;
		if (fsm != null && fsm.IsBusy())
		{
			num |= 0x400;
		}
		bool flag2 = num == 0 || CanBufferDiceSelection();
		if (num != LastBoardInputBlockers)
		{
			LastBoardInputBlockers = num;
			if (GlobalData.GameInstance != null)
			{
				Log.Instance.Info((ELogModule)202, (ELogAuthor)44, $"[DiceGame][InputGate] Ready={flag2} Blockers={num} State={GetMatchStatus()} Pending={RequestPending} Batches={DiceGameMatchModel.Instance.Fsm.GetPendingProtocolCount()}", default(ReadOnlySpan<(string, object)>));
			}
		}
		BoardPresentation?.SetInputEnabled(flag2);
		try
		{
			BattleMainView?.RefreshDiceRaycastInput();
		}
		catch (Exception value)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] controller presentation failed Operation=RefreshDiceRaycastInput Stage={DiceGameMatchModel.Instance.Fsm.GetCurrentState()?.GetType().Name} MatchId={DiceGameMatchModel.Instance.MatchId} MatchVersion={DiceGameMatchModel.Instance.MatchVersion} Error={value}", default(ReadOnlySpan<(string, object)>));
		}
		SyncFlowSelection();
	}

	internal void SetShakeHeld(bool held)
	{
		if (!held || CanRollDice())
		{
			bool flag = BoardPresentation?.SetShakeHeld(held) ?? false;
			if ((held & flag) && IsSelfSingleDieReadyToRoll())
			{
				BattleMainView?.TryBeginLastDieZoomIn();
			}
			else if (!held && !RequestPending && DiceGameMatchModel.Instance.Fsm.DicePhase != DiceGameDicePhase.Rolling)
			{
				BattleMainView?.EndLastDieCamera();
			}
		}
	}

	private bool IsSelfSingleDieReadyToRoll()
	{
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (currentMatch == null || !currentMatch.IsSelfTurn)
		{
			return false;
		}
		if (BoardPresentation != null && BoardPresentation.FlowEnabled)
		{
			int activeDiceCount = BoardPresentation.GetActiveDiceCount(self: true);
			if (activeDiceCount > 0)
			{
				return activeDiceCount == 1;
			}
		}
		DiceGamePlayerDataComponent selfPlayer = currentMatch.SelfPlayer;
		if (selfPlayer == null)
		{
			return false;
		}
		int num = 0;
		foreach (DiceGameDiceDataComponent die in selfPlayer.Dice)
		{
			if (die.State != DiceGameDiceState.Grabbed)
			{
				num++;
			}
		}
		return num == 1;
	}

	internal void OnDiceShortClicked(int incId)
	{
		switch (GetDiceInteraction(incId))
		{
		case DiceGameDiceInteraction.Inspect:
			if (OnDieDetailsRequested(incId))
			{
				AudioSystem.Instance.PostEvent("play_ui_dice_button_click_dice");
			}
			break;
		case DiceGameDiceInteraction.Select:
			if (ToggleDiceSelection(incId))
			{
				AudioSystem.Instance.PostEvent("play_ui_dice_button_click_dice");
			}
			break;
		}
	}

	internal bool OnDieDetailsRequested(long incId)
	{
		if (IsSelectionRequestInFlight() || !DiceGameMatchModel.Instance.PresentationReady || DiceGameMatchModel.Instance.Fsm.GetPendingProtocolCount() > 0 || DiceGameMatchModel.Instance.Fsm.IsBusy() || DiceGameMatchModel.Instance.QuitRequested || incId < int.MinValue || incId > int.MaxValue)
		{
			return false;
		}
		DiceGameMatchModel? currentMatch = GetCurrentMatch();
		if (currentMatch != null && currentMatch.EntitiesByIncId.TryGetValue((int)incId, out DiceGameEntityDataComponent value))
		{
			DiceGameBattleTipsView.ShowEntity(value);
			return true;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CSendEmoji_003Ed__56))]
	internal UniTask<bool> SendEmoji(int emojiId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSendEmoji_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.emojiId = emojiId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendEmoji_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CQueueInitializationAsync_003Ed__57))]
	private UniTask QueueInitializationAsync(int generation, Func<UniTask> operation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CQueueInitializationAsync_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj.operation = operation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueueInitializationAsync_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareBattlePresentationAsync_003Ed__58))]
	internal UniTask PrepareBattlePresentationAsync(int generation, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareBattlePresentationAsync_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareBattlePresentationAsync_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareDicePresentationAsync_003Ed__59))]
	internal UniTask PrepareDicePresentationAsync(int generation, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareDicePresentationAsync_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareDicePresentationAsync_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckInitializationCurrent(int generation, CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		if (generation != GetMatchVersion())
		{
			throw new OperationCanceledException();
		}
		if (DiceGameMatchModel.Instance.ActionGateClosed)
		{
			throw new InvalidOperationException("Battle initialization was aborted.");
		}
	}

	internal void CompleteBattleInitialization()
	{
		DiceGameMatchModel.Instance.PresentationReady = true;
		RefreshInput();
		TryPresentSettlement();
	}

	internal void FailBattleInitialization(int generation, string detail)
	{
		if (generation == GetMatchVersion())
		{
			DiceGameMatchModel.Instance.ActionGateClosed = true;
			if (!QuitRequested)
			{
				RequestPending = false;
			}
			GetFsm().GetInitStage().ReleaseWorldPreparation();
			GetFsm().CancelAll();
			GetFsm().GetInitStage().MarkFailed();
			BoardPresentation?.Cancel();
			RefreshBoardInput();
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] " + detail, default(ReadOnlySpan<(string, object)>));
			RefreshInput();
			if (!TryPresentSettlement() && !QuitRequested)
			{
				ShowSafeExit(ConfigMultiTextLang.GetLocalTextNew("DiceGame_InitFailed", (string)null) ?? string.Empty);
			}
		}
	}

	private bool TryPresentSettlement()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (LastSettleNotify == null || RequestPending)
		{
			return false;
		}
		if (DiceGameMatchModel.Instance.SettlementPresented)
		{
			return true;
		}
		if (DiceGameMatchModel.Instance.ActionGateClosed)
		{
			ShutdownFlowPresentation();
			GetFsm().CancelAll();
		}
		if (DiceGameMatchModel.Instance.Fsm.IsBusy())
		{
			return false;
		}
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		if (GlobalData.GameInstance != null && (BattleMainView == null || (!instance.PresentationReady && !instance.ActionGateClosed && instance.QuitProgress != DiceGameQuitProgress.Accepted)))
		{
			return false;
		}
		DiceGameMatchModel.Instance.SettlementPresented = true;
		BoardPresentation?.SetInputEnabled(enabled: false);
		UniTaskExtensions.Forget(PresentSettlementStageAsync(GetMatchVersion()));
		return true;
	}

	[AsyncStateMachine(typeof(_003CPresentSettlementStageAsync_003Ed__64))]
	private UniTask PresentSettlementStageAsync(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPresentSettlementStageAsync_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPresentSettlementStageAsync_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPresentSettlementAsync_003Ed__65))]
	private UniTask PresentSettlementAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPresentSettlementAsync_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPresentSettlementAsync_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CloseMatchViews()
	{
		CloseBattlePopups();
		UiManager.Instance.CloseView(EUiViewName.DiceGameRewardSettlementView);
		UiManager.Instance.CloseView(EUiViewName.DiceGameBetSettlementView);
		UiManager.Instance.CloseView(EUiViewName.DiceGameRankPromotionView);
	}

	private static void CloseBattlePopups()
	{
		UiManager instance = UiManager.Instance;
		instance.CloseView(EUiViewName.DiceGameTipsView);
		instance.CloseView(EUiViewName.DiceGameBattleTipsView);
		instance.CloseView(EUiViewName.DiceGameConfirmView);
		DiceGameBattlePopups.ClosePresentationViews();
		instance.CloseView(EUiViewName.DiceGameRulesView);
		instance.CloseView(EUiViewName.DiceGameEmoteView);
	}

	protected override bool OnClear()
	{
		CancelSettlementNavigation();
		Disable();
		return ((ControllerBase)this).OnClear();
	}

	public void Enable()
	{
		if (!Enabled)
		{
			Enabled = true;
			EventSystem.Instance.Add<int, int>(EEventName.OnInstanceChange, OnInstanceChangeEvt);
			EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
			EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		}
	}

	public void Disable()
	{
		CancelSettlementNavigation();
		if (Enabled)
		{
			Enabled = false;
			EventSystem.Instance.Remove(EEventName.OnInstanceChange, (Delegate)new Action<int, int>(OnInstanceChangeEvt));
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
			EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
			ClearGate();
		}
	}

	public void ResetForNewMatch()
	{
		CancelSettlementNavigation();
		ResetMatchContext(clearStatistics: false);
		GetFsm().GetInitStage().ResetWorldLifecycle();
	}

	private void ResetMatchContext(bool clearStatistics)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		DiceGameMatchModel model = DiceGameMatchModel.Instance;
		model.InvalidateMatch();
		ShutdownFlowPresentation();
		ResetPresentationState();
		model.Exiting = false;
		model.QuitProgress = DiceGameQuitProgress.None;
		model.SettleLeaveRequested = false;
		model.ActionGateClosed = false;
		model.PendingSelectionRollback = null;
		model.PendingDiceSelection = null;
		RequestPending = false;
		SelectRequestSerial++;
		GameplayRequestSerial++;
		MainViewPreparing = false;
		MainViewGeneration = -1;
		BattleMainView = null;
		DiceGameMatchStageFsm fsm = model.Fsm;
		fsm.GetInitStage().InitNotify = null;
		fsm.GetSettleStage().SettleNotify = null;
		if (clearStatistics)
		{
			MainViewPrepareCount = 0;
			AcceptedNotifyCount = 0;
			SettleHandledCount = 0;
		}
		UniTaskExtensions.Forget(QueueInitializationAsync(model.MatchVersion, () =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			ReleaseStoppedPresenters();
			model.ResetMatchData();
			return UniTask.CompletedTask;
		}));
	}

	internal void ReleaseStoppedPresenters()
	{
		foreach (DiceGameBoardPresentation retiringPresenter in RetiringPresenters)
		{
			retiringPresenter.EndSession();
		}
		RetiringPresenters.Clear();
	}

	private void OnInstanceChangeEvt(int oldInstanceId, int newInstanceId)
	{
		if (IsDiceGameInstance(newInstanceId))
		{
			Log.Instance.Info((ELogModule)202, (ELogAuthor)44, $"[DiceGame] enter dice instance InstanceId={newInstanceId} (from {oldInstanceId})", default(ReadOnlySpan<(string, object)>));
			DiceGameEntryController.EnsureEntryContextForInstance(newInstanceId);
			if (IsDiceGameInstance(oldInstanceId))
			{
				DiceGameMatchInitStage initStage = GetFsm().GetInitStage();
				if (initStage.HasWorldDone() || initStage.HasLoadingClosed())
				{
					ResetForNewMatch();
				}
				ReleasePlayerMovement();
				CloseOldMatchViews();
			}
			NotifyEnterContextAccepted();
		}
		else if (IsDiceGameInstance(oldInstanceId))
		{
			ClearGate();
			CloseOldMatchViews();
		}
	}

	private void CloseOldMatchViews()
	{
		UiManager.Instance.CloseView(EUiViewName.DiceGameBattleMainView);
		UiManager.Instance.CloseView(EUiViewName.DiceGameSettlementView);
		UiManager.Instance.CloseView(EUiViewName.DiceGameResultView);
		CloseMatchViews();
	}

	private void OnWorldDone()
	{
		int instanceId = CreatureModel.Instance?.GetInstanceId() ?? 0;
		if (IsDiceGameInstance(instanceId))
		{
			GameModeController.Instance.AddWorldDoneBlocker(GetFsm().GetInitStage().WaitForWorldPreparationAsync);
			GetFsm().GetInitStage().OnWorldDone();
		}
	}

	private void OnWorldDoneAndCloseLoading()
	{
		int instanceId = CreatureModel.Instance?.GetInstanceId() ?? 0;
		if (IsDiceGameInstance(instanceId))
		{
			GetFsm().GetInitStage().NotifyLoadingClosed();
			Log.Instance.Info((ELogModule)202, (ELogAuthor)59, "[DiceGame] framework Loading closed; initial presentation may begin", default(ReadOnlySpan<(string, object)>));
		}
	}

	internal bool IsDiceGameInstance(int instanceId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (instanceId <= 0)
		{
			return false;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.InstSubType == 66;
	}

	public void NotifyEnterContextAccepted()
	{
		GetFsm().GetInitStage().NotifyEnterContextAccepted();
	}

	public void ClearGate()
	{
		ReleasePlayerMovement();
		ResetMatchContext(clearStatistics: true);
		GetFsm().GetInitStage().ResetWorldLifecycle();
	}

	private bool TryStartMainViewPreparation()
	{
		if (MainViewPreparing && MainViewGeneration == GetMatchVersion())
		{
			return false;
		}
		FreezePlayerMovement();
		MainViewPreparing = true;
		MainViewGeneration = GetMatchVersion();
		MainViewPrepareCount++;
		Log instance = Log.Instance;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 2);
		defaultInterpolatedStringHandler.AppendLiteral("[DiceGame] main view preparation started MatchId=");
		DiceGameMatchModel? currentMatch = GetCurrentMatch();
		long? value;
		if (currentMatch == null)
		{
			DiceGameMatchInitNotify? initNotify = DiceGameMatchModel.Instance.Fsm.GetInitStage().InitNotify;
			value = ((initNotify != null) ? new long?(initNotify.MatchId) : ((long?)null));
		}
		else
		{
			value = currentMatch.MatchId;
		}
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(" Gen=");
		defaultInterpolatedStringHandler.AppendFormatted(GetMatchVersion());
		instance.Info((ELogModule)202, (ELogAuthor)59, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
		return true;
	}

	private void FreezePlayerMovement()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseMoveComponent>() : null);
		}
		BaseMoveComponent baseMoveComponent = (BaseMoveComponent)obj;
		if (baseMoveComponent != null && ((EntityComponent)baseMoveComponent).Valid && baseMoveComponent.CharacterMovement != null && baseMoveComponent != FrozenPlayerMoveComponent)
		{
			ReleasePlayerMovement();
			baseMoveComponent.StopMoveNew("[DiceGame] freeze player movement");
			baseMoveComponent.SetHiddenMovementMode(isHidden: true);
			FrozenPlayerMoveComponent = baseMoveComponent;
		}
	}

	private void ReleasePlayerMovement()
	{
		BaseMoveComponent frozenPlayerMoveComponent = FrozenPlayerMoveComponent;
		FrozenPlayerMoveComponent = null;
		if (frozenPlayerMoveComponent != null && ((EntityComponent)frozenPlayerMoveComponent).Valid)
		{
			frozenPlayerMoveComponent.SetHiddenMovementMode(isHidden: false);
		}
	}

	public void OnMatchInitNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		DiceGameMatchInitNotify val = (DiceGameMatchInitNotify)(object)((msg is DiceGameMatchInitNotify) ? msg : null);
		if (val == null)
		{
			return;
		}
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		DiceGameMatchInitStage stage = instance.Fsm.GetInitStage();
		if (stage.InitNotify != null)
		{
			if (stage.InitNotify.MatchId == val.MatchId)
			{
				return;
			}
			ResetForNewMatch();
		}
		DiceGameMatchInitNotify owned = val.Clone();
		stage.InitNotify = owned;
		int generation = GetMatchVersion();
		UniTaskExtensions.Forget(QueueInitializationAsync(generation, () =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return stage.InitializeAsync(owned, generation);
		}));
	}

	private void SetupFlowPresentation()
	{
		ReleaseStoppedPresenters();
		GetFsm();
		DiceGameBoardPresentation boardPresentation = BoardPresentation;
		if (boardPresentation != null)
		{
			boardPresentation.Cancel();
			boardPresentation.EndSession();
		}
		IReadOnlyList<DiceGameDiceEntityRecord> dicePresentationRecords = GetDicePresentationRecords(GetMatchVersion());
		DiceGameNativeBridge native = null;
		if (GlobalData.GameInstance != null)
		{
			native = new DiceGameNativeBridge((UnrealUObject)(object)GlobalData.GameInstance);
		}
		DiceGameBoardPresentation diceGameBoardPresentation = (BoardPresentation = new DiceGameBoardPresentation(GetMatchVersion(), native));
		List<long> list = new List<long>();
		List<long> list2 = new List<long>();
		for (int i = 0; i < dicePresentationRecords.Count; i++)
		{
			if (dicePresentationRecords[i].IsPlayer1)
			{
				list.Add(dicePresentationRecords[i].IncId);
			}
			else
			{
				list2.Add(dicePresentationRecords[i].IncId);
			}
		}
		diceGameBoardPresentation.BeginSession(list, list2);
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (currentMatch != null)
		{
			BindDiceViews(currentMatch);
		}
		SyncFlowSelection();
	}

	internal void BindDiceViews(DiceGameMatchModel model)
	{
		DiceGameBoardPresentation boardPresentation = BoardPresentation;
		if (boardPresentation == null)
		{
			return;
		}
		foreach (int key in model.EntitiesByIncId.Keys)
		{
			DiceGameDiceViewComponent diceGameDiceViewComponent = model.GetEntity(key)?.GetComponent<DiceGameDiceViewComponent>();
			if (diceGameDiceViewComponent != null)
			{
				boardPresentation.BindDiceView(diceGameDiceViewComponent);
			}
		}
	}

	private IReadOnlyList<DiceGameDiceEntityRecord> GetDicePresentationRecords(int generation)
	{
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (generation != GetMatchVersion() || currentMatch == null)
		{
			return Array.Empty<DiceGameDiceEntityRecord>();
		}
		DiceGameMatchModel currentMatch2 = GetCurrentMatch();
		return currentMatch.GetDicePresentationRecords(currentMatch2?.SelfIncId, currentMatch2?.NpcIncId);
	}

	private void ShutdownFlowPresentation()
	{
		DiceGameBattlePopups.ClosePresentationViews();
		ClearBufferedDiceSelection();
		DiceGameBoardPresentation boardPresentation = BoardPresentation;
		BoardPresentation = null;
		if (boardPresentation != null)
		{
			boardPresentation.Cancel();
			RetiringPresenters.Add(boardPresentation);
		}
	}

	private void HandleActionsList(IReadOnlyList<DiceGameMatchActionMsg> actions, DiceGameMatchStageType stageType, IMessage? protocol = null)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(ExecuteProtocolAsync(actions, stageType, GetMatchVersion(), protocol));
		RefreshBoardInput();
		TrySendQueuedQuit();
	}

	[AsyncStateMachine(typeof(_003CExecuteProtocolAsync_003Ed__90))]
	private UniTask ExecuteProtocolAsync(IReadOnlyList<DiceGameMatchActionMsg> actions, DiceGameMatchStageType stageType, int generation, IMessage? protocol)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteProtocolAsync_003Ed__90 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actions = actions;
		obj.stageType = stageType;
		obj.generation = generation;
		obj.protocol = protocol;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteProtocolAsync_003Ed__90>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPreviewActionsAborted(DiceGameActionAbortReason reason, int generation)
	{
		if (generation == GetMatchVersion())
		{
			Log.Instance.Warn((ELogModule)202, (ELogAuthor)44, $"[DiceGame] preview presentation skipped Reason={reason} Gen={generation}", default(ReadOnlySpan<(string, object)>));
			DiceGameMatchModel instance = DiceGameMatchModel.Instance;
			if (instance.PendingSelectionRollback != null)
			{
				RollbackPendingSelection();
				OnActionsQueueDone();
				return;
			}
			ClearBufferedDiceSelection();
			ClearDamagePreActivation();
			instance.ClearPreviewScore();
			instance.PendingSelectionRollback = null;
			instance.PendingDiceSelection = null;
			BattleMainView?.RefreshSelectionPreview();
			RefreshInput();
			OnActionsQueueDone();
		}
	}

	private void OnActionsAborted(DiceGameActionAbortReason reason, int generation)
	{
		if (generation != GetMatchVersion())
		{
			Log.Instance.Warn((ELogModule)202, (ELogAuthor)44, $"[DiceGame] stale action queue aborted Reason={reason} Gen={generation} CurGen={GetMatchVersion()}", default(ReadOnlySpan<(string, object)>));
		}
		else if (reason != DiceGameActionAbortReason.GenerationStale)
		{
			Log instance = Log.Instance;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 3);
			defaultInterpolatedStringHandler.AppendLiteral("[DiceGame] action queue frozen Reason=");
			defaultInterpolatedStringHandler.AppendFormatted(reason);
			defaultInterpolatedStringHandler.AppendLiteral(" MatchId=");
			DiceGameMatchInitNotify? initNotify = DiceGameMatchModel.Instance.Fsm.GetInitStage().InitNotify;
			defaultInterpolatedStringHandler.AppendFormatted((initNotify != null) ? new long?(initNotify.MatchId) : ((long?)null));
			defaultInterpolatedStringHandler.AppendLiteral(" Gen=");
			defaultInterpolatedStringHandler.AppendFormatted(generation);
			instance.Error((ELogModule)202, (ELogAuthor)44, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
			ShutdownFlowPresentation();
			GetFsm().CancelAll();
			DiceGameMatchModel.Instance.ActionGateClosed = true;
			if (!QuitRequested)
			{
				RequestPending = false;
			}
			BattleMainView?.AbortActionPresentation();
			BattleMainView?.RefreshFlowState();
			if (!TryPresentSettlement() && !QuitRequested)
			{
				ShowSafeExit(ConfigMultiTextLang.GetLocalTextNew("DiceGame_PlaybackFailed", (string)null) ?? string.Empty);
			}
		}
	}

	private void ShowSafeExit(string message, bool forceLeave = false)
	{
		int generation;
		if (GlobalData.GameInstance != null && !DiceGameMatchModel.Instance.FailureDialogShown && !UiManager.Instance.IsViewOpen(EUiViewName.DiceGameConfirmView))
		{
			DiceGameMatchModel.Instance.FailureDialogShown = true;
			generation = GetMatchVersion();
			DiceGameUiDialog.Confirm(ConfigMultiTextLang.GetLocalTextNew("DiceGame_BattleErrorTitle", (string)null) ?? string.Empty, message, Exit, Exit);
		}
		void Exit()
		{
			if (generation == GetMatchVersion())
			{
				DiceGameMatchModel.Instance.FailureDialogShown = false;
				if (LastSettleNotify != null)
				{
					TryPresentSettlement();
				}
				else if (!forceLeave && (GetCurrentMatch() != null || DiceGameMatchModel.Instance.Fsm.GetInitStage().InitNotify != null))
				{
					ConfirmQuit();
				}
				else
				{
					ForceLeaveInstance("battle initialization failure");
				}
			}
		}
	}

	private void ShowRequestTimeout(string text)
	{
		if (GlobalData.GameInstance != null)
		{
			ScrollingTipsController.Instance.ShowTipsByText(text);
		}
	}

	private void ShowResponseError(ErrorCode errorCode, EResponseMessageId responseId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.GameInstance != null)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(errorCode, responseId);
		}
	}

	public void OnMatchSettleNotify(IMessage? msg, CallbackStatus? _)
	{
		DiceGameMatchSettleNotify val = (DiceGameMatchSettleNotify)(object)((msg is DiceGameMatchSettleNotify) ? msg : null);
		if (val == null || !IsCurrentMatch(val.MatchId))
		{
			return;
		}
		GetFsm();
		DiceGameMatchSettleNotify? lastSettleNotify = LastSettleNotify;
		if (((lastSettleNotify != null) ? new long?(lastSettleNotify.MatchId) : ((long?)null)) == val.MatchId)
		{
			Log.Instance.Warn((ELogModule)202, (ELogAuthor)44, $"[DiceGame] duplicate settle ignored MatchId={val.MatchId} Round={val.RoundCount}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AcceptedNotifyCount++;
		SettleHandledCount++;
		ClearActivityUnfinishedMatch();
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		instance.Fsm.GetSettleStage().SettleNotify = val;
		if (instance.QuitProgress == DiceGameQuitProgress.Queued)
		{
			instance.QuitProgress = DiceGameQuitProgress.None;
		}
		CancelTurnResolutionWatch();
		Log.Instance.Info((ELogModule)202, (ELogAuthor)44, $"[DiceGame] settle MatchId={val.MatchId} Round={val.RoundCount} SelfWin={val.SelfWin}", default(ReadOnlySpan<(string, object)>));
		TryPresentSettlement();
		RefreshInput();
	}

	private void ClearActivityUnfinishedMatch()
	{
		int num = DiceGameEntryState.Current?.ActivityId ?? 0;
		if (num > 0)
		{
			DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(num);
			DiceGameViewData diceGameViewData = activityData?.GetViewData();
			if (activityData != null && diceGameViewData != null)
			{
				activityData.SetViewData(diceGameViewData.WithUnfinishedMatch(0, 0));
			}
			return;
		}
		foreach (DiceGameActivityData currentActivityData in DiceGameController.Instance.GetCurrentActivityDataList())
		{
			DiceGameViewData viewData = currentActivityData.GetViewData();
			if (viewData != null)
			{
				currentActivityData.SetViewData(viewData.WithUnfinishedMatch(0, 0));
			}
		}
	}

	public void OnSettleConfirmClicked()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(LeaveAfterSettlementAsync());
	}

	public void OnActivityClosed()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		CancelSettlementNavigation();
		UiManager.Instance.CloseView(EUiViewName.DiceGameMainView);
		UiManager.Instance.CloseView(EUiViewName.DiceGamePrepareWarView);
		int instanceId = InstanceDungeonModel.Instance?.GetInstanceId() ?? 0;
		if (!IsDiceGameInstance(instanceId))
		{
			ClearGate();
			return;
		}
		DiceGameMatchModel.Instance.Exiting = true;
		ShutdownFlowPresentation();
		GetFsm().CancelAll();
		DiceGameMatchModel.Instance.ActionGateClosed = true;
		UniTaskExtensions.Forget<bool>(LeaveInstanceAsync("activity closed"));
	}

	[AsyncStateMachine(typeof(_003COpenAfterBattleReportAsync_003Ed__100))]
	internal UniTask<bool> OpenAfterBattleReportAsync(DiceGameMatchSettleNotify notify)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAfterBattleReportAsync_003Ed__100 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.notify = notify;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAfterBattleReportAsync_003Ed__100>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenAttachedToNormalAsync_003Ed__101))]
	internal UniTask<int?> OpenAttachedToNormalAsync(EUiViewName view, object param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAttachedToNormalAsync_003Ed__101 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int?>.Create();
		obj.view = view;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAttachedToNormalAsync_003Ed__101>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal long GetRemainingNpcCurrency()
	{
		DiceGameEntryContext current = DiceGameEntryState.Current;
		if (current == null)
		{
			return 0L;
		}
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(current.ActivityId);
		if (viewData == null)
		{
			return 0L;
		}
		foreach (DiceGameNpcSnapshot npc in viewData.NpcList)
		{
			if (npc.NpcId != current.NpcId)
			{
				continue;
			}
			foreach (DiceGameNpcDungeonSnapshot item in npc.DungeonInfo)
			{
				if (item.Id == current.InstanceId)
				{
					return item.RewardPool;
				}
				if (DiceGameEntryController.ResolveInstanceId(npc.NpcId, item) == current.InstanceId)
				{
					return item.RewardPool;
				}
			}
		}
		return 0L;
	}

	[AsyncStateMachine(typeof(_003CLeaveSettlementAsync_003Ed__103))]
	internal UniTask<bool> LeaveSettlementAsync(DiceGameSettlementDestination destination)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveSettlementAsync_003Ed__103 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.destination = destination;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveSettlementAsync_003Ed__103>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelSettlementNavigation()
	{
		CancellationTokenSource? settlementNavigationCancellation = SettlementNavigationCancellation;
		SettlementNavigationCancellation = null;
		settlementNavigationCancellation?.Cancel();
	}

	[AsyncStateMachine(typeof(_003CLeaveAfterSettlementAsync_003Ed__105))]
	public UniTask<bool> LeaveAfterSettlementAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveAfterSettlementAsync_003Ed__105 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveAfterSettlementAsync_003Ed__105>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool ForceLeaveCurrentInstance()
	{
		return ForceLeaveInstance("forced by DiceGame GM command");
	}

	private bool ForceLeaveInstance(string reason)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = InstanceDungeonModel.Instance?.GetInstanceId() ?? 0;
		int instanceId2 = CreatureModel.Instance?.GetInstanceId() ?? 0;
		if (!IsDiceGameInstance(instanceId) && !IsDiceGameInstance(instanceId2) && BattleMainView == null && GetCurrentMatch() == null && DiceGameMatchModel.Instance.Fsm.GetInitStage().InitNotify == null)
		{
			return false;
		}
		if (DiceGameMatchModel.Instance.SettleLeaveRequested)
		{
			return true;
		}
		DiceGameMatchModel.Instance.SettleLeaveRequested = true;
		DiceGameMatchModel.Instance.FailureDialogShown = false;
		DiceGameMatchModel.Instance.ActionGateClosed = true;
		RequestPending = false;
		ShutdownFlowPresentation();
		GetFsm().CancelAll();
		BattleMainView?.AbortActionPresentation();
		CloseMatchViews();
		RefreshInput();
		DiceGameMatchModel.Instance.Exiting = true;
		UniTaskExtensions.Forget<bool>(LeaveInstanceAsync(reason));
		return true;
	}

	[AsyncStateMachine(typeof(_003CLeaveInstanceAsync_003Ed__108))]
	private UniTask<bool> LeaveInstanceAsync(string reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveInstanceAsync_003Ed__108 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.reason = reason;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveInstanceAsync_003Ed__108>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal bool CanOpenQuitConfirmation()
	{
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		if (!instance.Exiting && !instance.QuitRequested && LastSettleNotify == null)
		{
			if (!instance.HasMatch)
			{
				return instance.Fsm.GetInitStage().InitNotify != null;
			}
			return true;
		}
		return false;
	}

	public void OnQuitClicked()
	{
		if (CanOpenQuitConfirmation())
		{
			int num = DiceGameEntryState.Current?.BetAmount ?? 0;
			DiceGameUiDialog.Confirm(body: (num <= 0) ? (ConfigMultiTextLang.GetLocalTextNew("FateDice_Ingame_NormalExitTip", (string)null) ?? string.Empty) : StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("FateDice_Ingame_BetExitTip", (string)null) ?? string.Empty, new string[2]
			{
				num.ToString(),
				DiceGameUtil.GetBetCurrencyName(DiceGameEntryState.Current?.CostItemId ?? 0)
			}), title: ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_1771656010_Text", (string)null) ?? string.Empty, onConfirm: ConfirmQuit);
		}
	}

	private void ConfirmQuit()
	{
		if (CanOpenQuitConfirmation())
		{
			DiceGameMatchModel.Instance.QuitProgress = DiceGameQuitProgress.Queued;
			CancelTurnResolutionWatch();
			ClearBufferedDiceSelection();
			RefreshInput();
			TrySendQueuedQuit();
		}
	}

	private void TrySendQueuedQuit()
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected Obj, but got Unknown
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		if (instance.QuitProgress != DiceGameQuitProgress.Queued || RequestPending || instance.Exiting || LastSettleNotify != null)
		{
			return;
		}
		DiceGameMatchModel? currentMatch = GetCurrentMatch();
		long? num;
		if (currentMatch == null)
		{
			DiceGameMatchInitNotify? initNotify = DiceGameMatchModel.Instance.Fsm.GetInitStage().InitNotify;
			num = ((initNotify != null) ? new long?(initNotify.MatchId) : ((long?)null));
		}
		else
		{
			num = currentMatch.MatchId;
		}
		long? matchId = num;
		if (!matchId.HasValue)
		{
			instance.QuitProgress = DiceGameQuitProgress.None;
			RefreshInput();
			return;
		}
		instance.QuitProgress = DiceGameQuitProgress.InFlight;
		RequestPending = true;
		int serial = BeginGameplayRequestTimeout();
		Log.Instance.Info((ELogModule)202, (ELogAuthor)44, $"[DiceGame] quit request sent MatchId={matchId}", default(ReadOnlySpan<(string, object)>));
		DiceGameMatchQuitRequest val = new DiceGameMatchQuitRequest
		{
			MatchId = matchId.Value
		};
		Net.Instance.Call((ERequestMessageId)18194, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			DiceGameMatchQuitResponse val2 = (DiceGameMatchQuitResponse)(object)((msg is DiceGameMatchQuitResponse) ? msg : null);
			if (val2 != null)
			{
				HandleQuitResponse(val2, serial, matchId.Value);
			}
			else
			{
				HandleGameplayRequestUnavailable(serial, isQuit: true);
			}
		}), 10000);
	}

	private void HandleQuitResponse(DiceGameMatchQuitResponse resp, int serial, long matchId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		if (serial != GameplayRequestSerial)
		{
			return;
		}
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		GameplayRequestSerial++;
		if ((int)resp.ErrorCode != 0)
		{
			RequestPending = false;
			instance.QuitProgress = DiceGameQuitProgress.None;
			RefreshInput();
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] quit failed ErrorCode={resp.ErrorCode}", default(ReadOnlySpan<(string, object)>));
			ShowResponseError(resp.ErrorCode, (EResponseMessageId)26033);
			TryPresentSettlement();
			if (DiceGameMatchModel.Instance.ActionGateClosed)
			{
				ShowSafeExit(ConfigMultiTextLang.GetLocalTextNew("DiceGame_QuitFailed", (string)null) ?? string.Empty);
			}
			return;
		}
		instance.QuitProgress = DiceGameQuitProgress.Accepted;
		try
		{
			GetFsm().CancelAll();
			ShutdownFlowPresentation();
			BattleMainView?.AbortActionPresentation();
		}
		catch (Exception value)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] quit presentation cancellation failed MatchId={matchId} Error={value}", default(ReadOnlySpan<(string, object)>));
		}
		finally
		{
			RequestPending = false;
		}
		RefreshInput();
		if (!TryPresentSettlement())
		{
			UniTaskExtensions.Forget(WatchQuitSettlementAsync(GetMatchVersion(), matchId));
		}
	}

	[AsyncStateMachine(typeof(_003CWatchQuitSettlementAsync_003Ed__114))]
	private UniTask WatchQuitSettlementAsync(int generation, long matchId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWatchQuitSettlementAsync_003Ed__114 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj.matchId = matchId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWatchQuitSettlementAsync_003Ed__114>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnRollClicked()
	{
		if (CanRollDice())
		{
			RequestPending = true;
			BattleMainView?.RefreshFlowState();
			SendRollRequest();
		}
	}

	private bool IsTableDiceRowSelectionReady()
	{
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (currentMatch == null || !currentMatch.IsSelfTurn || currentMatch.Fsm.DicePhase != DiceGameDicePhase.Selecting)
		{
			return false;
		}
		if (BattleMainView != null && BattleMainView.IsDiceSwipeInProgress())
		{
			return false;
		}
		DiceGameBoardPresentation boardPresentation = BoardPresentation;
		if (boardPresentation != null && boardPresentation.FlowEnabled)
		{
			bool flag = boardPresentation.IsInputEnabled();
			bool flag2 = boardPresentation.IsDiceMotionRunning();
			bool flag3 = boardPresentation.IsSelectionReady();
			if ((!flag | flag2) || !flag3)
			{
				return false;
			}
		}
		return true;
	}

	public void OnDecideClicked(bool continueRoll)
	{
		if (!CanDecideDice())
		{
			return;
		}
		if (!((!continueRoll) ? CanSubmitSelection() : CanContinueSelection()))
		{
			if (IsTableDiceRowSelectionReady())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("FateDice_Ingame_SettleConfirm");
			}
		}
		else
		{
			RequestPending = true;
			BattleMainView?.RefreshFlowState();
			SendDecideRequest(continueRoll);
		}
	}

	public bool ToggleDiceSelection(int diceEntityIncId)
	{
		if (GetDiceInteraction(diceEntityIncId) != DiceGameDiceInteraction.Select)
		{
			return false;
		}
		if (CanBufferDiceSelection())
		{
			AddOrRemoveDiceIncId(BufferedDiceSelectionChanges, diceEntityIncId);
			return true;
		}
		if (!CanDecideDice())
		{
			return false;
		}
		IReadOnlyList<int> readOnlyList = DiceGameMatchModel.Instance.SelectionState.Snapshot();
		List<int> list = new List<int>(readOnlyList);
		AddOrRemoveDiceIncId(list, diceEntityIncId);
		SendSelectDiceRequest(list, readOnlyList);
		RefreshInput();
		return true;
	}

	private static void AddOrRemoveDiceIncId(List<int> diceIncIds, int incId)
	{
		if (!diceIncIds.Remove(incId))
		{
			diceIncIds.Add(incId);
		}
	}

	internal void ClearBufferedDiceSelection()
	{
		BufferedDiceSelectionChanges.Clear();
	}

	private void FlushBufferedDiceSelection()
	{
		if (BufferedDiceSelectionChanges.Count == 0 || RequestPending)
		{
			return;
		}
		if (BattleMainView == null || !CanDecideDice())
		{
			ClearBufferedDiceSelection();
			return;
		}
		IReadOnlyList<int> readOnlyList = DiceGameMatchModel.Instance.SelectionState.Snapshot();
		List<int> list = null;
		foreach (int bufferedDiceSelectionChange in BufferedDiceSelectionChanges)
		{
			if (GetDiceInteraction(bufferedDiceSelectionChange) == DiceGameDiceInteraction.Select)
			{
				if (list == null)
				{
					list = new List<int>(readOnlyList);
				}
				AddOrRemoveDiceIncId(list, bufferedDiceSelectionChange);
			}
		}
		ClearBufferedDiceSelection();
		if (list != null)
		{
			SendSelectDiceRequest(list, readOnlyList);
		}
	}

	public void ConfirmSelectionPreview()
	{
		bool flag = CanOperateMatch();
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (flag && currentMatch != null)
		{
			IReadOnlyList<int> pendingDiceSelection = currentMatch.PendingDiceSelection;
			IReadOnlyList<int> readOnlyList = pendingDiceSelection ?? currentMatch.SelectionState.Snapshot();
			if (AreSelectionTargetsAvailable(currentMatch, readOnlyList))
			{
				SendSelectDiceRequest(readOnlyList, currentMatch.SelectionState.Snapshot());
			}
		}
	}

	private void SendRollRequest()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		DiceGameMatchModel? currentMatch = GetCurrentMatch();
		long? num;
		if (currentMatch == null)
		{
			DiceGameMatchInitNotify? initNotify = DiceGameMatchModel.Instance.Fsm.GetInitStage().InitNotify;
			num = ((initNotify != null) ? new long?(initNotify.MatchId) : ((long?)null));
		}
		else
		{
			num = currentMatch.MatchId;
		}
		long? value = num;
		if (!value.HasValue || !RequestPending)
		{
			RequestPending = false;
			BattleMainView?.EndLastDieCamera();
			BattleMainView?.RefreshFlowState();
			return;
		}
		int serial = BeginGameplayRequestTimeout();
		DiceGameMatchRollRequest val = new DiceGameMatchRollRequest
		{
			MatchId = value.Value
		};
		Log.Instance.Info((ELogModule)202, (ELogAuthor)44, $"[DiceGame] roll request sent MatchId={value} Gen={GetMatchVersion()} Pending={RequestPending}", default(ReadOnlySpan<(string, object)>));
		Net.Instance.Call((ERequestMessageId)28498, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			DiceGameMatchRollResponse val2 = (DiceGameMatchRollResponse)(object)((msg is DiceGameMatchRollResponse) ? msg : null);
			if (val2 != null)
			{
				HandleRollResponse(val2, serial);
			}
			else
			{
				HandleGameplayRequestUnavailable(serial, isQuit: false);
			}
		}), 10000);
	}

	internal DiceGameMatchSelectDiceRequest BuildSelectDiceRequest(long matchId, IReadOnlyList<int> diceEntityIncIds)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		DiceGameMatchSelectDiceRequest val = new DiceGameMatchSelectDiceRequest
		{
			MatchId = matchId
		};
		val.DiceUnitIncIds.AddRange((IEnumerable<int>)diceEntityIncIds);
		return val;
	}

	internal DiceGameMatchDecideRequest BuildDecideRequest(long matchId, IReadOnlyList<int> diceEntityIncIds, bool continueRoll)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		DiceGameMatchDecideRequest val = new DiceGameMatchDecideRequest
		{
			MatchId = matchId,
			Continue = continueRoll
		};
		val.DiceUnitIncIds.AddRange((IEnumerable<int>)diceEntityIncIds);
		return val;
	}

	private void SendSelectDiceRequest(IReadOnlyList<int> diceEntityIncIds, IReadOnlyList<int> rollbackSnapshot)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		DiceGameMatchModel? currentMatch = GetCurrentMatch();
		long? num;
		if (currentMatch == null)
		{
			DiceGameMatchInitNotify? initNotify = DiceGameMatchModel.Instance.Fsm.GetInitStage().InitNotify;
			num = ((initNotify != null) ? new long?(initNotify.MatchId) : ((long?)null));
		}
		else
		{
			num = currentMatch.MatchId;
		}
		long? value = num;
		if (!value.HasValue || RequestPending)
		{
			return;
		}
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		instance.PendingDiceSelection = new List<int>(diceEntityIncIds);
		instance.PendingPreviewScore = instance.PreviewScore;
		instance.PendingPreviewConfirmed = instance.PreviewConfirmed;
		instance.PendingPreviewDamage = instance.PreviewDamage;
		instance.PendingSelectionRollback = new List<int>(rollbackSnapshot);
		RequestPending = true;
		int serial = ++SelectRequestSerial;
		UniTaskExtensions.Forget(ReleaseSelectPendingAfterTimeout(serial, GetMatchVersion()));
		DiceGameMatchSelectDiceRequest val = BuildSelectDiceRequest(value.Value, diceEntityIncIds);
		Log.Instance.Info((ELogModule)202, (ELogAuthor)44, $"[DiceGame] select dice request sent MatchId={value} Count={diceEntityIncIds.Count} Gen={GetMatchVersion()}", default(ReadOnlySpan<(string, object)>));
		Net.Instance.Call((ERequestMessageId)29308, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			DiceGameMatchSelectDiceResponse val2 = (DiceGameMatchSelectDiceResponse)(object)((msg is DiceGameMatchSelectDiceResponse) ? msg : null);
			if (val2 != null)
			{
				HandleSelectDiceResponse(val2, serial);
			}
			else
			{
				HandleSelectRequestUnavailable(serial);
			}
		}), 10000);
	}

	private void HandleSelectDiceResponse(DiceGameMatchSelectDiceResponse resp, int serial)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (serial == SelectRequestSerial)
		{
			SelectRequestSerial++;
			RequestPending = false;
			if ((int)resp.ErrorCode != 0)
			{
				RollbackPendingSelection();
				Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] select dice failed ErrorCode={resp.ErrorCode}", default(ReadOnlySpan<(string, object)>));
				ShowResponseError(resp.ErrorCode, (EResponseMessageId)24634);
				RefreshInput();
				ContinueAfterRequestFailure();
			}
			else
			{
				HandleActionsList((IReadOnlyList<DiceGameMatchActionMsg>)resp.Actions, DiceGameMatchStageType.Select, (IMessage?)(object)resp);
			}
		}
	}

	private int BeginGameplayRequestTimeout()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int num = ++GameplayRequestSerial;
		UniTaskExtensions.Forget(ReleaseGameplayPendingAfterTimeout(num, GetMatchVersion()));
		return num;
	}

	private void HandleGameplayRequestUnavailable(int serial, bool isQuit)
	{
		if (serial == GameplayRequestSerial)
		{
			GameplayRequestSerial++;
			RequestPending = false;
			if (isQuit)
			{
				DiceGameMatchModel.Instance.QuitProgress = DiceGameQuitProgress.None;
			}
			else
			{
				BattleMainView?.EndLastDieCamera();
			}
			RefreshInput();
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] {(isQuit ? "quit" : "gameplay")} request unavailable Serial={serial}", default(ReadOnlySpan<(string, object)>));
			if (isQuit && DiceGameMatchModel.Instance.ActionGateClosed)
			{
				ShowSafeExit(ConfigMultiTextLang.GetLocalTextNew("DiceGame_QuitFailed", (string)null) ?? string.Empty);
			}
			ContinueAfterRequestFailure();
		}
	}

	[AsyncStateMachine(typeof(_003CReleaseGameplayPendingAfterTimeout_003Ed__130))]
	private UniTask ReleaseGameplayPendingAfterTimeout(int serial, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CReleaseGameplayPendingAfterTimeout_003Ed__130 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.serial = serial;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReleaseGameplayPendingAfterTimeout_003Ed__130>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HandleSelectRequestUnavailable(int serial)
	{
		if (serial == SelectRequestSerial)
		{
			SelectRequestSerial++;
			RequestPending = false;
			RollbackPendingSelection();
			RefreshInput();
			Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] select dice request unavailable Serial={serial}", default(ReadOnlySpan<(string, object)>));
			ShowRequestTimeout(ConfigMultiTextLang.GetLocalTextNew("DiceGame_SelectTimeout", (string)null) ?? string.Empty);
			ContinueAfterRequestFailure();
		}
	}

	[AsyncStateMachine(typeof(_003CReleaseSelectPendingAfterTimeout_003Ed__132))]
	private UniTask ReleaseSelectPendingAfterTimeout(int serial, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CReleaseSelectPendingAfterTimeout_003Ed__132 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.serial = serial;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReleaseSelectPendingAfterTimeout_003Ed__132>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ContinueAfterRequestFailure()
	{
		TrySendQueuedQuit();
		TryPresentSettlement();
	}

	private void RollbackPendingSelection()
	{
		ClearBufferedDiceSelection();
		GetFsm();
		GetCurrentMatch()?.SelectionState.ReplaceWith(DiceGameMatchModel.Instance.PendingSelectionRollback);
		DiceGameMatchModel.Instance.PendingSelectionRollback = null;
		DiceGameMatchModel.Instance.PendingDiceSelection = null;
		GetCurrentMatch()?.SetPreviewScore(DiceGameMatchModel.Instance.PendingPreviewScore, DiceGameMatchModel.Instance.PendingPreviewConfirmed);
		GetCurrentMatch()?.SetPreviewDamage(DiceGameMatchModel.Instance.PendingPreviewDamage);
		SyncFlowSelection();
		BattleMainView?.RefreshSelectionPreview();
	}

	internal void ClearDamagePreActivation(IReadOnlyList<DiceGameMatchActionMsg>? nextPreviewActions = null)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		DiceGameMatchModel currentMatch = GetCurrentMatch();
		if (currentMatch == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		if (nextPreviewActions != null)
		{
			foreach (DiceGameMatchActionMsg nextPreviewAction in nextPreviewActions)
			{
				if ((int)nextPreviewAction.ActionType == 11 && nextPreviewAction.DirectDamage != null)
				{
					hashSet.Add(nextPreviewAction.ProducerIncId);
				}
			}
		}
		foreach (DiceGameEntityDataComponent value in currentMatch.EntitiesByIncId.Values)
		{
			if (!hashSet.Contains(value.IncId))
			{
				value.GetEntity()?.GetComponent<DiceGameEntityViewComponent>()?.SetPreActivation(active: false);
			}
		}
	}

	internal void ClearDiceSelection()
	{
		ClearBufferedDiceSelection();
		GetFsm();
		ClearDamagePreActivation();
		GetCurrentMatch()?.SelectionState.Clear();
		DiceGameMatchModel.Instance.PendingSelectionRollback = null;
		DiceGameMatchModel.Instance.PendingDiceSelection = null;
		GetCurrentMatch()?.ClearPreviewScore();
		BattleMainView?.RefreshSelectionPreview();
		RefreshInput();
	}

	private void SyncFlowSelection()
	{
		DiceGameBoardPresentation boardPresentation = BoardPresentation;
		DiceSelectionState diceSelectionState = GetCurrentMatch()?.SelectionState;
		if (boardPresentation != null && diceSelectionState != null)
		{
			try
			{
				DiceGameMatchModel currentMatch = GetCurrentMatch();
				boardPresentation.SyncDiceInteraction(diceSelectionState.Snapshot(), currentMatch.PreviewConfirmed);
			}
			catch (Exception value)
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] controller presentation failed Operation=SyncDiceSelection Stage={DiceGameMatchModel.Instance.Fsm.GetCurrentState()?.GetType().Name} MatchId={DiceGameMatchModel.Instance.MatchId} MatchVersion={DiceGameMatchModel.Instance.MatchVersion} Error={value}", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private void SendDecideRequest(bool continueRoll)
	{
		DiceGameMatchModel? currentMatch = GetCurrentMatch();
		long? num;
		if (currentMatch == null)
		{
			DiceGameMatchInitNotify? initNotify = DiceGameMatchModel.Instance.Fsm.GetInitStage().InitNotify;
			num = ((initNotify != null) ? new long?(initNotify.MatchId) : ((long?)null));
		}
		else
		{
			num = currentMatch.MatchId;
		}
		long? value = num;
		if (!value.HasValue || !RequestPending)
		{
			RequestPending = false;
			BattleMainView?.EndLastDieCamera();
			BattleMainView?.RefreshFlowState();
			return;
		}
		GetFsm();
		IReadOnlyList<int> readOnlyList = GetCurrentMatch()?.SelectionState.Snapshot() ?? Array.Empty<int>();
		if (readOnlyList.Count == 0)
		{
			RequestPending = false;
			RefreshInput();
			return;
		}
		int serial = BeginGameplayRequestTimeout();
		DiceGameMatchDecideRequest val = BuildDecideRequest(value.Value, readOnlyList, continueRoll);
		Log.Instance.Info((ELogModule)202, (ELogAuthor)44, $"[DiceGame] decide request sent MatchId={value} Continue={continueRoll} IncIds={val.DiceUnitIncIds.Count} Gen={GetMatchVersion()}", default(ReadOnlySpan<(string, object)>));
		Net.Instance.Call((ERequestMessageId)20453, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			DiceGameMatchDecideResponse val2 = (DiceGameMatchDecideResponse)(object)((msg is DiceGameMatchDecideResponse) ? msg : null);
			if (val2 != null)
			{
				HandleDecideResponse(val2, serial);
			}
			else
			{
				HandleGameplayRequestUnavailable(serial, isQuit: false);
			}
		}), 10000);
	}

	private void HandleRollResponse(DiceGameMatchRollResponse resp, int serial)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (serial == GameplayRequestSerial)
		{
			GameplayRequestSerial++;
			RequestPending = false;
			if ((int)resp.ErrorCode != 0)
			{
				BattleMainView?.RefreshFlowState();
				BattleMainView?.EndLastDieCamera();
				Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] roll failed ErrorCode={resp.ErrorCode}", default(ReadOnlySpan<(string, object)>));
				ShowResponseError(resp.ErrorCode, (EResponseMessageId)20820);
				ContinueAfterRequestFailure();
			}
			else
			{
				HandleActionsList((IReadOnlyList<DiceGameMatchActionMsg>)resp.Actions, DiceGameMatchStageType.Roll, (IMessage?)(object)resp);
			}
		}
	}

	internal void HandleDecideResponse(DiceGameMatchDecideResponse resp, int serial)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (serial == GameplayRequestSerial)
		{
			GameplayRequestSerial++;
			RequestPending = false;
			if ((int)resp.ErrorCode != 0)
			{
				BattleMainView?.RefreshFlowState();
				Log.Instance.Error((ELogModule)202, (ELogAuthor)44, $"[DiceGame] decide failed ErrorCode={resp.ErrorCode}", default(ReadOnlySpan<(string, object)>));
				ShowResponseError(resp.ErrorCode, (EResponseMessageId)21314);
				ContinueAfterRequestFailure();
			}
			else
			{
				HandleActionsList((IReadOnlyList<DiceGameMatchActionMsg>)resp.Actions, DiceGameMatchStageType.Decide, (IMessage?)(object)resp);
			}
		}
	}

	internal void HandleDecideResponse(DiceGameMatchDecideResponse resp)
	{
		HandleDecideResponse(resp, GameplayRequestSerial);
	}

	private void OnFsmDispatchStarted(DiceGameMatchStageFsm fsm)
	{
		if (fsm == DiceGameMatchModel.Instance.Fsm)
		{
			CancelTurnResolutionWatch();
			BattleMainView?.RefreshInteractionState();
		}
	}

	private void StartTurnResolutionWatch()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (TurnResolutionCancellation == null && LastSettleNotify == null && GlobalData.GameInstance != null)
		{
			DiceGameMatchModel currentMatch = GetCurrentMatch();
			if (currentMatch != null && !currentMatch.QuitRequested && !currentMatch.Fsm.IsBusy())
			{
				UniTaskExtensions.Forget(WatchTurnResolutionAsync(cancellation: TurnResolutionCancellation = new CancellationTokenSource(), generation: currentMatch.MatchVersion, matchId: currentMatch.MatchId));
			}
		}
	}

	private void CancelTurnResolutionWatch()
	{
		CancellationTokenSource? turnResolutionCancellation = TurnResolutionCancellation;
		TurnResolutionCancellation = null;
		turnResolutionCancellation?.Cancel();
	}

	[AsyncStateMachine(typeof(_003CWatchTurnResolutionAsync_003Ed__145))]
	private UniTask WatchTurnResolutionAsync(int generation, long matchId, CancellationTokenSource cancellation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CWatchTurnResolutionAsync_003Ed__145 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj.matchId = matchId;
		obj.cancellation = cancellation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWatchTurnResolutionAsync_003Ed__145>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void OnActionsQueueDone()
	{
		TryPresentSettlement();
	}

	private DiceGameMatchStageFsm GetFsm()
	{
		DiceGameMatchStageFsm fsm = DiceGameMatchModel.Instance.Fsm;
		fsm.IdleCallback = OnFsmIdle;
		fsm.DispatchStartedCallback = OnFsmDispatchStarted;
		return fsm;
	}

	private bool IsCurrentMatch(long matchId)
	{
		if (DiceGameMatchModel.Instance.Fsm.GetInitStage().InitNotify == null || DiceGameMatchModel.Instance.Fsm.GetInitStage().InitNotify.MatchId != matchId)
		{
			if (GetCurrentMatch() != null)
			{
				return GetCurrentMatch().MatchId == matchId;
			}
			return false;
		}
		return true;
	}

	public static DiceGameMatchController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new DiceGameMatchController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DiceGameMatchController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
