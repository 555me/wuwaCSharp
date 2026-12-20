using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Ui;

public class UiViewPlotContainer : UiViewContainer
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public UiViewBase view;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public UiViewBase view;

		public UiViewBase nextView;

		internal bool _003CCloseViewInternal_003Eb__0(UiViewPending pending)
		{
			if (pending.View == view)
			{
				return pending.PendingType == EViewPendingType.Open;
			}
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseViewAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewPlotContainer _003C_003E4__this;

		public UiViewBase view;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewPlotContainer uiViewPlotContainer = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0130;
				}
				if (!uiViewPlotContainer.IsLock)
				{
					uiViewPlotContainer.Lock();
					UniTask val2;
					if (uiViewPlotContainer.Stack.Peek() == view)
					{
						uiViewPlotContainer.PopView();
						val2 = uiViewPlotContainer.CloseViewInternal(view, uiViewPlotContainer.Stack.Peek());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewAsync_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_00be;
					}
					if (uiViewPlotContainer.DeleteView(view))
					{
						val2 = uiViewPlotContainer.CloseViewInternal(view, null);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewAsync_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_0130;
					}
					goto IL_0137;
				}
				uiViewPlotContainer.AddPendingView(view, EViewPendingType.Close);
				goto end_IL_000e;
				IL_0130:
				val.GetResult();
				goto IL_0137;
				IL_00be:
				val.GetResult();
				goto IL_0137;
				IL_0137:
				uiViewPlotContainer.Unlock();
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
	private struct _003CCloseViewInternal_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase view;

		public UiViewBase nextView;

		public UiViewPlotContainer _003C_003E4__this;

		private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0330: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewPlotContainer uiViewPlotContainer = _003C_003E4__this;
			try
			{
				Awaiter val;
				Log instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer;
				Log instance2;
				_003C_003Ey__InlineArray3<(string, object)> buffer2;
				switch (num)
				{
				default:
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass15_0();
					_003C_003E8__1.view = view;
					_003C_003E8__1.nextView = nextView;
					int num2 = uiViewPlotContainer.ViewPendingList.FindIndex((UiViewPending pending) => pending.View == _003C_003E8__1.view && pending.PendingType == EViewPendingType.Open);
					if (num2 >= 0)
					{
						uiViewPlotContainer.ViewPendingList.RemoveAt(num2);
					}
					UniTask val2;
					if (_003C_003E8__1.nextView != null)
					{
						val2 = UniTask.WhenAll(new UniTask[2]
						{
							DestroyView(),
							ShowNextView()
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewInternal_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_010e;
					}
					if (uiViewPlotContainer.Stack.Empty)
					{
						val2 = UiManager.Instance.ResumeNormalContainer(DestroyView2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewInternal_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0278;
					}
					val2 = DestroyView2();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewInternal_003Ed__15>(ref val, ref this);
						return;
					}
					break;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0278;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0278:
					val.GetResult();
					instance = Log.Instance;
					buffer = default;
					buffer[0] = ("ViewName", _003C_003E8__1.view.ViewInfo?.Name);
					buffer[1] = ("path", _003C_003E8__1.view.ViewInfo.UiPath);
					instance.Info((ELogModule)197, (ELogAuthor)10, "CloseViewImplement 界面关闭完成,栈容器界面Show", (ReadOnlySpan<(string, object)>)buffer);
					goto end_IL_000e;
					IL_010e:
					val.GetResult();
					instance2 = Log.Instance;
					buffer2 = default;
					buffer2[0] = ("ViewName", _003C_003E8__1.view.ViewInfo?.Name);
					buffer2[1] = ("path", _003C_003E8__1.view.ViewInfo.UiPath);
					buffer2[2] = ("NextViewName", _003C_003E8__1.nextView.ViewInfo?.Name);
					instance2.Info((ELogModule)197, (ELogAuthor)10, "CloseViewImplement 界面关闭完成", (ReadOnlySpan<(string, object)>)buffer2);
					goto end_IL_000e;
				}
				val.GetResult();
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("ViewName", _003C_003E8__1.view.ViewInfo?.Name);
				buffer3[1] = ("path", _003C_003E8__1.view.ViewInfo.UiPath);
				instance3.Info((ELogModule)197, (ELogAuthor)10, "CloseViewImplement 界面关闭完成", (ReadOnlySpan<(string, object)>)buffer3);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult();
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass15_0._003C_003CCloseViewInternal_003Eg__DestroyView_007C3_003Ed))]
			UniTask DestroyView()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass15_0._003C_003CCloseViewInternal_003Eg__DestroyView_007C3_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass15_0._003C_003CCloseViewInternal_003Eg__DestroyView_007C3_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass15_0._003C_003CCloseViewInternal_003Eg__DestroyView_007C7_003Ed))]
			UniTask DestroyView2()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass15_0._003C_003CCloseViewInternal_003Eg__DestroyView_007C7_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass15_0._003C_003CCloseViewInternal_003Eg__DestroyView_007C7_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass15_0._003C_003CCloseViewInternal_003Eg__ShowNextView_007C4_003Ed))]
			UniTask ShowNextView()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass15_0._003C_003CCloseViewInternal_003Eg__ShowNextView_007C4_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass15_0._003C_003CCloseViewInternal_003Eg__ShowNextView_007C4_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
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
	private struct _003COpenStackViewAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase view;

		public UiViewBase lastView;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				UniTask val2;
				Awaiter val;
				Log instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer;
				UniTask[] array;
				Nullable val3;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass14_0();
					_003C_003E8__1.view = view;
					if (lastView == null)
					{
						Log.Instance.Info((ELogModule)197, (ELogAuthor)10, "OpenViewImplement 界面Show,栈容器界面Hide", new ReadOnlySpan<(string, object)>(("ViewName", (object)_003C_003E8__1.view.ViewInfo?.Name)));
						val2 = UiManager.Instance.PauseNormalContainer(CreateView, ShowView);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenStackViewAsync_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_0118;
					}
					val2 = CreateView();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenStackViewAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0184;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0118;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0184;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0309;
					}
					IL_0118:
					val.GetResult();
					break;
					IL_0184:
					val.GetResult();
					instance = Log.Instance;
					buffer = default;
					buffer[0] = ("ViewName", _003C_003E8__1.view.ViewInfo?.Name);
					buffer[1] = ("LastViewName", lastView?.ViewInfo?.Name);
					instance.Info((ELogModule)197, (ELogAuthor)10, "OpenViewImplement 界面Show,上个界面Hide", (ReadOnlySpan<(string, object)>)buffer);
					array = new UniTask[2];
					val3 = lastView?.HideAsync();
					array[0] = (val3.HasValue ? UniTask<bool>.op_Implicit(val3.GetValueOrDefault()) : UniTask.CompletedTask);
					array[1] = UniTask<bool>.op_Implicit(_003C_003E8__1.view.ShowAsync());
					val2 = UniTask.WhenAll(array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenStackViewAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0309;
					IL_0309:
					val.GetResult();
					break;
				}
				Log.Instance.Info((ELogModule)197, (ELogAuthor)10, "界面打开完成", new ReadOnlySpan<(string, object)>(("path", (object)_003C_003E8__1.view.ViewInfo.UiPath)));
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult();
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass14_0._003C_003COpenStackViewAsync_003Eg__CreateView_007C0_003Ed))]
			UniTask CreateView()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass14_0._003C_003COpenStackViewAsync_003Eg__CreateView_007C0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass14_0._003C_003COpenStackViewAsync_003Eg__CreateView_007C0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass14_0._003C_003COpenStackViewAsync_003Eg__ShowView_007C1_003Ed))]
			UniTask ShowView()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass14_0._003C_003COpenStackViewAsync_003Eg__ShowView_007C1_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass14_0._003C_003COpenStackViewAsync_003Eg__ShowView_007C1_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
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
	private struct _003COpenViewAfterPreOpenedAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase view;

		private void MoveNext()
		{
			try
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("name", view.ViewInfo.Name);
				buffer[1] = ("type", view.ViewInfo.Type);
				instance.Error((ELogModule)17, (ELogAuthor)10, "此类型容器不支持预打开界面", (ReadOnlySpan<(string, object)>)buffer);
				throw new InvalidOperationException("此类型容器不支持预打开界面");
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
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
	private struct _003COpenViewAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiViewPlotContainer _003C_003E4__this;

		public UiViewBase view;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewPlotContainer uiViewPlotContainer = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0103;
				}
				if (!uiViewPlotContainer.IsLock)
				{
					UiViewBase lastView = uiViewPlotContainer.Stack.Peek();
					uiViewPlotContainer.Lock();
					uiViewPlotContainer.OpenViewMask.SetMask(view.MaskTag, value: true);
					uiViewPlotContainer.PushView(view);
					Log.Instance.Info((ELogModule)197, (ELogAuthor)10, "OpenViewAsync 入栈", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
					UniTask val2 = uiViewPlotContainer.OpenStackViewAsync(view, lastView);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenViewAsync_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0103;
				}
				uiViewPlotContainer.AddPendingView(view, EViewPendingType.Open);
				result = false;
				goto end_IL_000e;
				IL_0103:
				val.GetResult();
				uiViewPlotContainer.OpenViewMask.SetMask(view.MaskTag, value: false);
				uiViewPlotContainer.Unlock();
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
	private struct _003CPreOpenViewAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase view;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("name", view.ViewInfo.Name);
					buffer[1] = ("type", view.ViewInfo.Type);
					instance.Error((ELogModule)17, (ELogAuthor)10, "此类型容器不支持预打开界面", (ReadOnlySpan<(string, object)>)buffer);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreOpenViewAsync_003Ed__17>(ref val, ref this);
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
	private struct _003CProcessViewPending_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewPlotContainer _003C_003E4__this;

		private UiViewPending _003CfrontPending_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewPlotContainer uiViewPlotContainer = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
					if (uiViewPlotContainer.ViewPendingList.Count != 0)
					{
						_003CfrontPending_003E5__2 = uiViewPlotContainer.ViewPendingList[0];
						uiViewPlotContainer.ViewPendingList.RemoveAt(0);
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("界面", _003CfrontPending_003E5__2.View.ViewInfo.Name);
						buffer[1] = ("操作类型", _003CfrontPending_003E5__2.PendingType);
						instance.Info((ELogModule)197, (ELogAuthor)10, "[ProcessViewPending]执行已缓存的界面操作", (ReadOnlySpan<(string, object)>)buffer);
						switch (_003CfrontPending_003E5__2.PendingType)
						{
						case EViewPendingType.Open:
							break;
						case EViewPendingType.Close:
							goto IL_0166;
						case EViewPendingType.CloseSilently:
							goto IL_01d5;
						default:
							goto end_IL_000f;
						}
						val2 = uiViewPlotContainer.OpenViewAsync(_003CfrontPending_003E5__2.View).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessViewPending_003Ed__13>(ref val2, ref this);
							return;
						}
						goto IL_0159;
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0159;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cc;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_023f;
					}
					IL_0159:
					val2.GetResult();
					break;
					IL_01d5:
					uiViewPlotContainer.Lock();
					val3 = uiViewPlotContainer.CloseViewInternal(_003CfrontPending_003E5__2.View, null);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessViewPending_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_023f;
					IL_01cc:
					val.GetResult();
					break;
					IL_023f:
					val.GetResult();
					uiViewPlotContainer.Unlock();
					break;
					IL_0166:
					val3 = uiViewPlotContainer.CloseViewAsync(_003CfrontPending_003E5__2.View);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessViewPending_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_01cc;
					end_IL_000f:
					break;
				}
				_003CfrontPending_003E5__2.ExecutePromise?.SetResult(true);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfrontPending_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfrontPending_003E5__2 = null;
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

	private readonly Stack<UiViewBase>? Stack;

	private CustomPromise? LockOperationPromise;

	private bool Operating;

	private readonly List<UiViewPending> ViewPendingList = new List<UiViewPending>();

	private bool IsLock => Operating;

	private void PushView(UiViewBase view)
	{
		Stack.Push(view);
	}

	private UiViewBase? PopView()
	{
		UiViewBase uiViewBase = Stack.Pop();
		if (uiViewBase == null)
		{
			Log.Instance.Error((ELogModule)197, (ELogAuthor)10, "PlotContainer_PopView 出栈失败", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return uiViewBase;
	}

	private bool DeleteView(UiViewBase view)
	{
		bool flag = Stack.Delete(view);
		if (!flag)
		{
			Log.Instance.Error((ELogModule)197, (ELogAuthor)10, "PlotContainer_DeleteView删除界面不在栈内", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
		}
		return flag;
	}

	public UiViewPlotContainer(Stack<UiViewBase> stack)
	{
		Stack = stack;
	}

	private void Lock()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		Operating = true;
		LockOperationPromise = new CustomPromise();
	}

	private void Unlock(bool needHandlePending = true)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Operating = false;
		CustomPromise? lockOperationPromise = LockOperationPromise;
		if (lockOperationPromise != null)
		{
			lockOperationPromise.SetResult();
		}
		LockOperationPromise = null;
		if (needHandlePending)
		{
			ProcessViewPending();
		}
	}

	private UiViewPending AddPendingView(UiViewBase view, EViewPendingType type)
	{
		UiViewPending uiViewPending = new UiViewPending(view, type);
		if (ViewPendingList.Count > 0)
		{
			UiViewPending uiViewPending2 = ViewPendingList[ViewPendingList.Count - 1];
			if (uiViewPending2.Equal(uiViewPending))
			{
				Log.Instance.Warn((ELogModule)197, (ELogAuthor)10, "界面缓存操做重复", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
				uiViewPending.ExecutePromise?.SetResult(true);
				return uiViewPending;
			}
			if (uiViewPending2.IsPairWith(uiViewPending))
			{
				ViewPendingList.RemoveAt(ViewPendingList.Count - 1);
				UiManager.Instance.RemoveView(view.GetViewId());
				Log.Instance.Warn((ELogModule)197, (ELogAuthor)10, "界面缓存操作成对, 自动移除上一个", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
				uiViewPending.ExecutePromise?.SetResult(true);
				return uiViewPending;
			}
		}
		ViewPendingList.Add(uiViewPending);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("界面", view.ViewInfo.Name);
		buffer[1] = ("操作类型", type);
		instance.Info((ELogModule)197, (ELogAuthor)10, "缓存界面操作", (ReadOnlySpan<(string, object)>)buffer);
		return uiViewPending;
	}

	[AsyncStateMachine(typeof(_003CProcessViewPending_003Ed__13))]
	private UniTask ProcessViewPending()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CProcessViewPending_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProcessViewPending_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenStackViewAsync_003Ed__14))]
	private UniTask OpenStackViewAsync(UiViewBase view, UiViewBase? lastView)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenStackViewAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.view = view;
		obj.lastView = lastView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenStackViewAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseViewInternal_003Ed__15))]
	private UniTask CloseViewInternal(UiViewBase view, UiViewBase? nextView)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewInternal_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj.nextView = nextView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewInternal_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenViewAsync_003Ed__16))]
	public override UniTask<bool> OpenViewAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenViewAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenViewAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreOpenViewAsync_003Ed__17))]
	public override UniTask PreOpenViewAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreOpenViewAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreOpenViewAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenViewAfterPreOpenedAsync_003Ed__18))]
	public override UniTask OpenViewAfterPreOpenedAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenViewAfterPreOpenedAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenViewAfterPreOpenedAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseViewAsync_003Ed__19))]
	public override UniTask CloseViewAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void ClearContainer(bool isSeamlessTravel)
	{
		List<UiViewBase> list = new List<UiViewBase>();
		for (int num = ViewPendingList.Count - 1; num >= 0; num--)
		{
			UiViewBase view = ViewPendingList[num].View;
			view.IsExistInLeaveLevel = true;
			if (!view.ViewInfo.IsPermanent)
			{
				view.OpenPromise?.SetResult(false);
				UiManager.Instance.RemoveView(view.GetViewId());
				ViewPendingList.RemoveAt(ViewPendingList.Count - 1);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Name", view.GetType().Name);
				buffer[1] = ("ComponentId", view.ComponentId);
				instance.Info((ELogModule)197, (ELogAuthor)10, "[Clear] 清理缓存的界面数据", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		list.Clear();
		foreach (UiViewBase item in Stack)
		{
			item.IsExistInLeaveLevel = true;
			if (!item.ViewInfo.IsPermanent && (!isSeamlessTravel || !UiModel.Instance.SeamlessStackWhileList.Contains(item.ViewInfo.Name)))
			{
				TryCatchViewDestroyCompatible(item);
				list.Add(item);
			}
		}
		foreach (UiViewBase item2 in list)
		{
			DeleteView(item2);
		}
		Log.Instance.Info((ELogModule)197, (ELogAuthor)10, "ClearContainer 清栈", default(ReadOnlySpan<(string, object)>));
	}
}
