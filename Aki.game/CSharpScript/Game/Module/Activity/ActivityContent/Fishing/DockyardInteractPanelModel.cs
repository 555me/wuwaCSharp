using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardInteractPanelModel
{
	private class PanelPos : IPanelPos
	{
		public int RowIndex { get; set; }

		public int ColIndex { get; set; }
	}

	public int ConfigId;

	public DockyardInteractPanel Panel;

	public bool IsOutOfRange = true;

	public bool IsAllMatch;

	public bool IsOverlapAnother;

	private readonly List<List<IPanelPos>> PosDataDoublyList = new List<List<IPanelPos>>();

	public readonly List<IPanelPos> PosDataList = new List<IPanelPos>();

	private readonly Dictionary<IPanelPos, DockyardInteractGridData> GridDataMap = new Dictionary<IPanelPos, DockyardInteractGridData>();

	public bool LastCanTickState;

	protected DockyardInteractViewModel? ViewModel;

	public DockyardInteractBackpackPanelModel BackpackPanelModel;

	public Dictionary<int, DockyardInteractItemBlockData> ShowItemMap = new Dictionary<int, DockyardInteractItemBlockData>();

	public IPanelPos MatchPos = new PanelPos
	{
		RowIndex = -1,
		ColIndex = -1
	};

	public DockyardItemBlock? InSelectItemBlock => BackpackPanelModel.Panel.InSelectItemBlock;

	private void InitGridData()
	{
		for (int i = 0; i < 3; i++)
		{
			PosDataDoublyList.Add(new List<IPanelPos>());
			for (int j = 0; j < 6; j++)
			{
				PanelPos panelPos = new PanelPos
				{
					RowIndex = i,
					ColIndex = j
				};
				DockyardInteractGridData value = new DockyardInteractGridData(panelPos);
				PosDataList.Add(panelPos);
				PosDataDoublyList[i].Add(panelPos);
				GridDataMap.Add(panelPos, value);
			}
		}
	}

	private DockyardInteractItemBlockData CreateItemBlock(DockyardItemBlockOriginalData data, int rowIndex, int colIndex, int rotate)
	{
		return new DockyardInteractItemBlockData(data)
		{
			Pos = 
			{
				RowIndex = rowIndex,
				ColIndex = colIndex
			},
			Rotate = rotate
		};
	}

	private void InitShowItemMap()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected I4, but got Unknown
		Dictionary<int, DockyardItemBlockOriginalData> dataMapByInteract = FishingModel.Instance.GetDataMapByInteract(ConfigId);
		if (dataMapByInteract == null)
		{
			return;
		}
		foreach (KeyValuePair<int, DockyardItemBlockOriginalData> item in dataMapByInteract)
		{
			DockyardInteractItemBlockData value = CreateItemBlock(item.Value, item.Value.PosY, item.Value.PosX, (int)item.Value.Rotate);
			ShowItemMap.Add(item.Key, value);
		}
	}

	public void InitPanel(DockyardInteractPanel panel)
	{
		Panel = panel;
		InitShowItemMap();
		InitGridData();
	}

	public void RegisterViewModel(DockyardInteractViewModel viewModel)
	{
		ViewModel = viewModel;
	}

	public void RegisterBackpackPanel(DockyardBackpackPanelModelBase backpackPanel)
	{
		BackpackPanelModel = (DockyardInteractBackpackPanelModel)backpackPanel;
	}

	public DockyardInteractGridData GetInteractGridData(IPanelPos pos)
	{
		return GridDataMap[pos];
	}

	public IPanelPos GetInteractPosByPos(int rowIndex, int colIndex)
	{
		return PosDataDoublyList[rowIndex][colIndex];
	}

	public void Tick(float deltaTime)
	{
		if (!BackpackPanelModel.IsOutOfRange)
		{
			if (LastCanTickState)
			{
				Panel.ResetLastBackpackGridShowType();
			}
			LastCanTickState = false;
			return;
		}
		DockyardItemBlock? inSelectItemBlock = InSelectItemBlock;
		if (inSelectItemBlock == null || !inSelectItemBlock.IsItemBlockInPanel(Panel.AttachItem))
		{
			if (LastCanTickState)
			{
				Panel.ResetLastBackpackGridShowType();
			}
			IsOutOfRange = true;
			LastCanTickState = false;
		}
		else
		{
			Panel.RefreshAllBackpackGridState(LastCanTickState == BackpackPanelModel.IsOutOfRange);
			LastCanTickState = BackpackPanelModel.IsOutOfRange;
		}
	}

	public bool CanConfirm()
	{
		return IsAllMatch;
	}

	public bool IsOverlap()
	{
		return IsOverlapAnother;
	}

	public void DragClick(DockyardItemBlockOriginalData oldData, IPanelPos startPos)
	{
		if (CanClick(oldData.IncId))
		{
			LastCanTickState = true;
			Panel.InitAppropriatePos(oldData);
			ShowItemMap.Remove(oldData.IncId);
			Panel.DisableInteractItemBlock(oldData, startPos);
			DockyardItemBlockOriginalData dataByInteract = FishingModel.Instance.GetDataByInteract(ConfigId, oldData.IncId);
			BackpackPanelModel.WareHouseItemDragBegin(dataByInteract);
		}
	}

	public void DragBegin(DockyardItemBlockOriginalData oldData, IPanelPos startPos)
	{
		if (CanClick(oldData.IncId))
		{
			LastCanTickState = true;
			Panel.InitAppropriatePos(oldData);
			ShowItemMap.Remove(oldData.IncId);
			ViewModel?.HandleDragBegin();
			Panel.DisableInteractItemBlock(oldData, startPos);
			DockyardItemBlockOriginalData dataByInteract = FishingModel.Instance.GetDataByInteract(ConfigId, oldData.IncId);
			BackpackPanelModel.WareHouseItemDragBegin(dataByInteract);
		}
	}

	public void ChangeShowItemData()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected I4, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected I4, but got Unknown
		DockyardItemBlockData data = InSelectItemBlock.GetData();
		DockyardItemBlockOriginalData data2 = data.Data;
		DockyardInteractItemBlockData oldData = GetOldData(data2.ItemId, (int)data.Rotate);
		DockyardInteractItemBlockData value = CreateItemBlock(data2, MatchPos.RowIndex, MatchPos.ColIndex, (int)data.Rotate);
		ShowItemMap.Add(data2.IncId, value);
		Panel.EnableInteractItemBlock(data2);
		if (oldData != null)
		{
			BackpackPanelModel.Panel.ReplaceSelectItemBlock(oldData.Data);
			ShowItemMap.Remove(oldData.Data.IncId);
		}
	}

	public void ShowScrollingTips()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_MatchFail");
	}

	private DockyardInteractItemBlockData? GetOldData(int itemId, int rotateType)
	{
		foreach (DockyardInteractItemBlockData value in ShowItemMap.Values)
		{
			if (value.Data.ItemId == itemId && value.Pos.ColIndex == MatchPos.ColIndex && value.Pos.RowIndex == MatchPos.RowIndex && rotateType == value.Rotate)
			{
				return value;
			}
		}
		return null;
	}

	private bool CanClick(int id)
	{
		return BackpackPanelModel.IsWareHouseItemCanClick(id);
	}
}
