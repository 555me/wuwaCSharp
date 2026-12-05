using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryPickUpMobileView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EDefine
	{
		PanelLeft,
		PanelPickupBox,
		AttachPanel,
		CaptionItem,
		PanelTips,
		BtnMask,
		TogTabA,
		TogTabB,
		MoveUp,
		MoveDown,
		DescToggleItem,
		DeletePanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitDiscardBackpackPanel_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPickUpMobileView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryPickUpMobileView honamiStoryPickUpMobileView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryPickUpMobileView.DiscardPanel = new HonamiStoryDiscardBackpackPanel();
					honamiStoryPickUpMobileView.DragController.RegisterPanel(honamiStoryPickUpMobileView.DiscardPanel);
					honamiStoryPickUpMobileView.DiscardPanel.RegisterDragController(honamiStoryPickUpMobileView.DragController);
					UniTask val = honamiStoryPickUpMobileView.DiscardPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryPickUpMobileView.GetItem(11)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDiscardBackpackPanel_003Ed__18>(ref val2, ref this);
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
	private struct _003CInitEquipBackpackPanel_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPickUpMobileView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryPickUpMobileView honamiStoryPickUpMobileView = _003C_003E4__this;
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
						goto IL_01c8;
					}
					honamiStoryPickUpMobileView.EquipBackpackPanel = new HonamiStoryMobileEquipPanel();
					honamiStoryPickUpMobileView.EquipBackpackPanel.ToggleA = honamiStoryPickUpMobileView.GetExtendToggle(6);
					honamiStoryPickUpMobileView.EquipBackpackPanel.ToggleB = honamiStoryPickUpMobileView.GetExtendToggle(7);
					honamiStoryPickUpMobileView.EquipBackpackPanel.MoveUpItem = honamiStoryPickUpMobileView.GetItem(8);
					honamiStoryPickUpMobileView.EquipBackpackPanel.MoveDownItem = honamiStoryPickUpMobileView.GetItem(9);
					honamiStoryPickUpMobileView.EquipBackpackPanel.OnEnterGridCb = honamiStoryPickUpMobileView.OnEnterItem;
					honamiStoryPickUpMobileView.EquipBackpackPanel.OnExitGridCb = honamiStoryPickUpMobileView.OnExitItem;
					honamiStoryPickUpMobileView.EquipBackpackPanel.OnDownGridCb = honamiStoryPickUpMobileView.OnExitItem;
					honamiStoryPickUpMobileView.EquipBackpackPanel.OnClickedGridCb = honamiStoryPickUpMobileView.OnClickItem;
					honamiStoryPickUpMobileView.DragController.RegisterPanel(honamiStoryPickUpMobileView.EquipBackpackPanel);
					honamiStoryPickUpMobileView.BackpackLogicController.RegisterPanel(honamiStoryPickUpMobileView.EquipBackpackPanel);
					honamiStoryPickUpMobileView.EquipBackpackPanel.RegisterDragController(honamiStoryPickUpMobileView.DragController);
					val2 = honamiStoryPickUpMobileView.EquipBackpackPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryPickUpMobileView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitEquipBackpackPanel_003Ed__17>(ref val, ref this);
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
				val2 = honamiStoryPickUpMobileView.EquipBackpackPanel.Init();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitEquipBackpackPanel_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_01c8;
				IL_01c8:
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
	private struct _003CInitPickUpPanel_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPickUpMobileView _003C_003E4__this;

		private HonamiStoryBackpackData _003CpickBackpackData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryPickUpMobileView honamiStoryPickUpMobileView = _003C_003E4__this;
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
						goto IL_0197;
					}
					_003CpickBackpackData_003E5__2 = HonamiStoryModel.Instance.GetBackPackData(3);
					honamiStoryPickUpMobileView.PickUpPanel = new HonamiStoryBackpackPanel();
					honamiStoryPickUpMobileView.PickUpPanel.OnEnterGridCb = honamiStoryPickUpMobileView.OnEnterItem;
					honamiStoryPickUpMobileView.PickUpPanel.OnExitGridCb = honamiStoryPickUpMobileView.OnExitItem;
					honamiStoryPickUpMobileView.PickUpPanel.OnDownGridCb = honamiStoryPickUpMobileView.OnExitItem;
					honamiStoryPickUpMobileView.PickUpPanel.OnClickedGridCb = honamiStoryPickUpMobileView.OnClickItem;
					honamiStoryPickUpMobileView.DragController.RegisterPanel(honamiStoryPickUpMobileView.PickUpPanel);
					honamiStoryPickUpMobileView.BackpackLogicController.RegisterPanel(honamiStoryPickUpMobileView.PickUpPanel);
					honamiStoryPickUpMobileView.PickUpPanel.RegisterDragController(honamiStoryPickUpMobileView.DragController);
					val2 = honamiStoryPickUpMobileView.PickUpPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryPickUpMobileView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPickUpPanel_003Ed__16>(ref val, ref this);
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
				val2 = honamiStoryPickUpMobileView.PickUpPanel.Init(_003CpickBackpackData_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPickUpPanel_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_0197;
				IL_0197:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpickBackpackData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpickBackpackData_003E5__2 = null;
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
	private struct _003CInitTipsItem_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPickUpMobileView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryPickUpMobileView honamiStoryPickUpMobileView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryPickUpMobileView.TipsItem = new HonamiStoryItemTipsBase();
					honamiStoryPickUpMobileView.TipsItem.SetTipsState(EHonamiStoryTipsState.InGame);
					honamiStoryPickUpMobileView.TipsItem.SetMaskAttach(honamiStoryPickUpMobileView.GetButton(5));
					UUIButtonComponent? button = honamiStoryPickUpMobileView.GetButton(5);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
					}
					honamiStoryPickUpMobileView.OnTipsClickCb = honamiStoryPickUpMobileView.TipsItem.OnClickedMask;
					UniTask val = honamiStoryPickUpMobileView.TipsItem.CreateByResourceIdAsync("UiItem_TipHonamiStoryItem", honamiStoryPickUpMobileView.GetItem(4));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTipsItem_003Ed__19>(ref val2, ref this);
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
				honamiStoryPickUpMobileView.TipsItem.SetEnable(value: false);
				honamiStoryPickUpMobileView.BackpackLogicController.RegisterTipsItem(honamiStoryPickUpMobileView.TipsItem);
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPickUpMobileView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryPickUpMobileView honamiStoryPickUpMobileView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					HonamiStoryModel.Instance.SetBackpackLogic(honamiStoryPickUpMobileView.BackpackLogicController);
					honamiStoryPickUpMobileView.BackpackLogicController.SetInteractController(honamiStoryPickUpMobileView.DragController);
					honamiStoryPickUpMobileView.CaptionItem = new PopupCaptionItem(honamiStoryPickUpMobileView.GetItem(3));
					honamiStoryPickUpMobileView.CaptionItem.SetCloseCallBack(honamiStoryPickUpMobileView.OnClickCloseButton);
					honamiStoryPickUpMobileView.CaptionItem.SetHelpCallBack(() =>
					{
						HelpController.Instance.OpenHelpById(434);
					});
					int activityId = HonamiStoryModel.Instance.ActivityId;
					Nullable honamiStoryActivityConfig = HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(activityId);
					honamiStoryPickUpMobileView.TipsItemDetail = new HonamiStoryItemTipsDetail();
					honamiStoryPickUpMobileView.TipsAttrChange = new HonamiStoryItemTipsAttrChange();
					honamiStoryPickUpMobileView.DescToggleItem = new HonamiStorySkillDescToggle();
					UniTask[] array = new UniTask[8];
					PopupCaptionItem? captionItem = honamiStoryPickUpMobileView.CaptionItem;
					int[] array2 = new int[1];
					HonamiStoryActivity value = honamiStoryActivityConfig.Value;
					array2[0] = value.InnerItemId;
					array[0] = captionItem.SetCurrencyItemList(array2);
					array[1] = honamiStoryPickUpMobileView.DragController.Init(honamiStoryPickUpMobileView.GetItem(2));
					array[2] = honamiStoryPickUpMobileView.InitPickUpPanel();
					array[3] = honamiStoryPickUpMobileView.InitEquipBackpackPanel();
					array[4] = honamiStoryPickUpMobileView.InitDiscardBackpackPanel();
					array[5] = honamiStoryPickUpMobileView.DescToggleItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryPickUpMobileView.GetItem(10)).GetOwner());
					array[6] = honamiStoryPickUpMobileView.TipsItemDetail.CreateByResourceIdAsync("UiItem_TipHonamiStoryItemDetail", honamiStoryPickUpMobileView.GetItem(4));
					array[7] = honamiStoryPickUpMobileView.TipsAttrChange.CreateByResourceIdAsync("UiItem_TipHonamiStoryAttrChange", honamiStoryPickUpMobileView.GetItem(4));
					UniTask val = UniTask.WhenAll(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				honamiStoryPickUpMobileView.BackpackLogicController.RegisterBackpackView(null);
				honamiStoryPickUpMobileView.TipsItemDetail.SetUiActive(visibility: false);
				honamiStoryPickUpMobileView.TipsAttrChange.SetUiActive(visibility: false);
				HonamiStoryModel.Instance.QuickAllRefresh();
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

	private HonamiStoryMobileEquipPanel EquipBackpackPanel;

	private HonamiStoryBackpackPanel PickUpPanel;

	private HonamiStoryDiscardBackpackPanel DiscardPanel;

	private readonly HonamiStoryInteractController DragController = new HonamiStoryInteractController();

	private readonly HonamiStoryBackpackLogicController BackpackLogicController = new HonamiStoryBackpackLogicController();

	private PopupCaptionItem? CaptionItem;

	private HonamiStoryItemTipsBase? TipsItem;

	private HonamiStoryItemTipsDetail? TipsItemDetail;

	private HonamiStoryItemTipsAttrChange? TipsAttrChange;

	private HonamiStorySkillDescToggle? DescToggleItem;

	private Action? OnTipsClickCb;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickMask));
		num++;
		span2[num] = (6, new Action<EToggleState>(OnClickPlayerToggle));
		num++;
		span2[num] = (7, new Action<EToggleState>(OnClickBackpackToggle));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GetItem(8).SetUIActive(false);
		GetItem(9).SetUIActive(false);
		InitTipsItem();
	}

	[AsyncStateMachine(typeof(_003CInitPickUpPanel_003Ed__16))]
	private UniTask InitPickUpPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPickUpPanel_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPickUpPanel_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitEquipBackpackPanel_003Ed__17))]
	private UniTask InitEquipBackpackPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitEquipBackpackPanel_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitEquipBackpackPanel_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDiscardBackpackPanel_003Ed__18))]
	private UniTask InitDiscardBackpackPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDiscardBackpackPanel_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDiscardBackpackPanel_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTipsItem_003Ed__19))]
	private UniTask InitTipsItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTipsItem_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTipsItem_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowTips(HonamiStoryItemGridItem? item, Vector2D loc, Vector2D size, EHonamiStoryBackpackType packType)
	{
		if (item != null && item.GetData() != null)
		{
			DragController.OnClickedItem(isSelected: true, item.GetData().GetIncId(), item);
			HonamiStoryItemDataBase data = item.GetData();
			TipsItem?.Refresh(data, packType, data.GetPosition(), item.OnHideCallback, loc, size);
		}
	}

	protected void ShowTipsAttrChange(HonamiStoryEquipGridItem? item, HonamiStoryInteractOperateAgent operateAgent)
	{
		TipsItemDetail.SetUiActive(visibility: false);
		TipsAttrChange.SetUiActive(visibility: false);
		if (item == null || operateAgent.OperateData == null || operateAgent.OperateData.GetItemType() == EHonamiStoryItemType.Normal)
		{
			return;
		}
		HonamiStoryItemDataBase data = item.GetData();
		if (data == null)
		{
			return;
		}
		HonamiStoryEquipItemData honamiStoryEquipItemData = (HonamiStoryEquipItemData)HonamiStoryModel.Instance.GetItemData(data.GetIncId());
		HonamiStoryEquipItemData newData = (HonamiStoryEquipItemData)HonamiStoryModel.Instance.GetItemData(operateAgent.OperateData.GetIncId());
		if (honamiStoryEquipItemData != null)
		{
			TipsAttrChange.SetUiActive(visibility: true);
			TipsAttrChange.Refresh(honamiStoryEquipItemData, newData, () =>
			{
				TipsAttrChange.GetRootItem().SetUIParent(DragController.GetDragTipsRoot(), false);
			});
		}
	}

	protected override void OnBeforeShow()
	{
		DragController.OnBeforeShow();
		DescToggleItem?.RefreshState();
	}

	private void HideTipsDetail()
	{
		TipsItemDetail.SetUiActive(visibility: false);
	}

	private void ShowTipsDetail(HonamiStoryItemGridItem? item, EHonamiStoryBackpackType type)
	{
		bool flag = HonamiStoryModel.Instance.GetBackpackLogicState() == EHonamiStoryBackpackLogicState.Sell;
		bool flag2 = TipsItem?.GetActive() ?? false;
		bool flag3 = HonamiStoryUtil.IsMobileView();
		if (!((item == null || item.GetData() == null) | flag | flag2 | flag3))
		{
			HonamiStoryItemDataBase data = item.GetData();
			TipsItemDetail.Refresh(data, type);
			TipsItemDetail.SetAutoLocation(item.GetRootItem());
			TipsItemDetail.SetUiActive(visibility: true);
		}
	}

	private void OnClickMask()
	{
		if (OnTipsClickCb != null)
		{
			OnTipsClickCb();
		}
	}

	private void OnClickCloseButton()
	{
		CloseMe();
	}

	private void OnClickPlayerToggle(EToggleState toggleState)
	{
		EquipBackpackPanel.OnClickedEquipToggle();
	}

	private void OnClickBackpackToggle(EToggleState toggleState)
	{
		EquipBackpackPanel.OnClickedBackpackToggle();
	}

	private void OnEnterItem(HonamiStoryItemGridItem? item, EHonamiStoryBackpackType type)
	{
		ShowTipsDetail(item, type);
	}

	private void OnExitItem()
	{
		HideTipsDetail();
	}

	private void OnClickItem(HonamiStoryItemGridItem? data, Vector2D loc, Vector2D size, EHonamiStoryBackpackType packType)
	{
		HideTipsDetail();
		ShowTips(data, loc, size, packType);
	}
}
