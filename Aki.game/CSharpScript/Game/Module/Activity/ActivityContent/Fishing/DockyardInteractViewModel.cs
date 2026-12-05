using System.Collections.Generic;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardInteractViewModel : IDockyardBackpackInterface, IDockyardConfirmProvider
{
	private DockyardInteractView? View;

	public int ConfigId = -1;

	public int ActionIncId = -1;

	public bool IsComplete;

	public readonly DockyardInteractBackpackPanelModel BackpackPanelModel = new DockyardInteractBackpackPanelModel();

	public readonly DockyardInteractPanelModel InteractPanelModel = new DockyardInteractPanelModel();

	private object? TempPanelModel;

	public void RegisterView(DockyardInteractView view)
	{
		View = view;
		BackpackPanelModel.ConfigId = ConfigId;
		BackpackPanelModel.RegisterViewModel(this);
		InteractPanelModel.ConfigId = ConfigId;
		InteractPanelModel.RegisterViewModel(this);
		BackpackPanelModel.RegisterInteractPanel(InteractPanelModel);
		InteractPanelModel.RegisterBackpackPanel(BackpackPanelModel);
	}

	public bool IsTrawlInteractive()
	{
		return false;
	}

	public void SetInSelectState(bool isInSelectState)
	{
		if (!isInSelectState)
		{
			View?.HideTipsPanel();
		}
	}

	public void NotifyItemBlockToWareHouse(DockyardItemBlockOriginalData data)
	{
	}

	public UUIItem? GetQuicklySellPanelParentItem()
	{
		return null;
	}

	public void NotifyQuicklySellActive(bool isActive)
	{
	}

	public UniTask<bool> TrySetSelectedItemBlockToWareHouse()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.FromResult<bool>(false);
	}

	public UniTask<bool> TrySetSelectedItemBlockToBackpack()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.FromResult<bool>(false);
	}

	public void CloseClick()
	{
		if (BackpackPanelModel.IsInSelectState)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SelectingQuit");
		}
		else
		{
			View?.CloseMe();
		}
	}

	public bool CheckCurrencyItemClick(int itemId)
	{
		return false;
	}

	public bool CheckCurrencyItemClick()
	{
		if (BackpackPanelModel.IsInSelectState)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SelectingQuit");
			return false;
		}
		return true;
	}

	public void ItemBlockClick(int id)
	{
		View?.ShowTipsPanel(id);
	}

	public void DeleteClick()
	{
		List<FishingItemInfo> leftPanelItemBlockDataListExcludeSelected = GetLeftPanelItemBlockDataListExcludeSelected();
		List<FishingItemInfo> itemBlockDataListExcludeSelected = BackpackPanelModel.Panel.GetItemBlockDataListExcludeSelected();
		RequestHandleIn requestData = new RequestHandleIn
		{
			InteractId = ConfigId,
			LeftDataList = leftPanelItemBlockDataListExcludeSelected,
			RightDataList = itemBlockDataListExcludeSelected,
			ActionIncId = ActionIncId,
			RemoveIncId = BackpackPanelModel.InSelectedBlockId,
			Callback = (bool isSuccess, bool _) =>
			{
				if (isSuccess)
				{
					BackpackPanelModel.Panel.DestroySelectItemBlock();
				}
			}
		};
		FishingController.Instance.RequestFishingHandIn(requestData);
	}

	public void RotateClick()
	{
		if (!BackpackPanelModel.IsOutOfRange)
		{
			BackpackPanelModel.Panel.RotateClick();
		}
		else if (!InteractPanelModel.IsOutOfRange)
		{
			InteractPanelModel.Panel.RotateClick();
		}
	}

	public void ConfirmClick()
	{
		if (TempPanelModel == null)
		{
			return;
		}
		if (TempPanelModel is DockyardInteractBackpackPanelModel dockyardInteractBackpackPanelModel)
		{
			if (!dockyardInteractBackpackPanelModel.CanConfirm())
			{
				dockyardInteractBackpackPanelModel.ShowScrollingTips();
				return;
			}
		}
		else if (TempPanelModel is DockyardInteractPanelModel dockyardInteractPanelModel && !dockyardInteractPanelModel.CanConfirm())
		{
			dockyardInteractPanelModel.ShowScrollingTips();
			return;
		}
		if (TempPanelModel is DockyardInteractBackpackPanelModel dockyardInteractBackpackPanelModel2 && dockyardInteractBackpackPanelModel2.IsOverlap())
		{
			dockyardInteractBackpackPanelModel2.Panel.HandleOverlapConfirm();
			return;
		}
		if (TempPanelModel is DockyardInteractPanelModel dockyardInteractPanelModel2 && dockyardInteractPanelModel2.IsOverlap())
		{
			dockyardInteractPanelModel2.Panel.HandleOverlapConfirm();
			return;
		}
		List<FishingItemInfo> leftPanelItemBlockDataList = GetLeftPanelItemBlockDataList();
		List<FishingItemInfo> rightPanelItemBlockDataList = GetRightPanelItemBlockDataList();
		RequestHandleIn requestData = new RequestHandleIn
		{
			InteractId = ConfigId,
			LeftDataList = leftPanelItemBlockDataList,
			RightDataList = rightPanelItemBlockDataList,
			ActionIncId = ActionIncId,
			Callback = (bool isSuccess, bool isComplete) =>
			{
				IsComplete = isComplete;
				if (isSuccess)
				{
					if (TempPanelModel is DockyardInteractBackpackPanelModel dockyardInteractBackpackPanelModel3)
					{
						dockyardInteractBackpackPanelModel3.Panel.HandleFinishConfirm();
					}
					else if (TempPanelModel is DockyardInteractPanelModel dockyardInteractPanelModel3)
					{
						dockyardInteractPanelModel3.Panel.HandleFinishConfirm();
					}
				}
				if (isComplete)
				{
					View?.OpenInteractFinishTipsView();
				}
			}
		};
		FishingController.Instance.RequestFishingHandIn(requestData);
	}

	public void TrawlClick(bool isSelected)
	{
	}

	public void AllSellClick()
	{
	}

	public void HandleDragBegin()
	{
		if (InteractPanelModel.LastCanTickState)
		{
			TempPanelModel = InteractPanelModel;
		}
		else if (!BackpackPanelModel.IsOutOfRange)
		{
			TempPanelModel = BackpackPanelModel;
		}
	}

	public void HandleDragResult()
	{
		if (!BackpackPanelModel.IsOutOfRange)
		{
			TempPanelModel = BackpackPanelModel;
			BackpackPanelModel.Panel.HandleDragSuccess();
		}
		else if (!InteractPanelModel.IsOutOfRange)
		{
			TempPanelModel = InteractPanelModel;
			InteractPanelModel.Panel.HandleDragSuccess();
		}
		else if (InteractPanelModel.LastCanTickState)
		{
			TempPanelModel = InteractPanelModel;
			InteractPanelModel.Panel.HandleDragFail();
		}
		else if (TempPanelModel is DockyardInteractBackpackPanelModel dockyardInteractBackpackPanelModel)
		{
			dockyardInteractBackpackPanelModel.Panel.HandleDragFail();
		}
		else if (TempPanelModel is DockyardInteractPanelModel dockyardInteractPanelModel)
		{
			dockyardInteractPanelModel.Panel.HandleDragFail();
		}
	}

	public void BackpackTick(float deltaTime)
	{
		InteractPanelModel.Tick(deltaTime);
		BackpackPanelModel.Tick();
	}

	public bool IsConfirmInteractive()
	{
		if (!InteractPanelModel.CanConfirm())
		{
			return !BackpackPanelModel.IsSetFail;
		}
		return true;
	}

	public bool IsConfirmNiagaraActive()
	{
		if (!InteractPanelModel.CanConfirm())
		{
			return BackpackPanelModel.IsInCanConfirm;
		}
		return true;
	}

	public DockyardItemBlockOriginalData GetItemBlockDataByIncId(int incId)
	{
		return BackpackPanelModel.Panel.GetOriginalItemBlockDataByIncId(incId);
	}

	private List<FishingItemInfo> GetLeftPanelItemBlockDataList()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		List<FishingItemInfo> list = new List<FishingItemInfo>();
		foreach (DockyardInteractItemBlockData value in InteractPanelModel.ShowItemMap.Values)
		{
			FishingItemInfo item = DockyardPanelUtil.CreateFishingItemInfo(value.Data, (FishingItemRotate)value.Rotate, value.Pos);
			list.Add(item);
		}
		if (TempPanelModel is DockyardInteractPanelModel dockyardInteractPanelModel)
		{
			DockyardItemBlockData data = BackpackPanelModel.Panel.InSelectItemBlock.GetData();
			IPanelPos leftTopPanelPos = dockyardInteractPanelModel.Panel.GetLeftTopPanelPos(data.Data.ItemId);
			FishingItemInfo item2 = DockyardPanelUtil.CreateFishingItemInfo(data.Data, data.Rotate, leftTopPanelPos);
			list.Add(item2);
		}
		return list;
	}

	private List<FishingItemInfo> GetRightPanelItemBlockDataList()
	{
		List<FishingItemInfo> itemBlockDataList = BackpackPanelModel.Panel.GetItemBlockDataList();
		if (TempPanelModel is DockyardInteractPanelModel)
		{
			for (int i = 0; i < itemBlockDataList.Count; i++)
			{
				if (itemBlockDataList[i].IncrId == BackpackPanelModel.InSelectedBlockId)
				{
					itemBlockDataList.RemoveAt(i);
					break;
				}
			}
		}
		return itemBlockDataList;
	}

	private List<FishingItemInfo> GetLeftPanelItemBlockDataListExcludeSelected()
	{
		List<FishingItemInfo> list = new List<FishingItemInfo>();
		foreach (DockyardInteractItemBlockData value in InteractPanelModel.ShowItemMap.Values)
		{
			if (value.Data.IncId != BackpackPanelModel.InSelectedBlockId)
			{
				FishingItemInfo item = DockyardPanelUtil.CreateFishingItemInfo(value.Data, (FishingItemRotate)value.Rotate, value.Pos);
				list.Add(item);
			}
		}
		return list;
	}
}
