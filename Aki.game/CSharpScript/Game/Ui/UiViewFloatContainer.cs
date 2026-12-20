using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiViewFloatContainer : UiViewContainer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckInHandle_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiViewFloatContainer _003C_003E4__this;

		public string area;

		public EUiViewName name;

		public int? viewId;

		public bool onlyShowInMain;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewFloatContainer uiViewFloatContainer = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ad;
				}
				uiViewFloatContainer.ShowViewMap.TryGetValue(area, out UiViewBase value);
				if (value == null)
				{
					result = false;
				}
				else
				{
					if (uiViewFloatContainer.CheckView(value, name, viewId))
					{
						val = uiViewFloatContainer.CloseView(area, value).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckInHandle_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_00ad;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00ad:
				if (val.GetResult())
				{
					if (uiViewFloatContainer.InStaggeredState(onlyShowInMain))
					{
						uiViewFloatContainer.HideViewMap.TryGetValue(area, out UiViewBase value2);
						if (value2 != null && value2.GetViewId() == viewId)
						{
							uiViewFloatContainer.HideViewMap.Remove(area);
						}
						else
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("区域", area);
							buffer[1] = ("界面", name);
							instance.Warn((ELogModule)171, (ELogAuthor)10, "[HideViewMap.delete]可能存在同个界面执行多次关闭,业务需要关注", (ReadOnlySpan<(string, object)>)buffer);
						}
					}
					else
					{
						uiViewFloatContainer.ShowViewMap.TryGetValue(area, out UiViewBase value3);
						if (value3 != null && value3.GetViewId() == viewId)
						{
							uiViewFloatContainer.HandleNextViewFromQueue(area);
						}
						else
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
							buffer2[0] = ("区域", area);
							buffer2[1] = ("界面", name);
							instance2.Warn((ELogModule)171, (ELogAuthor)10, "[HandleNextViewFromQueue]可能存在同个界面执行多次关闭,业务需要关注", (ReadOnlySpan<(string, object)>)buffer2);
						}
					}
				}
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
	private struct _003CCloseView_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiViewFloatContainer _003C_003E4__this;

		public UiViewBase view;

		public string area;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewFloatContainer uiViewFloatContainer = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = uiViewFloatContainer.CloseViewImplementAsync(view).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseView_003Ed__9>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					result = false;
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("区域", area);
					buffer[1] = ("当前界面", view.ViewInfo.Name);
					instance.Info((ELogModule)171, (ELogAuthor)10, "界面关闭成功,显示中关闭", (ReadOnlySpan<(string, object)>)buffer);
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
	private struct _003CCloseViewAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase view;

		public UiViewFloatContainer _003C_003E4__this;

		private EUiViewName _003Cname_003E5__2;

		private string _003Carea_003E5__3;

		private int? _003CviewId_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewFloatContainer uiViewFloatContainer = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0191;
				}
				_003Cname_003E5__2 = view.ViewInfo.Name;
				Nullable uiFloatConfig = UiViewConfig.Instance.GetUiFloatConfig(_003Cname_003E5__2);
				object value;
				UiFloatConfig val2;
				if (!uiFloatConfig.HasValue)
				{
					value = null;
				}
				else
				{
					val2 = uiFloatConfig.GetValueOrDefault();
					value = val2.Area;
				}
				string text;
				if (!string.IsNullOrEmpty((string?)value))
				{
					val2 = uiFloatConfig.Value;
					text = val2.Area;
				}
				else
				{
					text = _003Cname_003E5__2.ToString();
				}
				_003Carea_003E5__3 = text;
				if (!view.IsDestroyByClear)
				{
					_003CviewId_003E5__4 = view.GetViewId();
					string area = _003Carea_003E5__3;
					val2 = uiFloatConfig.Value;
					val = uiViewFloatContainer.CheckInHandle(area, val2.OnlyShowInMain, _003Cname_003E5__2, _003CviewId_003E5__4).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseViewAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0191;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("区域", _003Carea_003E5__3);
				buffer[1] = ("当前界面", _003Cname_003E5__2);
				instance.Info((ELogModule)171, (ELogAuthor)10, "界面无需再次关闭", (ReadOnlySpan<(string, object)>)buffer);
				goto end_IL_000e;
				IL_0191:
				if (!val.GetResult() && !uiViewFloatContainer.CheckInHide(_003Carea_003E5__3, _003Cname_003E5__2, _003CviewId_003E5__4))
				{
					if (uiViewFloatContainer.FloatQueueMap.ContainsKey(_003Carea_003E5__3) && uiViewFloatContainer.FloatQueueMap[_003Carea_003E5__3].Delete(_003Cname_003E5__2, _003CviewId_003E5__4))
					{
						CustomPromise? closePromise = view.ClosePromise;
						if (closePromise != null)
						{
							closePromise.SetResult();
						}
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("区域", _003Carea_003E5__3);
						buffer2[1] = ("当前界面", _003Cname_003E5__2);
						instance2.Info((ELogModule)171, (ELogAuthor)10, "界面关闭成功,队列中关闭", (ReadOnlySpan<(string, object)>)buffer2);
						EventSystem.Instance.Emit(EEventName.FloatQueueCloseView, _003Cname_003E5__2, _003CviewId_003E5__4.Value);
					}
					else
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("区域", _003Carea_003E5__3);
						buffer3[1] = ("当前界面", _003Cname_003E5__2);
						instance3.Error((ELogModule)171, (ELogAuthor)10, "界面关闭失败", (ReadOnlySpan<(string, object)>)buffer3);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cname_003E5__2 = default;
				_003Carea_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cname_003E5__2 = default;
			_003Carea_003E5__3 = null;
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
	private struct _003COpenViewAfterPreOpenedAsync_003Ed__25 : IAsyncStateMachine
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
				instance.Error((ELogModule)17, (ELogAuthor)16, "此类型容器不支持预打开界面", (ReadOnlySpan<(string, object)>)buffer);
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
	private struct _003COpenViewAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiViewBase view;

		public UiViewFloatContainer _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewFloatContainer uiViewFloatContainer = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c5;
				}
				Nullable uiFloatConfig = UiViewConfig.Instance.GetUiFloatConfig(view.ViewInfo.Name);
				if (!uiFloatConfig.HasValue)
				{
					result = false;
				}
				else
				{
					if (!uiViewFloatContainer.PushToFloatQueue(uiFloatConfig.Value, view))
					{
						uiViewFloatContainer.RefreshParentUiItem(view);
						UniTask val2 = uiViewFloatContainer.OpenViewImplementAsync(view);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenViewAsync_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_00c5;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00c5:
				val.GetResult();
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
	private struct _003CPreOpenViewAsync_003Ed__24 : IAsyncStateMachine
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
				instance.Error((ELogModule)17, (ELogAuthor)16, "此类型容器不支持预打开界面", (ReadOnlySpan<(string, object)>)buffer);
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

	private readonly Dictionary<string, FloatViewQueue> FloatQueueMap = new Dictionary<string, FloatViewQueue>();

	private readonly Dictionary<string, UiViewBase> ShowViewMap = new Dictionary<string, UiViewBase>();

	private readonly Dictionary<string, UiViewBase> HideViewMap = new Dictionary<string, UiViewBase>();

	public UiViewFloatContainer(Dictionary<string, FloatViewQueue> floatQueueMap, Dictionary<string, UiViewBase> showViewMap, Dictionary<string, UiViewBase> hideViewMap)
	{
		FloatQueueMap = floatQueueMap;
		ShowViewMap = showViewMap;
		HideViewMap = hideViewMap;
	}

	[AsyncStateMachine(typeof(_003COpenViewAsync_003Ed__4))]
	public override UniTask<bool> OpenViewAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenViewAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenViewAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseViewAsync_003Ed__5))]
	public override UniTask CloseViewAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckInHandle_003Ed__6))]
	private UniTask<bool> CheckInHandle(string area, bool onlyShowInMain, EUiViewName name, int? viewId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckInHandle_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.area = area;
		obj.onlyShowInMain = onlyShowInMain;
		obj.name = name;
		obj.viewId = viewId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckInHandle_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckInHide(string area, EUiViewName name, int? viewId)
	{
		HideViewMap.TryGetValue(area, out UiViewBase value);
		if (value == null)
		{
			return false;
		}
		if (!CheckView(value, name, viewId))
		{
			return false;
		}
		value.Destroy();
		HideViewMap.Remove(area);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("区域", area);
		buffer[1] = ("当前界面", name);
		instance.Info((ELogModule)171, (ELogAuthor)10, "界面关闭成功,隐藏中关闭", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	private bool CheckView(UiViewBase view, EUiViewName name, int? viewId)
	{
		if (view.ViewInfo.Name != name || (viewId.HasValue && view.GetViewId() != viewId.Value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("view.Info.Name", view.ViewInfo.Name);
			buffer[1] = ("name", name);
			buffer[2] = ("view.GetViewId()", view.GetViewId());
			buffer[3] = ("viewId", viewId);
			instance.Error((ELogModule)171, (ELogAuthor)10, "界面检查失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CCloseView_003Ed__9))]
	private UniTask<bool> CloseView(string area, UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseView_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.area = area;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseView_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool InStaggeredState(bool onlyShowInMain)
	{
		if (onlyShowInMain)
		{
			return !UiModel.Instance.IsInMainView;
		}
		return false;
	}

	private bool NeedWaitNormalQueue(UiFloatConfig config)
	{
		if (config.IsWaitNormal && UiModel.Instance.InNormalQueue)
		{
			return true;
		}
		return false;
	}

	private void HandleNextViewFromQueue(string areaType)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		UiViewBase nextViewFromQueue = GetNextViewFromQueue(areaType);
		if (nextViewFromQueue != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("区域", areaType);
			buffer[1] = ("界面", nextViewFromQueue.ViewInfo.Name);
			instance.Info((ELogModule)171, (ELogAuthor)10, "从队列中获取要显示的界面", (ReadOnlySpan<(string, object)>)buffer);
			RefreshParentUiItem(nextViewFromQueue);
			OpenViewImplementAsync(nextViewFromQueue);
		}
	}

	private UiViewBase GetNextViewFromQueue(string areaType)
	{
		if (!FloatQueueMap.TryGetValue(areaType, out FloatViewQueue value))
		{
			ShowViewMap.Remove(areaType);
			return null;
		}
		IUiViewBase uiViewBase = value.Pop(UiModel.Instance.IsInMainView);
		if (uiViewBase == null)
		{
			ShowViewMap.Remove(areaType);
			return null;
		}
		if (value.Size <= 0)
		{
			FloatQueueMap.Remove(areaType);
		}
		ShowViewMap[areaType] = uiViewBase.ViewBase;
		return uiViewBase.ViewBase;
	}

	private bool PushToFloatQueue(UiFloatConfig config, UiViewBase view)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		string text = (StringUtils.IsEmpty(config.Area) ? view.ViewInfo.Name.ToString() : config.Area);
		if (ShowViewMap.ContainsKey(text) || InStaggeredState(config.OnlyShowInMain) || NeedWaitNormalQueue(config))
		{
			if (!FloatQueueMap.TryGetValue(text, out FloatViewQueue value))
			{
				value = new FloatViewQueue();
				FloatQueueMap[text] = value;
			}
			value.Push(view, config.Priority, config.OnlyShowInMain);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("区域", text);
			buffer[1] = ("界面", view.ViewInfo.Name);
			instance.Info((ELogModule)171, (ELogAuthor)10, "界面添加到区域队列中", (ReadOnlySpan<(string, object)>)buffer);
			return true;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("区域", text);
		buffer2[1] = ("界面", view.ViewInfo.Name);
		instance2.Info((ELogModule)171, (ELogAuthor)10, "界面直接在区域中显示", (ReadOnlySpan<(string, object)>)buffer2);
		ShowViewMap[text] = view;
		return false;
	}

	public override void ClearContainer(bool clearPermanent = false)
	{
		List<UiViewBase> list = new List<UiViewBase>();
		foreach (FloatViewQueue value3 in FloatQueueMap.Values)
		{
			value3.Clear(list);
		}
		List<string> list2 = new List<string>();
		foreach (KeyValuePair<string, UiViewBase> item in ShowViewMap)
		{
			UiViewBase value = item.Value;
			value.IsExistInLeaveLevel = true;
			if (!value.ViewInfo.IsPermanent)
			{
				TryCatchViewDestroyCompatible(value);
				list2.Add(item.Key);
			}
		}
		foreach (string item2 in list2)
		{
			ShowViewMap.Remove(item2);
		}
		list2.Clear();
		foreach (KeyValuePair<string, UiViewBase> item3 in HideViewMap)
		{
			UiViewBase value2 = item3.Value;
			value2.IsExistInLeaveLevel = true;
			if (!value2.ViewInfo.IsPermanent)
			{
				TryCatchViewDestroyCompatible(value2);
				list2.Add(item3.Key);
			}
		}
		foreach (string item4 in list2)
		{
			HideViewMap.Remove(item4);
		}
		foreach (UiViewBase item5 in list)
		{
			item5.OpenPromise?.SetResult(false);
		}
	}

	public void ShowFloatTips()
	{
		Log.Instance.Info((ELogModule)171, (ELogAuthor)10, "主界面显示", default(ReadOnlySpan<(string, object)>));
		RevertHideToShow();
		RevertFloatQueueToShow();
	}

	public void HideFloatTips()
	{
		Log.Instance.Info((ELogModule)171, (ELogAuthor)10, "主界面隐藏", default(ReadOnlySpan<(string, object)>));
		RevertShowToHide();
	}

	public void StartWaitingNormalView()
	{
		foreach (string item in new List<string>(FloatQueueMap.Keys))
		{
			if (!ShowViewMap.ContainsKey(item))
			{
				HandleNextViewFromQueue(item);
			}
		}
	}

	private void RevertHideToShow()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		foreach (string item in new List<string>(HideViewMap.Keys))
		{
			HideViewMap.TryGetValue(item, out UiViewBase value);
			HideViewMap.Remove(item);
			ShowViewMap.TryGetValue(item, out UiViewBase value2);
			ShowViewMap[item] = value;
			SetViewActive(value, bActive: true);
			if (value2 != null)
			{
				CloseView(item, value2);
			}
		}
	}

	private void RevertFloatQueueToShow()
	{
		foreach (string item in new List<string>(FloatQueueMap.Keys))
		{
			ShowViewMap.TryGetValue(item, out UiViewBase value);
			if (value == null)
			{
				HandleNextViewFromQueue(item);
			}
		}
	}

	private void RevertShowToHide()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		foreach (string item in new List<string>(ShowViewMap.Keys))
		{
			ShowViewMap.TryGetValue(item, out UiViewBase value);
			UiFloatConfig value2 = UiViewConfig.Instance.GetUiFloatConfig(value.ViewInfo.Name).Value;
			if (InStaggeredState(value2.OnlyShowInMain))
			{
				HideViewMap[item] = value;
				ShowViewMap.Remove(item);
				HandleNextViewFromQueue(item);
				SetViewActive(value, bActive: false);
			}
		}
	}

	private void SetViewActive(UiViewBase view, bool bActive)
	{
		if (view.OpenPromise != null && view.OpenPromise.IsPending)
		{
			view.SetLoadingFinishOperation(() =>
			{
				HandleAsyncViewSequence(view, bActive);
			});
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("view", view.ViewInfo.Name);
			buffer[1] = ("bActive", bActive);
			instance.Info((ELogModule)171, (ELogAuthor)10, "界面在打开中", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			HandleAsyncViewSequence(view, bActive);
		}
	}

	private void HandleAsyncViewSequence(UiViewBase view, bool bActive)
	{
		if (bActive)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("view", view.ViewInfo.Name);
			buffer[1] = ("bActive", bActive);
			instance.Info((ELogModule)171, (ELogAuthor)10, "界面唤醒界面动画", (ReadOnlySpan<(string, object)>)buffer);
			view.SetActive(visibility: true);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("view", view.ViewInfo.Name);
			buffer2[1] = ("bActive", bActive);
			instance2.Info((ELogModule)171, (ELogAuthor)10, "界面暂停界面动画", (ReadOnlySpan<(string, object)>)buffer2);
			view.SetActive(visibility: false);
		}
	}

	[AsyncStateMachine(typeof(_003CPreOpenViewAsync_003Ed__24))]
	public override UniTask PreOpenViewAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreOpenViewAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreOpenViewAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenViewAfterPreOpenedAsync_003Ed__25))]
	public override UniTask OpenViewAfterPreOpenedAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenViewAfterPreOpenedAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenViewAfterPreOpenedAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshByPureModeChanged()
	{
		foreach (UiViewBase value in ShowViewMap.Values)
		{
			RefreshParentUiItem(value);
		}
		foreach (UiViewBase value2 in HideViewMap.Values)
		{
			RefreshParentUiItem(value2);
		}
	}

	public void RefreshParentUiItem(UiViewBase view)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiFloatConfig = UiViewConfig.Instance.GetUiFloatConfig(view.ViewInfo.Name);
		if (!uiFloatConfig.HasValue)
		{
			return;
		}
		UiFloatConfig value = uiFloatConfig.Value;
		if (value.OnlyShowInMain)
		{
			UUIItem val = null;
			value = uiFloatConfig.Value;
			if (value.HideInPureMode && BattleUiModel.Instance.PureModeData != null && BattleUiModel.Instance.PureModeData.IsOpen)
			{
				val = UiLayer.Instance.GetPureModeFloatUnit(ELayerType.BattleFloat);
			}
			else
			{
				UiLayer instance = UiLayer.Instance;
				value = uiFloatConfig.Value;
				val = instance.GetFloatUnit(ELayerType.BattleFloat, value.RootItemIndex);
			}
			if (val != null)
			{
				view.SetParentUiItem(val);
			}
		}
	}
}
