using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardBackpackData
{
	private readonly Dictionary<IPanelPos, DockyardBackpackGridData> GridDataMap = new Dictionary<IPanelPos, DockyardBackpackGridData>();

	private readonly List<List<IPanelPos>> PosDataDoublyList = new List<List<IPanelPos>>();

	private readonly Dictionary<int, DockyardItemBlockData> ItemBlockDataMap = new Dictionary<int, DockyardItemBlockData>();

	private DockyardQuicklySellData? QuicklySellData;

	private readonly List<IPanelPos> PosDataList = new List<IPanelPos>();

	public DockyardBackpackData(bool isQuicklySellOpen)
	{
		InitQuicklySellData(isQuicklySellOpen);
		InitGridDataMap();
		InitItemBlockDataMap();
	}

	private void InitQuicklySellData(bool isQuicklySellOpen)
	{
		if (isQuicklySellOpen)
		{
			int quicklySellId = DockyardModel.Instance.GetQuicklySellId();
			if (quicklySellId > 0)
			{
				QuicklySellData = new DockyardQuicklySellData(quicklySellId);
			}
		}
	}

	private void InitGridDataMap()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		int fishingCabinShape = DockyardModel.Instance.FishingCabinShape;
		FishingGridItemShape fishingShapeConfig = FishingConfig.Instance.GetFishingShapeConfig(fishingCabinShape);
		for (int i = 0; i < 7; i++)
		{
			PosDataDoublyList.Add(new List<IPanelPos>());
			for (int j = 0; j < 8; j++)
			{
				PanelPos panelPos = new PanelPos
				{
					RowIndex = i,
					ColIndex = j
				};
				DockyardBackpackGridData dockyardBackpackGridData = new DockyardBackpackGridData(panelPos);
				DockyardQuicklySellData? quicklySellData = QuicklySellData;
				bool isQuicklySell = quicklySellData != null && quicklySellData.PosDataDoublyList[i][j] == 1;
				dockyardBackpackGridData?.SetIsQuicklySell(isQuicklySell);
				if (fishingShapeConfig.FillState()[i].ArrayInt(j) == 1)
				{
					dockyardBackpackGridData?.SetGridType(EBackpackGridType.Enable);
				}
				else
				{
					dockyardBackpackGridData?.SetGridType(EBackpackGridType.Disable);
				}
				PosDataList.Add(panelPos);
				PosDataDoublyList[i].Add(panelPos);
				GridDataMap.Add(panelPos, dockyardBackpackGridData);
			}
		}
	}

	private void ClearGridDataMapItemBlockId()
	{
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				GridDataMap.GetValueOrDefault(PosDataDoublyList[i][j])?.SetItemBlockId(-1);
			}
		}
	}

	private void InitItemBlockDataMap()
	{
		ItemBlockDataMap.Clear();
		foreach (DockyardItemBlockOriginalData backpackItem in DockyardModel.Instance.GetBackpackItemList())
		{
			DockyardItemBlockData dockyardItemBlockData = new DockyardItemBlockData(backpackItem);
			ItemBlockDataMap.Add(backpackItem.IncId, dockyardItemBlockData);
			RefreshBackpackGrid(dockyardItemBlockData);
		}
	}

	public void RefreshBackpackData()
	{
		ClearGridDataMapItemBlockId();
		InitItemBlockDataMap();
	}

	private void RefreshBackpackGrid(DockyardItemBlockData itemBlockData)
	{
		IPanelPosRange panelRange = itemBlockData.PanelRange;
		for (int i = panelRange.RowStartIndex; i <= panelRange.RowEndIndex; i++)
		{
			for (int j = panelRange.ColStartIndex; j <= panelRange.ColEndIndex; j++)
			{
				if (i >= 0 && i < 7 && j >= 0 && j < 8)
				{
					GridDataMap.GetValueOrDefault(PosDataDoublyList[i][j])?.SetItemBlockId(itemBlockData.Data.IncId);
				}
			}
		}
	}

	private void SetGridDataInQuicklySellType()
	{
		int count = QuicklySellData.PosDataDoublyList.Count;
		for (int i = 0; i < count; i++)
		{
			int count2 = QuicklySellData.PosDataDoublyList[i].Count;
			for (int j = 0; j < count2; j++)
			{
				DockyardQuicklySellData? quicklySellData = QuicklySellData;
				bool isQuicklySell = quicklySellData != null && quicklySellData.PosDataDoublyList[i][j] == 1;
				IPanelPos key = PosDataDoublyList[i][j];
				GridDataMap.GetValueOrDefault(key)?.SetIsQuicklySell(isQuicklySell);
			}
		}
	}

	private void ResetGridDataInQuicklySellType()
	{
		foreach (DockyardBackpackGridData value in GridDataMap.Values)
		{
			value.SetIsQuicklySell(value: false);
		}
	}

	public void RefreshQuicklySellOpen(bool isQuicklySellOpen)
	{
		if (isQuicklySellOpen)
		{
			int quicklySellId = DockyardModel.Instance.GetQuicklySellId();
			QuicklySellData = new DockyardQuicklySellData(quicklySellId);
			SetGridDataInQuicklySellType();
		}
		else
		{
			ResetGridDataInQuicklySellType();
		}
	}

	public List<IPanelPos> GetBackpackDataList()
	{
		return PosDataList;
	}

	public IPanelPos GetBackpackPosByPos(int rowIndex, int colIndex)
	{
		return PosDataDoublyList[rowIndex][colIndex];
	}

	public List<DockyardItemBlockData> GetBackpackItemList()
	{
		return new List<DockyardItemBlockData>(ItemBlockDataMap.Values);
	}

	public Dictionary<int, DockyardItemBlockData> GetBackpackItemMap()
	{
		return ItemBlockDataMap;
	}

	public DockyardBackpackGridData GetBackpackGridData(IPanelPos pos)
	{
		return GridDataMap[pos];
	}

	public DockyardItemBlockData AddItemBlockData(DockyardItemBlockOriginalData data)
	{
		DockyardItemBlockData dockyardItemBlockData = new DockyardItemBlockData(data);
		ItemBlockDataMap.Add(data.IncId, dockyardItemBlockData);
		return dockyardItemBlockData;
	}

	public void DeleteItemBlockData(int incId)
	{
		ItemBlockDataMap.Remove(incId);
	}

	public DockyardItemBlockData? GetItemBlockData(int incId)
	{
		return ItemBlockDataMap.GetValueOrDefault(incId);
	}
}
