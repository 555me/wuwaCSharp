using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryPickUpBackpackView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		EquipPanel,
		BackpackPanel,
		PickUpPanel,
		AttachPanel,
		CaptionItem,
		PanelTips,
		BtnMask,
		DescToggleItem,
		DeletePanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBackpackPanel_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPickUpBackpackView _003C_003E4__this;

		private HonamiStoryBackpackData _003CbackpackData_003E5__2;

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
			HonamiStoryPickUpBackpackView honamiStoryPickUpBackpackView = _003C_003E4__this;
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
					_003CbackpackData_003E5__2 = HonamiStoryModel.Instance.GetBackPackData(2);
					honamiStoryPickUpBackpackView.BackpackPanel = new HonamiStoryBackpackPanel();
					honamiStoryPickUpBackpackView.BackpackPanel.OnEnterGridCb = honamiStoryPickUpBackpackView.OnEnterItem;
					honamiStoryPickUpBackpackView.BackpackPanel.OnExitGridCb = honamiStoryPickUpBackpackView.OnExitItem;
					honamiStoryPickUpBackpackView.BackpackPanel.OnDownGridCb = honamiStoryPickUpBackpackView.OnExitItem;
					honamiStoryPickUpBackpackView.BackpackPanel.OnClickedGridCb = honamiStoryPickUpBackpackView.OnClickItem;
					honamiStoryPickUpBackpackView.DragController.RegisterPanel(honamiStoryPickUpBackpackView.BackpackPanel);
					honamiStoryPickUpBackpackView.BackpackLogicController.RegisterPanel(honamiStoryPickUpBackpackView.BackpackPanel);
					honamiStoryPickUpBackpackView.BackpackPanel.RegisterDragController(honamiStoryPickUpBackpackView.DragController);
					val2 = honamiStoryPickUpBackpackView.BackpackPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryPickUpBackpackView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBackpackPanel_003Ed__22>(ref val, ref this);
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
				val2 = honamiStoryPickUpBackpackView.BackpackPanel.Init(_003CbackpackData_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBackpackPanel_003Ed__22>(ref val, ref this);
					return;
				}
				goto IL_0197;
				IL_0197:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbackpackData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbackpackData_003E5__2 = null;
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
	private struct _003CInitDiscardBackpackPanel_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPickUpBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryPickUpBackpackView honamiStoryPickUpBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryPickUpBackpackView.DiscardPanel = new HonamiStoryDiscardBackpackPanel();
					honamiStoryPickUpBackpackView.DragController.RegisterPanel(honamiStoryPickUpBackpackView.DiscardPanel);
					honamiStoryPickUpBackpackView.DiscardPanel.RegisterDragController(honamiStoryPickUpBackpackView.DragController);
					UniTask val = honamiStoryPickUpBackpackView.DiscardPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryPickUpBackpackView.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDiscardBackpackPanel_003Ed__23>(ref val2, ref this);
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
	private struct _003CInitPickUpPanel_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPickUpBackpackView _003C_003E4__this;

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
			HonamiStoryPickUpBackpackView honamiStoryPickUpBackpackView = _003C_003E4__this;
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
					honamiStoryPickUpBackpackView.PickUpPanel = new HonamiStoryBackpackPanel();
					honamiStoryPickUpBackpackView.PickUpPanel.OnEnterGridCb = honamiStoryPickUpBackpackView.OnEnterItem;
					honamiStoryPickUpBackpackView.PickUpPanel.OnExitGridCb = honamiStoryPickUpBackpackView.OnExitItem;
					honamiStoryPickUpBackpackView.PickUpPanel.OnDownGridCb = honamiStoryPickUpBackpackView.OnExitItem;
					honamiStoryPickUpBackpackView.PickUpPanel.OnClickedGridCb = honamiStoryPickUpBackpackView.OnClickItem;
					honamiStoryPickUpBackpackView.DragController.RegisterPanel(honamiStoryPickUpBackpackView.PickUpPanel);
					honamiStoryPickUpBackpackView.BackpackLogicController.RegisterPanel(honamiStoryPickUpBackpackView.PickUpPanel);
					honamiStoryPickUpBackpackView.PickUpPanel.RegisterDragController(honamiStoryPickUpBackpackView.DragController);
					val2 = honamiStoryPickUpBackpackView.PickUpPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryPickUpBackpackView.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPickUpPanel_003Ed__25>(ref val, ref this);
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
				val2 = honamiStoryPickUpBackpackView.PickUpPanel.Init(_003CpickBackpackData_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPickUpPanel_003Ed__25>(ref val, ref this);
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
	private struct _003CInitPlayerBackpackPanel_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPickUpBackpackView _003C_003E4__this;

		private HonamiStoryPlayerBackpackData _003CplayerData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryPickUpBackpackView honamiStoryPickUpBackpackView = _003C_003E4__this;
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
						goto IL_01bd;
					}
					_003CplayerData_003E5__2 = HonamiStoryModel.Instance.GetPlayerBackpackData();
					honamiStoryPickUpBackpackView.EquipPanel = new HonamiStoryEquipBackpackPanel();
					honamiStoryPickUpBackpackView.EquipPanel.OnEnterGridCb = honamiStoryPickUpBackpackView.OnEnterItem;
					honamiStoryPickUpBackpackView.EquipPanel.ViewPanelHeight = honamiStoryPickUpBackpackView.BasePanelHeight;
					honamiStoryPickUpBackpackView.EquipPanel.OnExitGridCb = honamiStoryPickUpBackpackView.OnExitItem;
					honamiStoryPickUpBackpackView.EquipPanel.OnDownGridCb = honamiStoryPickUpBackpackView.OnExitItem;
					honamiStoryPickUpBackpackView.EquipPanel.OnCheckAttrGridCb = honamiStoryPickUpBackpackView.OnCheckAttrItem;
					honamiStoryPickUpBackpackView.EquipPanel.OnClickedGridCb = honamiStoryPickUpBackpackView.OnClickItem;
					honamiStoryPickUpBackpackView.DragController.RegisterPanel(honamiStoryPickUpBackpackView.EquipPanel);
					honamiStoryPickUpBackpackView.BackpackLogicController.RegisterPanel(honamiStoryPickUpBackpackView.EquipPanel);
					honamiStoryPickUpBackpackView.EquipPanel.RegisterDragController(honamiStoryPickUpBackpackView.DragController);
					val2 = honamiStoryPickUpBackpackView.EquipPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryPickUpBackpackView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPlayerBackpackPanel_003Ed__21>(ref val, ref this);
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
				val2 = honamiStoryPickUpBackpackView.EquipPanel.Init(_003CplayerData_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPlayerBackpackPanel_003Ed__21>(ref val, ref this);
					return;
				}
				goto IL_01bd;
				IL_01bd:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CplayerData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CplayerData_003E5__2 = null;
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
	private struct _003CInitTipsItem_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPickUpBackpackView _003C_003E4__this;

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
			HonamiStoryPickUpBackpackView honamiStoryPickUpBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryPickUpBackpackView.TipsItem = new HonamiStoryItemTipsBase();
					honamiStoryPickUpBackpackView.TipsItem.SetTipsState(EHonamiStoryTipsState.InGame);
					honamiStoryPickUpBackpackView.TipsItem.SetMaskAttach(honamiStoryPickUpBackpackView.GetButton(6));
					UUIButtonComponent? button = honamiStoryPickUpBackpackView.GetButton(6);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
					}
					honamiStoryPickUpBackpackView.OnTipsClickCb = honamiStoryPickUpBackpackView.TipsItem.OnClickedMask;
					UniTask val = honamiStoryPickUpBackpackView.TipsItem.CreateByResourceIdAsync("UiItem_TipHonamiStoryItem", honamiStoryPickUpBackpackView.GetItem(5));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTipsItem_003Ed__24>(ref val2, ref this);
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
				honamiStoryPickUpBackpackView.TipsItem.SetEnable(value: false);
				honamiStoryPickUpBackpackView.BackpackLogicController.RegisterTipsItem(honamiStoryPickUpBackpackView.TipsItem);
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryPickUpBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryPickUpBackpackView honamiStoryPickUpBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryPickUpBackpackView.BasePanelHeight = honamiStoryPickUpBackpackView.GetItem(1).GetHeight();
					HonamiStoryModel.Instance.SetBackpackLogic(honamiStoryPickUpBackpackView.BackpackLogicController);
					honamiStoryPickUpBackpackView.BackpackLogicController.SetInteractController(honamiStoryPickUpBackpackView.DragController);
					honamiStoryPickUpBackpackView.CaptionItem = new PopupCaptionItem(honamiStoryPickUpBackpackView.GetItem(4));
					honamiStoryPickUpBackpackView.CaptionItem.SetCloseCallBack(honamiStoryPickUpBackpackView.OnClickCloseButton);
					honamiStoryPickUpBackpackView.CaptionItem.SetHelpCallBack(() =>
					{
						HelpController.Instance.OpenHelpById(434);
					});
					int activityId = HonamiStoryModel.Instance.ActivityId;
					Nullable honamiStoryActivityConfig = HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(activityId);
					honamiStoryPickUpBackpackView.TipsItemDetail = new HonamiStoryItemTipsDetail();
					honamiStoryPickUpBackpackView.TipsItemHotkey = new HonamiStoryItemTipsHotKey();
					honamiStoryPickUpBackpackView.TipsAttrChange = new HonamiStoryItemTipsAttrChange();
					honamiStoryPickUpBackpackView.DescToggleItem = new HonamiStorySkillDescToggle();
					HonamiStoryModel.Instance.GetGamepadLogic().InitInteract(honamiStoryPickUpBackpackView.GetItem(3));
					UniTask[] array = new UniTask[10];
					PopupCaptionItem? captionItem = honamiStoryPickUpBackpackView.CaptionItem;
					int[] array2 = new int[1];
					HonamiStoryActivity value = honamiStoryActivityConfig.Value;
					array2[0] = value.InnerItemId;
					array[0] = captionItem.SetCurrencyItemList(array2);
					array[1] = honamiStoryPickUpBackpackView.DragController.Init(honamiStoryPickUpBackpackView.GetItem(3));
					array[2] = honamiStoryPickUpBackpackView.InitBackpackPanel();
					array[3] = honamiStoryPickUpBackpackView.InitPlayerBackpackPanel();
					array[4] = honamiStoryPickUpBackpackView.InitPickUpPanel();
					array[5] = honamiStoryPickUpBackpackView.InitDiscardBackpackPanel();
					array[6] = honamiStoryPickUpBackpackView.DescToggleItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryPickUpBackpackView.GetItem(7)).GetOwner());
					array[7] = honamiStoryPickUpBackpackView.TipsItemDetail.CreateByResourceIdAsync("UiItem_TipHonamiStoryItemDetail", honamiStoryPickUpBackpackView.GetItem(5));
					array[8] = honamiStoryPickUpBackpackView.TipsItemHotkey.CreateByResourceIdAsync("UiItem_TipHonamiStoryHotKey", honamiStoryPickUpBackpackView.GetItem(5));
					array[9] = honamiStoryPickUpBackpackView.TipsAttrChange.CreateByResourceIdAsync("UiItem_TipHonamiStoryAttrChange", honamiStoryPickUpBackpackView.GetItem(5));
					UniTask val = UniTask.WhenAll(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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
				honamiStoryPickUpBackpackView.BackpackLogicController.RegisterBackpackView(null);
				honamiStoryPickUpBackpackView.DragController.RegisterPickUpView(honamiStoryPickUpBackpackView);
				honamiStoryPickUpBackpackView.TipsItemDetail.SetUiActive(visibility: false);
				honamiStoryPickUpBackpackView.TipsItemHotkey.SetUiActive(visibility: false);
				honamiStoryPickUpBackpackView.TipsAttrChange.SetUiActive(visibility: false);
				HonamiStoryModel.Instance.QuickAllRefresh();
				HonamiStoryModel.Instance.GetGamepadLogic().RegisterPanel(honamiStoryPickUpBackpackView.EquipPanel);
				HonamiStoryModel.Instance.GetGamepadLogic().RegisterPanel(honamiStoryPickUpBackpackView.BackpackPanel);
				HonamiStoryModel.Instance.GetGamepadLogic().RegisterPanel(honamiStoryPickUpBackpackView.PickUpPanel);
				honamiStoryPickUpBackpackView.InitSequenceEvents();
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

	private HonamiStoryEquipBackpackPanel EquipPanel;

	private HonamiStoryBackpackPanel BackpackPanel;

	private HonamiStoryBackpackPanel PickUpPanel;

	private HonamiStoryDiscardBackpackPanel DiscardPanel;

	private readonly HonamiStoryInteractController DragController = new HonamiStoryInteractController();

	private readonly HonamiStoryBackpackLogicController BackpackLogicController = new HonamiStoryBackpackLogicController();

	private PopupCaptionItem? CaptionItem;

	private HonamiStoryItemTipsBase? TipsItem;

	private HonamiStoryItemTipsDetail? TipsItemDetail;

	private HonamiStoryItemTipsAttrChange? TipsAttrChange;

	private HonamiStoryItemTipsHotKey? TipsItemHotkey;

	private HonamiStorySkillDescToggle? DescToggleItem;

	private float BasePanelHeight;

	private Action? OnTipsClickCb;

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickMask));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		InitTipsItem();
	}

	protected void InitSequenceEvents()
	{
		UiViewSequence?.AddSequenceFinishEvent("Drag_Hide", (string _) =>
		{
			CaptionItem.SetCloseBtnActive(state: false);
		});
		UiViewSequence?.AddSequenceFinishEvent("Drag_Show", (string _) =>
		{
			CaptionItem.SetCloseBtnActive(state: true);
		});
	}

	protected override void OnBeforeDestroy()
	{
		HonamiStoryModel.Instance.SetGamepadLogic(null);
		HonamiStoryModel.Instance.SetBackpackLogic(null);
	}

	[AsyncStateMachine(typeof(_003CInitPlayerBackpackPanel_003Ed__21))]
	private UniTask InitPlayerBackpackPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPlayerBackpackPanel_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPlayerBackpackPanel_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBackpackPanel_003Ed__22))]
	private UniTask InitBackpackPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBackpackPanel_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBackpackPanel_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDiscardBackpackPanel_003Ed__23))]
	private UniTask InitDiscardBackpackPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDiscardBackpackPanel_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDiscardBackpackPanel_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTipsItem_003Ed__24))]
	private UniTask InitTipsItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTipsItem_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTipsItem_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPickUpPanel_003Ed__25))]
	private UniTask InitPickUpPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPickUpPanel_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPickUpPanel_003Ed__25>(ref obj);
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

	public void ShowTipsHotKeyOnly(HonamiStoryGridItemBase item)
	{
		if (HonamiStoryModel.Instance.GetGamepadLogic() != null)
		{
			TipsItemHotkey.GetRootItem().SetUIParent(GetItem(5), false);
			TipsItemHotkey.SetAutoLocation(item.GetRootItem());
			TipsItemHotkey.SetUiActive(visibility: true);
		}
	}

	public void HideAllTips()
	{
		TipsItem?.SetUiActive(visibility: false);
		TipsItemDetail.SetUiActive(visibility: false);
		TipsAttrChange.SetUiActive(visibility: false);
		TipsItemHotkey.SetUiActive(visibility: false);
	}

	private void ShowTipsDetail(HonamiStoryItemGridItem? item, EHonamiStoryBackpackType type)
	{
		bool flag = HonamiStoryModel.Instance.GetBackpackLogicState() == EHonamiStoryBackpackLogicState.Sell;
		bool active = TipsItem.GetActive();
		if (!((item == null || item.GetData() == null) | flag | active))
		{
			HonamiStoryItemDataBase data = item.GetData();
			HonamiStoryModel.Instance.GetGamepadLogic().SetCurItem(item);
			TipsItemDetail.Refresh(data, type);
			if (Info.Instance.IsInGamepad())
			{
				TipsItemDetail.AddHotKey(TipsItemHotkey.GetRootItem());
			}
			TipsItemDetail.SetAutoLocation(item.GetRootItem());
			TipsItemDetail.SetUiActive(visibility: true);
		}
	}

	private void HideTipsDetail()
	{
		TipsItemDetail.SetUiActive(visibility: false);
	}

	private void ShowTipsAttrChange(HonamiStoryEquipGridItem? item, HonamiStoryInteractOperateAgent operateAgent)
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
		if (honamiStoryEquipItemData == null)
		{
			return;
		}
		TipsAttrChange.SetUiActive(visibility: true);
		if (Info.Instance.IsInGamepad())
		{
			TipsAttrChange.Refresh(honamiStoryEquipItemData, newData, () =>
			{
				TipsAttrChange.GetRootItem().SetUIParent(DragController.GetDragTipsRoot(), false);
				TipsAttrChange.AddHotKey(TipsItemHotkey.GetRootItem());
			});
		}
		else
		{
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
	}

	public void OnEnterGamepadMask()
	{
		UiViewSequence?.PlaySequence("Drag_Hide");
	}

	public void OnExitGamepadMask()
	{
		UiViewSequence?.PlaySequence("Drag_Show");
	}

	public void OnDragBegin()
	{
		UiViewSequence?.PlaySequence("Drag_Hide");
	}

	public void OnDragEnd()
	{
		UiViewSequence?.PlaySequence("Drag_Show");
		TipsItemHotkey?.SetUiActive(visibility: false);
	}

	private void OnClickCloseButton()
	{
		CloseMe();
	}

	private void OnEnterItem(HonamiStoryItemGridItem? item, EHonamiStoryBackpackType type)
	{
		ShowTipsDetail(item, type);
	}

	private void OnExitItem()
	{
		HideTipsDetail();
	}

	private void OnCheckAttrItem(HonamiStoryEquipGridItem? item, HonamiStoryInteractOperateAgent operateAgent)
	{
		ShowTipsAttrChange(item, operateAgent);
	}

	private void OnClickItem(HonamiStoryItemGridItem? data, Vector2D loc, Vector2D size, EHonamiStoryBackpackType packType)
	{
		HideTipsDetail();
		ShowTips(data, loc, size, packType);
	}

	private void OnClickMask()
	{
		OnTipsClickCb?.Invoke();
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if ((int)last == 2)
		{
			HonamiStoryModel.Instance.GetGamepadLogic().SwitchToKeyboardState();
		}
		else if ((int)now == 2)
		{
			HonamiStoryModel.Instance.GetGamepadLogic().SwitchToGamepadState(isPickUp: true);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		switch (configParams[0])
		{
		case "RolePanel":
		case "Equips":
		case "AddBtn":
		case "UpdateBtn":
			return EquipPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "BtnSell":
		case "ToggleSelect":
		case "BtnReset":
			return BackpackPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
		default:
			return null;
		}
	}
}
