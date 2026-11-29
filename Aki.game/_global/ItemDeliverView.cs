using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemDeliver;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ItemDeliverView : UiViewBase
{
	private class EChildType
	{
		public const int TitleItem = 0;

		public const int ItemPanelItem = 1;

		public const int ConfirmButton = 2;

		public const int DescriptionText = 3;

		public const int DeliverScrollView = 4;

		public const int ContentHorizontalLayout = 5;

		public const int TitleText = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemDeliverView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemDeliverView itemDeliverView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					itemDeliverView.DeliverScrollView = new GenericLayout<DeliverMediumItemGrid, DeliverSlotData>((UUILayoutBase)(object)itemDeliverView.GetHorizontalLayout(5), itemDeliverView.OnCreateDeliverMediumItemGrid);
					itemDeliverView.PopupCaptionItem = new PopupCaptionItem(itemDeliverView.GetItem(0));
					itemDeliverView.PopupCaptionItem.SetCloseCallBack(itemDeliverView.OnClickedCloseButton);
					itemDeliverView.ItemInteractionPanel = new ItemInteractionPanel();
					itemDeliverView.ItemInteractionPanel.BindOnItemExtendToggleStateChanged(itemDeliverView.OnItemExtendToggleStateChanged);
					itemDeliverView.ItemInteractionPanel.BindOnCanExecuteChange(itemDeliverView.OnCanExecuteChange);
					itemDeliverView.ItemInteractionPanel.BindOnReduceButtonTrigger(itemDeliverView.OnItemReduceButtonTrigger);
					UniTask val = itemDeliverView.ItemInteractionPanel.CreateByActorAsync(((UActorComponent)itemDeliverView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private DeliverData? DeliverData;

	private GenericLayout<DeliverMediumItemGrid, DeliverSlotData>? DeliverScrollView;

	private ItemInteractionPanel? ItemInteractionPanel;

	private PopupCaptionItem? PopupCaptionItem;

	private bool IsDelivering;

	public ItemDeliverView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickConfirmButton));
		BtnBindInfo = list2;
	}

	private void OnClickConfirmButton()
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Invalid comparison between Unknown and I4
		if (IsDelivering)
		{
			return;
		}
		if (!IsEnoughSubmit())
		{
			ScrollingTipsController.Instance.ShowTipsById("DeliverNoMaterial");
			return;
		}
		GeneralContext context = DeliverData.Context;
		if (context == null)
		{
			return;
		}
		IsDelivering = true;
		List<DeliverSlotData> slotDataList = DeliverData.GetSlotDataList();
		if (context.Type == EGeneralContextType.GeneralLogicTree)
		{
			List<PbHandInItem> list = new List<PbHandInItem>();
			foreach (DeliverSlotData item in slotDataList)
			{
				if (!item.HasItem())
				{
					continue;
				}
				PbHandInItemInfo val = PbHandInItemInfo.Create();
				val.IncId = 0;
				val.ItemId = item.GetCurrentItemConfigId();
				val.Num = item.GetCurrentCount();
				List<PbHandInItemInfo> list2 = new List<PbHandInItemInfo> { val };
				PbHandInItem val2 = PbHandInItem.Create();
				val2.HandItemInfo.AddRange((IEnumerable<PbHandInItemInfo>)list2);
				val2.Count = item.GetNeedCount();
				val2.PbHandInItemType = (PbHandInItemType)0;
				EHandInItemType handInType = item.HandInType;
				if ((int)handInType != 0)
				{
					if ((int)handInType == 1)
					{
						val2.PbHandInItemType = (PbHandInItemType)1;
					}
				}
				else
				{
					val2.PbHandInItemType = (PbHandInItemType)0;
				}
				list.Add(val2);
			}
			ItemDeliverController.Instance.HandInItemRequest(context, list, OnDeliverResponse);
		}
		else if (context.Type == EGeneralContextType.Entity)
		{
			DeliverSlotData deliverSlotData = slotDataList[0];
			if (deliverSlotData.HasItem())
			{
				ItemDeliverController.Instance.ItemUseRequest(context, deliverSlotData.GetCurrentItemConfigId(), deliverSlotData.GetCurrentCount(), OnDeliverResponse);
			}
		}
		else if (context.Type == EGeneralContextType.CollectiblesDetection)
		{
			ItemDeliverExtraParam extraParam = DeliverData.ExtraParam;
			if (extraParam != null)
			{
				MapExploreToolController.Instance.CollectiblesDetectionRequest(extraParam.Id, OnDeliverResponse);
			}
			else
			{
				IsDelivering = false;
			}
		}
	}

	private void OnDeliverResponse(bool bSuccess)
	{
		IsDelivering = false;
		if (bSuccess)
		{
			CloseMe();
		}
	}

	private bool IsEnoughSubmit()
	{
		foreach (DeliverSlotData slotData in DeliverData.GetSlotDataList())
		{
			if (slotData.GetCurrentCount() < slotData.GetNeedCount())
			{
				return false;
			}
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		DeliverData = OpenParam as DeliverData;
		if (DeliverData == null)
		{
			return;
		}
		PopupCaptionItem.SetCloseBtnActive(state: true);
		PopupCaptionItem.SetHelpBtnActive(state: false);
		RefreshTitleText();
		RefreshDescriptionText();
		RefreshAllDeliverSlot(() =>
		{
			DeliverSlotData deliverSlotData = DeliverData.GetSlotDataList()[0];
			if (deliverSlotData != null)
			{
				RefreshItemInteractionPanel(deliverSlotData, deliverSlotData.GetNeedCount());
				bool flag = deliverSlotData.GetItemRangeList().Count <= 1;
				PopupCaptionItem.SetTitleIconVisible(flag);
				PopupCaptionItem.SetTitleTextActive(flag);
				if (flag)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_IconDeliver");
					PopupCaptionItem.SetTitleIcon(resourcePath);
				}
			}
		});
	}

	protected override void OnBeforeDestroy()
	{
		DeliverData?.Clear();
		DeliverData = null;
		DeliverScrollView = null;
		ItemInteractionPanel = null;
	}

	private void OnItemExtendToggleStateChanged(ItemInteractionPanelItemData data)
	{
		if (!data.IsEnable())
		{
			ItemController.Instance.OpenItemTipsByItemId(data.ItemConfigId);
			ItemInteractionPanel.SetItemGridSelected(bSelected: false, data);
			return;
		}
		if (!SetDeliverSlotItemByItemConfigId(data.ItemConfigId, 1))
		{
			ItemInteractionPanel.SetItemGridSelected(bSelected: false, data);
			return;
		}
		RefreshAllDeliverSlot();
		int currentCount = Math.Min(data.GetCurrentCount() + 1, data.GetItemCount());
		data.SetCurrentCount(currentCount);
		ItemInteractionPanel.RefreshItemGrid(data);
	}

	private bool OnCanExecuteChange(ItemInteractionPanelItemData data)
	{
		if (DeliverData != null)
		{
			return DeliverData.HasEmptySlot();
		}
		return false;
	}

	private void OnItemReduceButtonTrigger(ItemInteractionPanelItemData data)
	{
		int num = Math.Max(data.GetCurrentCount() - 1, 0);
		data.SetCurrentCount(num);
		ItemInteractionPanel.RefreshItemGrid(data);
		SetDeliverSlotItemByItemConfigId(data.ItemConfigId, -1);
		RefreshAllDeliverSlot();
		if (num <= 0)
		{
			ItemInteractionPanel.SetItemGridSelected(bSelected: false, data);
		}
	}

	private void OnClickedCloseButton()
	{
		ItemDeliverModel.Instance.SetItemDeliverData(null);
		CloseMe();
	}

	private DeliverMediumItemGrid OnCreateDeliverMediumItemGrid()
	{
		DeliverMediumItemGrid deliverMediumItemGrid = new DeliverMediumItemGrid();
		deliverMediumItemGrid.BindReduceButtonCallback(OnDeliverSlotReduceTrigger);
		return deliverMediumItemGrid;
	}

	private void OnDeliverSlotReduceTrigger(MediumItemGridButtonCallback callbackParameter)
	{
		DeliverSlotData deliverSlotData = callbackParameter.Data as DeliverSlotData;
		int num = deliverSlotData.GetCurrentCount() - 1;
		deliverSlotData.SetCurrentCount(Math.Max(num, 0));
		ItemInteractionPanelItemData itemData = ItemInteractionPanel.GetItemData(deliverSlotData.GetCurrentItemConfigId());
		if (itemData != null)
		{
			itemData.SetCurrentCount(itemData.GetCurrentCount() - 1);
			ItemInteractionPanel.RefreshItemGrid(itemData);
			if (num <= 0)
			{
				ItemInteractionPanel.SetItemGridSelected(bSelected: false, itemData);
			}
		}
		if (num <= 0)
		{
			deliverSlotData.ClearItem();
		}
		RefreshAllDeliverSlot();
	}

	private void RefreshTitleText()
	{
		string titleTextId = DeliverData.TitleTextId;
		if (!string.IsNullOrEmpty(titleTextId))
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(titleTextId);
			UUIText? text = GetText(6);
			if (text != null)
			{
				text.SetText(configTextByKey, true);
			}
		}
	}

	private void RefreshDescriptionText()
	{
		string descriptionTextId = DeliverData.DescriptionTextId;
		string text = (string.IsNullOrEmpty(descriptionTextId) ? "" : PublicUtil.Instance.GetConfigTextByKey(descriptionTextId));
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private bool SetDeliverSlotItemByItemConfigId(int itemConfigId, int changeCount)
	{
		List<DeliverSlotData> slotDataList = DeliverData.GetSlotDataList();
		if (changeCount > 0)
		{
			DeliverData? deliverData = DeliverData;
			if (deliverData != null && deliverData.IsSlotEnough(itemConfigId))
			{
				GenericPromptController.Instance.ShowPromptByCode("RepeatedDeliveryItem");
				return false;
			}
			foreach (DeliverSlotData item in slotDataList)
			{
				int num = item.GetCurrentCount() + changeCount;
				int num2 = MathUtils.Instance.Clamp(num, 0, item.GetNeedCount());
				if (!item.IsEnough())
				{
					if (num2 <= 0)
					{
						item.ClearItem();
						return true;
					}
					if (item.SetItem(itemConfigId, num2))
					{
						return true;
					}
				}
			}
		}
		else
		{
			for (int num3 = slotDataList.Count - 1; num3 >= 0; num3--)
			{
				DeliverSlotData deliverSlotData = slotDataList[num3];
				if (deliverSlotData.GetCurrentItemConfigId() == itemConfigId)
				{
					int num4 = deliverSlotData.GetCurrentCount() + changeCount;
					int num5 = MathUtils.Instance.Clamp(num4, 0, deliverSlotData.GetNeedCount());
					if (deliverSlotData.HasItem())
					{
						if (num5 <= 0)
						{
							deliverSlotData.ClearItem();
							return true;
						}
						if (deliverSlotData.SetItem(itemConfigId, num5))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	private void RefreshAllDeliverSlot(Action? callBack = null)
	{
		List<DeliverSlotData> slotDataList = DeliverData.GetSlotDataList();
		DeliverScrollView?.RefreshByData(slotDataList, callBack);
	}

	private void RefreshItemInteractionPanel(DeliverSlotData deliverSlotData, int needCount)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		List<ItemInteractionPanelItemInfo> list = new List<ItemInteractionPanelItemInfo>();
		IReadOnlyList<int> itemRangeList = deliverSlotData.GetItemRangeList();
		if (itemRangeList.Count <= 1)
		{
			ItemInteractionPanel.SetActive(visibility: false);
			return;
		}
		foreach (int item2 in itemRangeList)
		{
			ItemInteractionPanelItemInfo item = new ItemInteractionPanelItemInfo
			{
				ItemConfigId = item2,
				CurrentCount = 0,
				NeedCount = needCount
			};
			list.Add(item);
		}
		ItemInteractionPanelData itemInteractionPanelInfo = new ItemInteractionPanelData
		{
			ItemInfoList = new List<IItemInteractionPanelItemInfo>(list)
		};
		UniTaskExtensions.ContinueWith(ItemInteractionPanel.Refresh(itemInteractionPanelInfo), (Action)(() =>
		{
			IReadOnlyDictionary<int, List<ItemInteractionPanelItemData>> itemDataMainTypeMap = ItemInteractionPanel.GetItemDataMainTypeMap();
			int needCount2 = DeliverData.GetSlotDataList()[0].GetNeedCount();
			int num = ItemInteractionPanel.GetMainTypeIdList()[0];
			foreach (var (num3, list3) in itemDataMainTypeMap)
			{
				foreach (ItemInteractionPanelItemData item3 in list3)
				{
					if (item3.GetItemCount() >= needCount2 && num3 != num)
					{
						ItemInteractionPanel?.SetMainTypeRedDotVisible(num3, bVisible: true);
						break;
					}
				}
			}
		}));
		ItemInteractionPanel.SetActive(visibility: true);
	}
}
