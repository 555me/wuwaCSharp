using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.UiCamera;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Ui;

public class UiViewStackContainer : UiViewContainer
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_1
	{
		public bool showConfigBlackScreen;

		public Nullable config;

		public string blackScreenStyle;

		public bool willReleaseScene;

		public bool willLoadScene;

		public _003C_003Ec__DisplayClass21_0 CS_0024_003C_003E8__locals1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeforeClearContainerAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewStackContainer _003C_003E4__this;

		public bool isSeamlessTravel;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask promise;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02cb;
					}
					List<UiViewBase> list = new List<UiViewBase>();
					Dictionary<UiViewBase, DoublyLinkedNode<UiViewBase>>.ValueCollection.Enumerator enumerator = uiViewStackContainer.DoublyLinkNodeMap.Values.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DoublyLinkedNode<UiViewBase> current = enumerator.Current;
							UiViewBase element = current.Element;
							element.IsExistInLeaveLevel = true;
							if (!element.ViewInfo.IsPermanent && (!isSeamlessTravel || !UiModel.Instance.SeamlessStackWhileList.Contains(element.ViewInfo.Name)))
							{
								uiViewStackContainer.TryCatchViewDestroyCompatible(element);
								uiViewStackContainer.DoublyLinked.Remove(current);
								list.Add(element);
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
					List<UiViewBase>.Enumerator enumerator2 = list.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							UiViewBase current2 = enumerator2.Current;
							uiViewStackContainer.DoublyLinkNodeMap.Remove(current2);
							UiManager.Instance.RemoveView(current2.GetViewId());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					for (int num2 = uiViewStackContainer.ViewPendingList.Count - 1; num2 >= 0; num2--)
					{
						UiViewBase view = uiViewStackContainer.ViewPendingList[num2].View;
						view.IsExistInLeaveLevel = true;
						if (!view.ViewInfo.IsPermanent)
						{
							view.OpenPromise?.SetResult(false);
							UiManager.Instance.RemoveView(view.GetViewId());
							uiViewStackContainer.ViewPendingList.RemoveAt(num2);
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("Name", view.GetType().Name);
							buffer[1] = ("ComponentId", view.ComponentId);
							instance.Info((ELogModule)196, (ELogAuthor)10, "[Clear] 清理缓存的界面数据", (ReadOnlySpan<(string, object)>)buffer);
						}
					}
					if (uiViewStackContainer.ResetToViewPromise == null)
					{
						goto IL_0266;
					}
					promise = uiViewStackContainer.ResetToViewPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeforeClearContainerAsync_003Ed__27>(ref val, ref this);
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
				goto IL_0266;
				IL_0266:
				if (uiViewStackContainer.LockOperationPromise != null)
				{
					promise = uiViewStackContainer.LockOperationPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeforeClearContainerAsync_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_02cb;
				}
				goto end_IL_000e;
				IL_02cb:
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
	private struct _003CCloseAndOpenNewAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewStackContainer _003C_003E4__this;

		public UiViewBase view;

		public UiViewBase closeView;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				switch (num)
				{
				default:
					if (!uiViewStackContainer.IsLock && uiViewStackContainer.CheckMainViewAtBottom(view))
					{
						uiViewStackContainer.Lock(StringUtils.Format("CloseAndOpenNewAsync{0}", new string[1] { view.ViewInfo.Name }));
						if (closeView == uiViewStackContainer.Stack.Peek())
						{
							uiViewStackContainer.PopView();
							uiViewStackContainer.PushView(view);
							Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "CloseAndOpenNewAsync 入栈", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
							EventSystem.Instance.Emit(EEventName.OpenView, view.ViewInfo.Name, view.GetViewId());
							string text = closeView?.ViewInfo.SceneId;
							if (!string.IsNullOrEmpty(text) && view.ViewInfo.SceneId == text)
							{
								view.SkipLoadScene = true;
								view.SceneLoaded = true;
								closeView.SkipReleaseScene = true;
							}
							val2 = view.CreateAsync().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseAndOpenNewAsync_003Ed__19>(ref val2, ref this);
								return;
							}
							goto IL_01d0;
						}
						if (uiViewStackContainer.DeleteView(closeView))
						{
							val3 = uiViewStackContainer.CloseViewInternal(closeView, null);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseAndOpenNewAsync_003Ed__19>(ref val, ref this);
								return;
							}
							goto IL_0368;
						}
						goto IL_036f;
					}
					uiViewStackContainer.AddPendingView(closeView, EViewPendingType.CloseAndOpen, view);
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d0;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_027b;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02eb;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0368;
				case 4:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03dd;
					}
					IL_02eb:
					val.GetResult();
					break;
					IL_027b:
					val2.GetResult();
					val3 = uiViewStackContainer.CloseViewInternal(closeView, view, isCloseAndOpen: true);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseAndOpenNewAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_02eb;
					IL_01d0:
					if (val2.GetResult())
					{
						val2 = view.StartAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseAndOpenNewAsync_003Ed__19>(ref val2, ref this);
							return;
						}
						goto IL_027b;
					}
					Log.Instance.Warn((ELogModule)196, (ELogAuthor)10, "[CloseAndOpenNewAsync] CreateAsync failed", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
					goto end_IL_000e;
					IL_036f:
					uiViewStackContainer.PushView(view);
					val3 = uiViewStackContainer.OpenStackViewAsync(view, null);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseAndOpenNewAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_03dd;
					IL_03dd:
					val.GetResult();
					Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "CloseAndOpenNewAsync 入栈", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
					break;
					IL_0368:
					val.GetResult();
					goto IL_036f;
				}
				uiViewStackContainer.Unlock(StringUtils.Format("CloseAndOpenNewAsync{0}", new string[1] { view.ViewInfo.Name }));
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
	private struct _003CCloseHistoryRingViewAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewStackContainer _003C_003E4__this;

		public EUiViewName viewName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0126;
				}
				if (uiViewStackContainer.CheckContainerHasSameView(viewName))
				{
					List<UniTask> list = new List<UniTask>();
					int num2 = 0;
					List<UiViewBase> list2 = new List<UiViewBase>();
					IEnumerator<UiViewBase> enumerator = uiViewStackContainer.Stack.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							UiViewBase current = enumerator.Current;
							if (num2 == 0 || num2 == uiViewStackContainer.Stack.Size - 1)
							{
								num2++;
								continue;
							}
							list2.Add(current);
							num2++;
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					List<UiViewBase>.Enumerator enumerator2 = list2.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							UiViewBase current2 = enumerator2.Current;
							list.Add(uiViewStackContainer.CloseViewAsync(current2));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseHistoryRingViewAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0126;
				}
				goto end_IL_000e;
				IL_0126:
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
	private struct _003CCloseViewAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewStackContainer _003C_003E4__this;

		public UiViewBase view;

		private UiViewBase _003CcurrentView_003E5__2;

		private UiViewBase _003CnextView_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_0355: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_035e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0373: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				switch (num)
				{
				default:
					if (!uiViewStackContainer.IsLock)
					{
						if (UiModel.Instance.InNormalQueue)
						{
							uiViewStackContainer.Lock(StringUtils.Format("CloseViewAsync InNormalQueue{0}", new string[1] { view.ViewInfo.Name }));
							_003CcurrentView_003E5__2 = uiViewStackContainer.Stack.Peek();
							uiViewStackContainer.PopView();
							_003CnextView_003E5__3 = uiViewStackContainer.Stack.Peek();
							if (uiViewStackContainer.DoublyLinkNodeMap.Count > 0)
							{
								DoublyLinkedNode<UiViewBase> next = uiViewStackContainer.DoublyLinked.GetHeadNode().Next;
								_003CnextView_003E5__3 = next.Element;
								uiViewStackContainer.PushView(_003CnextView_003E5__3);
								uiViewStackContainer.DeleteDoublyLinkData(next);
								EventSystem.Instance.Emit(EEventName.OpenView, _003CnextView_003E5__3.ViewInfo.Name, _003CnextView_003E5__3.GetViewId());
								val2 = _003CnextView_003E5__3.CreateAsync().GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseViewAsync_003Ed__18>(ref val2, ref this);
									return;
								}
								goto IL_0171;
							}
							goto IL_0253;
						}
						uiViewStackContainer.Lock(StringUtils.Format("CloseViewAsync{0}", new string[1] { view.ViewInfo.Name }));
						if (uiViewStackContainer.Stack.Peek() == view)
						{
							uiViewStackContainer.PopView();
							val3 = uiViewStackContainer.CloseViewInternal(view, uiViewStackContainer.Stack.Peek());
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewAsync_003Ed__18>(ref val, ref this);
								return;
							}
							goto IL_03aa;
						}
						if (!uiViewStackContainer.DeleteView(view))
						{
							break;
						}
						val3 = uiViewStackContainer.CloseViewInternal(view, null);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewAsync_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_0424;
					}
					uiViewStackContainer.AddPendingView(view, EViewPendingType.Close);
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0171;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_024b;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02bb;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03aa;
				case 4:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0424;
					}
					IL_024b:
					val2.GetResult();
					goto IL_0253;
					IL_02bb:
					val.GetResult();
					uiViewStackContainer.Unlock(StringUtils.Format("CloseViewAsync InNormalQueue{0}", new string[1] { view.ViewInfo.Name }));
					goto end_IL_000e;
					IL_03aa:
					val.GetResult();
					break;
					IL_0253:
					val3 = uiViewStackContainer.CloseViewInternal(_003CcurrentView_003E5__2, _003CnextView_003E5__3);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_02bb;
					IL_0424:
					val.GetResult();
					break;
					IL_0171:
					if (val2.GetResult())
					{
						val2 = _003CnextView_003E5__3.StartAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseViewAsync_003Ed__18>(ref val2, ref this);
							return;
						}
						goto IL_024b;
					}
					Log.Instance.Warn((ELogModule)196, (ELogAuthor)10, "[CloseViewAsync] CreateAsync failed", new ReadOnlySpan<(string, object)>(("ViewName", (object)_003CnextView_003E5__3.ViewInfo.Name)));
					uiViewStackContainer.Unlock(StringUtils.Format("CloseViewAsync InNormalQueue{0}", new string[1] { view.ViewInfo.Name }));
					goto end_IL_000e;
				}
				uiViewStackContainer.Unlock(StringUtils.Format("CloseViewAsync{0}", new string[1] { view.ViewInfo.Name }));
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
	private struct _003CCloseViewInternal_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase view;

		public UiViewBase nextView;

		public UiViewStackContainer _003C_003E4__this;

		public bool isCloseAndOpen;

		private _003C_003Ec__DisplayClass21_1 _003C_003E8__1;

		private _003C_003Ec__DisplayClass21_0 _003C_003E8__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0442: Unknown result type (might be due to invalid IL or missing references)
			//IL_0447: Unknown result type (might be due to invalid IL or missing references)
			//IL_044f: Unknown result type (might be due to invalid IL or missing references)
			//IL_059d: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_064b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0650: Unknown result type (might be due to invalid IL or missing references)
			//IL_0658: Unknown result type (might be due to invalid IL or missing references)
			//IL_0862: Unknown result type (might be due to invalid IL or missing references)
			//IL_0867: Unknown result type (might be due to invalid IL or missing references)
			//IL_086f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0912: Unknown result type (might be due to invalid IL or missing references)
			//IL_0917: Unknown result type (might be due to invalid IL or missing references)
			//IL_091f: Unknown result type (might be due to invalid IL or missing references)
			//IL_08d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_060d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0612: Unknown result type (might be due to invalid IL or missing references)
			//IL_0616: Unknown result type (might be due to invalid IL or missing references)
			//IL_061b: Unknown result type (might be due to invalid IL or missing references)
			//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_08f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04db: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e5: Expected Obj, but got Unknown
			//IL_0630: Unknown result type (might be due to invalid IL or missing references)
			//IL_0632: Unknown result type (might be due to invalid IL or missing references)
			//IL_052d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0502: Unknown result type (might be due to invalid IL or missing references)
			//IL_050c: Expected Obj, but got Unknown
			//IL_055f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0564: Unknown result type (might be due to invalid IL or missing references)
			//IL_0568: Unknown result type (might be due to invalid IL or missing references)
			//IL_056d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0582: Unknown result type (might be due to invalid IL or missing references)
			//IL_0584: Unknown result type (might be due to invalid IL or missing references)
			//IL_0824: Unknown result type (might be due to invalid IL or missing references)
			//IL_0829: Unknown result type (might be due to invalid IL or missing references)
			//IL_082d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0832: Unknown result type (might be due to invalid IL or missing references)
			//IL_0847: Unknown result type (might be due to invalid IL or missing references)
			//IL_0849: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0404: Unknown result type (might be due to invalid IL or missing references)
			//IL_0409: Unknown result type (might be due to invalid IL or missing references)
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0412: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_0429: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_036f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0378: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			try
			{
				_003C_003Ec__DisplayClass21_1 obj;
				int showConfigBlackScreen;
				Awaiter val2;
				Awaiter<bool> val;
				UniTask val4;
				Log instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer;
				Log instance2;
				_003C_003Ey__InlineArray2<(string, object)> buffer2;
				switch (num)
				{
				default:
				{
					_003C_003E8__2 = new _003C_003Ec__DisplayClass21_0();
					_003C_003E8__2.view = view;
					_003C_003E8__2.nextView = nextView;
					EventSystem.Instance.Emit(EEventName.StackViewTransitionStart, _003C_003E8__2.view, _003C_003E8__2.nextView);
					DoublyLinkedNode<UiViewBase> valueOrDefault = uiViewStackContainer.DoublyLinkNodeMap.GetValueOrDefault(_003C_003E8__2.view);
					if (valueOrDefault != null)
					{
						uiViewStackContainer.DeleteDoublyLinkData(valueOrDefault);
					}
					int num2 = uiViewStackContainer.ViewPendingList.FindIndex((UiViewPending pending) => pending.View == _003C_003E8__2.view && pending.PendingType == EViewPendingType.Open);
					if (num2 >= 0)
					{
						uiViewStackContainer.ViewPendingList.RemoveAt(num2);
					}
					if (_003C_003E8__2.nextView != null)
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass21_1();
						_003C_003E8__1.CS_0024_003C_003E8__locals1 = _003C_003E8__2;
						string text = _003C_003E8__1.CS_0024_003C_003E8__locals1.nextView?.ViewInfo.SceneId;
						if (!string.IsNullOrEmpty(text) && _003C_003E8__1.CS_0024_003C_003E8__locals1.view.ViewInfo.SceneId == text)
						{
							_003C_003E8__1.CS_0024_003C_003E8__locals1.view.SkipReleaseScene = true;
							_003C_003E8__1.CS_0024_003C_003E8__locals1.nextView.SkipLoadScene = true;
						}
						_003C_003E8__1.config = UiViewConfig.Instance.GetUiShowConfig(_003C_003E8__1.CS_0024_003C_003E8__locals1.view.ViewInfo.Name);
						_003C_003E8__1.willLoadScene = _003C_003E8__1.CS_0024_003C_003E8__locals1.nextView?.WillLoadScene() ?? false;
						_003C_003E8__1.willReleaseScene = _003C_003E8__1.CS_0024_003C_003E8__locals1.view.WillReleaseScene();
						obj = _003C_003E8__1;
						ref Nullable reference = ref _003C_003E8__1.config;
						if (reference.HasValue)
						{
							UiShow val3 = reference.GetValueOrDefault();
							if (val3.CloseBlackScreen.HasValue)
							{
								val3 = _003C_003E8__1.config.Value;
								BlackScreen value = val3.CloseBlackScreen.Value;
								showConfigBlackScreen = ((!StringUtils.IsBlank(value.ShowAnimName)) ? 1 : 0);
								goto IL_0253;
							}
						}
						showConfigBlackScreen = 0;
						goto IL_0253;
					}
					int valueOrDefault2 = (UiCameraModel.Instance.GetLastHandleData()?.GetViewId()).GetValueOrDefault();
					EUiCameraHandleOperationType operationType = ((uiViewStackContainer.Stack.Size > 0 && valueOrDefault2 != _003C_003E8__2.view.GetViewId()) ? EUiCameraHandleOperationType.Delete : EUiCameraHandleOperationType.Activate);
					uiViewStackContainer.PopCameraHandleByCloseView(_003C_003E8__2.view, null, operationType);
					if (_003C_003E8__2.view.IsShowOrShowing)
					{
						_003C_003E8__2.view.LastHide = true;
						val = _003C_003E8__2.view.HideAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseViewInternal_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_087e;
					}
					goto IL_08c9;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03c9;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_045e;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05b9;
				case 3:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0667;
				case 4:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_087e;
				case 5:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_092e;
					}
					IL_05c0:
					_003C_003E8__1.CS_0024_003C_003E8__locals1.nextView.SkipRemoveBlackScreen = false;
					RemoveBlackScreen();
					if (_003C_003E8__1.CS_0024_003C_003E8__locals1.nextView.ShowPromise != null)
					{
						val4 = _003C_003E8__1.CS_0024_003C_003E8__locals1.nextView.ShowPromise.Promise;
						val2 = val4.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewInternal_003Ed__21>(ref val2, ref this);
							return;
						}
						goto IL_0667;
					}
					goto IL_066e;
					IL_0667:
					val2.GetResult();
					goto IL_066e;
					IL_0684:
					instance = Log.Instance;
					buffer = default;
					buffer[0] = ("ViewName", _003C_003E8__1.CS_0024_003C_003E8__locals1.view.ViewInfo?.Name);
					buffer[1] = ("path", _003C_003E8__1.CS_0024_003C_003E8__locals1.view.ViewInfo.UiPath);
					buffer[2] = ("NextViewName", _003C_003E8__1.CS_0024_003C_003E8__locals1.nextView?.ViewInfo?.Name);
					instance.Info((ELogModule)196, (ELogAuthor)16, "CloseViewImplement 界面关闭完成", (ReadOnlySpan<(string, object)>)buffer);
					_003C_003E8__1 = null;
					break;
					IL_092e:
					val.GetResult();
					Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "CloseViewImplement 界面Destroy", new ReadOnlySpan<(string, object)>(("ViewName", (object)_003C_003E8__2.view.ViewInfo?.Name)));
					instance2 = Log.Instance;
					buffer2 = default;
					buffer2[0] = ("ViewName", _003C_003E8__2.view.ViewInfo?.Name);
					buffer2[1] = ("path", _003C_003E8__2.view.ViewInfo.UiPath);
					instance2.Info((ELogModule)196, (ELogAuthor)16, "CloseViewImplement 界面关闭完成", (ReadOnlySpan<(string, object)>)buffer2);
					break;
					IL_03c9:
					val2.GetResult();
					goto IL_0684;
					IL_05b9:
					val2.GetResult();
					goto IL_05c0;
					IL_045e:
					val2.GetResult();
					if (isCloseAndOpen)
					{
						uiViewStackContainer.PopCameraHandleByCloseView(_003C_003E8__1.CS_0024_003C_003E8__locals1.view, null, EUiCameraHandleOperationType.Activate);
						uiViewStackContainer.PushCameraHandleByOpenView(_003C_003E8__1.CS_0024_003C_003E8__locals1.nextView, EUiCameraHandleOperationType.Activate);
					}
					else
					{
						uiViewStackContainer.PopCameraHandleByCloseView(_003C_003E8__1.CS_0024_003C_003E8__locals1.view, null, EUiCameraHandleOperationType.Activate);
					}
					if (_003C_003E8__1.CS_0024_003C_003E8__locals1.nextView != null)
					{
						_003C_003E8__1.CS_0024_003C_003E8__locals1.nextView.ShowPromise = new CustomPromise();
						if (_003C_003E8__1.willLoadScene)
						{
							_003C_003E8__1.CS_0024_003C_003E8__locals1.nextView.LoadScenePromise = new CustomPromise();
							_003C_003E8__1.CS_0024_003C_003E8__locals1.nextView.SkipRemoveBlackScreen = true;
						}
						ShowNextView();
						if (_003C_003E8__1.CS_0024_003C_003E8__locals1.nextView.LoadScenePromise != null)
						{
							val4 = _003C_003E8__1.CS_0024_003C_003E8__locals1.nextView.LoadScenePromise.Promise;
							val2 = val4.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewInternal_003Ed__21>(ref val2, ref this);
								return;
							}
							goto IL_05b9;
						}
						goto IL_05c0;
					}
					goto IL_0684;
					IL_0253:
					obj.showConfigBlackScreen = (byte)showConfigBlackScreen != 0;
					_003C_003E8__1.blackScreenStyle = (_003C_003E8__1.willLoadScene ? _003C_003E8__1.CS_0024_003C_003E8__locals1.nextView.GetBlackScreenStyleOnOpen() : _003C_003E8__1.CS_0024_003C_003E8__locals1.view.GetBlackScreenStyleOnClose());
					if (!_003C_003E8__1.willLoadScene && !_003C_003E8__1.willReleaseScene && !_003C_003E8__1.showConfigBlackScreen)
					{
						if (isCloseAndOpen)
						{
							uiViewStackContainer.PopCameraHandleByCloseView(_003C_003E8__1.CS_0024_003C_003E8__locals1.view, _003C_003E8__1.CS_0024_003C_003E8__locals1.nextView, EUiCameraHandleOperationType.Blend);
							uiViewStackContainer.PushCameraHandleByOpenView(_003C_003E8__1.CS_0024_003C_003E8__locals1.nextView);
						}
						else
						{
							uiViewStackContainer.PopCameraHandleByCloseView(_003C_003E8__1.CS_0024_003C_003E8__locals1.view, _003C_003E8__1.CS_0024_003C_003E8__locals1.nextView, EUiCameraHandleOperationType.Blend);
						}
						val4 = UniTask.WhenAll(new UniTask[2]
						{
							DestroyView(),
							ShowNextView()
						});
						val2 = val4.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewInternal_003Ed__21>(ref val2, ref this);
							return;
						}
						goto IL_03c9;
					}
					val4 = UniTask.WhenAll(new UniTask[2]
					{
						AddBlackScreen(),
						DestroyView()
					});
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseViewInternal_003Ed__21>(ref val2, ref this);
						return;
					}
					goto IL_045e;
					IL_08c9:
					val = _003C_003E8__2.view.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseViewInternal_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_092e;
					IL_066e:
					_003C_003E8__1.CS_0024_003C_003E8__locals1.nextView.ShowPromise = null;
					goto IL_0684;
					IL_087e:
					val.GetResult();
					Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "CloseViewImplement 界面Hide", new ReadOnlySpan<(string, object)>(("ViewName", (object)_003C_003E8__2.view.ViewInfo.Name)));
					goto IL_08c9;
				}
				EventSystem.Instance.Emit(EEventName.StackViewTransitionEnd, _003C_003E8__2.view, _003C_003E8__2.nextView);
				EventSystem.Instance.Emit(EEventName.StackCloseView, _003C_003E8__2.view.GetViewId(), _003C_003E8__2.view.ViewInfo.Name, uiViewStackContainer.Stack.Peek()?.ViewInfo);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__2 = null;
			_003C_003Et__builder.SetResult();
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass21_1._003C_003CCloseViewInternal_003Eg__AddBlackScreen_007C1_003Ed))]
			UniTask AddBlackScreen()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass21_1._003C_003CCloseViewInternal_003Eg__AddBlackScreen_007C1_003Ed obj2 = default;
				obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj2._003C_003E4__this = this;
				obj2._003C_003E1__state = -1;
				obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass21_1._003C_003CCloseViewInternal_003Eg__AddBlackScreen_007C1_003Ed>(ref obj2);
				return obj2._003C_003Et__builder.Task;
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass21_0._003C_003CCloseViewInternal_003Eg__DestroyView_007C5_003Ed))]
			UniTask DestroyView()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass21_0._003C_003CCloseViewInternal_003Eg__DestroyView_007C5_003Ed obj2 = default;
				obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj2._003C_003E4__this = this;
				obj2._003C_003E1__state = -1;
				obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass21_0._003C_003CCloseViewInternal_003Eg__DestroyView_007C5_003Ed>(ref obj2);
				return obj2._003C_003Et__builder.Task;
			}
			void RemoveBlackScreen()
			{
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				if (((_003C_003Ec__DisplayClass21_1)(object)this).showConfigBlackScreen)
				{
					BlackScreenController instance3 = BlackScreenController.Instance;
					ref Nullable reference2 = ref ((_003C_003Ec__DisplayClass21_1)(object)this).config;
					object hideAnimType;
					if (!reference2.HasValue)
					{
						hideAnimType = null;
					}
					else
					{
						UiShow valueOrDefault3 = reference2.GetValueOrDefault();
						Nullable closeBlackScreen = valueOrDefault3.CloseBlackScreen;
						if (!closeBlackScreen.HasValue)
						{
							hideAnimType = null;
						}
						else
						{
							BlackScreen valueOrDefault4 = closeBlackScreen.GetValueOrDefault();
							hideAnimType = valueOrDefault4.HideAnimName;
						}
					}
					instance3.RemoveBlackScreen((string)hideAnimType, ((_003C_003Ec__DisplayClass21_1)(object)this).CS_0024_003C_003E8__locals1.view.ViewInfo.Name.ToString(), ((_003C_003Ec__DisplayClass21_1)(object)this).blackScreenStyle);
				}
				else if (((_003C_003Ec__DisplayClass21_1)(object)this).willReleaseScene)
				{
					BlackScreenController.Instance.RemoveBlackScreen("Close", ((_003C_003Ec__DisplayClass21_1)(object)this).CS_0024_003C_003E8__locals1.view.ViewInfo.Name.ToString(), ((_003C_003Ec__DisplayClass21_1)(object)this).blackScreenStyle);
				}
				else if (((_003C_003Ec__DisplayClass21_1)(object)this).willLoadScene)
				{
					BlackScreenController.Instance.RemoveBlackScreen("Close", ((_003C_003Ec__DisplayClass21_1)(object)this).CS_0024_003C_003E8__locals1.nextView.ViewInfo.Name.ToString(), ((_003C_003Ec__DisplayClass21_1)(object)this).blackScreenStyle);
				}
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass21_0._003C_003CCloseViewInternal_003Eg__ShowNextView_007C6_003Ed))]
			UniTask ShowNextView()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass21_0._003C_003CCloseViewInternal_003Eg__ShowNextView_007C6_003Ed obj2 = default;
				obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj2._003C_003E4__this = this;
				obj2._003C_003E1__state = -1;
				obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass21_0._003C_003CCloseViewInternal_003Eg__ShowNextView_007C6_003Ed>(ref obj2);
				return obj2._003C_003Et__builder.Task;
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
	private struct _003CHideViewByPlot_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewStackContainer _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private UiViewBase _003CcurrentView_003E5__2;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					if (uiViewStackContainer.IsLock)
					{
						UiViewBase uiViewBase = uiViewStackContainer.Stack.Peek();
						if (uiViewBase != null)
						{
							val = uiViewStackContainer.AddPendingView(uiViewBase, EViewPendingType.HideByPlot).ExecutePromise.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHideViewByPlot_003Ed__28>(ref val, ref this);
								return;
							}
							goto IL_00ae;
						}
					}
					else
					{
						_003CcurrentView_003E5__2 = uiViewStackContainer.Stack.Peek();
						if (_003CcurrentView_003E5__2 != null)
						{
							uiViewStackContainer.Lock("HideViewByPlot");
							if (_003CcurrentView_003E5__2.WillReleaseScene())
							{
								UniTask val3 = BlackScreenController.Instance.AddBlackScreenAsync("Start", _003CcurrentView_003E5__2.ViewInfo.Name.ToString(), "Black", _003CcurrentView_003E5__2.GetBlackScreenStyleOnClose());
								val2 = val3.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideViewByPlot_003Ed__28>(ref val2, ref this);
									return;
								}
								goto IL_0187;
							}
							Log.Instance.Info((ELogModule)196, (ELogAuthor)10, "隐藏界面", new ReadOnlySpan<(string, object)>(("ViewName", (object)_003CcurrentView_003E5__2.ViewInfo.Name)));
							val = _003CcurrentView_003E5__2.HideAsync().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHideViewByPlot_003Ed__28>(ref val, ref this);
								return;
							}
							goto IL_030b;
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ae;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0187;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022b;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_030b;
					}
					IL_0187:
					val2.GetResult();
					Log.Instance.Info((ELogModule)196, (ELogAuthor)10, "隐藏界面", new ReadOnlySpan<(string, object)>(("ViewName", (object)_003CcurrentView_003E5__2.ViewInfo.Name)));
					val = _003CcurrentView_003E5__2.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHideViewByPlot_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_022b;
					IL_030b:
					val.GetResult();
					break;
					IL_022b:
					val.GetResult();
					BlackScreenController.Instance.RemoveBlackScreen("Close", _003CcurrentView_003E5__2.ViewInfo.Name.ToString(), _003CcurrentView_003E5__2.GetBlackScreenStyleOnClose());
					break;
					IL_00ae:
					val.GetResult();
					goto end_IL_000e;
				}
				_003CcurrentView_003E5__2 = null;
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
	private struct _003COpenStackViewAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase view;

		public UiViewBase lastView;

		public UiViewStackContainer _003C_003E4__this;

		private bool _003CwillLoadScene_003E5__2;

		private Nullable _003Cconfig_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_0338: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0499: Unknown result type (might be due to invalid IL or missing references)
			//IL_049e: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0663: Unknown result type (might be due to invalid IL or missing references)
			//IL_0668: Unknown result type (might be due to invalid IL or missing references)
			//IL_0670: Unknown result type (might be due to invalid IL or missing references)
			//IL_0760: Unknown result type (might be due to invalid IL or missing references)
			//IL_0765: Unknown result type (might be due to invalid IL or missing references)
			//IL_076d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0860: Unknown result type (might be due to invalid IL or missing references)
			//IL_0865: Unknown result type (might be due to invalid IL or missing references)
			//IL_086d: Unknown result type (might be due to invalid IL or missing references)
			//IL_09ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_09fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_037f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0381: Unknown result type (might be due to invalid IL or missing references)
			//IL_0822: Unknown result type (might be due to invalid IL or missing references)
			//IL_0827: Unknown result type (might be due to invalid IL or missing references)
			//IL_082b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0830: Unknown result type (might be due to invalid IL or missing references)
			//IL_045b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0460: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_0469: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0845: Unknown result type (might be due to invalid IL or missing references)
			//IL_0847: Unknown result type (might be due to invalid IL or missing references)
			//IL_047e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0480: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0502: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_051b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0520: Unknown result type (might be due to invalid IL or missing references)
			//IL_071d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0722: Unknown result type (might be due to invalid IL or missing references)
			//IL_0714: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_0625: Unknown result type (might be due to invalid IL or missing references)
			//IL_062a: Unknown result type (might be due to invalid IL or missing references)
			//IL_062e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0633: Unknown result type (might be due to invalid IL or missing references)
			//IL_0727: Unknown result type (might be due to invalid IL or missing references)
			//IL_072b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0730: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0648: Unknown result type (might be due to invalid IL or missing references)
			//IL_064a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0745: Unknown result type (might be due to invalid IL or missing references)
			//IL_0747: Unknown result type (might be due to invalid IL or missing references)
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0550: Unknown result type (might be due to invalid IL or missing references)
			//IL_0555: Unknown result type (might be due to invalid IL or missing references)
			//IL_056e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0573: Unknown result type (might be due to invalid IL or missing references)
			//IL_096c: Unknown result type (might be due to invalid IL or missing references)
			//IL_098a: Unknown result type (might be due to invalid IL or missing references)
			//IL_098f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0981: Unknown result type (might be due to invalid IL or missing references)
			//IL_0994: Unknown result type (might be due to invalid IL or missing references)
			//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_09ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_09b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_09b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_09be: Unknown result type (might be due to invalid IL or missing references)
			//IL_09d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_09d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				scoped ref Nullable reference;
				UiShow val4;
				BlackScreen val5;
				scoped ref Nullable reference3;
				Log instance4;
				_003C_003Ey__InlineArray2<(string, object)> buffer2;
				UniTask[] array;
				Nullable val6;
				switch (num)
				{
				default:
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ViewName", view.ViewInfo?.Name);
					buffer[1] = ("path", view.ViewInfo.UiPath);
					instance.Info((ELogModule)196, (ELogAuthor)10, "OpenViewImplement 界面打开开始", (ReadOnlySpan<(string, object)>)buffer);
					EventSystem.Instance.Emit(EEventName.OpenView, view.ViewInfo.Name, view.GetViewId());
					string text = lastView?.ViewInfo.SceneId;
					if (!string.IsNullOrEmpty(text) && view.ViewInfo.SceneId == text)
					{
						view.SkipLoadScene = true;
						view.SceneLoaded = true;
						lastView.SkipReleaseScene = true;
					}
					_003CwillLoadScene_003E5__2 = view.WillLoadScene();
					if (_003CwillLoadScene_003E5__2)
					{
						string blackScreenTypeOnOpenViewLoadScene = view.GetBlackScreenTypeOnOpenViewLoadScene();
						val3 = BlackScreenController.Instance.AddBlackScreenAsync(blackScreenTypeOnOpenViewLoadScene, view.ViewInfo.Name.ToString(), "Black", view.GetBlackScreenStyleOnOpen());
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenStackViewAsync_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_01fe;
					}
					goto IL_0205;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fe;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_034f;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03b6;
				case 3:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04b5;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_067f;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_077c;
				case 6:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_087c;
				case 7:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0a0a;
					}
					IL_01fe:
					val.GetResult();
					goto IL_0205;
					IL_0205:
					_003Cconfig_003E5__3 = UiViewConfig.Instance.GetUiShowConfig(view.ViewInfo.Name);
					reference = ref _003Cconfig_003E5__3;
					if (reference.HasValue)
					{
						val4 = reference.GetValueOrDefault();
						if (val4.StartBlackScreen.HasValue)
						{
							ref Nullable reference2 = ref _003Cconfig_003E5__3;
							object value;
							if (!reference2.HasValue)
							{
								value = null;
							}
							else
							{
								val4 = reference2.GetValueOrDefault();
								Nullable startBlackScreen = val4.StartBlackScreen;
								if (!startBlackScreen.HasValue)
								{
									value = null;
								}
								else
								{
									val5 = startBlackScreen.GetValueOrDefault();
									value = val5.ShowAnimName;
								}
							}
							if (!string.IsNullOrEmpty((string?)value))
							{
								BlackScreenController instance2 = BlackScreenController.Instance;
								val4 = _003Cconfig_003E5__3.Value;
								val5 = val4.StartBlackScreen.Value;
								val3 = instance2.AddBlackScreenAsync(val5.ShowAnimName, view.ViewInfo.Name.ToString(), "Black", view.GetBlackScreenStyleOnOpen());
								val = val3.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenStackViewAsync_003Ed__17>(ref val, ref this);
									return;
								}
								goto IL_034f;
							}
						}
					}
					goto IL_0356;
					IL_0a0a:
					val.GetResult();
					break;
					IL_034f:
					val.GetResult();
					goto IL_0356;
					IL_087c:
					val2.GetResult();
					break;
					IL_077c:
					val.GetResult();
					BlackScreenController.Instance.RemoveBlackScreen("Close", view.ViewInfo.Name.ToString(), view.GetBlackScreenStyleOnOpen());
					uiViewStackContainer.PushCameraHandleByOpenView(view, EUiCameraHandleOperationType.Activate);
					Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "OpenViewImplement 界面Show", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo?.Name)));
					val2 = view.ShowAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenStackViewAsync_003Ed__17>(ref val2, ref this);
						return;
					}
					goto IL_087c;
					IL_067f:
					val.GetResult();
					Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "OpenViewImplement 上个界面Hide", new ReadOnlySpan<(string, object)>(("LastViewName", (object)lastView?.ViewInfo?.Name)));
					val6 = lastView?.HideAsync();
					val3 = (val6.HasValue ? UniTask<bool>.op_Implicit(val6.GetValueOrDefault()) : UniTask.CompletedTask);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenStackViewAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_077c;
					IL_04b5:
					val2.GetResult();
					reference3 = ref _003Cconfig_003E5__3;
					if (reference3.HasValue)
					{
						val4 = reference3.GetValueOrDefault();
						if (val4.StartBlackScreen.HasValue)
						{
							ref Nullable reference4 = ref _003Cconfig_003E5__3;
							object obj;
							if (!reference4.HasValue)
							{
								obj = null;
							}
							else
							{
								val4 = reference4.GetValueOrDefault();
								Nullable startBlackScreen = val4.StartBlackScreen;
								if (!startBlackScreen.HasValue)
								{
									obj = null;
								}
								else
								{
									val5 = startBlackScreen.GetValueOrDefault();
									obj = val5.HideAnimName;
								}
							}
							if (obj == null)
							{
								obj = "";
							}
							if (!StringUtils.IsBlank((string)obj))
							{
								BlackScreenController instance3 = BlackScreenController.Instance;
								ref Nullable reference5 = ref _003Cconfig_003E5__3;
								object hideAnimType;
								if (!reference5.HasValue)
								{
									hideAnimType = null;
								}
								else
								{
									val4 = reference5.GetValueOrDefault();
									Nullable startBlackScreen = val4.StartBlackScreen;
									if (!startBlackScreen.HasValue)
									{
										hideAnimType = null;
									}
									else
									{
										val5 = startBlackScreen.GetValueOrDefault();
										hideAnimType = val5.HideAnimName;
									}
								}
								instance3.RemoveBlackScreen((string)hideAnimType, view.ViewInfo.Name.ToString(), view.GetBlackScreenStyleOnOpen());
							}
						}
					}
					EventSystem.Instance.Emit(EEventName.StackViewTransitionStart, lastView, view);
					if ((lastView?.WillReleaseScene() ?? false) | _003CwillLoadScene_003E5__2)
					{
						string blackScreenTypeOnShowViewLoadScene = view.GetBlackScreenTypeOnShowViewLoadScene();
						val3 = BlackScreenController.Instance.AddBlackScreenAsync(blackScreenTypeOnShowViewLoadScene, view.ViewInfo.Name.ToString(), "Black", view.GetBlackScreenStyleOnOpen());
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenStackViewAsync_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_067f;
					}
					uiViewStackContainer.PushCameraHandleByOpenView(view);
					instance4 = Log.Instance;
					buffer2 = default;
					buffer2[0] = ("ViewName", view.ViewInfo?.Name);
					buffer2[1] = ("LastViewName", lastView?.ViewInfo?.Name);
					instance4.Info((ELogModule)196, (ELogAuthor)16, "OpenViewImplement 界面Show,上个界面Hide", (ReadOnlySpan<(string, object)>)buffer2);
					array = new UniTask[2];
					val6 = lastView?.HideAsync();
					array[0] = (val6.HasValue ? UniTask<bool>.op_Implicit(val6.GetValueOrDefault()) : UniTask.CompletedTask);
					array[1] = UniTask<bool>.op_Implicit(view.ShowAsync());
					val3 = UniTask.WhenAll(array);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenStackViewAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0a0a;
					IL_03b6:
					if (val2.GetResult())
					{
						Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "OpenViewImplement 界面Start", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo?.Name)));
						val2 = view.StartAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenStackViewAsync_003Ed__17>(ref val2, ref this);
							return;
						}
						goto IL_04b5;
					}
					Log.Instance.Warn((ELogModule)196, (ELogAuthor)10, "[OpenStackViewAsync] CreateAsync failed", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
					goto end_IL_000e;
					IL_0356:
					val2 = view.CreateAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenStackViewAsync_003Ed__17>(ref val2, ref this);
						return;
					}
					goto IL_03b6;
				}
				EventSystem.Instance.Emit(EEventName.StackViewTransitionEnd, lastView, view);
				Log.Instance.Info((ELogModule)196, (ELogAuthor)10, "界面打开完成", new ReadOnlySpan<(string, object)>(("path", (object)view.ViewInfo.UiPath)));
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__3 = null;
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
	private struct _003COpenViewAfterPreOpenedAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewStackContainer _003C_003E4__this;

		public UiViewBase view;

		private UiViewBase _003ClastView_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d0;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026d;
				}
				if (uiViewStackContainer.IsLock || !uiViewStackContainer.CheckMainViewAtBottom(view))
				{
					uiViewStackContainer.AddPendingView(view, EViewPendingType.PreOpen);
				}
				else
				{
					_003ClastView_003E5__2 = uiViewStackContainer.Stack.Peek();
					if (!view.IsQueueView)
					{
						goto IL_00a5;
					}
					UiViewBase uiViewBase = _003ClastView_003E5__2;
					if (uiViewBase != null && uiViewBase.IsQueueView)
					{
						uiViewStackContainer.AddDoubleLinkData(view);
					}
					else
					{
						if (!UiModel.Instance.InNormalQueue)
						{
							goto IL_00a5;
						}
						uiViewStackContainer.AddDoubleLinkData(view);
					}
				}
				goto end_IL_000e;
				IL_01d0:
				val.GetResult();
				uiViewStackContainer.PushCameraHandleByOpenView(view);
				EventSystem.Instance.Emit(EEventName.StackViewTransitionStart, _003ClastView_003E5__2, view);
				_003ClastView_003E5__2?.Hide();
				val = view.ShowAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenViewAfterPreOpenedAsync_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_026d;
				IL_026d:
				val.GetResult();
				EventSystem.Instance.Emit(EEventName.StackViewTransitionEnd, _003ClastView_003E5__2, view);
				EventSystem.Instance.Emit(EEventName.StackOpenView, view.GetViewId(), _003ClastView_003E5__2?.ViewInfo);
				if (!uiViewStackContainer.IsIgnoreOpenViewMask(view))
				{
					uiViewStackContainer.OpenViewMask.SetMask(view.MaskTag, value: false);
				}
				uiViewStackContainer.Unlock(StringUtils.Format("OpenViewAfterPreOpenedAsync{0}", new string[1] { view.ViewInfo.Name }));
				goto end_IL_000e;
				IL_00a5:
				uiViewStackContainer.Lock(StringUtils.Format("OpenViewAfterPreOpenedAsync{0}", new string[1] { view.ViewInfo.Name }));
				if (!uiViewStackContainer.IsIgnoreOpenViewMask(view))
				{
					uiViewStackContainer.OpenViewMask.SetMask(view.MaskTag, value: true);
				}
				view.OnOpenAfterPreOpened();
				uiViewStackContainer.PushView(view);
				Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "OpenViewAfterPreOpenedAsync 入栈", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
				EventSystem.Instance.Emit(EEventName.OpenView, view.ViewInfo.Name, view.GetViewId());
				val = view.StartAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenViewAfterPreOpenedAsync_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_01d0;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClastView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClastView_003E5__2 = null;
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
	private struct _003COpenViewAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiViewStackContainer _003C_003E4__this;

		public UiViewBase view;

		private UiViewBase _003ClastView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d2;
				}
				if (uiViewStackContainer.IsLock || !uiViewStackContainer.CheckMainViewAtBottom(view))
				{
					uiViewStackContainer.AddPendingView(view, EViewPendingType.Open);
					result = false;
				}
				else
				{
					_003ClastView_003E5__2 = uiViewStackContainer.Stack.Peek();
					if (!view.IsQueueView)
					{
						goto IL_00b2;
					}
					UiViewBase uiViewBase = _003ClastView_003E5__2;
					if (uiViewBase != null && uiViewBase.IsQueueView)
					{
						uiViewStackContainer.AddDoubleLinkData(view);
						uiViewStackContainer.ProcessViewPending();
						result = false;
					}
					else
					{
						if (!UiModel.Instance.InNormalQueue)
						{
							goto IL_00b2;
						}
						uiViewStackContainer.AddDoubleLinkData(view);
						uiViewStackContainer.ProcessViewPending();
						result = false;
					}
				}
				goto end_IL_000e;
				IL_00b2:
				uiViewStackContainer.Lock(StringUtils.Format("OpenViewAsync{0}", new string[1] { view.ViewInfo.Name }));
				if (!uiViewStackContainer.IsIgnoreOpenViewMask(view))
				{
					uiViewStackContainer.OpenViewMask.SetMask(view.MaskTag, value: true);
				}
				EventSystem.Instance.Emit(EEventName.StackPreOpenView, view.ViewInfo.Name);
				uiViewStackContainer.PushView(view);
				Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "OpenViewAsync 入栈", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
				UniTask val2 = uiViewStackContainer.OpenStackViewAsync(view, _003ClastView_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenViewAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_01d2;
				IL_01d2:
				val.GetResult();
				EventSystem.Instance.Emit(EEventName.StackOpenView, view.GetViewId(), _003ClastView_003E5__2?.ViewInfo);
				if (!uiViewStackContainer.IsIgnoreOpenViewMask(view))
				{
					uiViewStackContainer.OpenViewMask.SetMask(view.MaskTag, value: false);
				}
				uiViewStackContainer.Unlock(StringUtils.Format("OpenViewAsync{0}", new string[1] { view.ViewInfo.Name }));
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClastView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClastView_003E5__2 = null;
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
	private struct _003CPreOpenViewAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewBase view;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = view.CreateAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreOpenViewAsync_003Ed__15>(ref val, ref this);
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
					Log.Instance.Warn((ELogModule)196, (ELogAuthor)16, "[PreOpenViewAsync] CreateAsync failed", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
				}
				if (view.WaitToDestroy)
				{
					view.Destroy();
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
	private struct _003CProcessViewPending_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewStackContainer _003C_003E4__this;

		private UiViewPending _003CfrontPending_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03be: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0424: Unknown result type (might be due to invalid IL or missing references)
			//IL_042c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Unknown result type (might be due to invalid IL or missing references)
			//IL_0385: Unknown result type (might be due to invalid IL or missing references)
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0407: Unknown result type (might be due to invalid IL or missing references)
			//IL_0409: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				switch (num)
				{
				default:
					if (uiViewStackContainer.ViewPendingList.Count != 0)
					{
						_003CfrontPending_003E5__2 = uiViewStackContainer.ViewPendingList[0];
						uiViewStackContainer.ViewPendingList.RemoveAt(0);
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("界面", _003CfrontPending_003E5__2.View.ViewInfo.Name);
						buffer[1] = ("操作类型", _003CfrontPending_003E5__2.PendingType);
						instance.Info((ELogModule)196, (ELogAuthor)16, "[ProcessViewPending]执行已缓存的界面操作", (ReadOnlySpan<(string, object)>)buffer);
						switch (_003CfrontPending_003E5__2.PendingType)
						{
						case EViewPendingType.PreOpen:
							break;
						case EViewPendingType.Open:
							goto IL_0187;
						case EViewPendingType.Close:
							goto IL_01fa;
						case EViewPendingType.CloseSilently:
							goto IL_026c;
						case EViewPendingType.ResetTo:
							goto IL_02f7;
						case EViewPendingType.CloseAndOpen:
							goto IL_0369;
						case EViewPendingType.HideByPlot:
							goto IL_03e3;
						default:
							goto end_IL_000f;
						}
						val3 = uiViewStackContainer.OpenViewAfterPreOpenedAsync(_003CfrontPending_003E5__2.View);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessViewPending_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_017b;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017b;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ed;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0260;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02df;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_035d;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03da;
				case 6:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_043b;
					}
					IL_01fa:
					val3 = uiViewStackContainer.CloseViewAsync(_003CfrontPending_003E5__2.View);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessViewPending_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0260;
					IL_03e3:
					val3 = uiViewStackContainer.HideViewByPlot();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessViewPending_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_043b;
					IL_0187:
					val2 = uiViewStackContainer.OpenViewAsync(_003CfrontPending_003E5__2.View).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessViewPending_003Ed__13>(ref val2, ref this);
						return;
					}
					goto IL_01ed;
					IL_043b:
					val.GetResult();
					break;
					IL_0369:
					val3 = uiViewStackContainer.CloseAndOpenNewAsync(_003CfrontPending_003E5__2.View, _003CfrontPending_003E5__2.NextView);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessViewPending_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_03da;
					IL_017b:
					val.GetResult();
					break;
					IL_03da:
					val.GetResult();
					break;
					IL_02f7:
					val3 = uiViewStackContainer.ResetToViewAsync(_003CfrontPending_003E5__2.View);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessViewPending_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_035d;
					IL_01ed:
					val2.GetResult();
					break;
					IL_035d:
					val.GetResult();
					break;
					IL_026c:
					uiViewStackContainer.Lock("EViewPendingType.CloseSilently");
					val3 = uiViewStackContainer.CloseViewInternal(_003CfrontPending_003E5__2.View, null);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessViewPending_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_02df;
					IL_0260:
					val.GetResult();
					break;
					IL_02df:
					val.GetResult();
					uiViewStackContainer.Unlock("EViewPendingType.CloseSilently");
					break;
					end_IL_000f:
					break;
				}
				_003CfrontPending_003E5__2.ExecutePromise.SetResult(true);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CResetToViewAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewStackContainer _003C_003E4__this;

		public UiViewBase targetView;

		private EUiViewName _003CtargetName_003E5__2;

		private UiViewBase _003Cview_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private UiViewBase _003ClastView_003E5__4;

		private Stack<UiViewBase> _003CwhiteViewStack_003E5__5;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
					if (uiViewStackContainer.IsLock)
					{
						UiViewPending uiViewPending = uiViewStackContainer.AddPendingView(targetView, EViewPendingType.ResetTo);
						if (uiViewPending?.ExecutePromise != null)
						{
							val2 = uiViewPending.ExecutePromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CResetToViewAsync_003Ed__20>(ref val2, ref this);
								return;
							}
							goto IL_00ac;
						}
					}
					else
					{
						List<UiViewPending> list = new List<UiViewPending>();
						List<UiViewPending>.Enumerator enumerator = uiViewStackContainer.ViewPendingList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								UiViewPending current = enumerator.Current;
								if (UiModel.Instance.ResetToViewWhiteSet.Contains(current.View.ViewInfo.Name) || current.PendingType == EViewPendingType.SwitchToPlot)
								{
									list.Add(current);
									continue;
								}
								if (current.PendingType == EViewPendingType.Open)
								{
									current.View.Destroy();
								}
								if (current.PendingType == EViewPendingType.CloseAndOpen)
								{
									current.NextView.Destroy();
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
						uiViewStackContainer.ViewPendingList = list;
						if (UiModel.Instance.InNormalQueue)
						{
							uiViewStackContainer.AddPendingView(targetView, EViewPendingType.ResetTo);
						}
						else if (!uiViewStackContainer.Stack.Empty)
						{
							uiViewStackContainer.Lock(StringUtils.Format("ResetToViewAsync{0}", new string[1] { targetView.ViewInfo.Name }));
							uiViewStackContainer.ResetToViewPromise = new CustomPromise();
							_003CtargetName_003E5__2 = targetView.ViewInfo.Name;
							_003Cview_003E5__3 = uiViewStackContainer.Stack.Peek();
							if (_003Cview_003E5__3.ViewInfo.Name != _003CtargetName_003E5__2)
							{
								uiViewStackContainer.PopView();
								_003CwhiteViewStack_003E5__5 = new Stack<UiViewBase>();
								goto IL_0302;
							}
							UiViewBase uiViewBase = uiViewStackContainer.Stack.Peek();
							if (uiViewBase.ViewInfo.Name == EUiViewName.BattleView)
							{
								EventSystem.Instance.Emit(EEventName.ResetModuleByResetToBattleView);
								EventSystem.Instance.Emit(EEventName.ResetModuleAfterResetToBattleView);
							}
							Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "重置回到界面成功", new ReadOnlySpan<(string, object)>(("ViewName", (object)uiViewBase.ViewInfo.Name)));
							break;
						}
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ac;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02fb;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03dd;
					}
					IL_03dd:
					val.GetResult();
					Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "重置回到界面成功", new ReadOnlySpan<(string, object)>(("ViewName", (object)_003ClastView_003E5__4.ViewInfo.Name)));
					if (_003ClastView_003E5__4.ViewInfo.Name == EUiViewName.BattleView)
					{
						EventSystem.Instance.Emit(EEventName.ResetModuleAfterResetToBattleView);
					}
					_003ClastView_003E5__4 = null;
					_003CwhiteViewStack_003E5__5 = null;
					break;
					IL_02fb:
					val.GetResult();
					goto IL_0302;
					IL_0302:
					while (uiViewStackContainer.Stack.Size > 0)
					{
						_003ClastView_003E5__4 = uiViewStackContainer.Stack.Peek();
						if (_003CtargetName_003E5__2 == _003ClastView_003E5__4.ViewInfo.Name)
						{
							break;
						}
						if (UiModel.Instance.ResetToViewWhiteSet.Contains(_003ClastView_003E5__4.ViewInfo.Name))
						{
							_003CwhiteViewStack_003E5__5.Push(_003ClastView_003E5__4);
							uiViewStackContainer.PopView();
							continue;
						}
						goto IL_0292;
					}
					while (_003CwhiteViewStack_003E5__5.Size > 0)
					{
						UiViewBase view = _003CwhiteViewStack_003E5__5.Pop();
						uiViewStackContainer.PushView(view);
					}
					_003ClastView_003E5__4 = uiViewStackContainer.Stack.Peek();
					if (_003ClastView_003E5__4.ViewInfo.Name == EUiViewName.BattleView)
					{
						EventSystem.Instance.Emit(EEventName.ResetModuleByResetToBattleView);
					}
					val3 = uiViewStackContainer.CloseViewInternal(_003Cview_003E5__3, _003ClastView_003E5__4);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetToViewAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_03dd;
					IL_00ac:
					val2.GetResult();
					goto end_IL_000e;
					IL_0292:
					uiViewStackContainer.PopView();
					val3 = uiViewStackContainer.CloseViewInternal(_003ClastView_003E5__4, null);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetToViewAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_02fb;
				}
				uiViewStackContainer.ResetToViewPromise.SetResult();
				uiViewStackContainer.ResetToViewPromise = null;
				uiViewStackContainer.Unlock(StringUtils.Format("ResetToViewAsync{0}", new string[1] { targetView.ViewInfo.Name }));
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtargetName_003E5__2 = default;
				_003Cview_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtargetName_003E5__2 = default;
			_003Cview_003E5__3 = null;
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
	private struct _003CShowViewByPlot_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewStackContainer _003C_003E4__this;

		public Func<UniTask> destroyOtherView;

		private UiViewBase _003CcurrentView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Expected Obj, but got Unknown
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Expected Obj, but got Unknown
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_036f: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003CcurrentView_003E5__2 = uiViewStackContainer.Stack.Peek();
					if (_003CcurrentView_003E5__2 != null)
					{
						if (_003CcurrentView_003E5__2.WillLoadScene())
						{
							val2 = UniTask.WhenAll(new UniTask[2]
							{
								BlackScreenController.Instance.AddBlackScreenAsync("None", _003CcurrentView_003E5__2.ViewInfo.Name.ToString(), "Black", _003CcurrentView_003E5__2.GetBlackScreenStyleOnOpen()),
								destroyOtherView?.Invoke() ?? UniTask.CompletedTask
							});
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowViewByPlot_003Ed__29>(ref val, ref this);
								return;
							}
							goto IL_01a6;
						}
						uiViewStackContainer.PushCameraHandleByOpenView(_003CcurrentView_003E5__2);
						val2 = UniTask.WhenAll(new UniTask[2]
						{
							destroyOtherView?.Invoke() ?? UniTask.CompletedTask,
							UniTask<bool>.op_Implicit(_003CcurrentView_003E5__2.ShowAsync())
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowViewByPlot_003Ed__29>(ref val, ref this);
							return;
						}
						goto IL_03b5;
					}
					if (destroyOtherView != null)
					{
						Log.Instance.Info((ELogModule)196, (ELogAuthor)75, "ShowViewByPlot Normal栈为空,仅销毁Plot层界面", default(ReadOnlySpan<(string, object)>));
						val2 = destroyOtherView();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowViewByPlot_003Ed__29>(ref val, ref this);
							return;
						}
						goto IL_00cb;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cb;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a6;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0254;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0302;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03b5;
					}
					IL_0302:
					val.GetResult();
					_003CcurrentView_003E5__2.ShowPromise = null;
					break;
					IL_03b5:
					val.GetResult();
					break;
					IL_01a6:
					val.GetResult();
					_003CcurrentView_003E5__2.ShowPromise = new CustomPromise();
					_003CcurrentView_003E5__2.LoadScenePromise = new CustomPromise();
					_003CcurrentView_003E5__2.SkipRemoveBlackScreen = true;
					_003CcurrentView_003E5__2.ShowAsync();
					uiViewStackContainer.PushCameraHandleByOpenView(_003CcurrentView_003E5__2);
					val2 = _003CcurrentView_003E5__2.LoadScenePromise.Promise;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowViewByPlot_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0254;
					IL_00cb:
					val.GetResult();
					goto end_IL_000e;
					IL_0254:
					val.GetResult();
					_003CcurrentView_003E5__2.SkipRemoveBlackScreen = false;
					BlackScreenController.Instance.RemoveBlackScreen("Close", _003CcurrentView_003E5__2.ViewInfo.Name.ToString(), _003CcurrentView_003E5__2.GetBlackScreenStyleOnOpen());
					val2 = _003CcurrentView_003E5__2.ShowPromise.Promise;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowViewByPlot_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0302;
				}
				uiViewStackContainer.Unlock("ShowViewByPlot");
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcurrentView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcurrentView_003E5__2 = null;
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
	private struct _003CWaitSwitchToPlotPending_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiViewStackContainer _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiViewStackContainer uiViewStackContainer = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009d;
				}
				if (uiViewStackContainer.IsLock)
				{
					UiViewBase view = uiViewStackContainer.Stack.Peek();
					UiViewPending uiViewPending = uiViewStackContainer.AddPendingView(view, EViewPendingType.SwitchToPlot);
					if (uiViewPending?.ExecutePromise != null)
					{
						val = uiViewPending.ExecutePromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitSwitchToPlotPending_003Ed__30>(ref val, ref this);
							return;
						}
						goto IL_009d;
					}
				}
				goto end_IL_000e;
				IL_009d:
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

	private readonly Stack<UiViewBase> Stack;

	private readonly Dictionary<EUiViewName, HashSet<UiViewBase>> NameToViewSetMap = new Dictionary<EUiViewName, HashSet<UiViewBase>>();

	private bool Operating;

	private CustomPromise? ResetToViewPromise;

	private CustomPromise? LockOperationPromise;

	private List<UiViewPending> ViewPendingList = new List<UiViewPending>();

	private readonly DoublyLinkedList<UiViewBase> DoublyLinked = new DoublyLinkedList<UiViewBase>((UiViewBase)null);

	private readonly Dictionary<UiViewBase, DoublyLinkedNode<UiViewBase>> DoublyLinkNodeMap = new Dictionary<UiViewBase, DoublyLinkedNode<UiViewBase>>();

	private bool IsLock => Operating;

	public UiViewStackContainer(Stack<UiViewBase> stack)
	{
		Stack = stack;
	}

	private void Lock(string lockReason = "")
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		Operating = true;
		LockOperationPromise = new CustomPromise();
	}

	private void Unlock(string unlockReason = "", bool needHandlePending = true)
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

	private void PushView(UiViewBase view)
	{
		Stack.Push(view);
		EUiViewName name = view.ViewInfo.Name;
		if (!NameToViewSetMap.TryGetValue(name, out HashSet<UiViewBase> value))
		{
			value = new HashSet<UiViewBase>();
			NameToViewSetMap[name] = value;
		}
		value.Add(view);
	}

	private void PopView()
	{
		UiViewBase uiViewBase = Stack.Pop();
		if (uiViewBase == null)
		{
			Log.Instance.Error((ELogModule)196, (ELogAuthor)16, "StackContainer_PopView 出栈失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EUiViewName name = uiViewBase.ViewInfo.Name;
		if (NameToViewSetMap.TryGetValue(name, out HashSet<UiViewBase> value))
		{
			value.Remove(uiViewBase);
			if (value.Count <= 0)
			{
				NameToViewSetMap.Remove(name);
			}
		}
	}

	private bool DeleteView(UiViewBase view)
	{
		EUiViewName name = view.ViewInfo.Name;
		if (NameToViewSetMap.TryGetValue(name, out HashSet<UiViewBase> value))
		{
			value.Remove(view);
			if (value.Count <= 0)
			{
				NameToViewSetMap.Remove(name);
			}
		}
		bool flag = Stack.Delete(view);
		if (!flag)
		{
			Log.Instance.Error((ELogModule)196, (ELogAuthor)16, "StackContainer_DeleteView删除界面不在栈内", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
		}
		return flag;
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

	[AsyncStateMachine(typeof(_003COpenViewAsync_003Ed__14))]
	public override UniTask<bool> OpenViewAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenViewAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenViewAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreOpenViewAsync_003Ed__15))]
	public override UniTask PreOpenViewAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreOpenViewAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreOpenViewAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenViewAfterPreOpenedAsync_003Ed__16))]
	public override UniTask OpenViewAfterPreOpenedAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenViewAfterPreOpenedAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenViewAfterPreOpenedAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenStackViewAsync_003Ed__17))]
	private UniTask OpenStackViewAsync(UiViewBase view, UiViewBase? lastView)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenStackViewAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj.lastView = lastView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenStackViewAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseViewAsync_003Ed__18))]
	public override UniTask CloseViewAsync(UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseAndOpenNewAsync_003Ed__19))]
	public UniTask CloseAndOpenNewAsync(UiViewBase closeView, UiViewBase view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseAndOpenNewAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.closeView = closeView;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseAndOpenNewAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CResetToViewAsync_003Ed__20))]
	public UniTask ResetToViewAsync(UiViewBase targetView)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CResetToViewAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetView = targetView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetToViewAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseViewInternal_003Ed__21))]
	private UniTask CloseViewInternal(UiViewBase view, UiViewBase? nextView, bool isCloseAndOpen = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewInternal_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj.nextView = nextView;
		obj.isCloseAndOpen = isCloseAndOpen;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewInternal_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseHistoryRingViewAsync_003Ed__22))]
	public UniTask CloseHistoryRingViewAsync(EUiViewName viewName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseHistoryRingViewAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseHistoryRingViewAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PushCameraHandleByOpenView(UiViewBase view, EUiCameraHandleOperationType operationType = EUiCameraHandleOperationType.Blend)
	{
		if (view is IUiViewCameraBehavior uiViewCameraBehavior)
		{
			uiViewCameraBehavior.PushCameraHandleByOpenView(view.ViewInfo.Name, view.GetViewId(), operationType);
		}
		else
		{
			UiCameraController.Instance.PushCameraHandleByOpenView(view.ViewInfo.Name, view.GetViewId(), operationType);
		}
	}

	private void PopCameraHandleByCloseView(UiViewBase view, UiViewBase? nextView, EUiCameraHandleOperationType operationType)
	{
		if (view is IUiViewCameraBehavior uiViewCameraBehavior)
		{
			uiViewCameraBehavior.PopCameraHandleByCloseView(view.ViewInfo.Name, nextView?.ViewInfo?.Name, view.GetViewId(), operationType);
		}
		else
		{
			UiCameraController.Instance.PopCameraHandleByCloseView(view.ViewInfo.Name, nextView?.ViewInfo?.Name, view.GetViewId(), operationType);
		}
	}

	private bool CheckContainerHasSameView(EUiViewName viewName)
	{
		return NameToViewSetMap.ContainsKey(viewName);
	}

	public override void ClearContainer(bool isSeamlessTravel)
	{
		List<UiViewBase> list = new List<UiViewBase>();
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
		Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "ClearContainer 清栈", default(ReadOnlySpan<(string, object)>));
	}

	[AsyncStateMachine(typeof(_003CBeforeClearContainerAsync_003Ed__27))]
	public override UniTask BeforeClearContainerAsync(bool isSeamlessTravel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CBeforeClearContainerAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isSeamlessTravel = isSeamlessTravel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeforeClearContainerAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideViewByPlot_003Ed__28))]
	public UniTask HideViewByPlot()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHideViewByPlot_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideViewByPlot_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowViewByPlot_003Ed__29))]
	public UniTask ShowViewByPlot(Func<UniTask> destroyOtherView = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowViewByPlot_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.destroyOtherView = destroyOtherView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowViewByPlot_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitSwitchToPlotPending_003Ed__30))]
	public UniTask WaitSwitchToPlotPending()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitSwitchToPlotPending_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitSwitchToPlotPending_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TryUnlock()
	{
		if (Operating)
		{
			Unlock("TryUnlock");
		}
	}

	private UiViewPending AddPendingView(UiViewBase view, EViewPendingType type, UiViewBase? nextView = null)
	{
		UiViewPending uiViewPending = new UiViewPending(view, type, nextView);
		if (ViewPendingList.Count > 0)
		{
			List<UiViewPending> viewPendingList = ViewPendingList;
			UiViewPending uiViewPending2 = viewPendingList[viewPendingList.Count - 1];
			if (uiViewPending2.Equal(uiViewPending))
			{
				Log.Instance.Warn((ELogModule)196, (ELogAuthor)16, "界面缓存操做重复", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
				uiViewPending.ExecutePromise?.SetResult(true);
				return uiViewPending;
			}
			if (uiViewPending2.IsPairWith(uiViewPending))
			{
				ViewPendingList.RemoveAt(ViewPendingList.Count - 1);
				UiManager.Instance.RemoveView(view.GetViewId());
				Log.Instance.Warn((ELogModule)196, (ELogAuthor)16, "界面缓存操作成对, 自动移除上一个", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
				uiViewPending.ExecutePromise?.SetResult(true);
				return uiViewPending;
			}
		}
		ViewPendingList.Add(uiViewPending);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("界面", view.ViewInfo.Name);
		buffer[1] = ("操作类型", type);
		instance.Info((ELogModule)196, (ELogAuthor)16, "缓存界面操作", (ReadOnlySpan<(string, object)>)buffer);
		return uiViewPending;
	}

	private void DeleteDoublyLinkData(DoublyLinkedNode<UiViewBase> node)
	{
		if (node != null)
		{
			DoublyLinked.Remove(node);
			DoublyLinkNodeMap.Remove(node.Element);
			if (DoublyLinkNodeMap.Count == 0)
			{
				UiModel.Instance.InNormalQueue = false;
				EventSystem.Instance.Emit(EEventName.ExitNormalQueueState);
			}
		}
	}

	private void AddDoubleLinkData(UiViewBase view)
	{
		DoublyLinkedNode<UiViewBase> val = null;
		DoublyLinkedNode<UiViewBase> val2 = DoublyLinked.Find((Func<DoublyLinkedNode<UiViewBase>, bool>)((DoublyLinkedNode<UiViewBase> node) => node.Element == null || view.ViewInfo.SortIndex < node.Element.ViewInfo.SortIndex));
		val = ((val2.Pre == null) ? DoublyLinked.AddTail(view) : DoublyLinked.Insert(view, val2.Pre));
		DoublyLinkNodeMap[view] = val;
		UiModel.Instance.InNormalQueue = true;
		Log.Instance.Info((ELogModule)196, (ELogAuthor)16, "缓存界面进入等待队列", new ReadOnlySpan<(string, object)>(("ViewName", (object)view.ViewInfo.Name)));
	}

	public bool IsViewPendingListEmpty()
	{
		return ViewPendingList.Count == 0;
	}

	private bool CheckMainViewAtBottom(UiViewBase view)
	{
		if (view.ViewInfo.GetContainerLayerType() != ELayerType.Normal)
		{
			return true;
		}
		if (Stack.Size >= 1)
		{
			return true;
		}
		if (view.ViewInfo.Name == UiModel.Instance.MainViewName || UiModel.Instance.NormalStackBottomWhiteSet.Contains(view.ViewInfo.Name))
		{
			return true;
		}
		return false;
	}
}
