using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Dialogue;
using CSharpScript.Game.Module.VisualNovel;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public static class SolarSchoolVisualNovelEntry
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string flowListName;

		public int flowId;

		public int stateId;

		public int solarSchoolFlowId;

		private VisualNovelContext _003Ccontext_003E5__2;

		private VisualNovelPlayer _003Cplayer_003E5__3;

		private SolarSchoolRootView _003CrootView_003E5__4;

		private object _003C_003E7__wrap4;

		private int _003C_003E7__wrap5;

		private bool _003C_003E7__wrap6;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<SolarSchoolRootView?> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_03da: Unknown result type (might be due to invalid IL or missing references)
			//IL_03df: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0312: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result3 = default;
			try
			{
				if ((uint)num > 4u)
				{
					if (num == 5)
					{
						goto IL_038a;
					}
					DialogueScript script = DialogueScript.Load(flowListName, flowId, stateId);
					int num2 = SolarSchoolGamePlayModel.Instance.ActivityId;
					if (num2 == 0)
					{
						num2 = SolarSchoolModel.Instance.GetCurrentActivityData()?.Id ?? 0;
					}
					_003Ccontext_003E5__2 = CreateContext(script, num2, solarSchoolFlowId);
					_003Cplayer_003E5__3 = new VisualNovelPlayer(_003Ccontext_003E5__2);
					_003CrootView_003E5__4 = null;
					CurrentPlayer = _003Cplayer_003E5__3;
					CurrentFlowId = solarSchoolFlowId;
					_003C_003E7__wrap4 = null;
					_003C_003E7__wrap5 = 0;
				}
				Awaiter val2;
				UniTask val4;
				try
				{
					Awaiter<SolarSchoolRootView> val3;
					Awaiter<bool> val;
					SolarSchoolRootView result;
					bool result2;
					switch (num)
					{
					default:
						val = _003Cplayer_003E5__3.PrepareAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_011c;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011c;
					case 1:
						val3 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0190;
					case 2:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_021b;
					case 3:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02fc;
					case 4:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0363;
						}
						IL_0190:
						result = val3.GetResult();
						_003CrootView_003E5__4 = result;
						if (_003CrootView_003E5__4 == null)
						{
							_003C_003E7__wrap6 = false;
							break;
						}
						val4 = _003CrootView_003E5__4.EnterVisualNovelAsync(_003Ccontext_003E5__2);
						val2 = val4.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__8>(ref val2, ref this);
							return;
						}
						goto IL_021b;
						IL_011c:
						if (!val.GetResult())
						{
							_003C_003E7__wrap6 = false;
							break;
						}
						val3 = SolarSchoolGamePlayModel.Instance.EnsureRootViewAsync().GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SolarSchoolRootView>, _003CPlayAsync_003Ed__8>(ref val3, ref this);
							return;
						}
						goto IL_0190;
						IL_021b:
						val2.GetResult();
						if (_003Ccontext_003E5__2.IsStopped || _003CrootView_003E5__4.VisualNovelContext != _003Ccontext_003E5__2)
						{
							_003C_003E7__wrap6 = false;
							break;
						}
						if (!_003Ccontext_003E5__2.IsReady)
						{
							Log.Instance.Error((ELogModule)356, (ELogAuthor)79, "第二索拉学院视觉小说场景初始化失败", default(ReadOnlySpan<(string, object)>));
							SolarSchoolModel.Instance.CloseLoadingView();
							_003C_003E7__wrap6 = false;
							break;
						}
						SolarSchoolModel.Instance.SetLoadingPhaseFinish(ESolarSchoolLoadingPhase.FirstScreenReady);
						val4 = SolarSchoolModel.Instance.WaitLoadingClosedAsync();
						val2 = val4.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__8>(ref val2, ref this);
							return;
						}
						goto IL_02fc;
						IL_02fc:
						val2.GetResult();
						val = _003Cplayer_003E5__3.PlayAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_0363;
						IL_0363:
						result2 = val.GetResult();
						_003C_003E7__wrap6 = result2;
						break;
					}
					_003C_003E7__wrap5 = 1;
				}
				catch (object obj)
				{
					_003C_003E7__wrap4 = obj;
				}
				goto IL_038a;
				IL_038a:
				try
				{
					if (num == 5)
					{
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03f6;
					}
					if (_003CrootView_003E5__4 != null)
					{
						val4 = _003CrootView_003E5__4.ExitVisualNovelAsync();
						val2 = val4.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__8>(ref val2, ref this);
							return;
						}
						goto IL_03f6;
					}
					goto end_IL_038a;
					IL_03f6:
					val2.GetResult();
					end_IL_038a:;
				}
				finally
				{
					if (num < 0)
					{
						_003Ccontext_003E5__2.Dispose();
						if (CurrentPlayer == _003Cplayer_003E5__3)
						{
							CurrentPlayer = null;
							CurrentFlowId = 0;
						}
					}
				}
				object obj2 = _003C_003E7__wrap4;
				if (obj2 != null)
				{
					ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
				}
				int num3 = _003C_003E7__wrap5;
				if (num3 == 1)
				{
					result3 = _003C_003E7__wrap6;
				}
				else
				{
					_003C_003E7__wrap4 = null;
					_003Ccontext_003E5__2 = null;
					_003Cplayer_003E5__3 = null;
					_003CrootView_003E5__4 = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontext_003E5__2 = null;
				_003Cplayer_003E5__3 = null;
				_003CrootView_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontext_003E5__2 = null;
			_003Cplayer_003E5__3 = null;
			_003CrootView_003E5__4 = null;
			_003C_003Et__builder.SetResult(result3);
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

	[StaticVariableRuleIgnore]
	private static VisualNovelPlayer? CurrentPlayer;

	[StaticVariableRuleIgnore]
	public static int CurrentFlowId { get; private set; }

	public static bool IsPlaying => CurrentPlayer != null;

	public static bool StopCurrent()
	{
		if (CurrentPlayer == null)
		{
			return false;
		}
		CurrentPlayer.Stop();
		return true;
	}

	[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__8))]
	public static UniTask<bool> PlayAsync(string flowListName, int flowId, int stateId, int solarSchoolFlowId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.flowListName = flowListName;
		obj.flowId = flowId;
		obj.stateId = stateId;
		obj.solarSchoolFlowId = solarSchoolFlowId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static VisualNovelContext CreateContext(DialogueScript script, int activityId, int solarSchoolFlowId)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolTimeData timeData = instance.TimeData;
		VisualNovelDate date = new VisualNovelDate(timeData.Month, timeData.Day, (int)timeData.DisplaySlot);
		if (instance.EndingVisualNovelTime.HasValue)
		{
			date = instance.EndingVisualNovelTime.Value;
		}
		SetPlotMode? plotMode = script.GetPlotMode();
		IVisualNovelConfig val = ((plotMode != null) ? plotMode.VisualNovelConfig : null);
		ISolarSchoolTime val2 = ((val != null) ? val.InitialTime : null);
		if (val2 != null)
		{
			IVisualNovelDate date2 = val2.Date;
			date = ((date2 != null) ? new VisualNovelDate(date2.Month, date2.Day, val2.PeriodId) : new VisualNovelDate(date.Month, date.Day, val2.PeriodId));
		}
		SolarSchoolConfig instance2 = SolarSchoolConfig.Instance;
		float fastForwardRate = (float)instance2.GetParamInt(activityId, "VisualNovelFastForwardRate", 200) / 100f;
		int paramInt = instance2.GetParamInt(activityId, "VisualNovelUltraFastForwardRate", 1000);
		float readFastForwardRate = (float)instance2.GetParamInt(activityId, "VisualNovelReadFastForwardRate", paramInt) / 100f;
		int num = ConfigCommonParamById.GetIntConfig("VisualNovelNoVoiceEndWaitTime") ?? 3000;
		Action<int> syncReadRecord = ((solarSchoolFlowId > 0) ? ((Action<int>)((int plotId) =>
		{
			SolarSchoolController.Instance.RecordReadPlot(solarSchoolFlowId, plotId);
		})) : null);
		VisualNovelContext visualNovelContext = new VisualNovelContext(script, date, ((val != null) ? val.InitialBackgroundId : ((int?)null)).GetValueOrDefault(), new SolarSchoolVisualNovelConfigCenter())
		{
			ActionCenter = new SolarSchoolVisualNovelActionCenter(),
			SyncReadRecord = syncReadRecord,
			FastForwardRate = fastForwardRate,
			ReadFastForwardRate = readFastForwardRate,
			UltraFastForwardRate = (float)paramInt / 100f,
			NoVoiceEndWaitTime = (float)((num >= 0) ? num : 3000) / 1000f
		};
		SolarSchoolModel instance3 = SolarSchoolModel.Instance;
		if (instance3.VisualNovelAutoPlayEnabled)
		{
			visualNovelContext.SetPlaybackMode(EVisualNovelPlaybackMode.Auto);
		}
		visualNovelContext.PlaybackModeChanged += OnPlaybackModeChanged;
		if (solarSchoolFlowId <= 0)
		{
			return visualNovelContext;
		}
		visualNovelContext.ReadRecord.Load(instance3.GetReadPlotIds(solarSchoolFlowId));
		return visualNovelContext;
	}

	private static void OnPlaybackModeChanged(EVisualNovelPlaybackMode playbackMode)
	{
		if (playbackMode == EVisualNovelPlaybackMode.Auto || playbackMode == EVisualNovelPlaybackMode.Manual)
		{
			SolarSchoolModel.Instance.VisualNovelAutoPlayEnabled = playbackMode == EVisualNovelPlaybackMode.Auto;
		}
	}
}
