using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Skin.Tab.Weapon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerSeasonRewardInfoPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonRewardInfoPanel _003C_003E4__this;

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
			WheelTowerSeasonRewardInfoPanel wheelTowerSeasonRewardInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerSeasonRewardInfoPanel.RewardInfoItem = new WheelTowerSeasonRewardInfoItem();
					UniTask val = wheelTowerSeasonRewardInfoPanel.RewardInfoItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSeasonRewardInfoPanel.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	public Action? PlaySwitchTween;

	private List<IWheelTowerSeasonScoreData>? DataList;

	private WheelTowerSeasonRewardInfoItem? RewardInfoItem;

	private TItem? RewardItem;

	private int MotorPreviewId;

	private int WeaponPreviewId;

	private int CurIndex;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickLook));
		num++;
		span2[num] = (3, new Action(OnClickLeft));
		num++;
		span2[num] = (4, new Action(OnClickRight));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshDataList(List<IWheelTowerSeasonScoreData> dataList)
	{
		DataList = dataList;
		int num = dataList.Count - 1;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (!dataList[i].IsReceived)
			{
				num = i;
				break;
			}
		}
		CurIndex = num;
		Refresh(dataList[num]);
	}

	private void Refresh(IWheelTowerSeasonScoreData data)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(data.DropId);
		if (dropPackagePreviewItemList.Count <= 0)
		{
			return;
		}
		TItem tItem = dropPackagePreviewItemList[0];
		RewardInfoItem?.Refresh(tItem, data.PreviewIcon);
		RewardItem = tItem;
		MotorPreviewId = data.MotorPreviewId;
		WeaponPreviewId = data.WeaponPreviewId;
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(tItem.ItemData.ItemId);
		if (itemConfigData != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), itemConfigData.Name);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "WheelTower_SeasonScore_TotalScoreGet", new _003C_003Ez__ReadOnlySingleElementList<object>(data.Score));
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(CurIndex > 0);
			}
		}
		UUIButtonComponent? button2 = GetButton(4);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(DataList != null && CurIndex < DataList.Count - 1);
			}
		}
	}

	private void OnClickLook()
	{
		if (RewardItem.HasValue)
		{
			if (MotorPreviewId > 0)
			{
				ReportRewardPreviewEvent(0, 0, MotorPreviewId);
				MotorcycleDiyController.Instance.OpenMotorGeneralPreviewView(MotorPreviewId);
			}
			else if (WeaponPreviewId > 0)
			{
				ReportRewardPreviewEvent(0, 0, WeaponPreviewId);
				WeaponSkinController.Instance.OpenWeaponSkinShowView(new List<int> { WeaponPreviewId });
			}
			else
			{
				int itemId = RewardItem.Value.ItemData.ItemId;
				ReportRewardPreviewEvent(0, itemId);
				ItemController.Instance.OpenItemTipsByItemId(itemId);
			}
		}
	}

	private void ReportRewardPreviewEvent(int goodsId = 0, int itemId = 0, int skinId = 0)
	{
		NewTowerRewardPreviewEvent newTowerRewardPreviewEvent = new NewTowerRewardPreviewEvent();
		newTowerRewardPreviewEvent.i_goods_id = goodsId;
		newTowerRewardPreviewEvent.i_item_id = itemId;
		newTowerRewardPreviewEvent.i_skin_id = skinId;
		LogReportController.Instance.LogReport(newTowerRewardPreviewEvent);
	}

	private void OnClickLeft()
	{
		if (DataList != null && DataList.Count != 0)
		{
			CurIndex = MathUtils.Instance.Clamp(CurIndex - 1, 0, DataList.Count - 1);
			PlaySwitchTween?.Invoke();
			Refresh(DataList[CurIndex]);
		}
	}

	private void OnClickRight()
	{
		if (DataList != null && DataList.Count != 0)
		{
			CurIndex = MathUtils.Instance.Clamp(CurIndex + 1, 0, DataList.Count - 1);
			PlaySwitchTween?.Invoke();
			Refresh(DataList[CurIndex]);
		}
	}
}
