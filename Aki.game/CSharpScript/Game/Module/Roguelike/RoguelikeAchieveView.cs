using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveView : UiViewBase
{
	private class ERoguelikeAchieveViewComponents
	{
		public const int CaptionItem = 0;

		public const int LeftItem = 1;

		public const int PnlEmpty = 2;

		public const int BtnRecordSave = 3;

		public const int TotalPanel = 4;

		public const int TokenPanel = 5;

		public const int SpecialPanel = 6;

		public const int BtnConfirmLeave = 7;

		public const int BtnConfirmSave = 8;

		public const int PnlBottomBtn = 9;

		public const int EntryPanel = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeAchieveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeAchieveView CS_0024_003C_003E8__locals44 = _003C_003E4__this;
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
						goto IL_029c;
					}
					CS_0024_003C_003E8__locals44.RefreshViewModel();
					CS_0024_003C_003E8__locals44.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals44.GetItem(0));
					CS_0024_003C_003E8__locals44.BtnRecordSaveItem = new ButtonItem(CS_0024_003C_003E8__locals44.GetItem(3));
					CS_0024_003C_003E8__locals44.BtnRecordSaveItem.SetFunction(CS_0024_003C_003E8__locals44.OnBtnRecordSaveClick);
					CS_0024_003C_003E8__locals44.BtnConfirmLeaveItem = new ButtonItem(CS_0024_003C_003E8__locals44.GetItem(7));
					CS_0024_003C_003E8__locals44.BtnConfirmLeaveItem.SetFunction(CS_0024_003C_003E8__locals44.OnBtnConfirmLeaveClick);
					CS_0024_003C_003E8__locals44.BtnConfirmSaveItem = new ButtonItem(CS_0024_003C_003E8__locals44.GetItem(8));
					CS_0024_003C_003E8__locals44.BtnConfirmSaveItem.SetFunction(CS_0024_003C_003E8__locals44.OnBtnOverwriteRecordSaveClick);
					CS_0024_003C_003E8__locals44.LeftPanel = new RoguelikeAchieveLeftItem();
					CS_0024_003C_003E8__locals44.LeftPanel.SetViewModel(CS_0024_003C_003E8__locals44.Vm);
					CS_0024_003C_003E8__locals44.LeftPanel.BindOnSelectedRoguelikeInfoChanged(CS_0024_003C_003E8__locals44.RefreshSelectedRoguelikeInfo);
					CS_0024_003C_003E8__locals44.TotalPanel = new RoguelikeAchieveTotalPanel();
					CS_0024_003C_003E8__locals44.TotalPanel.SetViewModel(CS_0024_003C_003E8__locals44.Vm);
					CS_0024_003C_003E8__locals44.TokenPanel = new RoguelikeAchieveTokenPanel();
					CS_0024_003C_003E8__locals44.TokenPanel.SetViewModel(CS_0024_003C_003E8__locals44.Vm);
					CS_0024_003C_003E8__locals44.SpecialPanel = new RoguelikeAchieveSpecialPanel();
					CS_0024_003C_003E8__locals44.SpecialPanel.SetViewModel(CS_0024_003C_003E8__locals44.Vm);
					CS_0024_003C_003E8__locals44.EntryPanel = new RoguelikeAchieveEntryPanel();
					CS_0024_003C_003E8__locals44.EntryPanel.SetViewModel(CS_0024_003C_003E8__locals44.Vm);
					val2 = UniTask.WhenAll(new UniTask[4]
					{
						CS_0024_003C_003E8__locals44.TotalPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals44.GetItem(4)).GetOwner()),
						CS_0024_003C_003E8__locals44.TokenPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals44.GetItem(5)).GetOwner()),
						CS_0024_003C_003E8__locals44.SpecialPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals44.GetItem(6)).GetOwner()),
						CS_0024_003C_003E8__locals44.EntryPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals44.GetItem(10)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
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
				val2 = CS_0024_003C_003E8__locals44.LeftPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals44.GetItem(1)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_029c;
				IL_029c:
				val.GetResult();
				CS_0024_003C_003E8__locals44.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals44.CloseMe();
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

	private PopupCaptionItem? CaptionItem;

	private RoguelikeAchieveLeftItem? LeftPanel;

	private ButtonItem? BtnRecordSaveItem;

	private RoguelikeAchieveTotalPanel? TotalPanel;

	private RoguelikeAchieveTokenPanel? TokenPanel;

	private RoguelikeAchieveSpecialPanel? SpecialPanel;

	private ButtonItem? BtnConfirmLeaveItem;

	private ButtonItem? BtnConfirmSaveItem;

	private RoguelikeAchieveEntryPanel? EntryPanel;

	private RoguelikeAchieveViewModel Vm;

	public RoguelikeAchieveView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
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

	protected override void OnStart()
	{
		RefreshByViewModel();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RoguelikeArchiveSaved, OnArchiveSaved);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RoguelikeArchiveSaved, OnArchiveSaved);
	}

	protected override void OnBeforeShow()
	{
		RefreshByViewModel();
	}

	private void OnBtnRecordSaveClick(int _)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeAchieveSlotData selectedSlotData = Vm.SelectedSlotData;
		if (!Vm.IsArchiveMode || selectedSlotData == null)
		{
			return;
		}
		UniTaskExtensions.ContinueWith<bool>(RoguelikeController.Instance.RoguelikeAchieveSaveRecordRequest(selectedSlotData.SlotIndex), (Action<bool>)((bool isSuccess) =>
		{
			if (isSuccess)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Rogue_HintText_SaveRecord");
			}
		}));
	}

	private void OnBtnOverwriteRecordSaveClick(int _)
	{
		RoguelikeAchieveSlotData selectedSlot = Vm.SelectedSlotData;
		if (Vm.IsArchiveMode && selectedSlot != null)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoguelikeOverwriteArchiveConfirm);
			confirmBoxDataNew.FunctionMap[2] = overwrite;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		void overwrite()
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.ContinueWith<bool>(RoguelikeController.Instance.RoguelikeAchieveSaveRecordRequest(selectedSlot.SlotIndex), (Action<bool>)((bool isSuccess) =>
			{
				if (isSuccess)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Rogue_HintText_CoverRecord");
				}
			}));
		}
	}

	private void OnBtnConfirmLeaveClick(int _)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeModel instance = RoguelikeModel.Instance;
		if (instance != null && instance.CheckInRoguelike())
		{
			UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon(), (Action<bool>)((bool flag) =>
			{
				if (UiManager.Instance.IsViewShow(ViewInfo.Name))
				{
					CloseMe();
				}
			}));
		}
		else
		{
			if (UiManager.Instance.GetViewByName(EUiViewName.RoguelikeSettleView) != null)
			{
				UiManager.Instance.CloseView(EUiViewName.RoguelikeSettleView);
			}
			CloseMe();
		}
	}

	private void OnArchiveSaved(int slotId)
	{
		Vm.TempArchiveSaved(slotId);
		RefreshByViewModel();
		RefreshSelectedRoguelikeInfo();
	}

	private void RefreshViewModel()
	{
		if (OpenParam is RoguelikeAchieveViewModel vm)
		{
			Vm = vm;
		}
	}

	private void RefreshByViewModel()
	{
		LeftPanel?.RefreshByViewModel();
		RefreshModeState();
	}

	private void RefreshSelectedRoguelikeInfo()
	{
		RogueArchiveInfoData selectedArchiveInfoData = Vm.SelectedArchiveInfoData;
		bool isTempRecordSelected = Vm.IsTempRecordSelected;
		TotalPanel?.Refresh(selectedArchiveInfoData);
		TokenPanel?.Refresh(selectedArchiveInfoData);
		SpecialPanel?.Refresh(selectedArchiveInfoData);
		EntryPanel?.Refresh(selectedArchiveInfoData, isTempRecordSelected);
		RefreshModeState();
	}

	private void RefreshModeState()
	{
		bool isArchiveMode = Vm.IsArchiveMode;
		bool isTempRecordSelected = Vm.IsTempRecordSelected;
		RoguelikeAchieveSlotData selectedSlotData = Vm.SelectedSlotData;
		bool uIActive = isArchiveMode && !isTempRecordSelected && (selectedSlotData == null || selectedSlotData.ArchiveInfoData?.HasData != true);
		bool uIActive2 = isArchiveMode && !isTempRecordSelected && selectedSlotData != null && selectedSlotData.ArchiveInfoData?.HasData == true;
		bool isTempRecordSaved = Vm.IsTempRecordSaved;
		bool flag = isArchiveMode && !isTempRecordSaved;
		string textId = (flag ? "Rogue_Record_CanSave" : "Rogue_Record_Saved");
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive2);
		}
		BtnConfirmLeaveItem?.SetUiActive(isArchiveMode & isTempRecordSaved);
		BtnRecordSaveItem?.SetUiActive(isArchiveMode);
		BtnRecordSaveItem?.SetEnableClick(flag);
		BtnRecordSaveItem?.SetLocalTextNew(textId);
		BtnConfirmSaveItem?.SetUiActive(isArchiveMode);
		BtnConfirmSaveItem?.SetEnableClick(flag);
		BtnConfirmSaveItem?.SetLocalTextNew(textId);
	}
}
