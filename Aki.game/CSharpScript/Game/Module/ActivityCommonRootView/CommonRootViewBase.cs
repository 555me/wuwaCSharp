using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ActivityCommonRootView;

public abstract class CommonRootViewBase<TViewModel>(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), ICommonRootViewBase where TViewModel : ICommonRootViewModel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CCloseCurChildView_003Eb__25_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> commonRootViewBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = commonRootViewBase.CloseCurChildViewInternalAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CCloseCurChildView_003Eb__25_0_003Ed>(ref val, ref this);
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
	private struct _003C_003CCloseCurChildViewIfNotKeep_003Eb__27_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> commonRootViewBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0080;
				}
				CommonChildViewBase commonChildViewBase = commonRootViewBase.ChildViewStack.Peek();
				if (commonChildViewBase != null && !commonChildViewBase.ShouldKeepInStack)
				{
					val = commonRootViewBase.CloseCurChildViewInternalAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CCloseCurChildViewIfNotKeep_003Eb__27_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_0080;
				}
				goto end_IL_000e;
				IL_0080:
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CCloseCurChildViewAsync_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass26_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0021: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass26_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = obj._003C_003E4__this.CloseCurChildViewInternalAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CCloseCurChildViewAsync_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result = val.GetResult();
					obj.closed = result;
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

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		public bool closed;

		[AsyncStateMachine(typeof(CommonRootViewBase<>._003C_003Ec__DisplayClass26_0._003C_003CCloseCurChildViewAsync_003Eb__0_003Ed))]
		internal UniTask _003CCloseCurChildViewAsync_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CCloseCurChildViewAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CCloseCurChildViewAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseCurChildViewAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		private _003C_003Ec__DisplayClass26_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> commonRootViewBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass26_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.closed = false;
					UniTask val = commonRootViewBase.RunAsyncTask(new UiAsyncTask("CommonRootViewBase", [AsyncStateMachine(typeof(CommonRootViewBase<>._003C_003Ec__DisplayClass26_0._003C_003CCloseCurChildViewAsync_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass26_0._003C_003CCloseCurChildViewAsync_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass26_0._003C_003CCloseCurChildViewAsync_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseCurChildViewAsync_003Ed__26>(ref val2, ref this);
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
				result = _003C_003E8__1.closed;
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
	private struct _003CCloseCurChildViewInternalAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		public bool notifyShowDone;

		private CommonChildViewBase _003CcurView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				}
				if (CS_0024_003C_003E8__locals7.ChildViewStack.Size >= 2)
				{
					CS_0024_003C_003E8__locals7.ViewMask.SetMask("CommonCloseChildView", value: true);
					CommonChildViewBase commonChildViewBase = CS_0024_003C_003E8__locals7.ChildViewStack.Pop();
					_003CcurView_003E5__2 = CS_0024_003C_003E8__locals7.ChildViewStack.Peek();
					CS_0024_003C_003E8__locals7.OnChildViewSwitch(commonChildViewBase, _003CcurView_003E5__2);
					UniTask val2 = UniTaskExtensions.ContinueWith<(bool, bool)>(UniTask.WhenAll<bool, bool>(commonChildViewBase.DestroyAsync(), _003CcurView_003E5__2.ShowAsync()), (Action<(bool, bool)>)(((bool, bool) _) =>
					{
						CS_0024_003C_003E8__locals7.ViewMask.SetMask("CommonCloseChildView", value: false);
					}));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseCurChildViewInternalAsync_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00dd;
				}
				result = false;
				goto end_IL_000e;
				IL_00dd:
				val.GetResult();
				if (notifyShowDone)
				{
					CS_0024_003C_003E8__locals7.NotifyChildViewShowDone(_003CcurView_003E5__2);
				}
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcurView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcurView_003E5__2 = null;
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
	private struct _003CCreateChildViewAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<CommonChildViewBase> _003C_003Et__builder;

		public ECommonChildViewName viewName;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		public object param;

		private CommonChildViewBase _003CchildView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> commonRootViewBase = _003C_003E4__this;
			CommonChildViewBase result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0131;
				}
				(Func<CommonChildViewBase>, string)? tuple = CommonChildViewRegistry.TryGetCreateInfo(viewName);
				if (tuple.HasValue)
				{
					_003CchildView_003E5__2 = tuple.Value.Item1();
					_003CchildView_003E5__2.ViewModel = commonRootViewBase.ViewModel;
					_003CchildView_003E5__2.RootView = commonRootViewBase;
					_003CchildView_003E5__2.ViewName = viewName;
					_003CchildView_003E5__2.OpenParam = param;
					UniTask val2 = _003CchildView_003E5__2.CreateByResourceIdAsync(tuple.Value.Item2, commonRootViewBase.ContentItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateChildViewAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0131;
				}
				Log.Instance.Error((ELogModule)40, (ELogAuthor)79, "[CommonRootViewBase] 中央注册表未找到该子页面，请在 CommonChildViewRegistry 登记", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
				result = null;
				goto end_IL_000e;
				IL_0131:
				val.GetResult();
				result = _003CchildView_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CchildView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CchildView_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		private Awaiter<CommonChildViewBase?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> commonRootViewBase = _003C_003E4__this;
			try
			{
				Awaiter<CommonChildViewBase> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d5;
				}
				commonRootViewBase.OnRegisterContentItem();
				if (!commonRootViewBase.DefaultChildViewName.HasValue)
				{
					Log.Instance.Error((ELogModule)40, (ELogAuthor)79, "[CommonRootViewBase] 未注册默认子页面 DefaultChildViewName", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (commonRootViewBase.ContentItem != null)
					{
						val = commonRootViewBase.CreateChildViewAsync(commonRootViewBase.DefaultChildViewName.Value).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<CommonChildViewBase>, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_00d5;
					}
					Log.Instance.Error((ELogModule)40, (ELogAuthor)79, "[CommonRootViewBase] 未注册子页面容器节点 ContentItem", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_00d5:
				CommonChildViewBase result = val.GetResult();
				if (result != null)
				{
					commonRootViewBase.ChildViewStack.Push(result);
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
	private struct _003COnDestroyAsyncImplementImplement_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> commonRootViewBase = _003C_003E4__this;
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
						goto IL_0108;
					}
					List<UniTask> list = new List<UniTask>();
					while (commonRootViewBase.ChildViewStack.Size > 0)
					{
						CommonChildViewBase commonChildViewBase = commonRootViewBase.ChildViewStack.Pop();
						if (commonChildViewBase != null)
						{
							list.Add(UniTask<bool>.op_Implicit(commonChildViewBase.DestroyAsync()));
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__18>(ref val, ref this);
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
				val2 = ((UiViewBase)commonRootViewBase).OnDestroyAsyncImplementImplement();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__18>(ref val, ref this);
					return;
				}
				goto IL_0108;
				IL_0108:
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
	private struct _003COnHideAsyncImplementImplement_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> commonRootViewBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				}
				if (num != 1)
				{
					CommonChildViewBase commonChildViewBase = commonRootViewBase.ChildViewStack.Peek();
					UniTask val2;
					if (commonChildViewBase == null)
					{
						val2 = ((UiViewBase)commonRootViewBase).OnHideAsyncImplementImplement();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_007f;
					}
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						((UiViewBase)commonRootViewBase).OnHideAsyncImplementImplement(),
						UniTask<bool>.op_Implicit(commonChildViewBase.HideAsync())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__17>(ref val, ref this);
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
				goto end_IL_000e;
				IL_007f:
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
	private struct _003COnShowAsyncImplementImplement_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> commonRootViewBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				}
				if (num != 1)
				{
					CommonChildViewBase commonChildViewBase = commonRootViewBase.ChildViewStack.Peek();
					UniTask val2;
					if (commonChildViewBase == null)
					{
						val2 = ((UiViewBase)commonRootViewBase).OnShowAsyncImplementImplement();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_007f;
					}
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						((UiViewBase)commonRootViewBase).OnShowAsyncImplementImplement(),
						UniTask<bool>.op_Implicit(commonChildViewBase.ShowAsync())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__14>(ref val, ref this);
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
				goto end_IL_000e;
				IL_007f:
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
	private struct _003COpenChildViewAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		public ECommonChildViewName viewName;

		public object param;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> commonRootViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CommonRootViewBase<TViewModel> commonRootViewBase2 = _003C_003E4__this;
					ECommonChildViewName viewName = this.viewName;
					object param = this.param;
					UniTask val = commonRootViewBase.RunAsyncTask(new UiAsyncTask("CommonRootViewBase", () =>
					{
						//IL_0012: Unknown result type (might be due to invalid IL or missing references)
						return commonRootViewBase2.OpenChildViewInternalAsync(viewName, param);
					}));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenChildViewAsync_003Ed__21>(ref val2, ref this);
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
	private struct _003COpenChildViewInternalAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		public ECommonChildViewName viewName;

		public object param;

		private CommonChildViewBase _003CcurView_003E5__2;

		private bool _003Cswitched_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<CommonChildViewBase?> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_040b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_036e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0373: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> CS_0024_003C_003E8__locals21 = _003C_003E4__this;
			try
			{
				Awaiter<CommonChildViewBase> val3;
				Awaiter<bool> val2;
				Awaiter val;
				CommonChildViewBase commonChildViewBase;
				UniTask val4;
				CommonChildViewBase result;
				switch (num)
				{
				default:
				{
					bool flag = false;
					IEnumerator<CommonChildViewBase> enumerator = CS_0024_003C_003E8__locals21.ChildViewStack.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							CommonChildViewBase current = enumerator.Current;
							if (current.ViewName == viewName)
							{
								flag = true;
								current.OpenParam = param;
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
					if (flag)
					{
						_003Cswitched_003E5__3 = CS_0024_003C_003E8__locals21.ChildViewStack.Peek().ViewName != viewName;
						goto IL_0137;
					}
					CS_0024_003C_003E8__locals21.ViewMask.SetMask("CommonOpenChildView", value: true);
					val3 = CS_0024_003C_003E8__locals21.CreateChildViewAsync(viewName, param).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<CommonChildViewBase>, _003COpenChildViewInternalAsync_003Ed__23>(ref val3, ref this);
						return;
					}
					goto IL_0242;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012e;
				case 1:
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0242;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0304;
				case 3:
					val = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03c8;
				case 4:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012e:
					if (val2.GetResult())
					{
						goto IL_0137;
					}
					goto IL_0177;
					IL_0177:
					commonChildViewBase = CS_0024_003C_003E8__locals21.ChildViewStack.Peek();
					if (commonChildViewBase != null && commonChildViewBase.ViewName == viewName)
					{
						commonChildViewBase.OnReopen();
						if (_003Cswitched_003E5__3)
						{
							CS_0024_003C_003E8__locals21.NotifyChildViewShowDone(commonChildViewBase);
						}
					}
					goto end_IL_000e;
					IL_0137:
					if (CS_0024_003C_003E8__locals21.ChildViewStack.Size > 1 && CS_0024_003C_003E8__locals21.ChildViewStack.Peek().ViewName != viewName)
					{
						val2 = CS_0024_003C_003E8__locals21.CloseCurChildViewInternalAsync(notifyShowDone: false).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenChildViewInternalAsync_003Ed__23>(ref val2, ref this);
							return;
						}
						goto IL_012e;
					}
					goto IL_0177;
					IL_03c8:
					val.GetResult();
					val4 = CS_0024_003C_003E8__locals21.RemoveNotKeepChildViewsAsync();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenChildViewInternalAsync_003Ed__23>(ref val, ref this);
						return;
					}
					break;
					IL_0242:
					result = val3.GetResult();
					_003CcurView_003E5__2 = result;
					if (_003CcurView_003E5__2 != null && !CS_0024_003C_003E8__locals21.WaitToDestroy && !CS_0024_003C_003E8__locals21.IsDestroyOrDestroying)
					{
						CommonChildViewBase commonChildViewBase2 = CS_0024_003C_003E8__locals21.ChildViewStack.Peek();
						if (commonChildViewBase2 == null)
						{
							CS_0024_003C_003E8__locals21.ChildViewStack.Push(_003CcurView_003E5__2);
							val2 = _003CcurView_003E5__2.ShowAsync().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenChildViewInternalAsync_003Ed__23>(ref val2, ref this);
								return;
							}
							goto IL_0304;
						}
						CS_0024_003C_003E8__locals21.ChildViewStack.Push(_003CcurView_003E5__2);
						CS_0024_003C_003E8__locals21.OnChildViewSwitch(commonChildViewBase2, _003CcurView_003E5__2);
						val4 = UniTaskExtensions.ContinueWith<(bool, bool)>(UniTask.WhenAll<bool, bool>(_003CcurView_003E5__2.ShowAsync(), commonChildViewBase2.HideAsync()), (Action<(bool, bool)>)(((bool, bool) _) =>
						{
							CS_0024_003C_003E8__locals21.ViewMask.SetMask("CommonOpenChildView", value: false);
						}));
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenChildViewInternalAsync_003Ed__23>(ref val, ref this);
							return;
						}
						goto IL_03c8;
					}
					CS_0024_003C_003E8__locals21.ViewMask.SetMask("CommonOpenChildView", value: false);
					goto end_IL_000e;
					IL_0304:
					val2.GetResult();
					CS_0024_003C_003E8__locals21.ViewMask.SetMask("CommonOpenChildView", value: false);
					CS_0024_003C_003E8__locals21.NotifyChildViewShowDone(_003CcurView_003E5__2);
					goto end_IL_000e;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals21.NotifyChildViewShowDone(_003CcurView_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcurView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcurView_003E5__2 = null;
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
	private struct _003CRemoveNotKeepChildViewsAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> commonRootViewBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013b;
				}
				CommonChildViewBase commonChildViewBase = commonRootViewBase.ChildViewStack.Peek();
				List<CommonChildViewBase> list = null;
				IEnumerator<CommonChildViewBase> enumerator = commonRootViewBase.ChildViewStack.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						CommonChildViewBase current = enumerator.Current;
						if (current != commonChildViewBase && !current.ShouldKeepInStack)
						{
							if (list == null)
							{
								list = new List<CommonChildViewBase>();
							}
							list.Add(current);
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
				if (list != null)
				{
					List<UniTask> list2 = new List<UniTask>();
					List<CommonChildViewBase>.Enumerator enumerator2 = list.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							CommonChildViewBase current2 = enumerator2.Current;
							if (commonRootViewBase.ChildViewStack.Size >= 2)
							{
								commonRootViewBase.ChildViewStack.Delete(current2);
								list2.Add(UniTask<bool>.op_Implicit(current2.DestroyAsync()));
								continue;
							}
							break;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRemoveNotKeepChildViewsAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_013b;
				}
				goto end_IL_000e;
				IL_013b:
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
	private struct _003CWaitChildViewSwitchIdleAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonRootViewBase<TViewModel> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected Obj, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRootViewBase<TViewModel> commonRootViewBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTaskCompletionSource completion = new UniTaskCompletionSource();
					UniTaskExtensions.Forget(commonRootViewBase.RunAsyncTask(new UiAsyncTask("CommonRootViewBase", () =>
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						completion.TrySetResult();
						return UniTask.CompletedTask;
					}, () =>
					{
						completion.TrySetResult();
					})));
					UniTask task = completion.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitChildViewSwitchIdleAsync_003Ed__22>(ref val, ref this);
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

	private const string SwitchTaskName = "CommonRootViewBase";

	public TViewModel ViewModel;

	protected UUIItem? ContentItem;

	protected ECommonChildViewName? DefaultChildViewName;

	private readonly Stack<CommonChildViewBase> ChildViewStack = new Stack<CommonChildViewBase>();

	protected UiMask ViewMask = new UiMask();

	protected abstract void OnRegisterViewData();

	protected abstract void OnRegisterDefaultChildView();

	protected abstract void OnRegisterContentItem();

	protected virtual void OnChildViewSwitch(CommonChildViewBase? lastView, CommonChildViewBase curView)
	{
	}

	protected override void OnTick(float delta)
	{
		GetCurChildView()?.OnTick(delta);
	}

	protected override void OnBeforeCreate()
	{
		OnRegisterViewData();
		OnRegisterDefaultChildView();
	}

	[AsyncStateMachine(typeof(CommonRootViewBase<>._003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(CommonRootViewBase<>._003COnShowAsyncImplementImplement_003Ed__14))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnFinishShow()
	{
		base.OnFinishShow();
		NotifyChildViewShowDone(GetCurChildView());
	}

	private void NotifyChildViewShowDone(CommonChildViewBase? childView)
	{
		if (IsShow && childView != null && childView.IsShow && childView.ViewName.HasValue)
		{
			EventSystem.Instance.Emit(EEventName.OnCommonChildViewShowDone, childView.ViewName.Value);
		}
	}

	[AsyncStateMachine(typeof(CommonRootViewBase<>._003COnHideAsyncImplementImplement_003Ed__17))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(CommonRootViewBase<>._003COnDestroyAsyncImplementImplement_003Ed__18))]
	protected override UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplementImplement_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplementImplement_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(CommonRootViewBase<>._003CCreateChildViewAsync_003Ed__19))]
	private UniTask<CommonChildViewBase?> CreateChildViewAsync(ECommonChildViewName viewName, object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateChildViewAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<CommonChildViewBase>.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateChildViewAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenChildView(ECommonChildViewName viewName, object? param = null)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		RunAsyncTask(new UiAsyncTask("CommonRootViewBase", () =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return OpenChildViewInternalAsync(viewName, param);
		}));
	}

	[AsyncStateMachine(typeof(CommonRootViewBase<>._003COpenChildViewAsync_003Ed__21))]
	public UniTask OpenChildViewAsync(ECommonChildViewName viewName, object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenChildViewAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenChildViewAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(CommonRootViewBase<>._003CWaitChildViewSwitchIdleAsync_003Ed__22))]
	protected UniTask WaitChildViewSwitchIdleAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitChildViewSwitchIdleAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitChildViewSwitchIdleAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(CommonRootViewBase<>._003COpenChildViewInternalAsync_003Ed__23))]
	private UniTask OpenChildViewInternalAsync(ECommonChildViewName viewName, object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenChildViewInternalAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenChildViewInternalAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(CommonRootViewBase<>._003CRemoveNotKeepChildViewsAsync_003Ed__24))]
	private UniTask RemoveNotKeepChildViewsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRemoveNotKeepChildViewsAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemoveNotKeepChildViewsAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseCurChildView()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RunAsyncTask(new UiAsyncTask("CommonRootViewBase", [AsyncStateMachine(typeof(CommonRootViewBase<>._003C_003CCloseCurChildView_003Eb__25_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CCloseCurChildView_003Eb__25_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CCloseCurChildView_003Eb__25_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
	}

	[AsyncStateMachine(typeof(CommonRootViewBase<>._003CCloseCurChildViewAsync_003Ed__26))]
	public UniTask<bool> CloseCurChildViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseCurChildViewAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseCurChildViewAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseCurChildViewIfNotKeep()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RunAsyncTask(new UiAsyncTask("CommonRootViewBase", [AsyncStateMachine(typeof(CommonRootViewBase<>._003C_003CCloseCurChildViewIfNotKeep_003Eb__27_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CCloseCurChildViewIfNotKeep_003Eb__27_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CCloseCurChildViewIfNotKeep_003Eb__27_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
	}

	[AsyncStateMachine(typeof(CommonRootViewBase<>._003CCloseCurChildViewInternalAsync_003Ed__28))]
	private UniTask<bool> CloseCurChildViewInternalAsync(bool notifyShowDone = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseCurChildViewInternalAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.notifyShowDone = notifyShowDone;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseCurChildViewInternalAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected CommonChildViewBase? GetCurChildView()
	{
		return ChildViewStack.Peek();
	}

	public void Back()
	{
		if (ChildViewStack.Size > 1)
		{
			CloseCurChildView();
		}
		else
		{
			CloseMe();
		}
	}
}
