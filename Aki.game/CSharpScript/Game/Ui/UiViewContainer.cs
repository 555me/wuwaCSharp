using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Ui;

public abstract class UiViewContainer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseViewImplementAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiViewBase view;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_022b;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ViewName", view.ViewInfo?.Name);
					buffer[1] = ("path", view.ViewInfo.UiPath);
					instance.Info((ELogModule)203, (ELogAuthor)16, "CloseViewImplement 界面关闭开始", (ReadOnlySpan<(string, object)>)buffer);
					if (!view.IsShowOrShowing)
					{
						goto IL_0178;
					}
					view.LastHide = true;
					Log.Instance.Info((ELogModule)203, (ELogAuthor)16, "CloseViewImplement 界面Hide", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo?.Name)));
					val = view.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseViewImplementAsync_003Ed__2>(ref val, ref this);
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
				goto IL_0178;
				IL_0178:
				Log.Instance.Info((ELogModule)203, (ELogAuthor)16, "CloseViewImplement 界面Destroy", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo?.Name)));
				val = view.DestroyAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseViewImplementAsync_003Ed__2>(ref val, ref this);
					return;
				}
				goto IL_022b;
				IL_022b:
				val.GetResult();
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("ViewName", view.ViewInfo?.Name);
				buffer2[1] = ("path", view.ViewInfo.UiPath);
				instance2.Info((ELogModule)203, (ELogAuthor)16, "CloseViewImplement 界面关闭完成", (ReadOnlySpan<(string, object)>)buffer2);
				result = true;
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
	private struct _003COpenViewImplementAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewContainer _003C_003E4__this;

		public UiViewBase view;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_0446: Unknown result type (might be due to invalid IL or missing references)
			//IL_044b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0453: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_0416: Unknown result type (might be due to invalid IL or missing references)
			//IL_042b: Unknown result type (might be due to invalid IL or missing references)
			//IL_042d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewContainer uiViewContainer = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				bool flag;
				switch (num)
				{
				default:
				{
					if (!uiViewContainer.IsIgnoreOpenViewMask(view))
					{
						uiViewContainer.OpenViewMask.SetMask(view.MaskTag, value: true);
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ViewName", view.ViewInfo?.Name);
					buffer[1] = ("path", view.ViewInfo.UiPath);
					instance.Info((ELogModule)203, (ELogAuthor)16, "OpenViewImplement 界面打开开始", (ReadOnlySpan<(string, object)>)buffer);
					uiViewContainer.OnContainerOpenView(view);
					val = view.CreateAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenViewImplementAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_013f;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0265;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0462;
					}
					IL_0265:
					val.GetResult();
					flag = true;
					if (view.ClosePromise != null || view.IsDestroy)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("ViewName", view.ViewInfo.Name);
						buffer2[1] = ("Id", view.GetViewId());
						instance2.Info((ELogModule)203, (ELogAuthor)38, "[OpenViewImplement] 界面打开中断显示,界面已开始关闭流程", (ReadOnlySpan<(string, object)>)buffer2);
						flag = false;
					}
					else if (view.Parent != null && view.Parent.GetClosePromiseImplement() != null)
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("ViewName", view.ViewInfo.Name);
						buffer3[1] = ("Id", view.GetViewId());
						instance3.Info((ELogModule)203, (ELogAuthor)38, "[OpenViewImplement] 界面打开中断显示,父界面已开始关闭流程", (ReadOnlySpan<(string, object)>)buffer3);
						flag = false;
					}
					if (!flag)
					{
						break;
					}
					Log.Instance.Info((ELogModule)203, (ELogAuthor)16, "OpenViewImplement 界面Show", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo?.Name)));
					val = view.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenViewImplementAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_0462;
					IL_0462:
					val.GetResult();
					break;
					IL_013f:
					if (val.GetResult())
					{
						EventSystem.Instance.Emit(EEventName.OpenView, view.ViewInfo.Name, view.GetViewId());
						Log.Instance.Info((ELogModule)203, (ELogAuthor)16, "OpenViewImplement 界面Start", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo?.Name)));
						val = view.StartAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenViewImplementAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_0265;
					}
					Log.Instance.Warn((ELogModule)203, (ELogAuthor)16, "[OpenViewImplement] CreateAsync failed", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
					goto end_IL_000e;
				}
				if (!uiViewContainer.IsIgnoreOpenViewMask(view))
				{
					uiViewContainer.OpenViewMask.SetMask(view.MaskTag, value: false);
				}
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("ViewName", view.ViewInfo?.Name);
				buffer4[1] = ("path", view.ViewInfo.UiPath);
				instance4.Info((ELogModule)203, (ELogAuthor)16, "OpenViewImplement 界面打开完成", (ReadOnlySpan<(string, object)>)buffer4);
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

	protected UiMask OpenViewMask = new UiMask();

	[AsyncStateMachine(typeof(_003COpenViewImplementAsync_003Ed__1))]
	protected UniTask OpenViewImplementAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenViewImplementAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenViewImplementAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseViewImplementAsync_003Ed__2))]
	protected UniTask<bool> CloseViewImplementAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewImplementAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewImplementAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected bool IsIgnoreOpenViewMask(UiViewBase view)
	{
		return (UiConfig.Instance.TryGetViewInfo(view.ViewInfo.Name).Type & (ELayerType.Float | ELayerType.Guide)) != 0;
	}

	protected void OnContainerOpenView(UiViewBase view)
	{
		if (view.OpenParam is UiPopViewData { NotAddChildToTopStackView: false })
		{
			UiModel.Instance.NormalStack.Peek()?.AddChild(view);
		}
	}

	protected void TryCatchViewDestroyCompatible(UiViewBase view)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Name", view.GetType().Name);
			buffer[1] = ("ComponentId", view.ComponentId);
			instance.Info((ELogModule)203, (ELogAuthor)10, "[Clear] 尝试执行销毁的界面", (ReadOnlySpan<(string, object)>)buffer);
			view.ClearAsync();
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)10, "界面同步关闭异常,业务变量可能未初始化完成,需要关注", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
		}
	}

	public abstract UniTask<bool> OpenViewAsync(UiViewBase view);

	public abstract UniTask PreOpenViewAsync(UiViewBase view);

	public abstract UniTask OpenViewAfterPreOpenedAsync(UiViewBase view);

	public abstract UniTask CloseViewAsync(UiViewBase view);

	public abstract void ClearContainer(bool isSeamlessTravel);

	public virtual UniTask BeforeClearContainerAsync(bool isSeamlessTravel)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}
}
