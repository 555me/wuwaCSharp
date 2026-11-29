using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Gameplay.WuWaGo;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.WuwaGo.Controller;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.View;

public class WuWaGoView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EViewComponent
	{
		CaptionItem,
		ProgressPanelItem,
		ProgressText,
		ProgressHorizontalLayout,
		ProgressItem,
		DialogueBubblePanel,
		PlayTipBtn,
		TipsIconSprite,
		TipText,
		GameplayTipsText,
		RollbackBtn,
		RollbackBtnNumText,
		InteractionBtn,
		PanelBubble,
		PanelFilter,
		SkipCinematicBtn
	}

	private enum EBoundInputMode
	{
		None,
		MouseKeyboard,
		Touch,
		Gamepad
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnsureProgressItems_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoView _003C_003E4__this;

		public int total;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoView wuWaGoView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011c;
				}
				if (wuWaGoView.ProgressItems.Count < total)
				{
					UUIItem item = wuWaGoView.GetItem(4);
					UUIHorizontalLayout? horizontalLayout = wuWaGoView.GetHorizontalLayout(3);
					UUIItem val2 = ((horizontalLayout != null) ? ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get() : null);
					if (item != null && val2 != null)
					{
						List<UniTask> list = new List<UniTask>();
						for (int i = wuWaGoView.ProgressItems.Count; i < total; i++)
						{
							UUIItem val3 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)val2);
							ProgressItem progressItem = new ProgressItem();
							val3.SetUIActive(true);
							list.Add(progressItem.CreateThenShowByActorAsync(((UActorComponent)val3).GetOwner()));
							wuWaGoView.ProgressItems.Add(progressItem);
						}
						UniTask val4 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureProgressItems_003Ed__51>(ref val, ref this);
							return;
						}
						goto IL_011c;
					}
				}
				goto end_IL_000e;
				IL_011c:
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
	private struct _003CInitCaptionItem_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoView _003C_003E4__this;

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
			WuWaGoView wuWaGoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wuWaGoView.CaptionItem = new CaptionItem();
					UniTask val = wuWaGoView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)wuWaGoView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaptionItem_003Ed__29>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoView wuWaGoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					EventSystem.Instance.Add(EEventName.OnWuWaGoUserRequestRollbackToSavePoint, (Action)wuWaGoView.OnUserRequestRollbackToSavePoint);
					UniTask val = wuWaGoView.InitCaptionItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__27>(ref val2, ref this);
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
				UUIItem? item = wuWaGoView.GetItem(4);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUIItem? item2 = wuWaGoView.GetItem(13);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				BP_WuWaGo_C setting = WuWaGoGlobal.Setting;
				if (setting != null)
				{
					wuWaGoView.HoverMinPixel = setting.HoverMinPixel;
					wuWaGoView.SwipeMinPixelDistance = setting.SwipeMinPixelDistance;
				}
				wuWaGoView.SetInteractionButtonActive(visible: false);
				wuWaGoView.RefreshTipsIconSprite();
				wuWaGoView.RefreshPlayTipButton();
				wuWaGoView.RefreshDialogueBubblePanel();
				wuWaGoView.RefreshRollbackButton();
				wuWaGoView.RefreshSkipCinematicButton();
				wuWaGoView.RefreshInitialProgress();
				wuWaGoView.UiViewSequence?.AddSequenceStartEvent("Talk_In", wuWaGoView.OnStartSequenceEvent);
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
	private struct _003CPlayTipsButtonClickImp_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoView wuWaGoView = _003C_003E4__this;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_0033;
				}
				if (!wuWaGoView.IsPlayingTip && WuWaGoController.Instance.CanUsePlayTip())
				{
					wuWaGoView.IsPlayingTip = true;
					goto IL_0033;
				}
				goto end_IL_000e;
				IL_0033:
				try
				{
					UniTask val2;
					Awaiter val;
					switch (num)
					{
					default:
						val2 = UniTask.WhenAll(new UniTask[2]
						{
							wuWaGoView.PlaySequenceAsync("Icon_Out_3", blockClick: true),
							wuWaGoView.PlaySequenceAsync("Talk_In", blockClick: true)
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTipsButtonClickImp_003Ed__68>(ref val, ref this);
							return;
						}
						goto IL_00dc;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00dc;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_013f;
					case 2:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_013f:
						val.GetResult();
						val2 = UniTask.WhenAll(new UniTask[2]
						{
							wuWaGoView.PlaySequenceAsync("Icon_In_3", blockClick: true),
							wuWaGoView.PlaySequenceAsync("Talk_Out", blockClick: true)
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTipsButtonClickImp_003Ed__68>(ref val, ref this);
							return;
						}
						break;
						IL_00dc:
						val.GetResult();
						val2 = WuWaGoController.Instance.PlayPlayTipCinematicAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTipsButtonClickImp_003Ed__68>(ref val, ref this);
							return;
						}
						goto IL_013f;
					}
					val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						wuWaGoView.IsPlayingTip = false;
					}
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
	private struct _003CRefreshProgressView_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoView _003C_003E4__this;

		public int total;

		public int reached;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoView wuWaGoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = wuWaGoView.EnsureProgressItems(total);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshProgressView_003Ed__50>(ref val2, ref this);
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
				UUIText? text = wuWaGoView.GetText(2);
				if (text != null)
				{
					text.SetText($"{reached}/{total}", true);
				}
				for (int i = 0; i < wuWaGoView.ProgressItems.Count; i++)
				{
					wuWaGoView.ProgressItems[i].SetActive(i < reached);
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
	private struct _003CRunWithFilterMaskAsync_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoView _003C_003E4__this;

		public Func<UniTask> action;

		private UUIItem _003CfilterItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected Obj, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoView wuWaGoView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003CfilterItem_003E5__2 = wuWaGoView.GetItem(14);
					UUIItem val = _003CfilterItem_003E5__2;
					if (val != null)
					{
						val.SetUIActive(true);
					}
				}
				try
				{
					Awaiter val3;
					if (num != 0)
					{
						CustomPromise<UniTaskVoid> minDelayPromise = new CustomPromise<UniTaskVoid>();
						TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
						{
							//IL_0008: Unknown result type (might be due to invalid IL or missing references)
							//IL_000e: Unknown result type (might be due to invalid IL or missing references)
							minDelayPromise.SetResult(default(UniTaskVoid));
						}), 500f, (Stat)null, (string)null, true, 1f);
						UniTask val2 = UniTask.WhenAll(new UniTask[2]
						{
							action(),
							UniTask<UniTaskVoid>.op_Implicit(minDelayPromise.Promise)
						});
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunWithFilterMaskAsync_003Ed__74>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val3.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						UUIItem val4 = _003CfilterItem_003E5__2;
						if (val4 != null)
						{
							val4.SetUIActive(false);
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfilterItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfilterItem_003E5__2 = null;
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

	private CaptionItem? CaptionItem;

	private readonly List<ProgressItem> ProgressItems = new List<ProgressItem>();

	private const int MaskMinDurationMs = 500;

	private const int InteractionHintCustomSubReason = 1;

	private EBoundInputMode CurrentInputMode;

	private int? TouchTrackingId;

	private readonly Vector TouchStartPosition = Vector.Create();

	private bool HasMouseDown;

	private readonly Vector2D MouseDownPosition = Vector2D.Create(0.0, 0.0);

	private bool HasLastPreview;

	private double LastPreviewX;

	private double LastPreviewY;

	private float HoverMinPixel;

	private float SwipeMinPixelDistance;

	private bool CinematicPlaying;

	private bool PlayTipAvailable;

	private bool RollbackAvailable;

	private bool IsPlayingTip;

	private const double GamepadTriggerThreshold = 0.30000001192092896;

	private const double GamepadReleaseThreshold = 0.15000000596046448;

	private double GamepadAxisForward;

	private double GamepadAxisRight;

	private bool GamepadDirectionLatched;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnPlayTipsButtonClick));
		num++;
		span2[num] = (10, new Action(OnRollbackButtonClick));
		num++;
		span2[num] = (12, new Action(OnInteractionButtonClick));
		num++;
		span2[num] = (15, new Action(OnSkipCinematicButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__27))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnWuWaGoUserRequestRollbackToSavePoint, (Action)OnUserRequestRollbackToSavePoint);
		base.OnBeforeDestroy();
	}

	[AsyncStateMachine(typeof(_003CInitCaptionItem_003Ed__29))]
	private UniTask InitCaptionItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaptionItem_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaptionItem_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		BattleUiModel.Instance.ChildViewData.AddBattleUiCommonChildVisibleReason(EBattleUiCommonChildVisibleReason.SurvivorsRogue);
		BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.InteractionHint, bVisible: false, dispatchEvent: true, 1);
		EventSystem.Instance.Emit(EEventName.ActiveBattleView);
	}

	protected override void OnAfterHide()
	{
		BattleUiModel.Instance.ChildViewData.RemoveBattleUiCommonChildVisibleReason(EBattleUiCommonChildVisibleReason.SurvivorsRogue);
		BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.InteractionHint, bVisible: true, dispatchEvent: true, 1);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Add<bool>(EEventName.OnWuWaGoInteractionAvailable, OnInteractionAvailableChanged);
		EventSystem.Instance.Add<bool>(EEventName.OnWuWaGoPlayTipAvailable, OnPlayTipAvailableChanged);
		EventSystem.Instance.Add<bool>(EEventName.OnWuWaGoMainControlInputAcceptingChanged, OnMainControlInputAcceptingChanged);
		EventSystem.Instance.Add<int, int>(EEventName.OnWuWaGoProgressUpdate, OnProgressUpdate);
		EventSystem.Instance.Add<bool>(EEventName.OnWuWaGoRollbackAvailable, OnRollbackAvailableChanged);
		EventSystem.Instance.Add<bool>(EEventName.OnWuWaGoCinematicPlayingChanged, OnCinematicPlayingChanged);
		EventSystem.Instance.Add<bool, string>(EEventName.OnWuWaGoDamageBatchStateChanged, OnDamageBatchStateChanged);
		RefreshInputBinding();
		RefreshRollbackButton();
		RefreshCaptionButtons();
	}

	protected override void OnRemoveEventListener()
	{
		UnbindAllInput();
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Remove<bool>(EEventName.OnWuWaGoInteractionAvailable, OnInteractionAvailableChanged);
		EventSystem.Instance.Remove<bool>(EEventName.OnWuWaGoPlayTipAvailable, OnPlayTipAvailableChanged);
		EventSystem.Instance.Remove<bool>(EEventName.OnWuWaGoMainControlInputAcceptingChanged, OnMainControlInputAcceptingChanged);
		EventSystem.Instance.Remove<int, int>(EEventName.OnWuWaGoProgressUpdate, OnProgressUpdate);
		EventSystem.Instance.Remove<bool>(EEventName.OnWuWaGoRollbackAvailable, OnRollbackAvailableChanged);
		EventSystem.Instance.Remove<bool>(EEventName.OnWuWaGoCinematicPlayingChanged, OnCinematicPlayingChanged);
		EventSystem.Instance.Remove<bool, string>(EEventName.OnWuWaGoDamageBatchStateChanged, OnDamageBatchStateChanged);
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshInputBinding();
	}

	private void OnInteractionAvailableChanged(bool available)
	{
		SetInteractionButtonActive(available);
		UiViewSequence?.PlaySequence(available ? "Icon_In_1" : "Icon_Out_1", blockClick: true);
	}

	private void SetInteractionButtonActive(bool visible)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(12);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(visible);
			}
		}
	}

	private void OnPlayTipAvailableChanged(bool available)
	{
		PlayTipAvailable = available;
		RefreshPlayTipButton();
		RefreshDialogueBubblePanel();
	}

	private void RefreshPlayTipButton()
	{
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(PlayTipAvailable && WuWaGoController.Instance.CanUsePlayTip());
		}
	}

	private void OnMainControlInputAcceptingChanged(bool accepting)
	{
		RefreshPlayTipButton();
	}

	private void OnRollbackAvailableChanged(bool available)
	{
		RollbackAvailable = available;
		RefreshRollbackButton();
	}

	private void RefreshRollbackButton()
	{
		UUIButtonComponent? button = GetButton(10);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!CinematicPlaying && !IsDamageBatchActive() && RollbackAvailable);
		}
	}

	private void OnCinematicPlayingChanged(bool playing)
	{
		CinematicPlaying = playing;
		RefreshPlayTipButton();
		RefreshRollbackButton();
		RefreshSkipCinematicButton();
		RefreshCaptionButtons();
		RefreshDialogueBubblePanel();
	}

	private void OnDamageBatchStateChanged(bool isActive, string reason)
	{
		RefreshRollbackButton();
		RefreshCaptionButtons();
		RefreshPlayTipButton();
	}

	private bool IsDamageBatchActive()
	{
		return WuWaGoController.Instance.IsDamageBatchActive();
	}

	private void RefreshCaptionButtons()
	{
		CaptionItem?.SetCloseButtonInteractive(!CinematicPlaying && !IsDamageBatchActive());
		CaptionItem?.SetRightTopButtonsVisible(!CinematicPlaying);
	}

	private void RefreshSkipCinematicButton()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(15);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(CinematicPlaying);
			}
		}
	}

	private void OnSkipCinematicButtonClick()
	{
		WuWaGoController.Instance.RequestInterruptPlayTipCinematic();
	}

	private void RefreshInitialProgress()
	{
		int progressTotalGridCount = WuWaGoModel.Instance.GameData.ProgressTotalGridCount;
		OnProgressUpdate(0, progressTotalGridCount);
	}

	private void OnProgressUpdate(int reached, int total)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		RefreshProgressView(reached, total);
	}

	[AsyncStateMachine(typeof(_003CRefreshProgressView_003Ed__50))]
	private UniTask RefreshProgressView(int reached, int total)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshProgressView_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reached = reached;
		obj.total = total;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshProgressView_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnsureProgressItems_003Ed__51))]
	private UniTask EnsureProgressItems(int total)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureProgressItems_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.total = total;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureProgressItems_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshInputBinding()
	{
		EBoundInputMode eBoundInputMode = EBoundInputMode.None;
		if (Info.Instance.IsInTouch())
		{
			eBoundInputMode = EBoundInputMode.Touch;
		}
		else if (Info.Instance.IsInGamepad())
		{
			eBoundInputMode = EBoundInputMode.Gamepad;
		}
		else if (Info.Instance.IsInKeyBoard())
		{
			eBoundInputMode = EBoundInputMode.MouseKeyboard;
		}
		if (eBoundInputMode != CurrentInputMode)
		{
			UnbindAllInput();
			CurrentInputMode = eBoundInputMode;
			switch (eBoundInputMode)
			{
			case EBoundInputMode.MouseKeyboard:
				BindMouseInput();
				break;
			case EBoundInputMode.Touch:
				BindTouchInput();
				break;
			case EBoundInputMode.Gamepad:
				BindGamepadInput();
				break;
			}
		}
	}

	private void UnbindAllInput()
	{
		switch (CurrentInputMode)
		{
		case EBoundInputMode.MouseKeyboard:
			UnbindMouseInput();
			break;
		case EBoundInputMode.Touch:
			UnbindTouchInput();
			break;
		case EBoundInputMode.Gamepad:
			UnbindGamepadInput();
			break;
		}
		CurrentInputMode = EBoundInputMode.None;
		TouchTrackingId = null;
		HasMouseDown = false;
		HasLastPreview = false;
		LastPreviewX = 0.0;
		LastPreviewY = 0.0;
	}

	private void BindMouseInput()
	{
		InputDistributeController.Instance.BindAction("UI左键点击", OnMouseClick);
	}

	private void UnbindMouseInput()
	{
		InputDistributeController.Instance.UnBindAction("UI左键点击", OnMouseClick);
	}

	private void BindTouchInput()
	{
		InputDistributeController.Instance.BindTouches(new int[1], OnTouch);
	}

	private void UnbindTouchInput()
	{
		InputDistributeController.Instance.UnBindTouches(new _003C_003Ez__ReadOnlySingleElementList<int>(0), OnTouch);
	}

	private void BindGamepadInput()
	{
		InputDistributeController.Instance.BindAxis("UiMoveForward", OnGamepadAxis);
		InputDistributeController.Instance.BindAxis("UiMoveRight", OnGamepadAxis);
	}

	private void UnbindGamepadInput()
	{
		InputDistributeController.Instance.UnBindAxis("UiMoveForward", OnGamepadAxis);
		InputDistributeController.Instance.UnBindAxis("UiMoveRight", OnGamepadAxis);
		GamepadAxisForward = 0.0;
		GamepadAxisRight = 0.0;
		GamepadDirectionLatched = false;
	}

	protected override void OnTick(float delta)
	{
		if (CurrentInputMode != EBoundInputMode.MouseKeyboard)
		{
			return;
		}
		WuWaGoMainControlRole? mainControlRole = WuWaGoModel.Instance.GameData.MainControlRole;
		if (mainControlRole == null || !mainControlRole.IsAcceptingInput)
		{
			return;
		}
		TsCharacterController characterController = Global.CharacterController;
		if (characterController != null)
		{
			Vector2D cursorPosition = characterController.GetCursorPosition();
			if (cursorPosition != null && (!HasLastPreview || !(Math.Abs(cursorPosition.X - LastPreviewX) + Math.Abs(cursorPosition.Y - LastPreviewY) < (double)HoverMinPixel)))
			{
				HasLastPreview = true;
				LastPreviewX = cursorPosition.X;
				LastPreviewY = cursorPosition.Y;
				EventSystem.Instance.Emit(EEventName.OnWuWaGoUserPreviewScreen, (int)cursorPosition.X, (int)cursorPosition.Y);
			}
		}
	}

	private void OnMouseClick(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification ii)
	{
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return;
		}
		Vector2D cursorPosition = characterController.GetCursorPosition();
		if (cursorPosition != null)
		{
			if (actionType == InputDistributeDefine.EActionType.Press)
			{
				HasMouseDown = true;
				MouseDownPosition.Set(cursorPosition.X, cursorPosition.Y);
			}
			else if (HasMouseDown)
			{
				HasMouseDown = false;
				HandleMouseRelease(cursorPosition);
			}
		}
	}

	private void HandleMouseRelease(Vector2D endPosition)
	{
		double num = endPosition.X - MouseDownPosition.X;
		double num2 = endPosition.Y - MouseDownPosition.Y;
		if (Math.Sqrt(num * num + num2 * num2) >= (double)SwipeMinPixelDistance)
		{
			EventSystem.Instance.Emit(EEventName.OnWuWaGoUserPickDirection, num, num2);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnWuWaGoUserPickScreen, (int)endPosition.X, (int)endPosition.Y);
		}
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification ii)
	{
		switch (touchData.TouchType)
		{
		case InputDistributeDefine.ETouchType.TouchBegin:
			TouchTrackingId = touchData.TouchId;
			TouchStartPosition.Set(touchData.TouchPosition.X, touchData.TouchPosition.Y, 0.0);
			break;
		case InputDistributeDefine.ETouchType.TouchEnd:
			if (TouchTrackingId == touchData.TouchId)
			{
				HandleTouchEnd(touchData.TouchPosition);
				TouchTrackingId = null;
			}
			break;
		case InputDistributeDefine.ETouchType.TouchMove:
			break;
		}
	}

	private void HandleTouchEnd(Vector endPosition)
	{
		double num = endPosition.X - TouchStartPosition.X;
		double num2 = endPosition.Y - TouchStartPosition.Y;
		if (Math.Sqrt(num * num + num2 * num2) >= (double)SwipeMinPixelDistance)
		{
			EventSystem.Instance.Emit(EEventName.OnWuWaGoUserPickDirection, num, num2);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnWuWaGoUserPickScreen, (int)endPosition.X, (int)endPosition.Y);
		}
	}

	private void OnGamepadAxis(string axisName, float value, InputIdentification ii)
	{
		if (axisName == "UiMoveForward")
		{
			GamepadAxisForward = value;
		}
		else
		{
			if (!(axisName == "UiMoveRight"))
			{
				return;
			}
			GamepadAxisRight = value;
		}
		UpdateGamepadDirection();
	}

	private void UpdateGamepadDirection()
	{
		double gamepadAxisForward = GamepadAxisForward;
		double gamepadAxisRight = GamepadAxisRight;
		double num = Math.Sqrt(gamepadAxisForward * gamepadAxisForward + gamepadAxisRight * gamepadAxisRight);
		if (GamepadDirectionLatched)
		{
			if (num < 0.15000000596046448)
			{
				GamepadDirectionLatched = false;
			}
		}
		else if (!(num < 0.30000001192092896))
		{
			EventSystem.Instance.Emit(EEventName.OnWuWaGoUserPickDirection, gamepadAxisRight, 0.0 - gamepadAxisForward);
			GamepadDirectionLatched = true;
		}
	}

	private void OnPlayTipsButtonClick()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		PlayTipsButtonClickImp();
	}

	[AsyncStateMachine(typeof(_003CPlayTipsButtonClickImp_003Ed__68))]
	private UniTask PlayTipsButtonClickImp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTipsButtonClickImp_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTipsButtonClickImp_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnStartSequenceEvent(string sequenceName)
	{
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(true);
		}
	}

	private void RefreshDialogueBubblePanel()
	{
		bool uIActive = CinematicPlaying || PlayTipAvailable;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshTipsIconSprite()
	{
		UUISprite sprite = GetSprite(7);
		if (sprite != null)
		{
			string resourceId = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? "SP_LaHaiLuoCubeMoveTipIconF" : "SP_LaHaiLuoCubeMoveTipIconM");
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			SetSpriteByPath(resourcePath, sprite, setSize: false);
		}
	}

	private void OnRollbackButtonClick()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RunWithFilterMaskAsync(() =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return WuWaGoController.Instance.RollbackToLastStepAsync();
		}));
	}

	private void OnUserRequestRollbackToSavePoint()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RunWithFilterMaskAsync(() =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return WuWaGoController.Instance.RollbackToSavePointAsync();
		}));
	}

	[AsyncStateMachine(typeof(_003CRunWithFilterMaskAsync_003Ed__74))]
	private UniTask RunWithFilterMaskAsync(Func<UniTask> action)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunWithFilterMaskAsync_003Ed__74 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.action = action;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunWithFilterMaskAsync_003Ed__74>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnInteractionButtonClick()
	{
		EventSystem.Instance.Emit(EEventName.OnWuWaGoUserUseInteraction);
	}
}
