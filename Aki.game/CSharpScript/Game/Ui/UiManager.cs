using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Ui;

public class UiManager : Singleton, ITickable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClearAsync_003Ed__89 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiManager _003C_003E4__this;

		public bool isSeamlessTravel;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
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
						goto IL_00fa;
					}
					Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[UIManager.ClearAsync] 清理UIManager 开始", default(ReadOnlySpan<(string, object)>));
					val2 = uiManager.ClearNonNormalAndPlotContainerView(isSeamlessTravel);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearAsync_003Ed__89>(ref val, ref this);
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
				val2 = uiManager.ClearNormalAndPlotContainerView(isSeamlessTravel);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearAsync_003Ed__89>(ref val, ref this);
					return;
				}
				goto IL_00fa;
				IL_00fa:
				val.GetResult();
				EventSystem.Instance.Emit(EEventName.OnUiManagerClearAsync);
				UiActorPool.Instance.ClearPool();
				UiSceneManager.Instance.Clear();
				uiManager.ClearUiCameraAnimation();
				uiManager.ResumeNormalViewInClear(isSeamlessTravel);
				uiManager.IsClear = true;
				Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[UIManager.ClearAsync] 清理UIManager 完成", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CClearNonNormalAndPlotContainerView_003Ed__85 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiManager _003C_003E4__this;

		public bool isSeamlessTravel;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)194, (ELogAuthor)10, "[UIManager.ClearAsync] ClearNonNormalAndPlotContainerView", default(ReadOnlySpan<(string, object)>));
					Dictionary<ELayerType, UiViewContainer>.Enumerator enumerator = uiManager.Containers.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							var (eLayerType2, uiViewContainer2) = enumerator.Current;
							if ((eLayerType2 & (ELayerType.Normal | ELayerType.Plot | ELayerType.CG)) <= (ELayerType)0)
							{
								uiViewContainer2.ClearContainer(isSeamlessTravel);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<UniTask> list = new List<UniTask>();
					Dictionary<int, UiViewBase>.ValueCollection.Enumerator enumerator2 = uiManager.IdToViewMap.Values.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							UiViewBase current = enumerator2.Current;
							UiViewInfo viewInfo = current.ViewInfo;
							if ((viewInfo != null && viewInfo.IsPermanent) || (current.ViewInfo.Type & (ELayerType.Normal | ELayerType.Plot | ELayerType.CG)) > (ELayerType)0)
							{
								continue;
							}
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("Name", current.GetType().Name);
							buffer[1] = ("ComponentId", current.ComponentId);
							instance.Info((ELogModule)194, (ELogAuthor)10, "[UIManager.ClearAsync] 需要等待销毁的界面-非stack plot容器", (ReadOnlySpan<(string, object)>)buffer);
							CustomPromise deadPromise = current.DeadPromise;
							if (deadPromise != null)
							{
								_ = deadPromise.Promise;
								if (true)
								{
									list.Add(current.DeadPromise.Promise);
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearNonNormalAndPlotContainerView_003Ed__85>(ref val2, ref this);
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
	private struct _003CClearNormalAndPlotContainerView_003Ed__86 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiManager _003C_003E4__this;

		public bool isSeamlessTravel;

		private UiViewStackContainer _003CstackContainer_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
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
						goto IL_0289;
					}
					Log.Instance.Info((ELogModule)194, (ELogAuthor)10, "[UIManager.ClearAsync] ClearNormalAndPlotContainerView", default(ReadOnlySpan<(string, object)>));
					_003CstackContainer_003E5__2 = (UiViewStackContainer)uiManager.Containers[ELayerType.Normal];
					if (UiModel.Instance.PlotNormalStack.Size > 0)
					{
						uiManager.ResumeNormalContainerInClear();
					}
					uiManager.ClearPreOpenView();
					val2 = _003CstackContainer_003E5__2.BeforeClearContainerAsync(isSeamlessTravel);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearNormalAndPlotContainerView_003Ed__86>(ref val, ref this);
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
				uiManager.Containers[ELayerType.Plot].ClearContainer(isSeamlessTravel);
				_003CstackContainer_003E5__2.ClearContainer(isSeamlessTravel);
				List<UniTask> list = new List<UniTask>();
				Dictionary<int, UiViewBase>.ValueCollection.Enumerator enumerator = uiManager.IdToViewMap.Values.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						UiViewBase current = enumerator.Current;
						if (current.ViewInfo.IsPermanent || (current.ViewInfo.Type & (ELayerType.Normal | ELayerType.Plot | ELayerType.CG)) <= (ELayerType)0 || (isSeamlessTravel && UiModel.Instance.SeamlessStackWhileList.Contains(current.ViewInfo.Name)))
						{
							continue;
						}
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("Name", current.GetType().Name);
						buffer[1] = ("ComponentId", current.ComponentId);
						instance.Info((ELogModule)194, (ELogAuthor)10, "[UIManager.ClearAsync] 需要等待销毁的界面-Stack和Plot容器", (ReadOnlySpan<(string, object)>)buffer);
						CustomPromise deadPromise = current.DeadPromise;
						if (deadPromise != null)
						{
							_ = deadPromise.Promise;
							if (true)
							{
								list.Add(current.DeadPromise.Promise);
							}
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearNormalAndPlotContainerView_003Ed__86>(ref val, ref this);
					return;
				}
				goto IL_0289;
				IL_0289:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstackContainer_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstackContainer_003E5__2 = null;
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
	private struct _003CCloseAndOpenViewAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool callJs;

		public EUiViewName closeViewName;

		public EUiViewName openViewName;

		public UiManager _003C_003E4__this;

		public object param;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0220;
				}
				if (callJs)
				{
					EventSystem.Instance.Emit(EEventName.CloseAndOpenRedirectToTs, closeViewName.ToString(), openViewName.ToString());
				}
				if (UiConfig.Instance.TryGetViewInfo(openViewName).Type != ELayerType.Normal)
				{
					Log.Instance.Error((ELogModule)194, (ELogAuthor)16, "[CloseAndOpenViewAsync]非栈容器的界面不允许使用该接口", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					UiViewBase uiViewBase = uiManager.PickViewByName(closeViewName);
					if (uiViewBase == null)
					{
						Log.Instance.Error((ELogModule)194, (ELogAuthor)16, "[CloseAndOpenViewAsync]未找到待关闭界面", new ReadOnlySpan<(string, object)>(("closeViewName", (object)closeViewName)));
						result = false;
					}
					else
					{
						bool isMultipleView = param is IViewOpenParamMultipleView viewOpenParamMultipleView && viewOpenParamMultipleView.IsMultipleView;
						if (!uiManager.CanOpenView(openViewName, isMultipleView, param))
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("closeViewName", closeViewName);
							buffer[1] = ("openViewName", openViewName);
							instance.Info((ELogModule)194, (ELogAuthor)16, "[CloseAndOpenView]流程执行失败, 不满足界面打开条件", (ReadOnlySpan<(string, object)>)buffer);
							result = false;
						}
						else
						{
							UiViewBase uiViewBase2 = uiManager.RegisterView(openViewName, param);
							if (uiViewBase2 != null)
							{
								uiViewBase2.OpenParam = param;
								UniTask val2 = ((UiViewStackContainer)uiManager.Containers[ELayerType.Normal]).CloseAndOpenNewAsync(uiViewBase, uiViewBase2);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseAndOpenViewAsync_003Ed__31>(ref val, ref this);
									return;
								}
								goto IL_0220;
							}
							result = false;
						}
					}
				}
				goto end_IL_000e;
				IL_0220:
				val.GetResult();
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("closeViewName", closeViewName);
				buffer2[1] = ("openViewName", openViewName);
				instance2.Info((ELogModule)194, (ELogAuthor)16, "[CloseAndOpenView]流程执行成功", (ReadOnlySpan<(string, object)>)buffer2);
				result = true;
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
	private struct _003CCloseHistoryRingViewAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiManager _003C_003E4__this;

		public EUiViewName viewName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				}
				UiViewStackContainer uiViewStackContainer = (UiViewStackContainer)uiManager.Containers.GetValueOrDefault(ELayerType.Normal);
				if (uiViewStackContainer != null)
				{
					UniTask val2 = uiViewStackContainer.CloseHistoryRingViewAsync(viewName);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseHistoryRingViewAsync_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_0083;
				}
				goto end_IL_000e;
				IL_0083:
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
	private struct _003CCloseViewAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiManager _003C_003E4__this;

		public EUiViewName name;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010c;
				}
				HashSet<UiViewBase> valueOrDefault = uiManager.NameToViewSetMap.GetValueOrDefault(name);
				if (valueOrDefault != null && valueOrDefault.Count != 0)
				{
					List<UniTask<bool>> list = new List<UniTask<bool>>();
					HashSet<UiViewBase>.Enumerator enumerator = valueOrDefault.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							UiViewBase current = enumerator.Current;
							list.Add(uiManager.CloseViewImplementAsync(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CCloseViewAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_010c;
				}
				Log.Instance.Warn((ELogModule)194, (ELogAuthor)16, "[CloseViewAsync]关闭界面失败, 界面不存在", new ReadOnlySpan<(string, object)>(("界面名称", (object)name)));
				result = true;
				goto end_IL_000e;
				IL_010c:
				bool[] result2 = val.GetResult();
				int num2 = 0;
				while (true)
				{
					if (num2 < result2.Length)
					{
						if (!result2[num2])
						{
							result = false;
							break;
						}
						num2++;
						continue;
					}
					result = true;
					break;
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
	private struct _003CCloseViewByIdAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiManager _003C_003E4__this;

		public int viewId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				}
				UiViewBase valueOrDefault = uiManager.IdToViewMap.GetValueOrDefault(viewId);
				if (valueOrDefault != null)
				{
					val = uiManager.CloseViewImplementAsync(valueOrDefault).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseViewByIdAsync_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00bb;
				}
				Log.Instance.Warn((ELogModule)194, (ELogAuthor)16, "[CloseViewByIdAsync]关闭界面失败, 界面不存在", new ReadOnlySpan<(string, object)>(("viewId", (object)viewId)));
				result = false;
				goto end_IL_000e;
				IL_00bb:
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
	private struct _003CCloseViewImplementAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiViewBase view;

		public UiManager _003C_003E4__this;

		private UiViewInfo _003Cinfo_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				UiViewContainer uiViewContainer = default;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01fa;
					}
					_003Cinfo_003E5__2 = view.ViewInfo;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("界面名称", _003Cinfo_003E5__2.Name);
					buffer[1] = ("ViewId", view.GetViewId());
					instance.Info((ELogModule)194, (ELogAuthor)16, "[CloseViewAsync]请求关闭界面", (ReadOnlySpan<(string, object)>)buffer);
					if (view.OpenPromise != null)
					{
						view.OpenPromise.SetResult(true);
					}
					if (view.ClosePromise == null)
					{
						view.ClosePromise = new CustomPromise();
					}
					uiViewContainer = uiManager.Containers[view.ViewInfo.GetContainerLayerType()];
				}
				UniTask val2;
				try
				{
					if (num != 0)
					{
						val2 = uiViewContainer.CloseViewAsync(view);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewImplementAsync_003Ed__29>(ref val, ref this);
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
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)17, (ELogAuthor)64, "ContainerCloseView异常->", ex, default(ReadOnlySpan<(string, object)>));
				}
				if (view.ClosePromise != null)
				{
					val2 = view.ClosePromise.Promise;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewImplementAsync_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_01fa;
				}
				goto IL_0201;
				IL_01fa:
				val.GetResult();
				goto IL_0201;
				IL_0201:
				view.ClosePromise = null;
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("界面名称", _003Cinfo_003E5__2.Name);
				buffer2[1] = ("ViewId", view.GetViewId());
				instance2.Info((ELogModule)194, (ELogAuthor)16, "[CloseViewAsync]关闭界面成功", (ReadOnlySpan<(string, object)>)buffer2);
				UiViewInfo viewInfo = view.ViewInfo;
				if (viewInfo != null && viewInfo.IsFullScreen)
				{
					FKuroPerfSightHelper.EndExtTag($"{"UiViewInFullScreen"}[{view.ViewInfo.Name}]");
				}
				else
				{
					UiViewInfo viewInfo2 = view.ViewInfo;
					if (viewInfo2 != null && !viewInfo2.IsFullScreen)
					{
						FKuroPerfSightHelper.EndExtTag($"{"UiViewInWindow"}[{view.ViewInfo.Name}]");
					}
				}
				result = true;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cinfo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cinfo_003E5__2 = null;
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
	private struct _003CInitialize_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (GlobalData.World == null)
					{
						Log.Instance.Error((ELogModule)194, (ELogAuthor)16, "游戏世界不存在", default(ReadOnlySpan<(string, object)>));
					}
					else if (uiManager.InitState == EInitState.None)
					{
						uiManager.IsClear = false;
						uiManager.InitState = EInitState.Initializing;
						Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[Initialize]初始化UiManager", default(ReadOnlySpan<(string, object)>));
						val2 = UniTask.WhenAll(new UniTask[2]
						{
							UiLayer.Instance.Initialize(),
							LguiEventSystemManager.Instance.Initialize()
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__60>(ref val, ref this);
							return;
						}
						goto IL_0104;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0104;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0167;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0104:
					val.GetResult();
					val2 = UiActorPool.Instance.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__60>(ref val, ref this);
						return;
					}
					goto IL_0167;
					IL_0167:
					val.GetResult();
					uiManager.InitContainer();
					UiNavigationViewManager.Instance.Initialize();
					val2 = UiGlobalMaterialParam.Instance.InitAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__60>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				uiManager.LastNormalTopViewName = UiModel.Instance.GetTopView(ELayerType.Normal)?.ViewInfo?.Name;
				uiManager.AddEventListener();
				EventSystem.Instance.Emit(EEventName.UiManagerInit);
				uiManager.InitState = EInitState.Inited;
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
	private struct _003CNormalResetToViewAsync_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool callJs;

		public EUiViewName viewName;

		public UiManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0125;
				}
				if (callJs)
				{
					EventSystem.Instance.Emit(EEventName.ResetToViewRedirectToTs, viewName.ToString());
				}
				UiViewStackContainer uiViewStackContainer = (UiViewStackContainer)uiManager.Containers[ELayerType.Normal];
				UiViewBase uiViewBase = uiManager.PickViewByName(viewName);
				if (uiViewBase != null)
				{
					Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[NormalResetToView]重置到界面", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
					UniTask val2 = uiViewStackContainer.ResetToViewAsync(uiViewBase);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNormalResetToViewAsync_003Ed__50>(ref val, ref this);
						return;
					}
					goto IL_0125;
				}
				Log.Instance.Warn((ELogModule)194, (ELogAuthor)16, "未找到待重置界面", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
				goto end_IL_000e;
				IL_0125:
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
	private struct _003COpenViewAfterPreOpenedAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiManager _003C_003E4__this;

		public int viewId;

		public object param;

		public bool callJs;

		private UiViewBase _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01da;
				}
				_003Cview_003E5__2 = uiManager.PreOpeningViewMap.GetValueOrDefault(viewId);
				if (_003Cview_003E5__2 == null)
				{
					result = false;
				}
				else
				{
					EUiViewName name = _003Cview_003E5__2.ViewInfo.Name;
					Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[OpenViewAfterPreOpenedAsync](已预打开过)请求打开界面", new ReadOnlySpan<(string, object)>(("界面名称", (object)name)));
					bool isMultipleView = param is IViewOpenParamMultipleView viewOpenParamMultipleView && viewOpenParamMultipleView.IsMultipleView;
					if (uiManager.CanOpenView(name, isMultipleView, param))
					{
						if (callJs)
						{
							EventSystem.Instance.Emit(EEventName.OpenViewAfterPreOpenedAsyncToTs, name.ToString());
						}
						_003Cview_003E5__2.OpenParam = param;
						_003Cview_003E5__2.OpenPromise = new CustomPromise<bool>();
						uiManager.RemovePreOpenView(viewId);
						UiViewContainer uiViewContainer = uiManager.Containers[_003Cview_003E5__2.ViewInfo.GetContainerLayerType()];
						UniTask val2 = UniTask.WhenAll(new UniTask[2]
						{
							uiViewContainer.OpenViewAfterPreOpenedAsync(_003Cview_003E5__2),
							UniTask<bool>.op_Implicit(_003Cview_003E5__2.OpenPromise.Promise)
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenViewAfterPreOpenedAsync_003Ed__33>(ref val, ref this);
							return;
						}
						goto IL_01da;
					}
					Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[OpenViewAfterPreOpenedAsync](已预打开过)打开界面失败, 不满足界面打开条件", new ReadOnlySpan<(string, object)>(("界面名称", (object)name)));
					result = false;
				}
				goto end_IL_000e;
				IL_01da:
				val.GetResult();
				_003Cview_003E5__2.OpenPromise = null;
				result = true;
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
	private struct _003COpenViewAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int?> _003C_003Et__builder;

		public EUiViewName name;

		public object param;

		public UiManager _003C_003E4__this;

		public ELayerType? layerType;

		private UiViewBase _003Cview_003E5__2;

		private Awaiter<(bool, bool)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			int? result;
			try
			{
				Awaiter<(bool, bool)> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01dd;
				}
				Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[OpenViewAsync]请求打开界面", new ReadOnlySpan<(string, object)>(("界面名称", (object)name)));
				bool isMultipleView = param != null && ((param as IViewOpenParamMultipleView)?.IsMultipleView ?? false);
				if (!uiManager.CanOpenView(name, isMultipleView, param))
				{
					Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[OpenViewAsync]打开界面失败, 不满足界面打开条件", new ReadOnlySpan<(string, object)>(("界面名称", (object)name)));
					result = null;
				}
				else
				{
					_003Cview_003E5__2 = uiManager.RegisterView(name, param, layerType);
					if (_003Cview_003E5__2 != null)
					{
						_003Cview_003E5__2.OpenParam = param;
						_003Cview_003E5__2.OpenPromise = new CustomPromise<bool>();
						UniTask<bool> val2 = uiManager.Containers[_003Cview_003E5__2.ViewInfo.GetContainerLayerType()].OpenViewAsync(_003Cview_003E5__2);
						UniTask<bool> promise = _003Cview_003E5__2.OpenPromise.Promise;
						val = UniTask.WhenAll<bool, bool>(val2, promise).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, bool)>, _003COpenViewAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_01dd;
					}
					Log.Instance.Error((ELogModule)194, (ELogAuthor)16, "[OpenViewAsync]打开界面失败, 注册界面失败", new ReadOnlySpan<(string, object)>(("name", (object)name)));
					result = null;
				}
				goto end_IL_000e;
				IL_01dd:
				(bool, bool) result2 = val.GetResult();
				_003Cview_003E5__2.OpenPromise = null;
				if (!result2.Item2)
				{
					Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[OpenViewAsync]打开界面失败, 界面在缓存队列中被清理", new ReadOnlySpan<(string, object)>(("name", (object)name)));
					result = null;
				}
				else
				{
					_003Cview_003E5__2.TryEmitInterruptOpExitView();
					if (_003Cview_003E5__2.ViewInfo.IsFullScreen)
					{
						FKuroPerfSightHelper.BeginExtTag($"{"UiViewInFullScreen"}[{_003Cview_003E5__2.ViewInfo.Name}]");
					}
					else if (!_003Cview_003E5__2.ViewInfo.IsFullScreen)
					{
						FKuroPerfSightHelper.BeginExtTag($"{"UiViewInWindow"}[{_003Cview_003E5__2.ViewInfo.Name}]");
					}
					result = _003Cview_003E5__2.GetViewId();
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
	private struct _003CPauseNormalContainer_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiManager _003C_003E4__this;

		public Func<UniTask> createPlotView;

		public Func<UniTask> showPlotView;

		private UiViewStackContainer _003CnormalContainer_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UiViewListContainer uiViewListContainer;
				switch (num)
				{
				default:
					Log.Instance.Info((ELogModule)194, (ELogAuthor)10, "[OpenView]指定Plot层级打开界面,暂停Normal层级的表现", default(ReadOnlySpan<(string, object)>));
					_003CnormalContainer_003E5__2 = (UiViewStackContainer)uiManager.Containers[ELayerType.Normal];
					val2 = _003CnormalContainer_003E5__2.WaitSwitchToPlotPending();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPauseNormalContainer_003Ed__78>(ref val, ref this);
						return;
					}
					goto IL_00ba;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ba;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0140;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f8;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0140:
					val.GetResult();
					Log.Instance.Info((ELogModule)194, (ELogAuthor)10, "[OpenView]指定pop,normal层级隐藏界面", default(ReadOnlySpan<(string, object)>));
					uiViewListContainer = (UiViewListContainer)uiManager.Containers[ELayerType.Pop];
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						uiViewListContainer.HideView(),
						_003CnormalContainer_003E5__2.HideViewByPlot()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPauseNormalContainer_003Ed__78>(ref val, ref this);
						return;
					}
					goto IL_01f8;
					IL_00ba:
					val.GetResult();
					Log.Instance.Info((ELogModule)194, (ELogAuthor)10, "[OpenView]指定Plot层级创建界面", default(ReadOnlySpan<(string, object)>));
					val2 = createPlotView();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPauseNormalContainer_003Ed__78>(ref val, ref this);
						return;
					}
					goto IL_0140;
					IL_01f8:
					val.GetResult();
					Log.Instance.Info((ELogModule)194, (ELogAuthor)10, "[OpenView]指定Plot层级显示界面", default(ReadOnlySpan<(string, object)>));
					UiTimeDilation.Instance.TemporarySaveData();
					val2 = showPlotView();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPauseNormalContainer_003Ed__78>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				UiCameraController.Instance.ExitUiCameraMode();
				UiLayer.Instance.SetLayerActive(ELayerType.Normal, show: false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnormalContainer_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnormalContainer_003E5__2 = null;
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
	private struct _003CPreOpenViewAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int?> _003C_003Et__builder;

		public EUiViewName name;

		public UiManager _003C_003E4__this;

		public bool callJs;

		private UiViewBase _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			int? result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0175;
				}
				Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[OpenViewAsync]请求预打开界面", new ReadOnlySpan<(string, object)>(("界面名称", (object)name)));
				_003Cview_003E5__2 = uiManager.RegisterView(name);
				if (_003Cview_003E5__2 != null)
				{
					if (callJs)
					{
						EventSystem.Instance.Emit(EEventName.PreOpenViewAsyncRedirectToTs, name.ToString());
					}
					_003Cview_003E5__2.OnPreOpen();
					uiManager.PreOpeningViewMap[_003Cview_003E5__2.GetViewId()] = _003Cview_003E5__2;
					UniTask val2 = uiManager.Containers[_003Cview_003E5__2.ViewInfo.GetContainerLayerType()].PreOpenViewAsync(_003Cview_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreOpenViewAsync_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_0175;
				}
				Log.Instance.Error((ELogModule)194, (ELogAuthor)16, "[OpenViewAsync]打开界面失败, 注册界面失败", new ReadOnlySpan<(string, object)>(("name", (object)name)));
				result = null;
				goto end_IL_000e;
				IL_0175:
				val.GetResult();
				result = _003Cview_003E5__2.GetViewId();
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
	private struct _003CResumeNormalContainer_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiManager _003C_003E4__this;

		public Func<UniTask> destroyOtherView;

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
			UiManager uiManager = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)194, (ELogAuthor)10, "[CloseView]指定Plot层级关闭界面,恢复Normal层级的表现", default(ReadOnlySpan<(string, object)>));
					UiTimeDilation.Instance.RestoreSaveData();
					UiLayer.Instance.SetLayerActive(ELayerType.Normal, show: true);
					UiViewStackContainer uiViewStackContainer = (UiViewStackContainer)uiManager.Containers[ELayerType.Normal];
					UiCameraController.Instance.EnterUiCameraMode();
					UniTask val = uiViewStackContainer.ShowViewByPlot(destroyOtherView);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResumeNormalContainer_003Ed__79>(ref val2, ref this);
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
				((UiViewListContainer)uiManager.Containers[ELayerType.Pop]).ShowView();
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
	private struct _003CResumeNormalViewInClear_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isSeamlessTravel;

		public UiManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiManager uiManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f8;
				}
				if (isSeamlessTravel)
				{
					UiViewBase uiViewBase = UiModel.Instance.NormalStack.Peek();
					if (uiViewBase != null && uiViewBase.IsHideOrHiding)
					{
						Log.Instance.Info((ELogModule)194, (ELogAuthor)10, "[UIManager.ClearAsync] ResumeNormalViewInClear", new ReadOnlySpan<(string, object)>(("ViewName", (object)uiViewBase.ViewInfo?.Name)));
						UniTask val2 = ((UiViewStackContainer)uiManager.Containers[ELayerType.Normal]).ShowViewByPlot();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResumeNormalViewInClear_003Ed__87>(ref val, ref this);
							return;
						}
						goto IL_00f8;
					}
				}
				goto end_IL_000e;
				IL_00f8:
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

	private EInitState InitState;

	public bool IsClear;

	private readonly Dictionary<ELayerType, UiViewContainer> Containers = new Dictionary<ELayerType, UiViewContainer>();

	private readonly Dictionary<EUiViewName, Dictionary<Func<EUiViewName, object?, bool>, string>> OpenViewCheckFunctionsMap = new Dictionary<EUiViewName, Dictionary<Func<EUiViewName, object, bool>, string>>();

	private readonly Stat StatsObject = Stat.Create("UiManger", "", "");

	private readonly Dictionary<int, UiViewBase> IdToViewMap = new Dictionary<int, UiViewBase>();

	private readonly Dictionary<EUiViewName, HashSet<UiViewBase>> NameToViewSetMap = new Dictionary<EUiViewName, HashSet<UiViewBase>>();

	private readonly OrderedSet<IPanelTickInterface> TickViewSet = new OrderedSet<IPanelTickInterface>();

	private readonly Dictionary<int, UiViewBase> PreOpeningViewMap = new Dictionary<int, UiViewBase>();

	private EUiViewName? LastNormalTopViewName;

	private int CsRequestId;

	private Dictionary<int, object?> CsRequestParamMap = new Dictionary<int, object>();

	private Dictionary<int, TOpenViewCallBack?> CsRequestCallbackMap = new Dictionary<int, TOpenViewCallBack>();

	private Dictionary<int, bool> CsRequestNeedOpenInSharpMap = new Dictionary<int, bool>();

	private bool OpenLock;

	private static UiManager? _instance;

	internal UiCommandSwitcherManager CommandSwitcherManager { get; } = new UiCommandSwitcherManager();

	public bool IsInited => InitState == EInitState.Inited;

	public bool IsLockOpen => OpenLock;

	public static UiManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public IReadOnlyDictionary<EUiViewName, HashSet<UiViewBase>> GetNameToViewSetMap()
	{
		return NameToViewSetMap;
	}

	private void OpenViewPrivate(EUiViewName name, object? param = null, ELayerType? layerType = null, TOpenViewCallBack? finishCallback = null)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit(EEventName.OpenViewBegined, name);
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<int?>(OpenViewAsync(name, param, layerType), (Action<int?>)((int? viewId) =>
		{
			if (viewId.HasValue)
			{
				finishCallback?.Invoke(success: true, viewId.Value);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ViewName", name);
				buffer[1] = ("ViewId", viewId);
				instance.Info((ELogModule)194, (ELogAuthor)16, "[OpenView]流程执行成功", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				finishCallback?.Invoke(success: false, 0);
				EventSystem.Instance.Emit(EEventName.OpenViewFail, name);
				Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[OpenView]流程执行失败", new ReadOnlySpan<(string, object)>(("ViewName", (object)name)));
			}
		})), (Action<Exception>)((Exception exception) =>
		{
			Log.Instance.ErrorWithStack((ELogModule)194, (ELogAuthor)16, "[OpenView]流程执行异常", exception, new ReadOnlySpan<(string, object)>(("ViewName", (object)name)));
			finishCallback?.Invoke(success: false, 0);
			EventSystem.Instance.Emit(EEventName.OpenViewFail, name);
		}), true);
	}

	public void OpenView(EUiViewName name, object? param = null, TOpenViewCallBack? finishCallback = null)
	{
		OpenViewPrivate(name, param, null, finishCallback);
	}

	public void OpenViewWithLayer(EUiViewName name, ELayerType layerType, object? param = null, TOpenViewCallBack? finishCallback = null)
	{
		OpenViewPrivate(name, param, layerType, finishCallback);
	}

	public void OpenViewByPlot(EUiViewName name, object? param = null, TOpenViewCallBack? finishCallback = null)
	{
		if ((UiConfig.Instance.TryGetViewInfo(name).Type & (ELayerType.Normal | ELayerType.Plot | ELayerType.CG)) > (ELayerType)0)
		{
			OpenViewWithLayer(name, ELayerType.Plot, param, finishCallback);
		}
		else
		{
			OpenView(name, param, finishCallback);
		}
	}

	[AsyncStateMachine(typeof(_003COpenViewAsync_003Ed__24))]
	public UniTask<int?> OpenViewAsync(EUiViewName name, object? param = null, ELayerType? layerType = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COpenViewAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int?>.Create();
		obj._003C_003E4__this = this;
		obj.name = name;
		obj.param = param;
		obj.layerType = layerType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenViewAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseView(EUiViewName name, Action<bool>? callback = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(CloseViewAsync(name), (Action<bool>)((bool result) =>
		{
			if (result)
			{
				Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[CloseView]流程执行成功", new ReadOnlySpan<(string, object)>(("ViewName", (object)name)));
			}
			else
			{
				Log.Instance.Error((ELogModule)194, (ELogAuthor)16, "[CloseView]流程执行异常", new ReadOnlySpan<(string, object)>(("ViewName", (object)name)));
			}
			callback?.Invoke(result);
		})), (Action<Exception>)((Exception exception) =>
		{
			Log.Instance.ErrorWithStack((ELogModule)194, (ELogAuthor)16, "[CloseView]流程执行异常", exception, new ReadOnlySpan<(string, object)>(("ViewName", (object)name)));
			callback?.Invoke(obj: false);
		}), true);
	}

	[AsyncStateMachine(typeof(_003CCloseViewAsync_003Ed__26))]
	public UniTask<bool> CloseViewAsync(EUiViewName name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseViewById(int viewId, Action<bool>? callback = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(CloseViewByIdAsync(viewId), (Action<bool>)((bool task) =>
		{
			Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[CloseViewById]流程执行成功", new ReadOnlySpan<(string, object)>(("viewId", (object)viewId)));
			callback?.Invoke(obj: true);
		})), (Action<Exception>)((Exception exception) =>
		{
			Log.Instance.ErrorWithStack((ELogModule)194, (ELogAuthor)16, "[CloseViewById]流程执行异常", exception, new ReadOnlySpan<(string, object)>(("viewId", (object)viewId)));
			callback?.Invoke(obj: false);
		}), true);
	}

	[AsyncStateMachine(typeof(_003CCloseViewByIdAsync_003Ed__28))]
	public UniTask<bool> CloseViewByIdAsync(int viewId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewByIdAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewId = viewId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewByIdAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseViewImplementAsync_003Ed__29))]
	public UniTask<bool> CloseViewImplementAsync(UiViewBase view, bool fromCloseMe = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewImplementAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewImplementAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseAndOpenView(EUiViewName closeViewName, EUiViewName openViewName, object? param = null, Action<bool>? finishCallback = null, bool callJs = true)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(CloseAndOpenViewAsync(closeViewName, openViewName, param, callJs), (Action<bool>)((bool task) =>
		{
			finishCallback?.Invoke(obj: true);
		})), (Action<Exception>)((Exception exception) =>
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("closeViewName", closeViewName);
			buffer[1] = ("openViewName", openViewName);
			instance.ErrorWithStack((ELogModule)194, (ELogAuthor)16, "[CloseAndOpenView]流程执行异常", exception, (ReadOnlySpan<(string, object)>)buffer);
			finishCallback?.Invoke(obj: false);
		}), true);
	}

	[AsyncStateMachine(typeof(_003CCloseAndOpenViewAsync_003Ed__31))]
	public UniTask<bool> CloseAndOpenViewAsync(EUiViewName closeViewName, EUiViewName openViewName, object? param, bool callJs = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseAndOpenViewAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.closeViewName = closeViewName;
		obj.openViewName = openViewName;
		obj.param = param;
		obj.callJs = callJs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseAndOpenViewAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreOpenViewAsync_003Ed__32))]
	public UniTask<int?> PreOpenViewAsync(EUiViewName name, bool callJs = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPreOpenViewAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int?>.Create();
		obj._003C_003E4__this = this;
		obj.name = name;
		obj.callJs = callJs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreOpenViewAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenViewAfterPreOpenedAsync_003Ed__33))]
	public UniTask<bool> OpenViewAfterPreOpenedAsync(int viewId, object? param = null, bool callJs = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COpenViewAfterPreOpenedAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewId = viewId;
		obj.param = param;
		obj.callJs = callJs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenViewAfterPreOpenedAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RemovePreOpenView(int viewId)
	{
		PreOpeningViewMap.Remove(viewId);
	}

	private void ClearPreOpenView()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		foreach (UiViewBase value in PreOpeningViewMap.Values)
		{
			try
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Name", value.GetType().Name);
				buffer[1] = ("ComponentId", value.ComponentId);
				instance.Info((ELogModule)194, (ELogAuthor)10, "[Clear] 尝试执行销毁的界面", (ReadOnlySpan<(string, object)>)buffer);
				value.OnOpenAfterPreOpened();
				value.ClearAsync();
			}
			catch (Exception item)
			{
				Log.Instance.Error((ELogModule)194, (ELogAuthor)10, "界面同步关闭异常,业务变量可能未初始化完成,需要关注", new ReadOnlySpan<(string, object)>(("Exception", (object)item)));
			}
		}
		PreOpeningViewMap.Clear();
	}

	public bool IsViewShow(EUiViewName name)
	{
		HashSet<UiViewBase> valueOrDefault = NameToViewSetMap.GetValueOrDefault(name);
		if (valueOrDefault == null)
		{
			return false;
		}
		foreach (UiViewBase item in valueOrDefault)
		{
			if (item.IsPreOpening)
			{
				return false;
			}
			if (item.IsShowOrShowing)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsViewOpen(EUiViewName viewName)
	{
		HashSet<UiViewBase> valueOrDefault = NameToViewSetMap.GetValueOrDefault(viewName);
		if (valueOrDefault == null)
		{
			return false;
		}
		foreach (UiViewBase item in valueOrDefault)
		{
			if (item.IsPreOpening)
			{
				return false;
			}
			if (item.WaitToDestroy)
			{
				return false;
			}
			if (!item.IsDestroyOrDestroying && !item.IsHideOrHiding)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsViewCreating(EUiViewName name)
	{
		HashSet<UiViewBase> valueOrDefault = NameToViewSetMap.GetValueOrDefault(name);
		if (valueOrDefault == null)
		{
			return false;
		}
		foreach (UiViewBase item in valueOrDefault)
		{
			if (item.IsCreating)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsViewDestroying(EUiViewName name)
	{
		HashSet<UiViewBase> valueOrDefault = NameToViewSetMap.GetValueOrDefault(name);
		if (valueOrDefault == null)
		{
			return false;
		}
		foreach (UiViewBase item in valueOrDefault)
		{
			if (item.IsDestroying)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsViewHide(EUiViewName name)
	{
		HashSet<UiViewBase> valueOrDefault = NameToViewSetMap.GetValueOrDefault(name);
		if (valueOrDefault == null)
		{
			return false;
		}
		foreach (UiViewBase item in valueOrDefault)
		{
			if (item.IsHideOrHiding)
			{
				return true;
			}
		}
		return false;
	}

	private void InitContainer()
	{
		Containers.Clear();
		Containers[ELayerType.HUD] = new UiViewSetContainer(UiModel.Instance.HudMap);
		UiViewStackContainer value = new UiViewStackContainer(UiModel.Instance.NormalStack);
		Containers[ELayerType.Normal] = value;
		Containers[ELayerType.CG] = value;
		Containers[ELayerType.Plot] = new UiViewPlotContainer(UiModel.Instance.PlotNormalStack);
		Containers[ELayerType.Pop] = new UiViewListContainer(UiModel.Instance.PopList);
		Containers[ELayerType.Float] = new UiViewFloatContainer(UiModel.Instance.FloatQueueMap, UiModel.Instance.ShowViewMap, UiModel.Instance.HideViewMap);
		Containers[ELayerType.Guide] = new UiViewListContainer(UiModel.Instance.GuideList);
		Containers[ELayerType.Loading] = new UiViewSetContainer(UiModel.Instance.LoadingMap);
		Containers[ELayerType.NetWork] = new UiViewListContainer(UiModel.Instance.NetWorkList);
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ExitNormalQueueState, (Action)ExitNormalQueueState);
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)ShowFloatTips);
		EventSystem.Instance.Add(EEventName.DisActiveBattleView, (Action)HideFloatTips);
		EventSystem.Instance.Add(EEventName.StackOpenView, (Delegate)new Action<int, UiViewInfo>(OnStackOpenView));
		EventSystem.Instance.Add(EEventName.StackCloseView, (Delegate)new Action<int, EUiViewName, UiViewInfo>(OnStackCloseView));
	}

	private void OnStackOpenView(int viewId, UiViewInfo? lastView)
	{
		CheckAndEmitNormalTopViewChange();
	}

	private void OnStackCloseView(int viewId, EUiViewName viewName, UiViewInfo? stackTopInfo)
	{
		CheckAndEmitNormalTopViewChange();
	}

	private void CheckAndEmitNormalTopViewChange()
	{
		EUiViewName? eUiViewName = UiModel.Instance.GetTopView(ELayerType.Normal)?.ViewInfo?.Name;
		if (eUiViewName.HasValue && !(LastNormalTopViewName == eUiViewName))
		{
			LastNormalTopViewName = eUiViewName;
			EventSystem.Instance.Emit(EEventName.OnNormalTopViewChange, eUiViewName.Value);
		}
	}

	private void ResetToBattleViewForEvent()
	{
		Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "重置回到主界面", default(ReadOnlySpan<(string, object)>));
		((UiViewListContainer)Containers[ELayerType.Pop]).CloseAllView();
		NormalResetToView(EUiViewName.BattleView);
	}

	private void ExitNormalQueueState()
	{
		Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "退出队列状态,重置回到主界面", default(ReadOnlySpan<(string, object)>));
		StartFloatWaitingNormalView();
	}

	public void ResetToBattleView(Action<bool>? callback = null)
	{
		Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "重置回到主界面", default(ReadOnlySpan<(string, object)>));
		((UiViewListContainer)Containers[ELayerType.Pop]).CloseAllView();
		NormalResetToView(UiModel.Instance.MainViewName, callback);
		EventSystem.Instance.Emit(EEventName.OnResetToBattleView);
	}

	public void NormalResetToView(EUiViewName viewName, Action<bool>? callback = null, bool callJs = true)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(NormalResetToViewAsync(viewName, callJs), (Action)(() =>
		{
			Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[NormalResetToView]流程执行成功", new ReadOnlySpan<(string, object)>(("ViewName", (object)viewName)));
			callback?.Invoke(obj: true);
		})), (Action<Exception>)((Exception exception) =>
		{
			Log.Instance.ErrorWithStack((ELogModule)194, (ELogAuthor)16, "[NormalResetToView]流程执行异常", exception, new ReadOnlySpan<(string, object)>(("ViewName", (object)viewName)));
			callback?.Invoke(obj: false);
		}), true);
	}

	[AsyncStateMachine(typeof(_003CNormalResetToViewAsync_003Ed__50))]
	public UniTask NormalResetToViewAsync(EUiViewName viewName, bool callJs = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNormalResetToViewAsync_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj.callJs = callJs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNormalResetToViewAsync_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseHistoryRingView(EUiViewName viewName, Action<bool>? callback = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(CloseHistoryRingViewAsync(viewName), (Action)(() =>
		{
			Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[CloseHistoryRingView]流程执行成功", new ReadOnlySpan<(string, object)>(("ViewName", (object)viewName)));
			callback?.Invoke(obj: true);
		})), (Action<Exception>)((Exception exception) =>
		{
			Log.Instance.ErrorWithStack((ELogModule)194, (ELogAuthor)16, "[CloseHistoryRingView]流程执行异常", exception, new ReadOnlySpan<(string, object)>(("ViewName", (object)viewName)));
			callback?.Invoke(obj: false);
		}), true);
	}

	[AsyncStateMachine(typeof(_003CCloseHistoryRingViewAsync_003Ed__52))]
	public UniTask CloseHistoryRingViewAsync(EUiViewName viewName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseHistoryRingViewAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseHistoryRingViewAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowFloatTips()
	{
		UiModel.Instance.IsInMainView = true;
		((UiViewFloatContainer)Containers[ELayerType.Float]).ShowFloatTips();
		EventSystem.Instance.Emit(EEventName.ShowFloatTips);
	}

	private void HideFloatTips()
	{
		UiModel.Instance.IsInMainView = false;
		((UiViewFloatContainer)Containers[ELayerType.Float]).HideFloatTips();
	}

	public void AddTickView(IPanelTickInterface view)
	{
		Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[AddTickView] 添加界面Tick", new ReadOnlySpan<(string, object)>(("name", (object)view.GetType().Name)));
		TickViewSet.Add(view);
	}

	public void RemoveTickView(IPanelTickInterface view)
	{
		Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[RemoveTickView] 移除界面Tick", new ReadOnlySpan<(string, object)>(("name", (object)view.GetType().Name)));
		TickViewSet.Remove(view);
	}

	private UiViewBase? RegisterView(EUiViewName name, object? param = null, ELayerType? layer = null)
	{
		UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(name);
		if (uiViewInfo == null)
		{
			Log.Instance.Error((ELogModule)194, (ELogAuthor)16, "界面信息viewInfo获取失败", new ReadOnlySpan<(string, object)>(("name", (object)name)));
			return null;
		}
		uiViewInfo?.SetContainerLayerType(layer);
		UiViewBase uiViewBase = uiViewInfo.Ctor(uiViewInfo);
		if (uiViewBase is IUiViewResource)
		{
			UiConfig.Instance.RewritePath(uiViewInfo, uiViewBase as IUiViewResource, param);
		}
		if (uiViewBase is IExtraUiPopFrameType)
		{
			UiConfig.Instance.RewritePopFrameType(uiViewInfo, uiViewBase as IExtraUiPopFrameType, param);
		}
		uiViewBase.InitRootActorLoadInfo();
		if (uiViewInfo.CommonPopBg > (EUiBehaviourPopType)0)
		{
			uiViewBase.AddChild((UiPanelBase)(uiViewBase.ChildPopView = new UiPopFrameView(uiViewInfo)));
		}
		AddView(uiViewBase);
		EventSystem.Instance.Emit(EEventName.CreateViewInstance, uiViewBase);
		return uiViewBase;
	}

	private UiViewBase? PickViewByName(EUiViewName viewName)
	{
		HashSet<UiViewBase> valueOrDefault = NameToViewSetMap.GetValueOrDefault(viewName);
		if (valueOrDefault == null)
		{
			return null;
		}
		UiViewBase uiViewBase = null;
		foreach (UiViewBase item in valueOrDefault)
		{
			if (uiViewBase == null || item.GetViewId() > uiViewBase.GetViewId())
			{
				uiViewBase = item;
			}
		}
		return uiViewBase;
	}

	private void StartFloatWaitingNormalView()
	{
		((UiViewFloatContainer)Containers[ELayerType.Float]).StartWaitingNormalView();
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__60))]
	public UniTask Initialize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void LockOpen()
	{
		LguiUtil.Instance.SetActorIsPermanent(UiLayer.Instance.UiRoot, isPermanent: true, hasChild: true);
		OpenLock = true;
		Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[UIManager.UnLockOpen] 禁止打开界面", default(ReadOnlySpan<(string, object)>));
	}

	public void UnLockOpen()
	{
		OpenLock = false;
		Log.Instance.Info((ELogModule)194, (ELogAuthor)16, "[UIManager.UnLockOpen] 恢复打开界面", default(ReadOnlySpan<(string, object)>));
	}

	private bool CanOpenView(EUiViewName viewName, bool isMultipleView = false, object? param = null)
	{
		if (GlobalData.IsSceneClearing && !UiConfig.Instance.CanOpenWhileClearSceneViewNameSet.Contains(viewName))
		{
			Log.Instance.Warn((ELogModule)194, (ELogAuthor)16, "[CanOpenView] 退出场景清理时不允许打开UI界面", new ReadOnlySpan<(string, object)>(("ViewName", (object)viewName)));
			return false;
		}
		if (OpenLock)
		{
			Log.Instance.Warn((ELogModule)194, (ELogAuthor)16, "全局锁定了界面打开!", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(viewName);
		if (uiViewInfo == null)
		{
			Log.Instance.Error((ELogModule)194, (ELogAuthor)16, "界面信息viewInfo获取失败", new ReadOnlySpan<(string, object)>(("name", (object)viewName)));
			return false;
		}
		if (!isMultipleView && (uiViewInfo.Type & ELayerType.Float) == 0)
		{
			if (IsViewOpen(viewName))
			{
				string item = "同名界面已经打开";
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("name", viewName);
				buffer[1] = ("reason", item);
				instance.Warn((ELogModule)194, (ELogAuthor)16, "[多开界面检查]打开界面失败", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			if (IsViewCreating(viewName))
			{
				string item2 = "同名界面正在创建中";
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("name", viewName);
				buffer2[1] = ("reason", item2);
				instance2.Warn((ELogModule)194, (ELogAuthor)16, "[多开界面检查]打开界面失败", (ReadOnlySpan<(string, object)>)buffer2);
				return false;
			}
		}
		if (!CheckOpenViewCheckFunctions(viewName, isAll: false, param))
		{
			return false;
		}
		if (!CheckOpenViewCheckFunctions(viewName, isAll: true, param))
		{
			return false;
		}
		return true;
	}

	public void AddOpenViewCheckFunction(EUiViewName viewName, Func<EUiViewName, object, bool> func, string reason)
	{
		if (!OpenViewCheckFunctionsMap.TryGetValue(viewName, out Dictionary<Func<EUiViewName, object, bool>, string> value))
		{
			value = new Dictionary<Func<EUiViewName, object, bool>, string>();
			OpenViewCheckFunctionsMap[viewName] = value;
		}
		value[func] = reason;
	}

	public void RemoveOpenViewCheckFunction(EUiViewName viewName, Func<EUiViewName, object, bool> func)
	{
		if (OpenViewCheckFunctionsMap.TryGetValue(viewName, out Dictionary<Func<EUiViewName, object, bool>, string> value))
		{
			value.Remove(func);
		}
	}

	private bool CheckOpenViewCheckFunctions(EUiViewName viewName, bool isAll = false, object? param = null)
	{
		if (!OpenViewCheckFunctionsMap.TryGetValue(isAll ? EUiViewName.All : viewName, out Dictionary<Func<EUiViewName, object, bool>, string> value) || value.Count == 0)
		{
			return true;
		}
		foreach (KeyValuePair<Func<EUiViewName, object, bool>, string> item2 in value)
		{
			Func<EUiViewName, object, bool> key = item2.Key;
			string value2 = item2.Value;
			try
			{
				if (!key(viewName, param))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("name", viewName);
					buffer[1] = ("reason", value2);
					instance.Warn((ELogModule)194, (ELogAuthor)16, "[自定义检查]打开界面失败", (ReadOnlySpan<(string, object)>)buffer);
					return false;
				}
			}
			catch (Exception item)
			{
				Log.Instance.Error((ELogModule)194, (ELogAuthor)16, "[自定义检查]检查函数抛出异常", new ReadOnlySpan<(string, object)>(("Exception", (object)item)));
				if (!isAll)
				{
					return false;
				}
			}
		}
		return true;
	}

	public UiViewBase? GetViewByName(EUiViewName viewName)
	{
		return PickViewByName(viewName);
	}

	public UiViewBase? GetView(int viewId)
	{
		IdToViewMap.TryGetValue(viewId, out UiViewBase value);
		return value;
	}

	private void AddView(UiViewBase view)
	{
		int viewId = view.GetViewId();
		IdToViewMap[viewId] = view;
		EUiViewName name = view.ViewInfo.Name;
		NameToViewSetMap.TryAdd(name, new HashSet<UiViewBase>());
		if (NameToViewSetMap.TryGetValue(name, out HashSet<UiViewBase> value))
		{
			value.Add(view);
		}
	}

	public void RemoveView(int viewId)
	{
		if (!IdToViewMap.TryGetValue(viewId, out UiViewBase value))
		{
			return;
		}
		EUiViewName name = value.ViewInfo.Name;
		IdToViewMap.Remove(viewId);
		if (NameToViewSetMap.TryGetValue(name, out HashSet<UiViewBase> value2))
		{
			value2.Remove(value);
			if (value2.Count == 0)
			{
				NameToViewSetMap.Remove(name);
			}
		}
	}

	public void RefreshByPureModeChanged()
	{
		Containers.TryGetValue(ELayerType.Float, out UiViewContainer value);
		if (value is UiViewFloatContainer uiViewFloatContainer)
		{
			uiViewFloatContainer.RefreshByPureModeChanged();
		}
	}

	public void GmClearFloatContainer()
	{
		(Containers[ELayerType.Float] as UiViewFloatContainer).ClearContainer(false);
	}

	public void Tick(float delta)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		float deltaTime = delta * Time.Instance.InverseSelfCenteredTimeDilation;
		Enumerator<IPanelTickInterface> enumerator = TickViewSet.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Tick(deltaTime);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		UiActorPool.Instance.Tick(deltaTime);
	}

	public void AfterTick(float delta)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<IPanelTickInterface> enumerator = TickViewSet.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.AfterTick(delta);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		UiAudioSystem.Instance.AfterTick();
	}

	[AsyncStateMachine(typeof(_003CPauseNormalContainer_003Ed__78))]
	public UniTask PauseNormalContainer(Func<UniTask> createPlotView, Func<UniTask> showPlotView)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPauseNormalContainer_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.createPlotView = createPlotView;
		obj.showPlotView = showPlotView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPauseNormalContainer_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CResumeNormalContainer_003Ed__79))]
	public UniTask ResumeNormalContainer(Func<UniTask> destroyOtherView = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CResumeNormalContainer_003Ed__79 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.destroyOtherView = destroyOtherView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResumeNormalContainer_003Ed__79>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResumeNormalContainerInClear()
	{
		Log.Instance.Info((ELogModule)194, (ELogAuthor)10, "[UIManager.ClearAsync]ResumeNormalContainerInClear", default(ReadOnlySpan<(string, object)>));
		UiTimeDilation.Instance.RestoreSaveData();
		UiLayer.Instance.SetLayerActive(ELayerType.Normal, show: true);
		((UiViewStackContainer)Containers[ELayerType.Normal]).TryUnlock();
	}

	public bool CheckIfCanShowPlotView()
	{
		UiViewBase topView = UiModel.Instance.GetTopView(ELayerType.Normal);
		if (topView != null)
		{
			EUiViewName name = topView.ViewInfo.Name;
			if (UiModel.Instance.CanShowPlotViewWhiteList.Contains(name))
			{
				return IsViewShow(name);
			}
			return false;
		}
		return false;
	}

	public bool IsNormalContainerEmpty()
	{
		return ((UiViewStackContainer)Containers[ELayerType.Normal]).IsViewPendingListEmpty();
	}

	public void CloseAllPopView()
	{
		((UiViewListContainer)Containers[ELayerType.Pop]).CloseAllView();
	}

	public UniTask ContinueNormalContainer(Func<UniTask> destroyOtherView = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return ResumeNormalContainer(destroyOtherView);
	}

	[AsyncStateMachine(typeof(_003CClearNonNormalAndPlotContainerView_003Ed__85))]
	private UniTask ClearNonNormalAndPlotContainerView(bool isSeamlessTravel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClearNonNormalAndPlotContainerView_003Ed__85 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isSeamlessTravel = isSeamlessTravel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearNonNormalAndPlotContainerView_003Ed__85>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CClearNormalAndPlotContainerView_003Ed__86))]
	private UniTask ClearNormalAndPlotContainerView(bool isSeamlessTravel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClearNormalAndPlotContainerView_003Ed__86 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isSeamlessTravel = isSeamlessTravel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearNormalAndPlotContainerView_003Ed__86>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CResumeNormalViewInClear_003Ed__87))]
	private UniTask ResumeNormalViewInClear(bool isSeamlessTravel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CResumeNormalViewInClear_003Ed__87 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isSeamlessTravel = isSeamlessTravel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResumeNormalViewInClear_003Ed__87>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearUiCameraAnimation()
	{
		Log.Instance.Info((ELogModule)194, (ELogAuthor)10, "[UIManager.ClearAsync] ClearUiCameraAnimation", default(ReadOnlySpan<(string, object)>));
		try
		{
			UiCameraModel.Instance.ClearDisplay();
		}
		catch (Exception item)
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)3, "[Game.LeaveLevel] 调用UiCameraModel.ClearDisplay异常。", new ReadOnlySpan<(string, object)>(("Exception", (object)item)));
		}
	}

	[AsyncStateMachine(typeof(_003CClearAsync_003Ed__89))]
	public UniTask ClearAsync(bool isSeamlessTravel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClearAsync_003Ed__89 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isSeamlessTravel = isSeamlessTravel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearAsync_003Ed__89>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
