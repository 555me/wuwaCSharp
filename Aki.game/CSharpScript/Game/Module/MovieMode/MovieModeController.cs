using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.MovieMode;

[TickController(0)]
public class MovieModeController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAspectView_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MovieModeController _003C_003E4__this;

		public IEnterMovieModeParams param;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MovieModeController movieModeController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0159;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0211;
				}
				UniTask val2;
				if (movieModeController.MovieModeAspectView == null)
				{
					movieModeController.MovieModeAspectView = new MovieModeAspectView();
					param.Parent?.AddChild(movieModeController.MovieModeAspectView);
					MovieModeAspectViewParams openParam = new MovieModeAspectViewParams
					{
						IsBanAdaptation = (param.IsBanAdaptation == true),
						AdaptUiLayers = param.AdaptUiLayers,
						IsIgnoreUiLayerVisible = param.IsIgnoreUiLayerVisible
					};
					movieModeController.MovieModeAspectView.OpenParam = openParam;
					val2 = movieModeController.MovieModeAspectView.CreateThenShowByResourceIdAsync("UiView_BlackFadeScreen_Prefab", UiLayer.Instance.GetLayerRootUiItem(param.UiLayer ?? ELayerType.MovieBlack));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAspectView_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0159;
				}
				Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "执行黑边淡入逻辑失败,黑边已存在", new ReadOnlySpan<(string, object)>(("CurrentState", (object)movieModeController.CurrentState)));
				goto end_IL_000e;
				IL_0159:
				val.GetResult();
				if (movieModeController.CurrentState == EMovieModeState.Entering)
				{
					val2 = movieModeController.MovieModeAspectView.Fade(isFadeIn: true, param.BlendTime * 1000f);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAspectView_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0211;
				}
				Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "执行黑边淡入逻辑失败,已经不在进入状态", new ReadOnlySpan<(string, object)>(("CurrentState", (object)movieModeController.CurrentState)));
				goto end_IL_000e;
				IL_0211:
				val.GetResult();
				Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "电影模式黑边动画完成", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CCreateUiView_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IEnterMovieModeParams param;

		public MovieModeController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MovieModeController movieModeController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012c;
				}
				if (param.IsNeedMovieModeUi == true)
				{
					if (movieModeController.MovieModeUiView == null)
					{
						movieModeController.MovieModeUiView = new MovieModeUiView();
						param.Parent?.AddChild(movieModeController.MovieModeUiView);
						movieModeController.MovieModeUiView.OpenParam = param;
						UniTask val2 = movieModeController.MovieModeUiView.CreateThenShowByResourceIdAsync("UiView_MotorcycleMovieMode", UiLayer.Instance.GetLayerRootUiItem(param.UiLayer ?? ELayerType.Loading));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateUiView_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_012c;
					}
					Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "打开电影模式UI界面失败,界面已存在", new ReadOnlySpan<(string, object)>(("CurrentState", (object)movieModeController.CurrentState)));
				}
				goto end_IL_000e;
				IL_012c:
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
	private struct _003CEnterMovieMode_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MovieModeController _003C_003E4__this;

		public Action<bool> callBack;

		public IEnterMovieModeParams param;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MovieModeController movieModeController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0114;
				}
				if (movieModeController.CurrentState == EMovieModeState.CancelEnter)
				{
					movieModeController.ReEnterMovieMode();
					callBack?.Invoke(obj: false);
					Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "进入电影模式,还在取消进入的过程中,黑边反向", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (movieModeController.CurrentState == EMovieModeState.Idle)
					{
						movieModeController.CurrentState = EMovieModeState.Entering;
						UniTask val2 = movieModeController.ExecuteEnter(param);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnterMovieMode_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0114;
					}
					callBack?.Invoke(obj: false);
					Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "进入电影模式失败,非电影模式空闲态", new ReadOnlySpan<(string, object)>(("CurrentState", (object)movieModeController.CurrentState)));
				}
				goto end_IL_000e;
				IL_0114:
				val.GetResult();
				if (movieModeController.CurrentState != EMovieModeState.Entering)
				{
					movieModeController.ClearViews();
					callBack?.Invoke(obj: false);
					Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "进入电影模式失败,已经不在进入状态", new ReadOnlySpan<(string, object)>(("CurrentState", (object)movieModeController.CurrentState)));
				}
				else
				{
					movieModeController.IsAutoExitInFlowSequence = param.IsAutoExitInFlowSequence == true;
					movieModeController.CurrentState = EMovieModeState.Active;
					movieModeController.PlayMovieCamera(param);
					movieModeController.ResetMovieModeHideUi(isHide: false);
					EventSystem.Instance.Emit(EEventName.MovieModeAspectOffsetApply, p1: true, movieModeController.GetAspectOffset());
					callBack?.Invoke(obj: true);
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
	private struct _003CExecuteEnter_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MovieModeController _003C_003E4__this;

		public IEnterMovieModeParams param;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MovieModeController movieModeController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						movieModeController.CreateAspectView(param),
						movieModeController.CreateUiView(param)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteEnter_003Ed__16>(ref val2, ref this);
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
	private struct _003CExecuteExit_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MovieModeController _003C_003E4__this;

		public IExitMovieModeParams param;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MovieModeController movieModeController = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				float? blackFadeInTime;
				switch (num)
				{
				default:
				{
					movieModeController.ResetMovieModeHideUi(isHide: true);
					List<UniTask> list = new List<UniTask>();
					blackFadeInTime = param.BlackFadeInTime;
					if (blackFadeInTime.HasValue && blackFadeInTime.GetValueOrDefault() > 0f)
					{
						list.Add(LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "ExitMovieMode", param.BlackFadeInTime.Value));
					}
					list.Add(movieModeController.RemoveAspectView(param));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteExit_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00f5;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f5;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016e;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00f5:
					val.GetResult();
					if (param.AfterBlackFadeInCallbackAsync != null)
					{
						val2 = param.AfterBlackFadeInCallbackAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteExit_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_016e;
					}
					goto IL_0175;
					IL_016e:
					val.GetResult();
					goto IL_0175;
					IL_0175:
					movieModeController.RemoveUiView();
					val2 = movieModeController.StopMovieCamera();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteExit_003Ed__18>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				blackFadeInTime = param.BlackFadeInTime;
				if (blackFadeInTime.HasValue && blackFadeInTime.GetValueOrDefault() > 0f)
				{
					LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "ExitMovieMode");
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
	private struct _003CExitMovieMode_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MovieModeController _003C_003E4__this;

		public IExitMovieModeParams param;

		public Action<bool> callBack;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MovieModeController movieModeController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0144;
				}
				if (movieModeController.CurrentState == EMovieModeState.Entering)
				{
					if (param.BlendTime == 0f)
					{
						movieModeController.ClearViews();
					}
					else
					{
						movieModeController.CancelEnterMovieMode();
					}
					callBack?.Invoke(obj: false);
					Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "退出电影模式,还在进入的过程中,黑边反向", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (movieModeController.CurrentState == EMovieModeState.Active)
					{
						movieModeController.CurrentState = EMovieModeState.Exiting;
						movieModeController.ResetMovieModeHideUi(isHide: true);
						MovieModeModel.Instance.FreezeUi("ExitMovieMode");
						UniTask val2 = movieModeController.ExecuteExit(param);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitMovieMode_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_0144;
					}
					callBack?.Invoke(obj: false);
					Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "退出电影模式失败,非电影模式激活态", new ReadOnlySpan<(string, object)>(("CurrentState", (object)movieModeController.CurrentState)));
				}
				goto end_IL_000e;
				IL_0144:
				val.GetResult();
				MovieModeModel.Instance.UnFreezeUi("ExitMovieMode");
				movieModeController.CurrentState = EMovieModeState.Idle;
				movieModeController.ResetMovieModeHideUi(isHide: false);
				EventSystem.Instance.Emit(EEventName.MovieModeAspectOffsetApply, p1: false, movieModeController.GetAspectOffset());
				callBack?.Invoke(obj: true);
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
	private struct _003CPlaySpecialMovieCamera_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string specialRowName;

		public EntityHandle targetEntity;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					string specialRowName = this.specialRowName;
					CustomPromise promise = new CustomPromise();
					CameraModel.Instance.MainModel.PlaySpecialMovieCamera(specialRowName, (bool success) =>
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("success", success);
						buffer[1] = ("specialRowName", specialRowName);
						instance.Info((ELogModule)313, (ELogAuthor)88, "[电影镜头]通过MovieModeController播放特殊电影镜头结果", (ReadOnlySpan<(string, object)>)buffer);
						promise.SetResult();
					}, targetEntity);
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySpecialMovieCamera_003Ed__30>(ref val, ref this);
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
	private struct _003CRemoveAspectView_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MovieModeController _003C_003E4__this;

		public IExitMovieModeParams param;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MovieModeController movieModeController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b9;
				}
				if (movieModeController.MovieModeAspectView != null)
				{
					if (param.BlendTime != 0f)
					{
						UniTask val2 = movieModeController.MovieModeAspectView.Fade(isFadeIn: false, param.BlendTime * 1000f);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRemoveAspectView_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_00b9;
					}
					movieModeController.MovieModeAspectView.Destroy();
					movieModeController.MovieModeAspectView = null;
				}
				goto end_IL_000e;
				IL_00b9:
				val.GetResult();
				Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "电影模式黑边淡出完成", default(ReadOnlySpan<(string, object)>));
				movieModeController.MovieModeAspectView.Destroy();
				movieModeController.MovieModeAspectView = null;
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
	private struct _003CStopMovieCamera_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					CustomPromise promise = new CustomPromise();
					CameraModel.Instance.MainModel.StopMovieCamera((bool success) =>
					{
						Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "[电影镜头]通过MovieModeController离开电影镜头结果", new ReadOnlySpan<(string, object)>(("success", (object)success)));
						promise.SetResult();
					}, "电影模式,停止电影镜头");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStopMovieCamera_003Ed__28>(ref val, ref this);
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

	private MovieModeAspectView? MovieModeAspectView;

	private MovieModeUiView? MovieModeUiView;

	private int TickHandleId;

	private readonly Dictionary<int, Action<float>> TickGroup = new Dictionary<int, Action<float>>();

	private EMovieModeState CurrentState;

	private bool IsAutoExitInFlowSequence;

	private static MovieModeController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static MovieModeController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.PlotSequenceStarted, (Action)PlotSequenceStarted);
		EventSystem.Instance.Add(EEventName.PlotSequenceEnd, (Action)PlotSequenceEnd);
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnUiViewPortSizeChanged);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.PlotSequenceStarted, (Action)PlotSequenceStarted);
		EventSystem.Instance.Remove(EEventName.PlotSequenceEnd, (Action)PlotSequenceEnd);
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnUiViewPortSizeChanged);
	}

	private void OnUiViewPortSizeChanged()
	{
		MovieModeAspectView?.UpdateTransform();
	}

	public int AddTick(Action<float> handle)
	{
		TickHandleId++;
		TickGroup[TickHandleId] = handle;
		return TickHandleId;
	}

	public void RemoveTick(int id)
	{
		TickGroup.Remove(id);
	}

	protected override void OnTick(float delta)
	{
		if (TickGroup.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, Action<float>> item in TickGroup)
		{
			item.Value(delta);
		}
	}

	[AsyncStateMachine(typeof(_003CEnterMovieMode_003Ed__15))]
	public UniTask EnterMovieMode(IEnterMovieModeParams param, Action<bool>? callBack = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterMovieMode_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj.callBack = callBack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterMovieMode_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteEnter_003Ed__16))]
	private UniTask ExecuteEnter(IEnterMovieModeParams param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteEnter_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteEnter_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExitMovieMode_003Ed__17))]
	public UniTask ExitMovieMode(IExitMovieModeParams param, Action<bool>? callBack = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExitMovieMode_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj.callBack = callBack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExitMovieMode_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteExit_003Ed__18))]
	private UniTask ExecuteExit(IExitMovieModeParams param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteExit_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteExit_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateAspectView_003Ed__19))]
	public UniTask CreateAspectView(IEnterMovieModeParams param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAspectView_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAspectView_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRemoveAspectView_003Ed__20))]
	public UniTask RemoveAspectView(IExitMovieModeParams param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRemoveAspectView_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemoveAspectView_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateUiView_003Ed__21))]
	public UniTask CreateUiView(IEnterMovieModeParams param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateUiView_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateUiView_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RemoveUiView()
	{
		MovieModeUiView?.Destroy();
		MovieModeUiView = null;
	}

	public bool IsHorizontalBlackBarsVisible()
	{
		return MovieModeAspectView?.IsHorizontalBlackBarsVisible() ?? false;
	}

	public IMovieModeAspectOffset? GetAspectOffset()
	{
		return MovieModeAspectView?.GetAspectOffset();
	}

	private void CancelEnterMovieMode()
	{
		Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "取消进入电影模式", default(ReadOnlySpan<(string, object)>));
		MovieModeAspectView?.FadeReverse();
		CurrentState = EMovieModeState.CancelEnter;
	}

	private void ReEnterMovieMode()
	{
		Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "重新进入电影模式", default(ReadOnlySpan<(string, object)>));
		MovieModeAspectView?.FadeReverse();
		CurrentState = EMovieModeState.Entering;
	}

	private void PlayMovieCamera(IEnterMovieModeParams param)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		if (param.MovieCameraConfig == null)
		{
			Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "进入电影模式没有配置对应电影镜头", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IEnterMovieCameraType movieCameraType = param.MovieCameraConfig.MovieCameraType;
		if ((int)movieCameraType.Type == 0)
		{
			IEnterCommonMovieCamera val = (IEnterCommonMovieCamera)(object)((movieCameraType is IEnterCommonMovieCamera) ? movieCameraType : null);
			string rowName = val.RowName;
			int initialIndex = val.SpecElementIndex ?? (-1);
			CameraModel.Instance.MainModel.PlayMovieCamera(rowName, initialIndex, (bool success) =>
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("success", success);
				buffer[1] = ("RowName", rowName);
				buffer[2] = ("InitialIndex", initialIndex);
				instance.Info((ELogModule)313, (ELogAuthor)88, "[电影镜头]通过MovieModeController进入常规电影镜头结果", (ReadOnlySpan<(string, object)>)buffer);
			}, param.FollowTarget);
		}
		else if ((int)movieCameraType.Type == 1)
		{
			IEnterSpecMovieCamera val2 = (IEnterSpecMovieCamera)(object)((movieCameraType is IEnterSpecMovieCamera) ? movieCameraType : null);
			string rowName2 = val2.RowName;
			CameraModel.Instance.MainModel.PlaySpecialMovieCamera(rowName2, (bool success) =>
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("success", success);
				buffer[1] = ("RowName", rowName2);
				instance.Info((ELogModule)313, (ELogAuthor)88, "[电影镜头]通过MovieModeController进入特殊电影镜头结果", (ReadOnlySpan<(string, object)>)buffer);
			}, param.FollowTarget);
		}
	}

	[AsyncStateMachine(typeof(_003CStopMovieCamera_003Ed__28))]
	private UniTask StopMovieCamera()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CStopMovieCamera_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStopMovieCamera_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResumeMovieCamera()
	{
		CameraModel.Instance.MainModel.ResumeMovieCamera();
		Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "[电影镜头]通过MovieModeController恢复电影镜头播放", default(ReadOnlySpan<(string, object)>));
	}

	[AsyncStateMachine(typeof(_003CPlaySpecialMovieCamera_003Ed__30))]
	public UniTask PlaySpecialMovieCamera(string specialRowName, EntityHandle? targetEntity = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySpecialMovieCamera_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.specialRowName = specialRowName;
		obj.targetEntity = targetEntity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySpecialMovieCamera_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool IsPlayingSpecialMovieCamera(string specialRowName)
	{
		return CameraModel.Instance.MainModel.IsPlayingSpecialMovieCamera(specialRowName);
	}

	public void ResetMovieModeHideUi(bool isHide)
	{
		if (!MovieModeModel.Instance.IsFreezingUi)
		{
			EventSystem.Instance.Emit(EEventName.MovieModeHideUiChange, isHide);
			MovieModeUiView?.ActivateTimer();
		}
	}

	private void PlotSequenceStarted()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		MovieModeUiView?.SetUiActive(visibility: false);
		Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "电影模式UI显示状态", new ReadOnlySpan<(string, object)>(("isActive", (object)false)));
		if (IsAutoExitInFlowSequence)
		{
			UniTaskExtensions.Forget(ExitMovieMode(new ExitMovieModeParams
			{
				BlendTime = 0f
			}));
			IsAutoExitInFlowSequence = false;
		}
	}

	private void PlotSequenceEnd()
	{
		MovieModeUiView?.SetUiActive(visibility: true);
		Log.Instance.Info((ELogModule)313, (ELogAuthor)88, "电影模式UI显示状态", new ReadOnlySpan<(string, object)>(("isActive", (object)true)));
	}

	public void ClearViews()
	{
		CurrentState = EMovieModeState.Idle;
		if (MovieModeAspectView != null)
		{
			MovieModeAspectView.Destroy();
			MovieModeAspectView = null;
		}
		if (MovieModeUiView != null)
		{
			MovieModeUiView.Destroy();
			MovieModeUiView = null;
		}
	}

	public bool IsInMovieMode()
	{
		return CurrentState != EMovieModeState.Idle;
	}

	protected override bool OnClear()
	{
		ClearViews();
		TickGroup.Clear();
		return true;
	}

	public static MovieModeController GetOrCreateInstance()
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
		_Instance = new MovieModeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MovieModeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
