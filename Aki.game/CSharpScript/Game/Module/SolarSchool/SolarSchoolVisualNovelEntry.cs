using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Dialogue;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public static class SolarSchoolVisualNovelEntry
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseRemainedMovieViewAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelContext context;

		public bool waitClosed;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected Obj, but got Unknown
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d9;
				}
				if (context.IsMovieViewRemained)
				{
					context.IsMovieViewRemained = false;
					if (UiManager.Instance.IsViewShow(EUiViewName.VideoView))
					{
						if (waitClosed)
						{
							UniTaskCompletionSource closed = new UniTaskCompletionSource();
							VideoLauncher.CloseVideoCg((bool _) =>
							{
								closed.TrySetResult();
							});
							UniTask val2 = WaitMovieCoverAsync(closed.Task, "关闭视频界面");
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseRemainedMovieViewAsync_003Ed__10>(ref val, ref this);
								return;
							}
							goto IL_00d9;
						}
						VideoLauncher.CloseVideoCg();
					}
				}
				goto end_IL_0007;
				IL_00d9:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAsync_003Ed__9 : IAsyncStateMachine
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

		private bool _003CcoverByMovie_003E5__8;

		private object _003C_003E7__wrap8;

		private int _003C_003E7__wrap9;

		private void MoveNext()
		{
			//IL_0514: Unknown result type (might be due to invalid IL or missing references)
			//IL_0519: Unknown result type (might be due to invalid IL or missing references)
			//IL_051d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0522: Unknown result type (might be due to invalid IL or missing references)
			//IL_0552: Unknown result type (might be due to invalid IL or missing references)
			//IL_0557: Unknown result type (might be due to invalid IL or missing references)
			//IL_055f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0537: Unknown result type (might be due to invalid IL or missing references)
			//IL_0539: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_037a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0454: Unknown result type (might be due to invalid IL or missing references)
			//IL_0459: Unknown result type (might be due to invalid IL or missing references)
			//IL_0461: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_048f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0499: Unknown result type (might be due to invalid IL or missing references)
			//IL_049e: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0416: Unknown result type (might be due to invalid IL or missing references)
			//IL_041b: Unknown result type (might be due to invalid IL or missing references)
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0424: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0439: Unknown result type (might be due to invalid IL or missing references)
			//IL_043b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result3 = default;
			try
			{
				Awaiter val;
				UniTask val2;
				bool isStopped = default;
				switch (num)
				{
				default:
				{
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
					goto case 0;
				}
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
					try
					{
						Awaiter<SolarSchoolRootView> val4;
						Awaiter<bool> val3;
						SolarSchoolRootView result;
						bool result2;
						switch (num)
						{
						default:
							val3 = _003Cplayer_003E5__3.PrepareAsync().GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayAsync_003Ed__9>(ref val3, ref this);
								return;
							}
							goto IL_0134;
						case 0:
							val3 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0134;
						case 1:
							val4 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01a8;
						case 2:
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0233;
						case 3:
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0314;
						case 4:
							{
								val3 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
								goto IL_0391;
							}
							IL_01a8:
							result = val4.GetResult();
							_003CrootView_003E5__4 = result;
							if (_003CrootView_003E5__4 == null)
							{
								_003C_003E7__wrap6 = false;
								break;
							}
							val2 = _003CrootView_003E5__4.EnterVisualNovelAsync(_003Ccontext_003E5__2);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__9>(ref val, ref this);
								return;
							}
							goto IL_0233;
							IL_0134:
							if (!val3.GetResult())
							{
								_003C_003E7__wrap6 = false;
								break;
							}
							val4 = SolarSchoolGamePlayModel.Instance.EnsureRootViewAsync().GetAwaiter();
							if (!val4.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val4;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SolarSchoolRootView>, _003CPlayAsync_003Ed__9>(ref val4, ref this);
								return;
							}
							goto IL_01a8;
							IL_0233:
							val.GetResult();
							if (_003Ccontext_003E5__2.IsStopped || _003CrootView_003E5__4.VisualNovelContext != _003Ccontext_003E5__2)
							{
								_003C_003E7__wrap6 = false;
								break;
							}
							if (!_003Ccontext_003E5__2.IsReady)
							{
								Log.Instance.Error((ELogModule)353, (ELogAuthor)79, "第二索拉学院视觉小说场景初始化失败", default(ReadOnlySpan<(string, object)>));
								SolarSchoolModel.Instance.CloseLoadingView();
								_003C_003E7__wrap6 = false;
								break;
							}
							SolarSchoolModel.Instance.SetLoadingPhaseFinish(ESolarSchoolLoadingPhase.FirstScreenReady);
							val2 = SolarSchoolModel.Instance.WaitLoadingClosedAsync();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__3 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__9>(ref val, ref this);
								return;
							}
							goto IL_0314;
							IL_0314:
							val.GetResult();
							if (_003Ccontext_003E5__2.IsStopped)
							{
								_003C_003E7__wrap6 = false;
								break;
							}
							val3 = _003Cplayer_003E5__3.PlayAsync().GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__1 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayAsync_003Ed__9>(ref val3, ref this);
								return;
							}
							goto IL_0391;
							IL_0391:
							result2 = val3.GetResult();
							_003C_003E7__wrap6 = result2;
							break;
						}
						_003C_003E7__wrap5 = 1;
					}
					catch (object obj)
					{
						_003C_003E7__wrap4 = obj;
					}
					isStopped = _003Ccontext_003E5__2.IsStopped;
					_003CcoverByMovie_003E5__8 = !isStopped && _003Ccontext_003E5__2.IsMovieViewRemained;
					_003C_003E7__wrap8 = null;
					_003C_003E7__wrap9 = 0;
					goto case 5;
				case 5:
				case 6:
					try
					{
						if (num != 5)
						{
							if (num == 6)
							{
								val = _003C_003Eu__3;
								_003C_003Eu__3 = default;
								num = (_003C_003E1__state = -1);
								goto IL_04f3;
							}
							if (_003CrootView_003E5__4 == null)
							{
								goto IL_0477;
							}
							val2 = _003CrootView_003E5__4.ExitVisualNovelAsync(isStopped || _003Ccontext_003E5__2.IsMovieViewRemained);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 5);
								_003C_003Eu__3 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__9>(ref val, ref this);
								return;
							}
						}
						else
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
						}
						val.GetResult();
						goto IL_0477;
						IL_0477:
						if ((_003CrootView_003E5__4 != null) & _003CcoverByMovie_003E5__8)
						{
							val2 = WaitMovieCoverAsync(_003CrootView_003E5__4.CloseVisualNovelViewAsync(), "弹出视觉小说舞台");
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 6);
								_003C_003Eu__3 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__9>(ref val, ref this);
								return;
							}
							goto IL_04f3;
						}
						goto end_IL_03eb;
						IL_04f3:
						val.GetResult();
						end_IL_03eb:;
					}
					catch (object obj)
					{
						_003C_003E7__wrap8 = obj;
					}
					val2 = CloseRemainedMovieViewAsync(_003Ccontext_003E5__2, _003CcoverByMovie_003E5__8);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
				case 7:
					val = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					break;
				}
				val.GetResult();
				_003Ccontext_003E5__2.Dispose();
				if (CurrentPlayer == _003Cplayer_003E5__3)
				{
					CurrentPlayer = null;
					CurrentFlowId = 0;
				}
				object obj2 = _003C_003E7__wrap8;
				if (obj2 != null)
				{
					ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
				}
				_003C_003E7__wrap8 = null;
				obj2 = _003C_003E7__wrap4;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitMovieCoverAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UniTask task;

		public string step;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<int> val;
				if (num != 0)
				{
					val = UniTask.WhenAny(new UniTask[2]
					{
						task,
						TimerSystem.Instance.Wait(1000f, (Stat)null)
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CWaitMovieCoverAsync_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult() != 0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("step", step);
					buffer[1] = ("timeoutMs", 1000);
					instance.Warn((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 视频收尾等待超时，跳过等待继续流程", (ReadOnlySpan<(string, object)>)buffer);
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

	private const int MovieCoverWaitTimeoutMs = 1000;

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

	[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__9))]
	public static UniTask<bool> PlayAsync(string flowListName, int flowId, int stateId, int solarSchoolFlowId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.flowListName = flowListName;
		obj.flowId = flowId;
		obj.stateId = stateId;
		obj.solarSchoolFlowId = solarSchoolFlowId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseRemainedMovieViewAsync_003Ed__10))]
	private static UniTask CloseRemainedMovieViewAsync(VisualNovelContext context, bool waitClosed)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseRemainedMovieViewAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.context = context;
		obj.waitClosed = waitClosed;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseRemainedMovieViewAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitMovieCoverAsync_003Ed__11))]
	private static UniTask WaitMovieCoverAsync(UniTask task, string step)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitMovieCoverAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.task = task;
		obj.step = step;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitMovieCoverAsync_003Ed__11>(ref obj);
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
			NoVoiceEndWaitTime = (float)((num >= 0) ? num : 3000) / 1000f,
			RemainLastMovieView = true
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
