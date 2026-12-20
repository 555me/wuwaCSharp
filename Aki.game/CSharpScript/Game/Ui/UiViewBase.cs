using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public abstract class UiViewBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClearAsync_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals6.IsDestroyByClear = true;
					if (CS_0024_003C_003E8__locals6.OpenPromise == null)
					{
						goto IL_0081;
					}
					val = CS_0024_003C_003E8__locals6.OpenPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CClearAsync_003Ed__121>(ref val, ref this);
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
				goto IL_0081;
				IL_0081:
				CS_0024_003C_003E8__locals6.Destroy(() =>
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Name", CS_0024_003C_003E8__locals6.GetType().Name);
					buffer[1] = ("ComponentId", CS_0024_003C_003E8__locals6.ComponentId);
					instance.Info((ELogModule)194, (ELogAuthor)10, "[Clear] 完成销毁的界面", (ReadOnlySpan<(string, object)>)buffer);
				});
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
	private struct _003CCloseMeAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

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
			UiViewBase view = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = UiManager.Instance.CloseViewImplementAsync(view, fromCloseMe: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseMeAsync_003Ed__42>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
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
	private struct _003CHandlePostLoadSceneAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		public bool isSceneLoad;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiViewBase.OnHandlePostLoadSceneAsync(isSceneLoad);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandlePostLoadSceneAsync_003Ed__34>(ref val2, ref this);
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
				uiViewBase.OnHandlePostLoadScene(isSceneLoad);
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
	private struct _003CHandlePreReleaseSceneAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		public bool isSceneRelease;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiViewBase.OnHandlePreReleaseSceneAsync(isSceneRelease);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandlePreReleaseSceneAsync_003Ed__38>(ref val2, ref this);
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
	private struct _003CLoadScene_003Ed__116 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					if (!uiViewBase.WillLoadScene())
					{
						uiViewBase.SkipLoadScene = false;
						val2 = uiViewBase.HandlePostLoadSceneAsync(isSceneLoad: false);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadScene_003Ed__116>(ref val, ref this);
							return;
						}
						goto IL_0088;
					}
					uiViewBase.SceneLoaded = true;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ViewName", uiViewBase.ViewInfo.Name);
					buffer[1] = ("SceneId", uiViewBase.ViewInfo.SceneId);
					instance.Info((ELogModule)17, (ELogAuthor)16, "开始加载UI场景", (ReadOnlySpan<(string, object)>)buffer);
					val2 = UiSceneManager.Instance.LoadScene(uiViewBase.ViewInfo.SceneId, uiViewBase.OnHandleLoadScene);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadScene_003Ed__116>(ref val, ref this);
						return;
					}
					goto IL_017b;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017b;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0088:
					val.GetResult();
					goto end_IL_000e;
					IL_017b:
					val.GetResult();
					val2 = uiViewBase.HandlePostLoadSceneAsync(isSceneLoad: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadScene_003Ed__116>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				EventSystem.Instance.Emit(EEventName.OnUiScenePostLoaded);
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
	private struct _003COnBeforeShowAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiViewBase.OnBeforeShowAsyncImplementImplement();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsync_003Ed__78>(ref val2, ref this);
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
	private struct _003COnBeforeShowAsyncImplement_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						uiViewBase.OnBeforeShowAsync(),
						uiViewBase.LoadScene()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__76>(ref val2, ref this);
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
				CustomPromise? loadScenePromise = uiViewBase.LoadScenePromise;
				if (loadScenePromise != null)
				{
					loadScenePromise.SetResult();
				}
				if (uiViewBase.SceneLoaded && !uiViewBase.SkipRemoveBlackScreen)
				{
					BlackScreenController.Instance.RemoveBlackScreen("Close", uiViewBase.ViewInfo.Name.ToString(), uiViewBase.GetBlackScreenStyleOnOpen());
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
	private struct _003COnCreateAsyncImplementImplement_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private void MoveNext()
		{
			try
			{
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
	private struct _003COnDestroyAsyncImplementImplement_003Ed__90 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		private void MoveNext()
		{
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				uiViewBase.ChildPopView = null;
				uiViewBase.ResetOperationQueue();
				UiManager.Instance.RemoveView(uiViewBase.GetViewId());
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
	private struct _003COnHideAsyncImplementImplement_003Ed__86 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					uiViewBase.CancelPerformanceSeqLimit();
					if (uiViewBase.ViewInfo.IsFullScreen)
					{
						ULGUIBPLibrary.SetIsFullScreenUIRendering((UObject)(object)uiViewBase.GetRootActor(), uiViewBase.LastUiSceneRendering);
					}
					if (!uiViewBase.WaitToDestroy)
					{
						if (uiViewBase.LastHide)
						{
							uiViewBase.LastHide = false;
							uiViewBase.OnBeforePlayCloseSequence();
							val2 = UniTask.WhenAll(new UniTask[2]
							{
								uiViewBase.PlayViewCloseSequenceAsync(),
								uiViewBase.OnPlayingCloseSequenceAsync()
							});
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__86>(ref val, ref this);
								return;
							}
							goto IL_00dd;
						}
						val2 = UniTask.WhenAll(new UniTask[2]
						{
							uiViewBase.PlayViewHideSequenceAsync(),
							uiViewBase.OnPlayingHideSequenceAsync()
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__86>(ref val, ref this);
							return;
						}
						goto IL_015c;
					}
					goto IL_0163;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015c;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_015c:
					val.GetResult();
					goto IL_0163;
					IL_0163:
					val2 = uiViewBase.ReleaseScene();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__86>(ref val, ref this);
						return;
					}
					break;
					IL_00dd:
					val.GetResult();
					goto IL_0163;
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
	private struct _003COnShowAsyncImplementImplement_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						UniTask val;
						if (uiViewBase.FirstShow)
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("ViewName", uiViewBase.ViewInfo.Name);
							buffer[1] = ("SequenceName", uiViewBase.UiViewSequence.StartSequenceName);
							instance.Info((ELogModule)17, (ELogAuthor)16, "播放界面动画Start(开始)", (ReadOnlySpan<(string, object)>)buffer);
							if (uiViewBase.ViewInfo.IsPermanent || !uiViewBase.IsExistInLeaveLevel)
							{
								val = UniTask.WhenAll(new UniTask[2]
								{
									uiViewBase.PlayViewSequenceAsync(uiViewBase.UiViewSequence.StartSequenceName),
									uiViewBase.OnPlayingStartSequenceAsync()
								});
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__80>(ref val2, ref this);
									return;
								}
								goto IL_012f;
							}
							goto IL_0136;
						}
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("ViewName", uiViewBase.ViewInfo.Name);
						buffer2[1] = ("SequenceName", uiViewBase.UiViewSequence.ShowSequenceName);
						instance2.Info((ELogModule)17, (ELogAuthor)16, "播放界面动画Show(开始)", (ReadOnlySpan<(string, object)>)buffer2);
						val = uiViewBase.PlayViewSequenceAsync(uiViewBase.UiViewSequence.ShowSequenceName);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__80>(ref val2, ref this);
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
					goto IL_0239;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_012f;
				IL_012f:
				val2.GetResult();
				goto IL_0136;
				IL_0239:
				uiViewBase.ApplyPerformanceSeqLimit();
				if (uiViewBase.ViewInfo.IsFullScreen)
				{
					ULGUIBPLibrary.SetIsFullScreenUIRendering((UObject)(object)uiViewBase.GetRootActor(), true);
				}
				Log.Instance.Info((ELogModule)17, (ELogAuthor)16, "播放界面动画(结束)", new ReadOnlySpan<(string, object)>(("ViewName", (object)uiViewBase.ViewInfo.Name)));
				goto end_IL_000e;
				IL_0136:
				uiViewBase.OnAfterPlayStartSequence();
				uiViewBase.UiViewSequence?.PlaySequencePurely("AutoLoop");
				uiViewBase.FirstShow = false;
				goto IL_0239;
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
	private struct _003CPlaySequenceAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		public string sequenceName;

		public bool blockClick;

		public bool playReverse;

		public float? playRate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = uiViewBase.UiViewSequence.PlaySequenceAsync(sequenceName, stopPromise, blockClick, playReverse, playRate);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAsync_003Ed__45>(ref val2, ref this);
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
	private struct _003CPlayViewCloseSequenceAsync_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				}
				string closeSequenceName = uiViewBase.UiViewSequence.CloseSequenceName;
				if (closeSequenceName != null)
				{
					UniTask val2 = uiViewBase.PlayViewSequenceAsync(closeSequenceName);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayViewCloseSequenceAsync_003Ed__94>(ref val, ref this);
						return;
					}
					goto IL_0078;
				}
				goto end_IL_000e;
				IL_0078:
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
	private struct _003CPlayViewHideSequenceAsync_003Ed__95 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				}
				string hideSequenceName = uiViewBase.UiViewSequence.HideSequenceName;
				if (hideSequenceName != null)
				{
					UniTask val2 = uiViewBase.PlayViewSequenceAsync(hideSequenceName);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayViewHideSequenceAsync_003Ed__95>(ref val, ref this);
						return;
					}
					goto IL_0078;
				}
				goto end_IL_000e;
				IL_0078:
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
	private struct _003CPlayViewSequenceAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		public string sequenceName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = uiViewBase.PlaySequenceAsync(sequenceName, (uiViewBase.ViewInfo.Type & (ELayerType.Normal | ELayerType.Plot | ELayerType.Pop)) > (ELayerType)0, playReverse: false, uiViewBase.ViewSequencePlayRate);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayViewSequenceAsync_003Ed__52>(ref val2, ref this);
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
	private struct _003CReleaseScene_003Ed__117 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewBase uiViewBase = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					if (!uiViewBase.WillReleaseScene())
					{
						val2 = uiViewBase.HandlePreReleaseSceneAsync(isSceneRelease: false);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReleaseScene_003Ed__117>(ref val, ref this);
							return;
						}
						goto IL_0081;
					}
					uiViewBase.SceneLoaded = false;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ViewName", uiViewBase.ViewInfo.Name);
					buffer[1] = ("SceneId", uiViewBase.ViewInfo.SceneId);
					instance.Info((ELogModule)17, (ELogAuthor)16, "开始释放UI场景", (ReadOnlySpan<(string, object)>)buffer);
					val2 = uiViewBase.HandlePreReleaseSceneAsync(isSceneRelease: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReleaseScene_003Ed__117>(ref val, ref this);
						return;
					}
					goto IL_0160;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0081;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0160;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0081:
					val.GetResult();
					uiViewBase.SkipReleaseScene = false;
					goto end_IL_000e;
					IL_0160:
					val.GetResult();
					val2 = UiSceneManager.Instance.ExitScene();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReleaseScene_003Ed__117>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				uiViewBase.OnHandleReleaseScene();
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

	public readonly UiViewInfo ViewInfo;

	public IUiPopFrameInterface? ChildPopView;

	public UiBehaviorLevelSequence? UiViewSequence;

	protected UiBehaviourUiBlur? UiBlurBehaviour;

	protected UiBehaviourHomeBtn? UiBehaviourHomeBtn;

	protected string? AudioEvent;

	private bool FirstShow = true;

	public bool LastHide;

	protected PlayResult PlayEventResult = new PlayResult();

	private bool LastUiSceneRendering;

	public bool IsPreOpening;

	public bool IsDestroyByClear;

	public bool IsExistInLeaveLevel;

	public CustomPromise<bool>? OpenPromise;

	public CustomPromise? ClosePromise;

	public CustomPromise? ShowPromise;

	public CustomPromise? HidePromise;

	public CustomPromise? LoadScenePromise;

	private bool SkipAnimViewFlow;

	public readonly string MaskTag;

	private readonly Queue<Action> OperationQueue = new Queue<Action>(4);

	public bool SkipLoadScene;

	public bool SkipReleaseScene;

	public bool SceneLoaded;

	public bool SkipRemoveBlackScreen;

	public bool IsQueueView => ViewInfo.SortIndex >= 0;

	protected virtual float? ViewSequencePlayRate => null;

	protected UiViewBase(UiViewInfo viewInfo)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		ViewInfo = viewInfo;
		MaskTag = viewInfo?.Name.ToString() + ComponentId;
		MemoryTag = UiConfig.Instance.GetMemoryTag(viewInfo.Name);
	}

	public override CustomPromise? GetClosePromiseImplement()
	{
		return ClosePromise;
	}

	protected virtual void OnAddEventListener()
	{
	}

	protected virtual void OnRemoveEventListener()
	{
	}

	protected virtual UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual void OnAfterPlayStartSequence()
	{
	}

	protected virtual void OnBeforePlayCloseSequence()
	{
	}

	protected virtual UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual UniTask OnPlayingHideSequenceAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual bool OnCheckIfNeedScene()
	{
		return true;
	}

	protected virtual void OnHandleLoadScene()
	{
	}

	[AsyncStateMachine(typeof(_003CHandlePostLoadSceneAsync_003Ed__34))]
	protected virtual UniTask HandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandlePostLoadSceneAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isSceneLoad = isSceneLoad;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandlePostLoadSceneAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual void OnHandlePostLoadScene(bool isSceneLoad)
	{
	}

	protected virtual void OnHandleReleaseScene()
	{
	}

	[AsyncStateMachine(typeof(_003CHandlePreReleaseSceneAsync_003Ed__38))]
	protected UniTask HandlePreReleaseSceneAsync(bool isSceneRelease)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandlePreReleaseSceneAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isSceneRelease = isSceneRelease;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandlePreReleaseSceneAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual UniTask OnHandlePreReleaseSceneAsync(bool isSceneRelease)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void CloseSelf()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(CloseMeAsync(), (Action<bool>)((bool result) =>
		{
			if (!result)
			{
				Log.Instance.Error((ELogModule)17, (ELogAuthor)16, "[CloseMe]流程执行异常", new ReadOnlySpan<(string, object)>(("ViewName", (object)ViewInfo.Name)));
			}
		}));
	}

	public void CloseMe(Action<bool>? callback = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(CloseMeAsync(), (Action<bool>)((bool result) =>
		{
			if (result)
			{
				callback?.Invoke(obj: true);
			}
			else
			{
				Log.Instance.Error((ELogModule)17, (ELogAuthor)16, "[CloseMe]流程执行异常", new ReadOnlySpan<(string, object)>(("ViewName", (object)ViewInfo.Name)));
				callback?.Invoke(obj: false);
			}
		}));
	}

	[AsyncStateMachine(typeof(_003CCloseMeAsync_003Ed__42))]
	public override UniTask<bool> CloseMeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseMeAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseMeAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int GetViewId()
	{
		return ComponentId;
	}

	protected void PlaySequence(string sequenceName, Action? onStop = null, bool blockClick = false)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(PlaySequenceAsync(sequenceName, blockClick), (Action)(() =>
		{
			onStop?.Invoke();
		}));
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceAsync_003Ed__45))]
	protected UniTask PlaySequenceAsync(string sequenceName, bool blockClick = false, bool playReverse = false, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.blockClick = blockClick;
		obj.playReverse = playReverse;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void PlayOrReplaySequence(string sequenceName, bool blockClick = false, int? playRate = null)
	{
		UiViewSequence.PlayOrReplaySequenceByName(sequenceName, blockClick, playRate);
	}

	protected void SetAudioEvent(string? audioEvent)
	{
		AudioEvent = audioEvent;
	}

	protected virtual void RegisterUiBehavior()
	{
		InitUiViewSequenceBehavior();
		RegisterUiBlur();
		RegisterUiAudio();
		RegisterUiBehaviorHomeBtn();
	}

	private void PlayViewSequence(string sequenceName, Action? onStop = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(PlayViewSequenceAsync(sequenceName), (Action)(() =>
		{
			onStop?.Invoke();
		}));
	}

	[AsyncStateMachine(typeof(_003CPlayViewSequenceAsync_003Ed__52))]
	private UniTask PlayViewSequenceAsync(string sequenceName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayViewSequenceAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayViewSequenceAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PauseCurrentSequence()
	{
		UiViewSequence?.PauseSequence();
	}

	public void ResumeCurrentSequence()
	{
		UiViewSequence?.ResumeSequence();
	}

	private void InitUiViewSequenceBehavior()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		UiViewSequence.SetSequenceName(OpenParam as UiViewData);
		AddUiBehavior(UiViewSequence);
	}

	private void RegisterUiBlur()
	{
		UiBehaviourUiBlur uiBehaviourUiBlur = (UiBlurBehaviour = new UiBehaviourUiBlur());
		uiBehaviourUiBlur.SetCurrentLayer(ViewInfo.Type);
		uiBehaviourUiBlur.SetViewInfo(this);
		AddUiBehavior(uiBehaviourUiBlur);
	}

	private void RegisterUiAudio()
	{
		AddUiBehavior(new UiBehaviorAudio(this));
	}

	private void RegisterUiBehaviorHomeBtn()
	{
		UiBehaviourHomeBtn uiBehaviourHomeBtn = (UiBehaviourHomeBtn = new UiBehaviourHomeBtn());
		uiBehaviourHomeBtn.SetViewInfo(this);
		AddUiBehavior(uiBehaviourHomeBtn);
	}

	public UUIViewAudioEffectComponent? GetUiAudioComponent()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		AActor val = (AActor)((ChildPopView != null) ? ((object)ChildPopView.GetPopViewRootActor()) : ((object)RootActor));
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		UActorComponent componentByClass = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIViewAudioEffectComponent.StaticClass()));
		return (UUIViewAudioEffectComponent?)(object)((componentByClass is UUIViewAudioEffectComponent) ? componentByClass : null);
	}

	public string GetBgm()
	{
		return OnGetBgm();
	}

	public void RefreshUiBlurBehaviour()
	{
		UiBlurBehaviour?.RefreshBlur();
	}

	public bool IsPartialBlurActive()
	{
		return UiBlurBehaviour?.IsCurrentViewPartialBlurActive() ?? false;
	}

	public UUIItem GetBlurRootItem()
	{
		return OnGetBlurRootItem();
	}

	protected virtual UUIItem OnGetBlurRootItem()
	{
		return RootItem;
	}

	public virtual bool GetBgmSwitch()
	{
		return true;
	}

	private UUIItem? GetLayerRoot()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (IsPreOpening)
		{
			return UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pool);
		}
		ELayerType layer = GetLayer();
		switch (layer)
		{
		case ELayerType.Float:
		{
			Nullable uiFloatConfig = UiViewConfig.Instance.GetUiFloatConfig(ViewInfo.Name);
			if (uiFloatConfig.HasValue)
			{
				UiFloatConfig value = uiFloatConfig.Value;
				if (value.OnlyShowInMain)
				{
					UiLayer instance = UiLayer.Instance;
					value = uiFloatConfig.Value;
					return instance.GetFloatUnit(ELayerType.BattleFloat, value.RootItemIndex);
				}
				UiLayer instance2 = UiLayer.Instance;
				value = uiFloatConfig.Value;
				return instance2.GetFloatUnit(ELayerType.Float, value.RootItemIndex);
			}
			break;
		}
		case ELayerType.Loading:
			return UiLayer.Instance.GetFloatUnit(ELayerType.Loading, 0);
		}
		return UiLayer.Instance.GetLayerRootUiItem(layer);
	}

	public void InitRootActorLoadInfo()
	{
		UiViewInfo viewInfo = ViewInfo;
		SetRootActorLoadInfoByPath(viewInfo.UiPath, GetLayerRoot(), viewInfo.SourceType == ESourceType.UiActorPool, viewInfo.IsPermanent);
	}

	protected virtual void OnBeforeCreateImplementImplement()
	{
	}

	protected override void OnBeforeCreateImplement()
	{
		RegisterUiBehavior();
		OnBeforeCreateImplementImplement();
	}

	protected override void OnAfterCreateImplement()
	{
		if (IsExistInLeaveLevel || UiManager.Instance.IsLockOpen)
		{
			Log.Instance.Info((ELogModule)17, (ELogAuthor)10, "场景切换过程中, 设置无缝加载标记", default(ReadOnlySpan<(string, object)>));
			SetViewPermanent();
		}
	}

	private void SetViewPermanent()
	{
		Log.Instance.Info((ELogModule)17, (ELogAuthor)16, "SetViewPermanent", new ReadOnlySpan<(string, object)>(("ViewName", (object)ViewInfo.Name)));
		LguiUtil.Instance.SetActorIsPermanent(GetOriginalActor(), isPermanent: true, hasChild: true);
		ChildPopView?.SetViewPermanent();
	}

	[AsyncStateMachine(typeof(_003COnCreateAsyncImplementImplement_003Ed__72))]
	protected override UniTask OnCreateAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsyncImplementImplement_003Ed__72 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsyncImplementImplement_003Ed__72>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual void OnStartImplementImplement()
	{
	}

	protected override void OnStartImplement()
	{
		SetAudioEvent(ViewInfo.AudioEvent);
		LastUiSceneRendering = ULGUIBPLibrary.GetWorldUISceneRendering((UObject)(object)GetRootActor());
		FirstShow = true;
		EventSystem.Instance.Emit(EEventName.OnViewLoadCompleted, ViewInfo.Name);
		EventSystem.Instance.Emit(EEventName.OnViewDone, ViewInfo.Name, this);
		UiViewSequence.AddSequenceStartEvent(UiViewSequence.StartSequenceName.ToString(), (string arg1) =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			SkipAnimViewFlow = false;
			TimerSystem.Instance.Next((TTimerAction)((float num) =>
			{
				InputDistributeController.Instance.BindActions(ViewInfo.SkipAnimActions, InterruptOpSkipAnim);
			}), (Stat)null, (string)null);
		});
		UiViewSequence.AddSequenceFinishEvent(UiViewSequence.StartSequenceName.ToString(), (string arg1) =>
		{
			InputDistributeController.Instance.UnBindActions(ViewInfo.SkipAnimActions, InterruptOpSkipAnim);
		});
		OnStartImplementImplement();
	}

	protected virtual void OnBeforeShowImplementImplement()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__76))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__76 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__76>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsync_003Ed__78))]
	private UniTask OnBeforeShowAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsync_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsync_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShowImplement()
	{
		OnAddEventListener();
		OnBeforeShowImplementImplement();
		ApplyPerformanceLimit();
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__80))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__80 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__80>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InterruptOpSkipAnim(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification ii)
	{
		if (actionType == InputDistributeDefine.EActionType.Press)
		{
			SkipAnimViewFlow = true;
			if (UiViewSequence.HasSequenceNameInPlaying(UiViewSequence.StartSequenceName.ToString()))
			{
				UiViewSequence.StopSequenceByKey(UiViewSequence.StartSequenceName.ToString(), needEvent: true, toLastFrame: true);
			}
			InputDistributeController.Instance.UnBindActions(ViewInfo.SkipAnimActions, InterruptOpSkipAnim);
		}
	}

	public void TryEmitInterruptOpExitView()
	{
		if (SkipAnimViewFlow)
		{
			Log.Instance.Info((ELogModule)17, (ELogAuthor)38, "跳过界面动画Start流程,关闭界面", new ReadOnlySpan<(string, object)>(("ViewName", (object)ViewInfo.Name)));
			UiNavigationNewController.Instance.HotKeyCloseView();
			SkipAnimViewFlow = false;
		}
	}

	protected override void OnShowAsyncImplementImplementCompatible()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ViewInfo.IsFullScreen)
		{
			ULGUIBPLibrary.SetIsFullScreenUIRendering((UObject)(object)GetRootActor(), true);
		}
		LoadScene();
		if (FirstShow)
		{
			PlayViewSequence(UiViewSequence.StartSequenceName);
			OnAfterPlayStartSequence();
			UiViewSequence?.PlaySequencePurely("AutoLoop");
			FirstShow = false;
		}
		else
		{
			PlayViewSequence(UiViewSequence.ShowSequenceName);
		}
	}

	protected override void OnAfterShowImplement()
	{
		OpenPromise?.SetResult(true);
		CustomPromise? showPromise = ShowPromise;
		if (showPromise != null)
		{
			showPromise.SetResult();
		}
		HandleAllLoadingFinishOperation();
		EventSystem.Instance.Emit(EEventName.OnViewShow, ViewInfo.Name, this);
		Log.Instance.Info((ELogModule)17, (ELogAuthor)96, "界面显示完成", new ReadOnlySpan<(string, object)>(("ViewName", (object)ViewInfo.Name)));
	}

	protected override void HandleCacheShowActionFailIfIsPair()
	{
		if (FirstShow)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ViewName", ViewInfo.Name);
			buffer[1] = ("ComponentId", ComponentId);
			instance.Info((ELogModule)17, (ELogAuthor)10, "界面在首次打开时已经执行了Hide逻辑,Show逻辑不生效", (ReadOnlySpan<(string, object)>)buffer);
			OpenPromise?.SetResult(true);
		}
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplementImplement_003Ed__86))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__86 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__86>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHideAsyncImplementImplementCompatible()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		CancelPerformanceSeqLimit();
		if (ViewInfo.IsFullScreen)
		{
			ULGUIBPLibrary.SetIsFullScreenUIRendering((UObject)(object)GetRootActor(), LastUiSceneRendering);
		}
		if (LastHide)
		{
			LastHide = false;
			OnBeforePlayCloseSequence();
			PlayViewSequence(UiViewSequence.CloseSequenceName);
		}
		else
		{
			PlayViewSequence(UiViewSequence.HideSequenceName);
		}
		ReleaseScene();
	}

	protected virtual void OnAfterHideImplementImplement()
	{
	}

	protected override void OnAfterHideImplement()
	{
		OnAfterHideImplementImplement();
		OnRemoveEventListener();
		EventSystem.Instance.Emit(EEventName.OnViewHidden, ViewInfo.Name);
		CancelPerformanceLimit();
		CustomPromise? hidePromise = HidePromise;
		if (hidePromise != null)
		{
			hidePromise.SetResult();
		}
	}

	[AsyncStateMachine(typeof(_003COnDestroyAsyncImplementImplement_003Ed__90))]
	protected override UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplementImplement_003Ed__90 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplementImplement_003Ed__90>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnDestroyAsyncImplementImplementCompatible()
	{
		ChildPopView = null;
		ResetOperationQueue();
		UiManager.Instance.RemoveView(GetViewId());
	}

	protected override void OnAfterDestroyImplement()
	{
		CustomPromise? closePromise = ClosePromise;
		if (closePromise != null)
		{
			closePromise.SetResult();
		}
		EventSystem.Instance.Emit(EEventName.CloseView, ViewInfo.Name, GetViewId());
		if (ViewInfo.NeedGc)
		{
			Log.Instance.Info((ELogModule)17, (ELogAuthor)38, "执行Force GC", new ReadOnlySpan<(string, object)>(("ViewName", (object)ViewInfo.Name)));
			WorldController.Instance.ManuallyGarbageCollection(EGarbageCollectionReason.CloseUiView);
			WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
		}
	}

	public void AddChildViewById(int childViewId)
	{
		AddChild(UiManager.Instance.GetView(childViewId));
	}

	[AsyncStateMachine(typeof(_003CPlayViewCloseSequenceAsync_003Ed__94))]
	private UniTask PlayViewCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayViewCloseSequenceAsync_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayViewCloseSequenceAsync_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayViewHideSequenceAsync_003Ed__95))]
	private UniTask PlayViewHideSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayViewHideSequenceAsync_003Ed__95 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayViewHideSequenceAsync_003Ed__95>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void DeleteCloseSequence()
	{
		UiViewSequence.CloseSequenceName = "Close";
	}

	public ELayerType GetLayer()
	{
		return OnGetLayer();
	}

	protected virtual ELayerType OnGetLayer()
	{
		return ViewInfo.Type;
	}

	public float GetTimeDilation()
	{
		return OnGetTimeDilation();
	}

	protected virtual float OnGetTimeDilation()
	{
		return ViewInfo.TimeDilation;
	}

	protected virtual string OnGetBgm()
	{
		return ViewInfo.LoopAudioEvent;
	}

	public void SetLoadingFinishOperation(Action finishOperation)
	{
		OperationQueue.Push(finishOperation);
	}

	public void HandleAllLoadingFinishOperation()
	{
		while (OperationQueue.Size > 0)
		{
			OperationQueue.Pop()?.Invoke();
		}
	}

	public void ResetOperationQueue()
	{
		OperationQueue.Clear();
	}

	public virtual string GetBlackScreenTypeOnOpenViewLoadScene()
	{
		return "Start";
	}

	public virtual string GetBlackScreenTypeOnShowViewLoadScene()
	{
		return "Start";
	}

	public virtual string GetBlackScreenStyle()
	{
		return "Default";
	}

	public virtual string GetBlackScreenStyleOnOpen()
	{
		return GetBlackScreenStyle();
	}

	public virtual string GetBlackScreenStyleOnClose()
	{
		return GetBlackScreenStyle();
	}

	public bool WillLoadScene()
	{
		if (!SkipLoadScene && !string.IsNullOrEmpty(ViewInfo.SceneId) && OnCheckIfNeedScene())
		{
			return UiSceneManager.Instance.CurUiSceneId != ViewInfo.SceneId;
		}
		return false;
	}

	public bool WillReleaseScene()
	{
		if (!SkipReleaseScene)
		{
			return SceneLoaded;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CLoadScene_003Ed__116))]
	public virtual UniTask LoadScene()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadScene_003Ed__116 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadScene_003Ed__116>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CReleaseScene_003Ed__117))]
	public virtual UniTask ReleaseScene()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CReleaseScene_003Ed__117 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReleaseScene_003Ed__117>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnPreOpen()
	{
		IsPreOpening = true;
	}

	public void OnOpenAfterPreOpened()
	{
		IsPreOpening = false;
		if (GetOriginalItem() != null)
		{
			GetOriginalItem().SetUIParent(GetLayerRoot(), false);
		}
	}

	public void SetParentUiItem(UUIItem parentUiItem)
	{
		if (ParentUiItem != parentUiItem)
		{
			ParentUiItem = parentUiItem;
			UUIItem rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIParent(ParentUiItem, false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CClearAsync_003Ed__121))]
	public UniTask ClearAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClearAsync_003Ed__121 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearAsync_003Ed__121>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool GetCacheWorldFrame()
	{
		switch (ViewInfo.LockWorldRender)
		{
		case EViewLockWorldRenderType.Default:
			if (ViewInfo.Type == ELayerType.Normal)
			{
				return string.IsNullOrEmpty(ViewInfo.SceneId);
			}
			return false;
		case EViewLockWorldRenderType.ForceLock:
			return true;
		case EViewLockWorldRenderType.Ignore:
			return false;
		default:
			return false;
		}
	}

	public void ApplyPerformanceLimit()
	{
		bool cacheWorldFrame = GetCacheWorldFrame();
		if (cacheWorldFrame || ViewInfo.LockFrameRate)
		{
			GameSettingsDeviceRender.Instance.ApplyPerformanceLimit(ViewInfo.Name.ToString(), cacheWorldFrame, ViewInfo.LockFrameRate);
		}
	}

	public void CancelPerformanceLimit()
	{
		GameSettingsDeviceRender.Instance.CancelPerformanceLimit(ViewInfo.Name.ToString());
	}

	public void ApplyPerformanceSeqLimit()
	{
		bool flag = ViewInfo.LockWorldRender == EViewLockWorldRenderType.SeqLock;
		if (flag || ViewInfo.LockFrameRate)
		{
			GameSettingsDeviceRender.Instance.ApplyPerformanceLimit(ViewInfo.Name.ToString() + "_Seq", flag, ViewInfo.LockFrameRate);
		}
	}

	public void CancelPerformanceSeqLimit()
	{
		GameSettingsDeviceRender.Instance.CancelPerformanceLimit(ViewInfo.Name.ToString() + "_Seq");
	}
}
