using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabMachineSeltView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabMachineSeltView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabMachineSeltView dollGrabMachineSeltView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dollGrabMachineSeltView.PnlEndSuccessful = new DollGrabMachineEndSuccessfulItem();
					UniTask val = dollGrabMachineSeltView.PnlEndSuccessful.CreateThenShowByResourceIdAsync("UiItem_ComSuccessful", dollGrabMachineSeltView.GetItem(2), usePool: true);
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
				dollGrabMachineSeltView.GenericLayout = new GenericLayout<DollGrabSmallItemGrid, IGrabItemData>((UUILayoutBase)(object)dollGrabMachineSeltView.GetHorizontalLayout(12), dollGrabMachineSeltView.CreateDollGrabSmallItem);
				dollGrabMachineSeltView.PnlEndlessModel = dollGrabMachineSeltView.GetItem(6);
				dollGrabMachineSeltView.PnlEmptyReward = dollGrabMachineSeltView.GetItem(3);
				dollGrabMachineSeltView.PnlComModel = dollGrabMachineSeltView.GetItem(5);
				UUIButtonComponent? button = dollGrabMachineSeltView.GetButton(1);
				object obj;
				if (button == null)
				{
					obj = null;
				}
				else
				{
					AActor owner = ((UActorComponent)button).GetOwner();
					obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
				}
				dollGrabMachineSeltView.BtnConfirmR = (UUIItem?)((obj is UUIItem) ? obj : null);
				UUIItem? btnConfirmR = dollGrabMachineSeltView.BtnConfirmR;
				if (btnConfirmR != null)
				{
					btnConfirmR.SetUIActive(true);
				}
				dollGrabMachineSeltView.TxtGetValue = dollGrabMachineSeltView.GetText(7);
				dollGrabMachineSeltView.TxtTotalValue = dollGrabMachineSeltView.GetText(8);
				dollGrabMachineSeltView.SprCheck = dollGrabMachineSeltView.GetSprite(9);
				dollGrabMachineSeltView.TxtDescri02 = dollGrabMachineSeltView.GetText(10);
				dollGrabMachineSeltView.PnlRewardScroll = dollGrabMachineSeltView.GetItem(11);
				dollGrabMachineSeltView.TxtTips = dollGrabMachineSeltView.GetText(14);
				dollGrabMachineSeltView.PnlReward = dollGrabMachineSeltView.GetItem(4);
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

	private GenericLayout<DollGrabSmallItemGrid, IGrabItemData>? GenericLayout;

	private UUIItem? PnlEmptyReward;

	private UUIItem? PnlEndlessModel;

	private UUIItem? PnlComModel;

	private DollGrabMachineEndSuccessfulItem? PnlEndSuccessful;

	private UUIItem? PnlRewardScroll;

	private UUIItem? BtnConfirmR;

	private UUIText? TxtGetValue;

	private UUIText? TxtTotalValue;

	private UUISprite? SprCheck;

	private UUIText? TxtDescri02;

	private UUIText? TxtTips;

	private UUIItem? PnlReward;

	private bool CloseByButton;

	public DollGrabMachineSeltView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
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
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnLeftButtonClick));
		num++;
		span2[num] = (1, new Action(OnRightButtonClick));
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

	protected override void OnBeforeShow()
	{
		if (!DollGrabMachineController.Instance.IsEndlessMode)
		{
			RefreshNormalMode();
		}
		else
		{
			RefreshEndlessMode();
		}
		CloseByButton = false;
	}

	protected override void OnBeforeHide()
	{
		if (!CloseByButton)
		{
			DollGrabMachineController.Instance.RestartDollGrabMachine();
		}
	}

	private void RefreshNormalMode()
	{
		UUIItem? pnlEndlessModel = PnlEndlessModel;
		if (pnlEndlessModel != null)
		{
			pnlEndlessModel.SetUIActive(false);
		}
		List<IGrabItemData> currentDropItemList = DollGrabMachineController.Instance.CurrentDropItemList;
		if (currentDropItemList == null || currentDropItemList.Count == 0)
		{
			UUIItem? pnlEmptyReward = PnlEmptyReward;
			if (pnlEmptyReward != null)
			{
				pnlEmptyReward.SetUIActive(true);
			}
			UUIItem? pnlComModel = PnlComModel;
			if (pnlComModel != null)
			{
				pnlComModel.SetUIActive(false);
			}
			UUIItem? pnlReward = PnlReward;
			if (pnlReward != null)
			{
				pnlReward.SetUIActive(false);
			}
		}
		else
		{
			UUIItem? pnlEmptyReward2 = PnlEmptyReward;
			if (pnlEmptyReward2 != null)
			{
				pnlEmptyReward2.SetUIActive(false);
			}
			UUIItem? pnlComModel2 = PnlComModel;
			if (pnlComModel2 != null)
			{
				pnlComModel2.SetUIActive(true);
			}
			UUIItem? pnlReward2 = PnlReward;
			if (pnlReward2 != null)
			{
				pnlReward2.SetUIActive(true);
			}
			GenericLayout?.RefreshByData(currentDropItemList);
		}
		int leaveDollCount = DollGrabMachineController.Instance.LeaveDollCount;
		if (leaveDollCount == 0)
		{
			UUIItem? btnConfirmR = BtnConfirmR;
			if (btnConfirmR != null)
			{
				btnConfirmR.SetUIActive(false);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(TxtTips, "PrefabTextItem_3391462024_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(leaveDollCount));
		}
	}

	private void RefreshEndlessMode()
	{
		UUIItem? pnlEndlessModel = PnlEndlessModel;
		if (pnlEndlessModel != null)
		{
			pnlEndlessModel.SetUIActive(true);
		}
		UUIItem? pnlEmptyReward = PnlEmptyReward;
		if (pnlEmptyReward != null)
		{
			pnlEmptyReward.SetUIActive(false);
		}
		UUIItem? pnlComModel = PnlComModel;
		if (pnlComModel != null)
		{
			pnlComModel.SetUIActive(false);
		}
		UUIText? txtTips = TxtTips;
		if (txtTips != null)
		{
			((UUIItem)txtTips).SetUIActive(false);
		}
		IDollGrabInfiniteRewardData endlessRewardData = DollGrabMachineController.Instance.EndlessRewardData;
		if (endlessRewardData == null)
		{
			return;
		}
		UUIText? txtGetValue = TxtGetValue;
		if (txtGetValue != null)
		{
			txtGetValue.SetText($"{endlessRewardData.CurrentScore}", true);
		}
		UUIText? txtTotalValue = TxtTotalValue;
		if (txtTotalValue != null)
		{
			txtTotalValue.SetText($"{endlessRewardData.CurrentAccumulatedScore}", true);
		}
		UUISprite? sprCheck = SprCheck;
		if (sprCheck != null)
		{
			((UUIItem)sprCheck).SetUIActive(endlessRewardData.IsFinalReward);
		}
		UUIText? txtDescri = TxtDescri02;
		if (txtDescri != null)
		{
			txtDescri.SetText($"{endlessRewardData.TargetAccumulatedScore}", true);
		}
		LguiUtil.Instance.SetLocalTextNew(TxtDescri02, "KClaw_Infinite_Requirement", new _003C_003Ez__ReadOnlySingleElementList<object>((endlessRewardData != null) ? ((object)endlessRewardData.TargetAccumulatedScore) : "0"));
		if (endlessRewardData.IsFirstGetReward)
		{
			UUIItem? pnlRewardScroll = PnlRewardScroll;
			if (pnlRewardScroll != null)
			{
				pnlRewardScroll.SetUIActive(true);
			}
			List<IGrabItemData> list = new List<IGrabItemData>();
			Dictionary<int, int> dropPackagePreview = RewardConfig.Instance.GetDropPackagePreview(endlessRewardData.DropId);
			if (dropPackagePreview != null && dropPackagePreview.Count > 0)
			{
				foreach (KeyValuePair<int, int> item in dropPackagePreview)
				{
					list.Add(new GrabItemData
					{
						ItemId = item.Key,
						Count = item.Value
					});
				}
			}
			GenericLayout?.RefreshByData(list);
		}
		else
		{
			UUIItem? pnlRewardScroll2 = PnlRewardScroll;
			if (pnlRewardScroll2 != null)
			{
				pnlRewardScroll2.SetUIActive(false);
			}
		}
	}

	private DollGrabSmallItemGrid CreateDollGrabSmallItem()
	{
		DollGrabSmallItemGrid dollGrabSmallItemGrid = new DollGrabSmallItemGrid();
		dollGrabSmallItemGrid.BindOnExtendToggleRelease(OnExtendToggleRelease);
		dollGrabSmallItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		return dollGrabSmallItemGrid;
	}

	private void OnExtendToggleRelease(MediumItemGridExtendCallback callbackParameter)
	{
		if (callbackParameter.MediumItemGrid.IsHover)
		{
			IGrabItemData grabItemData = callbackParameter.Data as IGrabItemData;
			ItemController.Instance.OpenItemTipsByItemId(grabItemData.ItemId);
		}
	}

	private void OnLeftButtonClick()
	{
		CloseByButton = true;
		DollGrabMachineController.Instance.ExitDollGrabMachine();
	}

	private void OnRightButtonClick()
	{
		CloseByButton = true;
		if (DollGrabMachineController.Instance.IsEndlessMode)
		{
			IDollGrabInfiniteRewardData? endlessRewardData = DollGrabMachineController.Instance.EndlessRewardData;
			if (endlessRewardData != null && endlessRewardData.IsFinalReward)
			{
				IDollGrabInfiniteRewardData endlessRewardData2 = DollGrabMachineController.Instance.EndlessRewardData;
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DollGrabMachineEndlessRestartConfirm);
				confirmBoxDataNew.SetTextArgs(endlessRewardData2?.CurrentAccumulatedScore.ToString() ?? "0", endlessRewardData2?.TargetAccumulatedScore.ToString() ?? "0");
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					CloseMe();
					DollGrabMachineController.Instance.RestartDollGrabMachine();
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				return;
			}
		}
		DollGrabMachineController.Instance.RestartDollGrabMachine();
	}
}
