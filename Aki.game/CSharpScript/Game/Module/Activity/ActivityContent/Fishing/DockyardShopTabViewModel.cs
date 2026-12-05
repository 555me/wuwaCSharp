using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardShopTabViewModel : DockyardViewModelBase
{
	private DockyardShopMainView MainView;

	public override DockyardShopBackpackPanelModel BackpackPanelModel { get; } = new DockyardShopBackpackPanelModel();

	public override DockyardShopListPanelModel ListPanelModel { get; } = new DockyardShopListPanelModel();

	public bool HasFishingCanSell
	{
		get
		{
			List<DockyardItemBlockOriginalData> showItemList = ListPanelModel.GetShowItemList();
			List<DockyardItemBlockOriginalData> backpackItemList = DockyardModel.Instance.GetBackpackItemList();
			List<int> list = new List<int>();
			foreach (DockyardItemBlockOriginalData item in showItemList)
			{
				if (item.Price > 0)
				{
					list.Add(item.IncId);
				}
			}
			foreach (DockyardItemBlockOriginalData item2 in backpackItemList)
			{
				if (item2.Price > 0)
				{
					list.Add(item2.IncId);
				}
			}
			return list.Count > 0;
		}
	}

	public void RegisterMainView(DockyardShopMainView mainView)
	{
		MainView = mainView;
	}

	public override void ItemBlockClick(int id)
	{
		base.ItemBlockClick(id);
		MainView.HidePlotPanel();
	}

	public void SellClick(int incId, int itemId)
	{
		if (BackpackPanelModel.IsInDragState || !BackpackPanelModel.IsInSelectState || BackpackPanelModel.InSelectedBlockId == -1)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GenericPrompt_NotAllowOpenPhotograph_TipsText");
			return;
		}
		bool isInSelectState = BackpackPanelModel.IsInSelectState;
		FishingController instance = FishingController.Instance;
		int num = 1;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = incId;
		index = 1;
		List<int> list2 = new List<int>(index);
		CollectionsMarshal.SetCount(list2, index);
		span = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span[num] = itemId;
		instance.TryRequestFishingSell(list, list2, isInSelectState, (bool isSuccess) =>
		{
			if (isSuccess)
			{
				ListPanelModel.DeleteSelectedItemBlockAndRefresh();
				BackpackPanelModel.Panel.DestroySelectItemBlock();
				MainView.ShowPlotPanel("SellItem");
			}
		});
	}

	public override void AllSellClick()
	{
		List<FishingItemInfo> leftPanelItemBlockDataList = GetLeftPanelItemBlockDataList();
		List<int> leftIncIdList = GetAllSellIncIdList(leftPanelItemBlockDataList);
		List<int> allSellItemIdList = GetAllSellItemIdList(leftPanelItemBlockDataList);
		List<FishingItemInfo> itemBlockDataList = BackpackPanelModel.Panel.GetItemBlockDataList();
		List<int> rightIncIdList = GetAllSellIncIdList(itemBlockDataList);
		List<int> allSellItemIdList2 = GetAllSellItemIdList(itemBlockDataList);
		if (leftIncIdList.Count + rightIncIdList.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SellAllFailed");
			return;
		}
		bool isInSelectState = BackpackPanelModel.IsInSelectState;
		List<int> list = new List<int>(leftIncIdList);
		list.AddRange(rightIncIdList);
		List<int> list2 = new List<int>(allSellItemIdList);
		list2.AddRange(allSellItemIdList2);
		FishingController.Instance.TryRequestFishingSell(list, list2, isInSelectState, (bool isSuccess) =>
		{
			if (isSuccess)
			{
				if (leftIncIdList.Count > 0)
				{
					ListPanelModel.DeleteItemBlockListFromWareHouse(leftIncIdList);
				}
				foreach (int item in rightIncIdList)
				{
					BackpackPanelModel.Panel.DestroyItemBlockById(item);
				}
				MainView.ShowPlotPanel("SellAllItem");
			}
		});
	}

	public void NotifyMainViewClose()
	{
		MainView.CloseMe();
	}

	private List<int> GetAllSellIncIdList(List<FishingItemInfo> dataList)
	{
		List<int> list = new List<int>();
		foreach (FishingItemInfo data in dataList)
		{
			if (data.Price > 0)
			{
				list.Add(data.IncrId);
			}
		}
		return list;
	}

	private List<int> GetAllSellItemIdList(List<FishingItemInfo> dataList)
	{
		List<int> list = new List<int>();
		foreach (FishingItemInfo data in dataList)
		{
			if (data.Price > 0)
			{
				list.Add(data.ItemId);
			}
		}
		return list;
	}

	public void NotifyMainViewUiBlur(bool enable)
	{
		MainView.NotifyUiBlur(enable);
	}
}
