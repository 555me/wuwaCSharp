using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

[Controller(0)]
public class ActivityDangoBrawlController : ActivityControllerBase
{
	[Flags]
	private enum ERoundStartGate
	{
		None = 0,
		TipsClosed = 1,
		ThreeChosen = 2
	}

	[Flags]
	private enum EThreeChooseGate
	{
		None = 0,
		TipsClosed = 1,
		EventArrived = 2
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnDangoBrawlInstBaseNotify_003Eb__28_0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0058: Unknown result type (might be due to invalid IL or missing references)
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0021: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0067;
					}
					CustomPromise<bool> val2 = ActivityGameplayEntitySystem.WaitEntityReady();
					if (val2 != null)
					{
						val = val2.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003COnDangoBrawlInstBaseNotify_003Eb__28_0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0067;
					}
					goto end_IL_0007;
					IL_0067:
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

		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Func<UniTask> _003C_003E9__28_0;

		public static TTimerAction _003C_003E9__76_0;

		public static TTimerAction _003C_003E9__83_0;

		[AsyncStateMachine(typeof(_003C_003COnDangoBrawlInstBaseNotify_003Eb__28_0_003Ed))]
		internal UniTask _003COnDangoBrawlInstBaseNotify_003Eb__28_0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnDangoBrawlInstBaseNotify_003Eb__28_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnDangoBrawlInstBaseNotify_003Eb__28_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		internal void _003CPlaySettleLevelSequence_003Eb__76_0(float _)
		{
			UiManager.Instance.CloseView(EUiViewName.DangoBrawlPauseView);
		}

		internal void _003CFinishSettlePlotBeforeLeaveDungeon_003Eb__83_0(float _)
		{
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.UiTransition, "DangoBrawlLeaveSettle", null, 0f);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass83_0
	{
		public long? settleFlowIncId;

		public UniTaskCompletionSource tcs;

		internal void _003CFinishSettlePlotBeforeLeaveDungeon_003Eb__1(PlotResultInfo result)
		{
			if (result.FlowIncId == settleFlowIncId)
			{
				tcs.TrySetResult();
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFinishSettlePlotBeforeLeaveDungeon_003Ed__83 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private _003C_003Ec__DisplayClass83_0 _003C_003E8__1;

		private Action<PlotResultInfo> _003ConPlotEnd_003E5__2;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Expected Obj, but got Unknown
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Expected Obj, but got Unknown
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<int> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
				}
				if (num == 1)
				{
					goto IL_016a;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass83_0();
				if (PlotModel.Instance.IsInPlot)
				{
					val = UniTask.WhenAny(new UniTask[2]
					{
						LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.UiTransition, ELoadingPerform.CameraFade, "DangoBrawlLeaveSettle", 0.3f),
						TimerSystem.RealTimeInstance.Wait(1500f, (Stat)null)
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CFinishSettlePlotBeforeLeaveDungeon_003Ed__83>(ref val, ref this);
						return;
					}
					goto IL_00cf;
				}
				goto end_IL_0007;
				IL_016a:
				try
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0235;
					}
					FlowController.Instance.EnableSkip(enable: true);
					FlowController.Instance.BackgroundFlow("团子乱斗结算离场", useFade: false);
					if (PlotModel.Instance.IsInPlot)
					{
						val = UniTask.WhenAny(new UniTask[2]
						{
							_003C_003E8__1.tcs.Task,
							TimerSystem.Instance.Wait(5f * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null)
						}).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CFinishSettlePlotBeforeLeaveDungeon_003Ed__83>(ref val, ref this);
							return;
						}
						goto IL_0235;
					}
					goto end_IL_016a;
					IL_0235:
					if (val.GetResult() != 0)
					{
						Log.Instance.Warn((ELogModule)345, (ELogAuthor)78, "团子乱斗 - 等待结算剧情结束超时，直接离场", default(ReadOnlySpan<(string, object)>));
					}
					end_IL_016a:;
				}
				finally
				{
					if (num < 0 && EventSystem.Instance.Has(EEventName.PlotNetworkEnd, _003ConPlotEnd_003E5__2))
					{
						EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, _003ConPlotEnd_003E5__2);
					}
				}
				goto end_IL_0007;
				IL_00cf:
				val.GetResult();
				TimerSystemInstance realTimeInstance = TimerSystem.RealTimeInstance;
				TTimerAction val2 = _003C_003Ec._003C_003E9__83_0;
				if (val2 == null)
				{
					TTimerAction val3 = (float _) =>
					{
						LevelLoadingController.Instance.CloseLoading(ELoadingReason.UiTransition, "DangoBrawlLeaveSettle", null, 0f);
					};
					_003C_003Ec._003C_003E9__83_0 = val3;
					val2 = val3;
				}
				realTimeInstance.Delay(val2, 3000f, (Stat)null, "DangoBrawlLeaveSettle", true, 1f);
				_003C_003E8__1.settleFlowIncId = PlotModel.Instance.PlotResult.FlowIncId;
				_003C_003E8__1.tcs = new UniTaskCompletionSource();
				_003ConPlotEnd_003E5__2 = (PlotResultInfo result) =>
				{
					if (result.FlowIncId == _003C_003E8__1.settleFlowIncId)
					{
						_003C_003E8__1.tcs.TrySetResult();
					}
				};
				EventSystem.Instance.Add(EEventName.PlotNetworkEnd, _003ConPlotEnd_003E5__2);
				goto IL_016a;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003ConPlotEnd_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003ConPlotEnd_003E5__2 = null;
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
	private struct _003COnOpenSubView_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				if (viewName == EUiViewName.DangoBrawlMainView)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.DangoBrawlMainView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				result = false;
				goto end_IL_0007;
				IL_0085:
				result = val.GetResult().HasValue;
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
	private struct _003CRequestBagOperate_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityDangoBrawlController _003C_003E4__this;

		public DangoBrawlBagOpInfo[] ops;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Expected Obj, but got Unknown
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoBrawlController activityDangoBrawlController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0042;
				}
				DangoBrawlBagOperateRequest val = default;
				if (activityDangoBrawlController.TryLockRequest((ERequestMessageId)27984, "[协议闸门] 拒绝请求：上一发背包操作未回包"))
				{
					val = DangoBrawlBagOperateRequest.Create();
					val.Ops.AddRange((IEnumerable<DangoBrawlBagOpInfo>)ops);
					goto IL_0042;
				}
				result = false;
				goto end_IL_000e;
				IL_0042:
				try
				{
					Awaiter<IMessage> val2;
					if (num != 0)
					{
						val2 = Net.Instance.CallAsync((ERequestMessageId)27984, (IMessage)(object)val, 0).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestBagOperate_003Ed__46>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					DangoBrawlBagOperateResponse val3 = (DangoBrawlBagOperateResponse)val2.GetResult();
					if (val3 == null)
					{
						result = false;
					}
					else
					{
						bool flag = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)17507);
						if (flag)
						{
							DangoBrawlModel.Instance?.GetRollbackController()?.RebuildFromServerData();
						}
						result = flag;
					}
				}
				finally
				{
					if (num < 0)
					{
						activityDangoBrawlController.ReqInFlight.Remove((ERequestMessageId)27984);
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
	private struct _003CRequestEnterInstanceDungeon_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int levelId;

		public int roleId;

		public bool isSave;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				DangoBrawlEnterCtx val2 = DangoBrawlEnterCtx.Create();
				Nullable challengeConfigById = DangoBrawlConfig.Instance.GetChallengeConfigById(levelId);
				if (challengeConfigById.HasValue)
				{
					DangoBrawlChallenge value = challengeConfigById.Value;
					int instanceId = value.InstanceId;
					val2.ChallengeId = levelId;
					val2.RoleId = roleId;
					val2.IsContinue = isSave;
					InstanceDungeonModel.Instance.InstanceEnterContentText.DangoBrawlEnterCtx = val2;
					val = InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceId, new List<int>()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestEnterInstanceDungeon_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_00e1;
				}
				result = false;
				goto end_IL_0007;
				IL_00e1:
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
	private struct _003CRequestEventRefresh_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int slotIndex;

		public ActivityDangoBrawlController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected Obj, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoBrawlController activityDangoBrawlController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					DangoBrawlEventRefreshRequest val = DangoBrawlEventRefreshRequest.Create();
					val.SlotIndex = slotIndex;
					val2 = Net.Instance.CallAsync((ERequestMessageId)28024, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestEventRefresh_003Ed__47>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoBrawlEventRefreshResponse val3 = (DangoBrawlEventRefreshResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 27098);
					result = false;
				}
				else if (activityDangoBrawlController.ActivityData == null)
				{
					result = false;
				}
				else
				{
					if (activityDangoBrawlController.ActivityData.EventSelectServerData.UpdateSlot(val3.SlotIndex, val3.Slot))
					{
						EventSystem.Instance.Emit(EEventName.OnDangoBrawlChooseCardRefresh, val3.SlotIndex);
					}
					result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)27098);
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
	private struct _003CRequestEventSelect_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int slotIndex;

		public ActivityDangoBrawlController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected Obj, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoBrawlController activityDangoBrawlController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					DangoBrawlEventSelectRequest val = DangoBrawlEventSelectRequest.Create();
					val.SlotIndex = slotIndex;
					val2 = Net.Instance.CallAsync((ERequestMessageId)19472, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestEventSelect_003Ed__48>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoBrawlEventSelectResponse val3 = (DangoBrawlEventSelectResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 29706);
					result = false;
				}
				else if (activityDangoBrawlController.ActivityData?.InstBase == null)
				{
					result = false;
				}
				else
				{
					activityDangoBrawlController.ActivityData.InstBase.ActiveEventIds.Clear();
					activityDangoBrawlController.ActivityData.InstBase.ActiveEventIds.AddRange((IEnumerable<int>)val3.ActiveEventIds);
					activityDangoBrawlController.ThreeChooseResolved = true;
					DangoBrawlModel.Instance.GetDataController()?.SetLastEventSelectIndex(slotIndex);
					EventSystem.Instance.Emit(EEventName.OnDangoBrawlActiveEventsUpdated);
					result = true;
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
	private struct _003CRequestFightOver_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool isAdditionalRound;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					DangoBrawlFightOverRequest val = DangoBrawlFightOverRequest.Create();
					val.ContinueAddition = isAdditionalRound;
					val2 = Net.Instance.CallAsync((ERequestMessageId)28918, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestFightOver_003Ed__50>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoBrawlFightOverResponse val3 = (DangoBrawlFightOverResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 16631);
					result = false;
				}
				else
				{
					if (isAdditionalRound)
					{
						DangoBrawlModel.Instance.GetBattleManager(needCheck: false)?.SetHasEnteredAdditionRound(value: true);
					}
					result = true;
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
	private struct _003CRequestLeaveInstanceDungeon_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityDangoBrawlController _003C_003E4__this;

		public AfterLeaveInstanceDungeonOpenViewParam openParam;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoBrawlController activityDangoBrawlController = _003C_003E4__this;
			bool result;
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
						goto IL_0116;
					}
					DangoBrawlModel.Instance.GetBattleManager(needCheck: false)?.SetIsLeavingBattle(value: true);
					UniTask val2 = activityDangoBrawlController.FinishSettlePlotBeforeLeaveDungeon();
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestLeaveInstanceDungeon_003Ed__54>(ref val3, ref this);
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
				DangoBrawlModel.Instance.DestroyBattleManager();
				if (activityDangoBrawlController.ActivityData != null && !activityDangoBrawlController.ActivityData.CheckIfClose())
				{
					activityDangoBrawlController.OpenViewParam = openParam;
				}
				val = InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestLeaveInstanceDungeon_003Ed__54>(ref val, ref this);
					return;
				}
				goto IL_0116;
				IL_0116:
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
	private struct _003CRequestSettle_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					DangoBrawlSettleRequest val = DangoBrawlSettleRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)28335, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestSettle_003Ed__51>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoBrawlSettleResponse val3 = (DangoBrawlSettleResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 24979);
					result = false;
				}
				else
				{
					result = true;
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
	private struct _003CRequestShopBuy_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityDangoBrawlController _003C_003E4__this;

		public int slotUid;

		public bool toBench;

		public DangoBrawlBagSlotInfo bagSlot;

		public int[] toBenchUids;

		public int configId;

		private int _003CslotIndex_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Expected Obj, but got Unknown
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoBrawlController activityDangoBrawlController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0099;
				}
				_003CslotIndex_003E5__2 = activityDangoBrawlController.ActivityData.GetShopGoodsSlotIndex(slotUid);
				DangoBrawlShopBuyRequest val = default;
				if (_003CslotIndex_003E5__2 < 0)
				{
					result = false;
				}
				else
				{
					if (activityDangoBrawlController.TryLockRequest((ERequestMessageId)24895, "[商店] 上一发购买未回，忽略本次点击"))
					{
						val = DangoBrawlShopBuyRequest.Create();
						val.SlotUid = slotUid;
						val.ToBench = toBench;
						val.Slot = bagSlot;
						val.ToBenchUids.AddRange((IEnumerable<int>)(toBenchUids ?? Array.Empty<int>()));
						goto IL_0099;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_0099:
				try
				{
					Awaiter<IMessage> val2;
					if (num != 0)
					{
						val2 = Net.Instance.CallAsync((ERequestMessageId)24895, (IMessage)(object)val, 0).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestShopBuy_003Ed__43>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					DangoBrawlShopBuyResponse val3 = (DangoBrawlShopBuyResponse)val2.GetResult();
					if (val3 == null)
					{
						result = false;
					}
					else if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)25948))
					{
						result = false;
					}
					else
					{
						if (!val3.UseServerBagUpdate)
						{
							_003CslotIndex_003E5__2 = activityDangoBrawlController.ActivityData?.OnShopBought(slotUid, configId, toBench, bagSlot) ?? (-1);
							DangoBrawlModel.Instance?.GetRollbackController()?.RebuildFromServerData();
						}
						EventSystem.Instance.Emit(EEventName.OnDangoBrawlShopBought, _003CslotIndex_003E5__2, slotUid, configId, toBench);
						EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "DangoBrawlShopBought");
						result = true;
					}
				}
				finally
				{
					if (num < 0)
					{
						activityDangoBrawlController.ReqInFlight.Remove((ERequestMessageId)24895);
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
	private struct _003CRequestShopCompose_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityDangoBrawlController _003C_003E4__this;

		public int resultItemId;

		public int[] itemUids;

		public int composeId;

		public bool toBench;

		public DangoBrawlBagSlotInfo slot;

		public EDragSourceKind[] sourceKinds;

		public int mainUid;

		private bool _003CisFirstCompose_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Expected Obj, but got Unknown
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoBrawlController activityDangoBrawlController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ActivityDangoBrawlData? activityData = activityDangoBrawlController.ActivityData;
					_003CisFirstCompose_003E5__2 = activityData != null && activityData.GetOutGameData()?.IsItemUnlocked(resultItemId) == false;
					DangoBrawlShopComposeRequest val = DangoBrawlShopComposeRequest.Create();
					val.ItemUids.AddRange((IEnumerable<int>)itemUids);
					val.DangoBrawlItemComposeId = composeId;
					val.ToBench = toBench;
					if (slot != null)
					{
						val.Slot = slot;
					}
					val2 = Net.Instance.CallAsync((ERequestMessageId)20473, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestShopCompose_003Ed__45>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoBrawlShopComposeResponse val3 = (DangoBrawlShopComposeResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else
				{
					bool flag = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)15368);
					if (flag)
					{
						activityDangoBrawlController.LastComposeIsFirstUnlock = _003CisFirstCompose_003E5__2;
						activityDangoBrawlController.ActivityData?.OnShopComposed(itemUids, sourceKinds, val3.NewItemUid, resultItemId, toBench, slot);
						DangoBrawlModel.Instance?.GetRollbackController()?.RebuildFromServerData();
						EventSystem.Instance.Emit(EEventName.OnDangoBrawlShopComposed, mainUid, val3.NewItemUid, resultItemId, toBench, itemUids, sourceKinds);
					}
					result = flag;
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
	private struct _003CRequestShopLock_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityDangoBrawlController _003C_003E4__this;

		public int slotUid;

		public bool locked;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Expected Obj, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoBrawlController activityDangoBrawlController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0049;
				}
				DangoBrawlShopLockRequest val = default;
				if (activityDangoBrawlController.TryLockRequest((ERequestMessageId)24357, "[商店] 上一发锁定未回，忽略本次请求"))
				{
					val = DangoBrawlShopLockRequest.Create();
					val.SlotUid = slotUid;
					val.Locked = locked;
					goto IL_0049;
				}
				result = false;
				goto end_IL_000e;
				IL_0049:
				try
				{
					Awaiter<IMessage> val2;
					if (num != 0)
					{
						val2 = Net.Instance.CallAsync((ERequestMessageId)24357, (IMessage)(object)val, 0).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestShopLock_003Ed__42>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					DangoBrawlShopLockResponse val3 = (DangoBrawlShopLockResponse)val2.GetResult();
					if (val3 == null)
					{
						result = false;
					}
					else if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)19957))
					{
						result = false;
					}
					else
					{
						activityDangoBrawlController.ActivityData?.OnShopSlotLocked(slotUid, locked);
						EventSystem.Instance.Emit(EEventName.OnDangoBrawlShopLockChangedNotify, slotUid, locked);
						result = true;
					}
				}
				finally
				{
					if (num < 0)
					{
						activityDangoBrawlController.ReqInFlight.Remove((ERequestMessageId)24357);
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
	private struct _003CRequestShopRefresh_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityDangoBrawlController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Expected Obj, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoBrawlController activityDangoBrawlController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0031;
				}
				DangoBrawlShopRefreshRequest val = default;
				if (activityDangoBrawlController.TryLockRequest((ERequestMessageId)23068, "[商店] 上一发刷新未回，忽略本次请求"))
				{
					val = DangoBrawlShopRefreshRequest.Create();
					goto IL_0031;
				}
				result = false;
				goto end_IL_000e;
				IL_0031:
				try
				{
					Awaiter<IMessage> val2;
					if (num != 0)
					{
						val2 = Net.Instance.CallAsync((ERequestMessageId)23068, (IMessage)(object)val, 0).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestShopRefresh_003Ed__41>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					DangoBrawlShopRefreshResponse val3 = (DangoBrawlShopRefreshResponse)val2.GetResult();
					if (val3 == null)
					{
						result = false;
					}
					else if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)15810))
					{
						result = false;
					}
					else
					{
						activityDangoBrawlController.ActivityData?.OnShopRefreshed(val3.Shop);
						EventSystem.Instance.Emit(EEventName.OnDangoBrawlShopRefreshed);
						result = true;
					}
				}
				finally
				{
					if (num < 0)
					{
						activityDangoBrawlController.ReqInFlight.Remove((ERequestMessageId)23068);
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
	private struct _003CRequestShopSell_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityDangoBrawlController _003C_003E4__this;

		public int itemUid;

		public bool fromBench;

		public int[] toBenchUids;

		public bool deferSoldEvent;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Expected Obj, but got Unknown
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoBrawlController activityDangoBrawlController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0062;
				}
				DangoBrawlShopSellRequest val = default;
				if (activityDangoBrawlController.TryLockRequest((ERequestMessageId)29894, "[商店] 上一发售卖未回，忽略本次请求"))
				{
					val = DangoBrawlShopSellRequest.Create();
					val.ItemUid = itemUid;
					val.FromBench = fromBench;
					if (toBenchUids != null)
					{
						val.ToBenchUids.AddRange((IEnumerable<int>)toBenchUids);
					}
					goto IL_0062;
				}
				result = false;
				goto end_IL_000e;
				IL_0062:
				try
				{
					Awaiter<IMessage> val2;
					if (num != 0)
					{
						val2 = Net.Instance.CallAsync((ERequestMessageId)29894, (IMessage)(object)val, 0).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestShopSell_003Ed__44>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					DangoBrawlShopSellResponse val3 = (DangoBrawlShopSellResponse)val2.GetResult();
					if (val3 == null)
					{
						result = false;
					}
					else if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)24125))
					{
						result = false;
					}
					else
					{
						activityDangoBrawlController.ActivityData?.OnShopSold(itemUid);
						DangoBrawlModel.Instance?.GetRollbackController()?.RebuildFromServerData();
						if (!deferSoldEvent)
						{
							EventSystem.Instance.Emit(EEventName.OnDangoBrawlShopSold, itemUid);
						}
						result = true;
					}
				}
				finally
				{
					if (num < 0)
					{
						activityDangoBrawlController.ReqInFlight.Remove((ERequestMessageId)29894);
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
	private struct _003CRequestStartFight_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Expected Obj, but got Unknown
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					DangoBrawlModel.Instance.GetBattleManager()?.BattleReportClear();
					DangoBrawlStartFightRequest val = DangoBrawlStartFightRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)26094, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestStartFight_003Ed__49>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DangoBrawlStartFightResponse val3 = (DangoBrawlStartFightResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 28659);
					result = false;
				}
				else
				{
					result = true;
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
	private struct _003CRestartInstanceDungeon_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityDangoBrawlController _003C_003E4__this;

		public bool isInDungeon;

		private DangoBrawlBattleManager _003Cmanager_003E5__2;

		private bool _003CrestartSucceeded_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityDangoBrawlController activityDangoBrawlController = _003C_003E4__this;
			try
			{
				if ((uint)num > 2u)
				{
					_003Cmanager_003E5__2 = DangoBrawlModel.Instance.GetBattleManager(needCheck: false);
					_003Cmanager_003E5__2?.SetIsLeavingBattle(value: true);
					_003CrestartSucceeded_003E5__3 = false;
				}
				try
				{
					Awaiter val2;
					Awaiter<bool> val;
					DangoBrawlInstBaseNotify val4;
					bool result;
					switch (num)
					{
					default:
					{
						UniTask val3 = activityDangoBrawlController.FinishSettlePlotBeforeLeaveDungeon();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRestartInstanceDungeon_003Ed__55>(ref val2, ref this);
							return;
						}
						goto IL_00a6;
					}
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00a6;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_013a;
					case 2:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_013a:
						result = val.GetResult();
						_003CrestartSucceeded_003E5__3 = result;
						goto end_IL_003d;
						IL_00a6:
						val2.GetResult();
						if (!isInDungeon)
						{
							val = InstanceDungeonEntranceController.Instance.RestartInstanceDungeon().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRestartInstanceDungeon_003Ed__55>(ref val, ref this);
								return;
							}
							break;
						}
						val4 = activityDangoBrawlController.ActivityData?.InstBase;
						if (val4 != null)
						{
							val = activityDangoBrawlController.RequestEnterInstanceDungeon(val4.ChallengeId, isSave: false, val4.RoleId).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRestartInstanceDungeon_003Ed__55>(ref val, ref this);
								return;
							}
							goto IL_013a;
						}
						goto end_IL_003d;
					}
					result = val.GetResult();
					_003CrestartSucceeded_003E5__3 = result;
					end_IL_003d:;
				}
				finally
				{
					if (num < 0)
					{
						DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager(needCheck: false);
						if (!_003CrestartSucceeded_003E5__3 && _003Cmanager_003E5__2 == battleManager)
						{
							_003Cmanager_003E5__2?.SetIsLeavingBattle(value: false);
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmanager_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmanager_003E5__2 = null;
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

	private int ActivityId;

	private ActivityDangoBrawlData? ActivityData;

	private AfterLeaveInstanceDungeonOpenViewParam OpenViewParam;

	private bool LastComposeIsFirstUnlock;

	private bool HasThreeChoose;

	private bool ThreeChooseResolved = true;

	private EThreeChooseGate ThreeChooseGate;

	private ERoundStartGate RoundStartGate;

	private bool IsRoleUnlockShowing;

	private const string SettleSequenceBlackScreenTag = "DangoBrawlSettle";

	private const string LeaveSettleMaskContext = "DangoBrawlLeaveSettle";

	private const float LeaveSettleMaskFadeInTime = 0.3f;

	private const float LeaveSettleMaskKeepTime = 3000f;

	private const float LeaveSettleMaskOpenTimeout = 1500f;

	private const float LeaveSettlePlotEndTimeoutSeconds = 5f;

	private readonly HashSet<ERequestMessageId> ReqInFlight = new HashSet<ERequestMessageId>();

	private static ActivityDangoBrawlController? _Instance;

	public int MyActivityId => ActivityId;

	public ActivityDangoBrawlData? MyActivityData => ActivityData;

	public bool ConsumeComposeFirstUnlock
	{
		get
		{
			bool lastComposeIsFirstUnlock = LastComposeIsFirstUnlock;
			LastComposeIsFirstUnlock = false;
			return lastComposeIsFirstUnlock;
		}
	}

	public bool IsBagOperatePending => ReqInFlight.Contains((ERequestMessageId)27984);

	public static ActivityDangoBrawlController Instance => _Instance;

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityUnlockTipDangoBrawlView);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityDangoBrawlGuide";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewDangoBrawl();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		ActivityData = new ActivityDangoBrawlData();
		ActivityData.Init(data);
		return ActivityData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		foreach (EUiViewName item in new List<EUiViewName>
		{
			EUiViewName.DangoBrawlMainView,
			EUiViewName.DangoBrawlRewardsView,
			EUiViewName.DangoBrawlLevelView,
			EUiViewName.DangoBrawlRoleView,
			EUiViewName.DangoBrawlRoleHandBookView,
			EUiViewName.DangoBrawlHandBookView,
			EUiViewName.DangoBrawlShopView
		})
		{
			if (UiManager.Instance.IsViewOpen(item))
			{
				return true;
			}
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__12))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.OnSetGameModeDataDone, (Action)OnGameModeDataChange);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopStateTipsClosed, (Action)OnDangoBrawlShopStateTipsClosed);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlThreeChooseClosed, (Action)OnDangoBrawlThreeChooseClosed);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.OnSetGameModeDataDone, (Action)OnGameModeDataChange);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopStateTipsClosed, (Action)OnDangoBrawlShopStateTipsClosed);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlThreeChooseClosed, (Action)OnDangoBrawlThreeChooseClosed);
	}

	private void OnGameModeDataChange()
	{
		TryInitMap();
	}

	private void TryInitMap()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		GameModeModel instance = GameModeModel.Instance;
		int? num;
		if (instance == null)
		{
			num = null;
		}
		else
		{
			Nullable instanceDungeon = instance.InstanceDungeon;
			if (!instanceDungeon.HasValue)
			{
				num = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
				num = valueOrDefault.InstSubType;
			}
		}
		int? num2 = num;
		if (GameModeController.Instance.IsInInstance() && num2.HasValue && num2.Value == 58)
		{
			FDamageConfig val = new FDamageConfig();
			val.EnableCompactNumberFormat = true;
			val.DamageFormatType = (EDamageFormatType)2;
			DamageUiController.Instance.SetUeDamageConfig(val);
		}
	}

	private void OnWorldDone()
	{
		AddShowViewSplashTask();
	}

	private void AddShowViewSplashTask()
	{
		if (ActivityData == null || OpenViewParam.OpenViewName == EDangoBrawlViewName.Null)
		{
			return;
		}
		SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, () =>
		{
			switch (OpenViewParam.OpenViewName)
			{
			case EDangoBrawlViewName.MainView:
				UiManager.Instance.OpenView(EUiViewName.DangoBrawlMainView);
				break;
			case EDangoBrawlViewName.LevelView:
				UiManager.Instance.OpenView(EUiViewName.DangoBrawlLevelView, new DangoBrawlLevelViewOpenData
				{
					LevelId = OpenViewParam.LevelId,
					IsNormalMode = OpenViewParam.IsNormalMode,
					IfReturnToMainView = true
				});
				break;
			case EDangoBrawlViewName.RoleSelectView:
				UiManager.Instance.OpenView(EUiViewName.DangoBrawlRoleView, new DangoBrawlRoleViewOpenData
				{
					LevelId = OpenViewParam.LevelId,
					IfReturnToLevelView = true
				});
				break;
			}
			OpenViewParam.OpenViewName = EDangoBrawlViewName.Null;
		});
		SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21615, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlTaskUpdateNotify resp = (DangoBrawlTaskUpdateNotify)msg;
			OnDangoBrawlTaskUpdateNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)15179, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlRoleUnlockNotify resp = (DangoBrawlRoleUnlockNotify)msg;
			OnDangoBrawlRoleUnlockNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)22794, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlItemUnlockNotify resp = (DangoBrawlItemUnlockNotify)msg;
			OnDangoBrawlItemUnlockNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)22943, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlChallengeUnlockNotify resp = (DangoBrawlChallengeUnlockNotify)msg;
			OnDangoBrawlChallengeUnlockNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)15653, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlSaveMatchBriefNotify resp = (DangoBrawlSaveMatchBriefNotify)msg;
			OnDangoBrawlSaveMatchBriefNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)25541, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlActivityLimitCoinUpdateNotify resp = (DangoBrawlActivityLimitCoinUpdateNotify)msg;
			OnDangoBrawlLimitCoinUpdateNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)16916, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlInstBaseNotify resp = (DangoBrawlInstBaseNotify)msg;
			OnDangoBrawlInstBaseNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)27221, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlInstPrepareNotify resp = (DangoBrawlInstPrepareNotify)msg;
			OnDangoBrawlInstPrepareNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)16117, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlInstEventSelectNotify resp = (DangoBrawlInstEventSelectNotify)msg;
			OnDangoBrawlInstEventSelectNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)28886, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlRoundSwitchNotify resp = (DangoBrawlRoundSwitchNotify)msg;
			OnDangoBrawlRoundSwitchNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)29648, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlCoinUpdateNotify resp = (DangoBrawlCoinUpdateNotify)msg;
			OnDangoBrawlCoinUpdateNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)24695, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlBagUpdateNotify resp = (DangoBrawlBagUpdateNotify)msg;
			OnDangoBrawlBagUpdateNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)18644, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlSettleNotify resp = (DangoBrawlSettleNotify)msg;
			OnDangoBrawlSettleNotify(resp);
		}));
		Net.Instance.Register((ENotifyMessageId)21289, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlFightActionNotify message = (DangoBrawlFightActionNotify)msg;
			OnDangoBrawlFightActionNotify(message);
		}));
		Net.Instance.Register((ENotifyMessageId)21162, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlStartFightNotify message = (DangoBrawlStartFightNotify)msg;
			OnDangoBrawlStartFightNotify(message);
		}));
		Net.Instance.Register((ENotifyMessageId)29224, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlFighterAttrChangeNotify message = (DangoBrawlFighterAttrChangeNotify)msg;
			OnDangoBrawlFighterAttrChangeNotify(message);
		}));
		Net.Instance.Register((ENotifyMessageId)26926, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlLoseCountUpdateNotify message = (DangoBrawlLoseCountUpdateNotify)msg;
			OnDangoBrawlLoseCountUpdateNotify(message);
		}));
		Net.Instance.Register((ENotifyMessageId)26647, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlItemGiveCoinNotify message = (DangoBrawlItemGiveCoinNotify)msg;
			OnDangoBrawlItemGiveCoinNotify(message);
		}));
		Net.Instance.Register((ENotifyMessageId)15034, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DangoBrawlItemEffectShowNotify message = (DangoBrawlItemEffectShowNotify)msg;
			OnDangoBrawlItemEffectShowNotify(message);
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21615);
		Net.Instance.UnRegister((ENotifyMessageId)15179);
		Net.Instance.UnRegister((ENotifyMessageId)22794);
		Net.Instance.UnRegister((ENotifyMessageId)22943);
		Net.Instance.UnRegister((ENotifyMessageId)15653);
		Net.Instance.UnRegister((ENotifyMessageId)25541);
		Net.Instance.UnRegister((ENotifyMessageId)16916);
		Net.Instance.UnRegister((ENotifyMessageId)27221);
		Net.Instance.UnRegister((ENotifyMessageId)16117);
		Net.Instance.UnRegister((ENotifyMessageId)28886);
		Net.Instance.UnRegister((ENotifyMessageId)29648);
		Net.Instance.UnRegister((ENotifyMessageId)24695);
		Net.Instance.UnRegister((ENotifyMessageId)18644);
		Net.Instance.UnRegister((ENotifyMessageId)21289);
		Net.Instance.UnRegister((ENotifyMessageId)21162);
		Net.Instance.UnRegister((ENotifyMessageId)29224);
		Net.Instance.UnRegister((ENotifyMessageId)26926);
		Net.Instance.UnRegister((ENotifyMessageId)26647);
		Net.Instance.UnRegister((ENotifyMessageId)15034);
	}

	private void OnDangoBrawlTaskUpdateNotify(DangoBrawlTaskUpdateNotify resp)
	{
		(ActivityData?.GetOutGameData())?.UpdateTaskDataList((IReadOnlyList<ConditionTask>)resp.Tasks);
	}

	private void OnDangoBrawlRoleUnlockNotify(DangoBrawlRoleUnlockNotify resp)
	{
		ActivityData?.EnsureUnlockReadInitialized();
		List<int> list = (ActivityData?.GetOutGameData())?.UpdateRoleDataList((IReadOnlyList<int>)resp.RoleIds, isNotify: true);
		if (list != null && list.Count > 0)
		{
			ActivityData?.OnNewRolesUnlocked(list);
		}
		if (ActivityData != null)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData.Id);
		}
	}

	private void OnDangoBrawlItemUnlockNotify(DangoBrawlItemUnlockNotify resp)
	{
		ActivityData?.EnsureUnlockReadInitialized();
		List<int> list = (ActivityData?.GetOutGameData())?.UpdateItemDataList((IReadOnlyList<int>)resp.ItemIds, isNotify: true);
		if (list != null && list.Count > 0)
		{
			ActivityData?.OnNewItemsUnlocked(list);
		}
		if (ActivityData != null)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData.Id);
		}
	}

	private void OnDangoBrawlChallengeUnlockNotify(DangoBrawlChallengeUnlockNotify resp)
	{
		ActivityData?.EnsureUnlockReadInitialized();
		List<int> list = (ActivityData?.GetOutGameData())?.UpdateLevelDataList((IReadOnlyList<DangoBrawlChallengeInfo>)resp.ChallengeInfos);
		if (list != null && list.Count > 0)
		{
			ActivityData?.OnNewLevelsUnlocked(list);
		}
		if (ActivityData != null)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData.Id);
		}
	}

	private void OnDangoBrawlSaveMatchBriefNotify(DangoBrawlSaveMatchBriefNotify resp)
	{
		(ActivityData?.GetOutGameData())?.UpdateSaveData(resp.SaveMatchBrief);
	}

	private void OnDangoBrawlLimitCoinUpdateNotify(DangoBrawlActivityLimitCoinUpdateNotify resp)
	{
		(ActivityData?.GetOutGameData())?.UpdateShopCoinCost(resp.LimitCoinCost);
		if (ActivityData != null)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData.Id);
		}
	}

	private void OnDangoBrawlInstBaseNotify(DangoBrawlInstBaseNotify resp)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		GameModeController.Instance.AddWorldDoneBlocker([AsyncStateMachine(typeof(_003C_003Ec._003C_003COnDangoBrawlInstBaseNotify_003Eb__28_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003COnDangoBrawlInstBaseNotify_003Eb__28_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003COnDangoBrawlInstBaseNotify_003Eb__28_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		ActivityData?.ProtoInstBaseNotify(resp);
		DangoBrawlModel.Instance?.GetRollbackController()?.RebuildFromServerData();
		ClearAllReqInFlight();
		HasThreeChoose = (int)resp.Phase == 0 && resp.Event != null && resp.Event.Slots.Count > 0;
		ResetRoundGates();
	}

	private void OnDangoBrawlInstPrepareNotify(DangoBrawlInstPrepareNotify resp)
	{
		ActivityData?.ProtoInstPrepareNotify(resp);
	}

	private void OnDangoBrawlInstEventSelectNotify(DangoBrawlInstEventSelectNotify resp)
	{
		ActivityData?.ProtoInstEventSelectNotify(resp);
		ThreeChooseGate |= EThreeChooseGate.EventArrived;
		TryOpenThreeChoose();
	}

	private void OnDangoBrawlRoundSwitchNotify(DangoBrawlRoundSwitchNotify resp)
	{
		ActivityData?.ProtoRoundSwitchNotify(resp);
		ClearAllReqInFlight();
		HasThreeChoose = resp.Event != null && resp.Event.Slots.Count > 0;
		ResetRoundGates();
	}

	private void OnDangoBrawlCoinUpdateNotify(DangoBrawlCoinUpdateNotify resp)
	{
		ActivityData?.ProtoCoinUpdateNotify(resp);
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlCoinUpdated);
	}

	private void OnDangoBrawlBagUpdateNotify(DangoBrawlBagUpdateNotify resp)
	{
		ActivityData?.ProtoBagUpdateNotify(resp);
		DangoBrawlModel.Instance?.GetRollbackController()?.RebuildFromServerData();
		ClearBagOperatePending();
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagUpdated);
	}

	private void OnDangoBrawlSettleNotify(DangoBrawlSettleNotify resp)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		ActivityData?.ProtoSettleNotify(resp);
		ActivityData?.GetOutGameData()?.ClearSaveData();
		ActivityData?.GetOutGameData()?.SetIsEnterSave(isEnterSave: false);
		ActivityDangoBrawlData? activityData = ActivityData;
		int? num;
		if (activityData == null)
		{
			num = null;
		}
		else
		{
			DangoBrawlInstBaseNotify? instBase = activityData.InstBase;
			num = ((instBase != null) ? new int?(instBase.RoleId) : ((int?)null));
		}
		int? num2 = num;
		int valueOrDefault = num2.GetValueOrDefault();
		if (valueOrDefault == 0)
		{
			return;
		}
		PlaySettleLevelSequence(valueOrDefault, resp.IsWin);
		DangoBrawlBattleManager? battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager != null)
		{
			DangoBrawlFsm? battleFsm = battleManager.GetBattleFsm();
			if (battleFsm != null)
			{
				UniTaskExtensions.Forget(battleFsm.ChangeState(EDangoBrawlFsmState.FinalSettle));
			}
		}
	}

	private void OnDangoBrawlFightActionNotify(DangoBrawlFightActionNotify message)
	{
		DangoBrawlModel.Instance.GetBattleManager()?.OnReceiveBattleReport(message);
	}

	private void OnDangoBrawlStartFightNotify(DangoBrawlStartFightNotify message)
	{
		ActivityData?.OnStartFightFighters((IReadOnlyList<DangoBrawlFighterInfo>)message.Fighters);
		DangoBrawlModel.Instance.GetBattleManager()?.InitDango((IList<DangoBrawlFighterInfo>)message.Fighters);
	}

	private void OnDangoBrawlFighterAttrChangeNotify(DangoBrawlFighterAttrChangeNotify message)
	{
		ActivityData?.OnDangoBrawlFighterAttrChange(message);
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlFighterAttrChanged);
	}

	private void OnDangoBrawlLoseCountUpdateNotify(DangoBrawlLoseCountUpdateNotify message)
	{
		ActivityData?.OnDangoBrawlLoseCountChange(message);
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlLoseCountChanged);
	}

	private void OnDangoBrawlItemGiveCoinNotify(DangoBrawlItemGiveCoinNotify message)
	{
		ActivityData?.OnDangoBrawlItemGiveCoinNotify(message);
		EventSystem.Instance.Emit<DangoBrawlItemGiveCoinNotify>(EEventName.OnDangoBrawlItemGiveCoinNotify, message);
	}

	private void OnDangoBrawlItemEffectShowNotify(DangoBrawlItemEffectShowNotify message)
	{
		EventSystem.Instance.Emit<DangoBrawlItemEffectShowNotify>(EEventName.OnDangoBrawlItemEffectShowNotify, message);
	}

	[AsyncStateMachine(typeof(_003CRequestShopRefresh_003Ed__41))]
	public UniTask<bool> RequestShopRefresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestShopRefresh_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestShopRefresh_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestShopLock_003Ed__42))]
	public UniTask<bool> RequestShopLock(int slotUid, bool locked)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestShopLock_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.slotUid = slotUid;
		obj.locked = locked;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestShopLock_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestShopBuy_003Ed__43))]
	public UniTask<bool> RequestShopBuy(int slotUid, int configId, bool toBench, DangoBrawlBagSlotInfo? bagSlot = null, int[]? toBenchUids = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestShopBuy_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.slotUid = slotUid;
		obj.configId = configId;
		obj.toBench = toBench;
		obj.bagSlot = bagSlot;
		obj.toBenchUids = toBenchUids;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestShopBuy_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestShopSell_003Ed__44))]
	public UniTask<bool> RequestShopSell(int itemUid, bool fromBench = false, int[]? toBenchUids = null, bool deferSoldEvent = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestShopSell_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.itemUid = itemUid;
		obj.fromBench = fromBench;
		obj.toBenchUids = toBenchUids;
		obj.deferSoldEvent = deferSoldEvent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestShopSell_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestShopCompose_003Ed__45))]
	public UniTask<bool> RequestShopCompose(int mainUid, int[] itemUids, EDragSourceKind[] sourceKinds, int composeId, int resultItemId, bool toBench, DangoBrawlBagSlotInfo? slot = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestShopCompose_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.mainUid = mainUid;
		obj.itemUids = itemUids;
		obj.sourceKinds = sourceKinds;
		obj.composeId = composeId;
		obj.resultItemId = resultItemId;
		obj.toBench = toBench;
		obj.slot = slot;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestShopCompose_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestBagOperate_003Ed__46))]
	public UniTask<bool> RequestBagOperate(DangoBrawlBagOpInfo[] ops)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestBagOperate_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.ops = ops;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestBagOperate_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestEventRefresh_003Ed__47))]
	public UniTask<bool> RequestEventRefresh(int slotIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestEventRefresh_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.slotIndex = slotIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestEventRefresh_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestEventSelect_003Ed__48))]
	public UniTask<bool> RequestEventSelect(int slotIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestEventSelect_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.slotIndex = slotIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestEventSelect_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestStartFight_003Ed__49))]
	public UniTask<bool> RequestStartFight()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestStartFight_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestStartFight_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestFightOver_003Ed__50))]
	public UniTask<bool> RequestFightOver(bool isAdditionalRound = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestFightOver_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.isAdditionalRound = isAdditionalRound;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestFightOver_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestSettle_003Ed__51))]
	public UniTask<bool> RequestSettle()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestSettle_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestSettle_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestEnterInstanceDungeon_003Ed__52))]
	public UniTask<bool> RequestEnterInstanceDungeon(int levelId, bool isSave, int roleId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestEnterInstanceDungeon_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.levelId = levelId;
		obj.isSave = isSave;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestEnterInstanceDungeon_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool TryLeaveIfActivityClosed()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityData != null && !ActivityData.CheckIfClose())
		{
			return false;
		}
		UniTaskExtensions.Forget<bool>(RequestLeaveInstanceDungeon());
		return true;
	}

	[AsyncStateMachine(typeof(_003CRequestLeaveInstanceDungeon_003Ed__54))]
	public UniTask<bool> RequestLeaveInstanceDungeon(AfterLeaveInstanceDungeonOpenViewParam openParam = default(AfterLeaveInstanceDungeonOpenViewParam))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestLeaveInstanceDungeon_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.openParam = openParam;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestLeaveInstanceDungeon_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRestartInstanceDungeon_003Ed__55))]
	public UniTask RestartInstanceDungeon(bool isInDungeon = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRestartInstanceDungeon_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isInDungeon = isInDungeon;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRestartInstanceDungeon_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestTaskReward(List<int> taskIds, Action? finishCallback)
	{
		DangoBrawlTaskRewardRequest val = DangoBrawlTaskRewardRequest.Create();
		val.ActivityId = ActivityId;
		val.TaskIds.AddRange((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)19998, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			if ((int)(DangoBrawlTaskRewardResponse)msg != 0)
			{
				ActivityData?.GetOutGameData()?.SetTaskRewardReceived(taskIds);
				finishCallback?.Invoke();
			}
		}), 0);
	}

	public void RequestDangoBrawlScoreReward(Action? finishCallback)
	{
		List<int> scoreIds = ActivityData?.GetOutGameData()?.GetCanClaimedScoreRewardList() ?? new List<int>();
		if (ActivityData == null || scoreIds.Count <= 0)
		{
			return;
		}
		DangoBrawlScoreRewardRequest val = DangoBrawlScoreRewardRequest.Create();
		val.ActivityId = ActivityId;
		val.ScoreIds.AddRange((IEnumerable<int>)scoreIds);
		Net.Instance.Call((ERequestMessageId)15066, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			DangoBrawlScoreRewardResponse val2 = (DangoBrawlScoreRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, (EResponseMessageId)24133);
				}
				else
				{
					ActivityData.GetOutGameData().SetScoreRewardReceived(scoreIds);
					finishCallback?.Invoke();
				}
			}
		}), 0);
	}

	private void ResetRoundGates()
	{
		ThreeChooseGate = EThreeChooseGate.None;
		RoundStartGate = ERoundStartGate.None;
		ThreeChooseResolved = !HasThreeChoose;
	}

	private void TryOpenThreeChoose()
	{
		if ((ThreeChooseGate & (EThreeChooseGate.TipsClosed | EThreeChooseGate.EventArrived)) == (EThreeChooseGate.TipsClosed | EThreeChooseGate.EventArrived))
		{
			UiManager.Instance.OpenView(EUiViewName.DangoBrawlChooseCardView);
		}
	}

	private void TryFireRoundStartEffects()
	{
		ERoundStartGate eRoundStartGate = ((!HasThreeChoose) ? ERoundStartGate.TipsClosed : (ERoundStartGate.TipsClosed | ERoundStartGate.ThreeChosen));
		if ((RoundStartGate & eRoundStartGate) == eRoundStartGate)
		{
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlRoundStartEffectsReady);
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "DangoBrawlRoundStartAnimDone");
		}
	}

	private void OnDangoBrawlShopStateTipsClosed()
	{
		ThreeChooseGate |= EThreeChooseGate.TipsClosed;
		TryOpenThreeChoose();
		RoundStartGate |= ERoundStartGate.TipsClosed;
		TryFireRoundStartEffects();
	}

	private void OnDangoBrawlThreeChooseClosed()
	{
		RoundStartGate |= ERoundStartGate.ThreeChosen;
		TryFireRoundStartEffects();
	}

	public bool IsThreeChooseBlocking()
	{
		if (HasThreeChoose)
		{
			return !ThreeChooseResolved;
		}
		return false;
	}

	public void TryPlayRoleUnlockQueue()
	{
		if (IsRoleUnlockShowing)
		{
			return;
		}
		int? num = ActivityData?.GetOutGameData()?.DequeueUnlockNotifyRole();
		if (num.HasValue)
		{
			IsRoleUnlockShowing = true;
			UiManager.Instance.OpenView(EUiViewName.DangoBrawlRoleUnlockView, new DangoBrawlRoleUnlockViewOpenData
			{
				RoleId = num.Value,
				OnCloseCallback = () =>
				{
					IsRoleUnlockShowing = false;
					TryPlayRoleUnlockQueue();
				}
			});
		}
	}

	public void PlaySettleLevelSequence(int roleId, bool isWin)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(roleId);
		if (!roleConfigById.HasValue)
		{
			return;
		}
		DangoBrawlRole value = roleConfigById.Value;
		if (!isWin)
		{
			DangoBrawlMontageComponent dangoBrawlMontageComponent = DangoBrawlModel.Instance.GetBattleManager()?.GetEntity(isSelf: true)?.GetComponent<DangoBrawlMontageComponent>();
			if (dangoBrawlMontageComponent != null && !dangoBrawlMontageComponent.IsPlayingDefeat())
			{
				dangoBrawlMontageComponent.ResetTerminalState();
				dangoBrawlMontageComponent.PlayDefeat();
			}
		}
		string flowListName = (isWin ? value.WinFlowListName : value.LoseFlowListName);
		int flowId = (isWin ? value.WinFlowId : value.LoseFlowId);
		int stateId = (isWin ? value.WinStateId : value.LoseStateId);
		BlackScreenController.Instance.AddBlackScreen("Start", "DangoBrawlSettle");
		EventSystem.Instance.Add(EEventName.PlotSequenceStarted, (Action)OnSettleSequenceStarted);
		FlowController.Instance.StartFlow(flowListName, flowId, stateId, null, 0L);
		if (UiManager.Instance.GetViewByName(EUiViewName.DangoBrawlPauseView) == null)
		{
			return;
		}
		TimerSystemInstance instance = TimerSystem.Instance;
		TTimerAction val = _003C_003Ec._003C_003E9__76_0;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				UiManager.Instance.CloseView(EUiViewName.DangoBrawlPauseView);
			};
			_003C_003Ec._003C_003E9__76_0 = val2;
			val = val2;
		}
		instance.Delay(val, 200f, (Stat)null, (string)null, true, 1f);
	}

	private void OnSettleSequenceStarted()
	{
		EventSystem.Instance.Remove(EEventName.PlotSequenceStarted, (Action)OnSettleSequenceStarted);
		BlackScreenController.Instance.RemoveBlackScreen("Close", "DangoBrawlSettle");
	}

	[AsyncStateMachine(typeof(_003CFinishSettlePlotBeforeLeaveDungeon_003Ed__83))]
	private UniTask FinishSettlePlotBeforeLeaveDungeon()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishSettlePlotBeforeLeaveDungeon_003Ed__83 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishSettlePlotBeforeLeaveDungeon_003Ed__83>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int RegisterTermHyperlink(UUIText uiText)
	{
		if (TermExplanationController.Instance.IsUiTextRegistered(uiText))
		{
			return 0;
		}
		return TermExplanationController.Instance.RegisterTextHyperlinkByParam(new TermExplanationRegistryParam
		{
			UiText = uiText,
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.Team
		});
	}

	public void UnRegisterTermHyperlink(UUIText uiText)
	{
		if (TermExplanationController.Instance.IsUiTextRegistered(uiText))
		{
			TermExplanationController.Instance.UnRegisterTextHyperlink(uiText);
		}
	}

	private bool TryLockRequest(ERequestMessageId msgId, string busyHint)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (ReqInFlight.Contains(msgId))
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, busyHint, default(ReadOnlySpan<(string, object)>));
			return false;
		}
		ReqInFlight.Add(msgId);
		return true;
	}

	private void ClearAllReqInFlight()
	{
		ReqInFlight.Clear();
	}

	private void ClearBagOperatePending()
	{
		ReqInFlight.Remove((ERequestMessageId)27984);
	}

	public static ActivityDangoBrawlController GetOrCreateInstance()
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
		_Instance = new ActivityDangoBrawlController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityDangoBrawlController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
