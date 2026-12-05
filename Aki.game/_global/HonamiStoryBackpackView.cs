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

public class HonamiStoryBackpackView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		EquipPanel,
		BackpackPanel,
		AttachPanel,
		DeletePanel,
		CaptionItem,
		PanelTips,
		BtnMask,
		DescToggleItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBackpackPanel_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackView _003C_003E4__this;

		private HonamiStoryBackpackData _003CbackpackData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryBackpackView honamiStoryBackpackView = _003C_003E4__this;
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
						goto IL_01cc;
					}
					EHonamiStoryBackpack eHonamiStoryBackpack = ((!HonamiStoryUtil.CheckInHonamiStoryDungeon()) ? EHonamiStoryBackpack.Inventory : EHonamiStoryBackpack.Backpack);
					_003CbackpackData_003E5__2 = HonamiStoryModel.Instance.GetBackPackData((int)eHonamiStoryBackpack);
					if (eHonamiStoryBackpack == EHonamiStoryBackpack.Inventory)
					{
						_003CbackpackData_003E5__2.RefreshOverflowCapacity();
					}
					honamiStoryBackpackView.BackpackPanel = new HonamiStoryBackpackPanel();
					honamiStoryBackpackView.BackpackLogicController.RegisterPanel(honamiStoryBackpackView.BackpackPanel);
					honamiStoryBackpackView.BackpackPanel.OnEnterGridCb = honamiStoryBackpackView.OnEnterItem;
					honamiStoryBackpackView.BackpackPanel.OnExitGridCb = honamiStoryBackpackView.OnExitItem;
					honamiStoryBackpackView.BackpackPanel.OnDownGridCb = honamiStoryBackpackView.OnExitItem;
					honamiStoryBackpackView.BackpackPanel.OnCheckAttrGridCb = honamiStoryBackpackView.OnCheckAttrItem;
					honamiStoryBackpackView.BackpackPanel.OnClickedGridCb = honamiStoryBackpackView.OnClickItem;
					honamiStoryBackpackView.DragController.RegisterPanel(honamiStoryBackpackView.BackpackPanel);
					honamiStoryBackpackView.BackpackPanel.RegisterDragController(honamiStoryBackpackView.DragController);
					val2 = honamiStoryBackpackView.BackpackPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryBackpackView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBackpackPanel_003Ed__21>(ref val, ref this);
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
				val2 = honamiStoryBackpackView.BackpackPanel.Init(_003CbackpackData_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBackpackPanel_003Ed__21>(ref val, ref this);
					return;
				}
				goto IL_01cc;
				IL_01cc:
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
	private struct _003CInitDiscardBackpackPanel_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackView _003C_003E4__this;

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
			HonamiStoryBackpackView honamiStoryBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryBackpackView.DiscardPanel = new HonamiStoryDiscardBackpackPanel();
					honamiStoryBackpackView.DragController.RegisterPanel(honamiStoryBackpackView.DiscardPanel);
					honamiStoryBackpackView.DiscardPanel.RegisterDragController(honamiStoryBackpackView.DragController);
					UniTask val = honamiStoryBackpackView.DiscardPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryBackpackView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDiscardBackpackPanel_003Ed__22>(ref val2, ref this);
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
	private struct _003CInitPlayerBackpackPanel_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackView _003C_003E4__this;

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
			HonamiStoryBackpackView honamiStoryBackpackView = _003C_003E4__this;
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
					honamiStoryBackpackView.EquipPanel = new HonamiStoryEquipBackpackPanel();
					honamiStoryBackpackView.EquipPanel.ViewPanelHeight = honamiStoryBackpackView.BasePanelHeight;
					honamiStoryBackpackView.EquipPanel.OnEnterGridCb = honamiStoryBackpackView.OnEnterItem;
					honamiStoryBackpackView.EquipPanel.OnExitGridCb = honamiStoryBackpackView.OnExitItem;
					honamiStoryBackpackView.EquipPanel.OnDownGridCb = honamiStoryBackpackView.OnExitItem;
					honamiStoryBackpackView.EquipPanel.OnCheckAttrGridCb = honamiStoryBackpackView.OnCheckAttrItem;
					honamiStoryBackpackView.EquipPanel.OnClickedGridCb = honamiStoryBackpackView.OnClickItem;
					honamiStoryBackpackView.BackpackLogicController.RegisterPanel(honamiStoryBackpackView.EquipPanel);
					honamiStoryBackpackView.DragController.RegisterPanel(honamiStoryBackpackView.EquipPanel);
					honamiStoryBackpackView.EquipPanel.RegisterDragController(honamiStoryBackpackView.DragController);
					val2 = honamiStoryBackpackView.EquipPanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryBackpackView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPlayerBackpackPanel_003Ed__20>(ref val, ref this);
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
				val2 = honamiStoryBackpackView.EquipPanel.Init(_003CplayerData_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPlayerBackpackPanel_003Ed__20>(ref val, ref this);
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
	private struct _003CInitTipsItem_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryBackpackView honamiStoryBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryBackpackView.TipsItem = new HonamiStoryItemTipsBase();
					EHonamiStoryTipsState tipsState = ((!HonamiStoryUtil.CheckInHonamiStoryDungeon()) ? EHonamiStoryTipsState.Inventory : EHonamiStoryTipsState.InGame);
					honamiStoryBackpackView.TipsItem.SetTipsState(tipsState);
					honamiStoryBackpackView.TipsItem.SetMaskAttach(honamiStoryBackpackView.GetButton(6));
					UUIButtonComponent? button = honamiStoryBackpackView.GetButton(6);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
					}
					honamiStoryBackpackView.OnTipsClickCb = honamiStoryBackpackView.TipsItem.OnClickedMask;
					UniTask val = honamiStoryBackpackView.TipsItem.CreateByResourceIdAsync("UiItem_TipHonamiStoryItem", honamiStoryBackpackView.GetItem(5));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTipsItem_003Ed__23>(ref val2, ref this);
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
				honamiStoryBackpackView.TipsItem.SetEnable(value: false);
				honamiStoryBackpackView.BackpackLogicController.RegisterTipsItem(honamiStoryBackpackView.TipsItem);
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
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryBackpackView honamiStoryBackpackView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryBackpackView.BackpackLogicController.RegisterBackpackView(honamiStoryBackpackView);
					honamiStoryBackpackView.BasePanelHeight = honamiStoryBackpackView.GetItem(1).GetHeight();
					HonamiStoryModel.Instance.SetBackpackLogic(honamiStoryBackpackView.BackpackLogicController);
					honamiStoryBackpackView.BackpackLogicController.SetInteractController(honamiStoryBackpackView.DragController);
					bool flag = HonamiStoryUtil.CheckInHonamiStoryDungeon();
					honamiStoryBackpackView.CaptionItem = new PopupCaptionItem(honamiStoryBackpackView.GetItem(4));
					honamiStoryBackpackView.CaptionItem.SetCloseCallBack(honamiStoryBackpackView.OnClickCloseButton);
					honamiStoryBackpackView.CaptionItem.SetTitleByTextIdAndArgNew(flag ? "HonamiStory_BackPack" : "HonamiStory_WareHouse");
					honamiStoryBackpackView.CaptionItem.SetHelpCallBack(() =>
					{
						HelpController.Instance.OpenHelpById(434);
					});
					int activityId = HonamiStoryModel.Instance.ActivityId;
					Nullable honamiStoryActivityConfig = HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(activityId);
					bool num2 = HonamiStoryModel.Instance.GetActivityData(needErrorLog: false)?.GetPreGuideQuestFinishState() ?? false;
					honamiStoryBackpackView.TipsItemDetail = new HonamiStoryItemTipsDetail();
					honamiStoryBackpackView.TipsAttrChange = new HonamiStoryItemTipsAttrChange();
					honamiStoryBackpackView.DescToggleItem = new HonamiStorySkillDescToggle();
					HonamiStoryModel.Instance.GetGamepadLogic().InitInteract(honamiStoryBackpackView.GetItem(2));
					List<UniTask> list = new List<UniTask>
					{
						honamiStoryBackpackView.CaptionItem.SetTitleIconByResourceId(flag ? "SP_TipsBtnBIcon1" : "SP_TipsBtnBIcon2"),
						honamiStoryBackpackView.DragController.Init(honamiStoryBackpackView.GetItem(2)),
						honamiStoryBackpackView.InitBackpackPanel(),
						honamiStoryBackpackView.InitPlayerBackpackPanel(),
						honamiStoryBackpackView.InitDiscardBackpackPanel(),
						honamiStoryBackpackView.DescToggleItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryBackpackView.GetItem(7)).GetOwner()),
						honamiStoryBackpackView.TipsItemDetail.CreateByResourceIdAsync("UiItem_TipHonamiStoryItemDetail", honamiStoryBackpackView.GetItem(5)),
						honamiStoryBackpackView.TipsAttrChange.CreateByResourceIdAsync("UiItem_TipHonamiStoryAttrChange", honamiStoryBackpackView.GetItem(5))
					};
					if (!HonamiStoryUtil.IsMobileView())
					{
						honamiStoryBackpackView.TipsItemHotkey = new HonamiStoryItemTipsHotKey();
						list.Add(honamiStoryBackpackView.TipsItemHotkey.CreateByResourceIdAsync("UiItem_TipHonamiStoryHotKey", honamiStoryBackpackView.GetItem(5)));
					}
					if (num2)
					{
						HonamiStoryActivity value;
						int num3;
						if (!flag)
						{
							value = honamiStoryActivityConfig.Value;
							num3 = value.OutCoinItemId;
						}
						else
						{
							value = honamiStoryActivityConfig.Value;
							num3 = value.InnerItemId;
						}
						int num4 = num3;
						list.Add(honamiStoryBackpackView.CaptionItem.SetCurrencyItemList(new int[1] { num4 }));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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
				honamiStoryBackpackView.TipsItemDetail.SetUiActive(visibility: false);
				honamiStoryBackpackView.TipsItemHotkey?.SetUiActive(visibility: false);
				honamiStoryBackpackView.TipsAttrChange.SetUiActive(visibility: false);
				honamiStoryBackpackView.DragController.RegisterBackpackView(honamiStoryBackpackView);
				HonamiStoryModel.Instance.QuickAllRefresh();
				HonamiStoryModel.Instance.GetGamepadLogic().RegisterPanel(honamiStoryBackpackView.EquipPanel);
				HonamiStoryModel.Instance.GetGamepadLogic().RegisterPanel(honamiStoryBackpackView.BackpackPanel);
				honamiStoryBackpackView.InitSequenceEvents();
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

	private HonamiStoryDiscardBackpackPanel DiscardPanel;

	private readonly HonamiStoryInteractController DragController = new HonamiStoryInteractController();

	private readonly HonamiStoryBackpackLogicController BackpackLogicController = new HonamiStoryBackpackLogicController();

	private PopupCaptionItem? CaptionItem;

	private HonamiStoryItemTipsBase? TipsItem;

	private HonamiStoryItemTipsDetail? TipsItemDetail;

	private HonamiStoryItemTipsAttrChange? TipsAttrChange;

	private HonamiStoryItemTipsHotKey? TipsItemHotkey;

	private Action? OnTipsClickCb;

	private float BasePanelHeight;

	private HonamiStorySkillDescToggle? DescToggleItem;

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickMask));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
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
		EHonamiStoryBackpack backpackId = ((!HonamiStoryUtil.CheckInHonamiStoryDungeon()) ? EHonamiStoryBackpack.Inventory : EHonamiStoryBackpack.Backpack);
		HonamiStoryModel.Instance.GetBackPackData((int)backpackId, notLog: true)?.ClearNewInBackpack();
		HonamiStoryModel.Instance.SetGamepadLogic(null);
		HonamiStoryModel.Instance.SetBackpackLogic(null);
	}

	[AsyncStateMachine(typeof(_003CInitPlayerBackpackPanel_003Ed__20))]
	private UniTask InitPlayerBackpackPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPlayerBackpackPanel_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPlayerBackpackPanel_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBackpackPanel_003Ed__21))]
	private UniTask InitBackpackPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBackpackPanel_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBackpackPanel_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDiscardBackpackPanel_003Ed__22))]
	private UniTask InitDiscardBackpackPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDiscardBackpackPanel_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDiscardBackpackPanel_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTipsItem_003Ed__23))]
	private UniTask InitTipsItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTipsItem_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTipsItem_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		DragController.OnBeforeShow();
		DescToggleItem?.RefreshState();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
	}

	private void ShowTips(HonamiStoryItemGridItem? item, Vector2D loc, Vector2D size, EHonamiStoryBackpackType type)
	{
		if (item != null && item.GetData() != null)
		{
			DragController.OnClickedItem(isSelected: true, item.GetData().GetIncId(), item);
			HonamiStoryItemDataBase data = item.GetData();
			TipsItem?.Refresh(data, type, data.GetPosition(), item.OnHideCallback, loc, size);
		}
	}

	public void ShowTipsHotKeyOnly(HonamiStoryGridItemBase item)
	{
		if (HonamiStoryModel.Instance.GetGamepadLogic() != null)
		{
			HonamiStoryItemTipsHotKey? tipsItemHotkey = TipsItemHotkey;
			if (tipsItemHotkey != null)
			{
				tipsItemHotkey.GetRootItem().SetUIParent(GetItem(5), false);
			}
			TipsItemHotkey?.SetAutoLocation(item.GetRootItem());
			TipsItemHotkey?.SetUiActive(visibility: true);
		}
	}

	public void HideAllTips()
	{
		TipsItem?.SetTipsVisible(isVisible: false);
		TipsItemDetail.SetUiActive(visibility: false);
		TipsAttrChange.SetUiActive(visibility: false);
		TipsItemHotkey?.SetUiActive(visibility: false);
	}

	private void ShowTipsDetail(HonamiStoryItemGridItem? item, EHonamiStoryBackpackType type)
	{
		EHonamiStoryBackpackLogicState backpackLogicState = HonamiStoryModel.Instance.GetBackpackLogicState();
		bool flag = backpackLogicState == EHonamiStoryBackpackLogicState.Sell;
		bool flag2 = backpackLogicState == EHonamiStoryBackpackLogicState.Tips || backpackLogicState == EHonamiStoryBackpackLogicState.TipsWithPlugins;
		bool flag3 = HonamiStoryUtil.IsMobileView();
		HonamiStoryModel.Instance.GetGamepadLogic().SetCurItem(item);
		if (!((item == null || item.GetData() == null) | flag | flag2 | flag3))
		{
			HonamiStoryItemDataBase data = item.GetData();
			TipsItemDetail.Refresh(data, type);
			if (TipsItemHotkey != null && Info.Instance.IsInGamepad())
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
		HonamiStoryEquipItemData honamiStoryEquipItemData = HonamiStoryModel.Instance.GetItemData(data.GetIncId()) as HonamiStoryEquipItemData;
		HonamiStoryEquipItemData honamiStoryEquipItemData2 = HonamiStoryModel.Instance.GetItemData(operateAgent.OperateData.GetIncId()) as HonamiStoryEquipItemData;
		if (honamiStoryEquipItemData == honamiStoryEquipItemData2)
		{
			return;
		}
		TipsAttrChange.SetUiActive(visibility: true);
		if (Info.Instance.IsInGamepad())
		{
			TipsAttrChange.Refresh(honamiStoryEquipItemData, honamiStoryEquipItemData2, () =>
			{
				TipsAttrChange.GetRootItem().SetUIParent(DragController.GetDragTipsRoot(), false);
				if (TipsItemHotkey != null)
				{
					TipsAttrChange.AddHotKey(TipsItemHotkey.GetRootItem());
				}
			});
		}
		else
		{
			TipsAttrChange.Refresh(honamiStoryEquipItemData, honamiStoryEquipItemData2, () =>
			{
				TipsAttrChange.GetRootItem().SetUIParent(DragController.GetDragTipsRoot(), false);
			});
		}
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

	public void SetSellMode(bool active)
	{
		CaptionItem?.SetCloseBtnActive(!active);
		CaptionItem?.SetHelpBtnActive(!active);
		CaptionItem?.SetHomeBtnShowState(!active);
		if (active)
		{
			HideTipsDetail();
		}
		UiNavigationNewController.Instance.SetLockUseDragState(active);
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

	private void OnClickItem(HonamiStoryItemGridItem? item, Vector2D loc, Vector2D size, EHonamiStoryBackpackType type)
	{
		HideTipsDetail();
		ShowTips(item, loc, size, type);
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
			HonamiStoryModel.Instance.GetGamepadLogic().SwitchToGamepadState();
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
		case "Capybara":
		case "SuitDesc":
			return EquipPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "BtnSell":
		case "ToggleSelect":
		case "BtnReset":
		case "Item":
			return BackpackPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "SkillRoleText":
			return TipsItem?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "Plugin":
		{
			UUIItem[] array = EquipPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
			if (array != null && array.Length != 0)
			{
				return array;
			}
			UUIItem[] array2 = BackpackPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
			if (array2 != null && array2.Length != 0)
			{
				return array2;
			}
			break;
		}
		}
		return null;
	}
}
