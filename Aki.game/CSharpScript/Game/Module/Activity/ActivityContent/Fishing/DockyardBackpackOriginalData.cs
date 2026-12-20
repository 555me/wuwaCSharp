using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardBackpackOriginalData
{
	private readonly Dictionary<int, DockyardItemBlockOriginalData> ItemDataMap = new Dictionary<int, DockyardItemBlockOriginalData>();

	public readonly List<List<int>> PosDataDoublyList = new List<List<int>>();

	public int QuicklySellDataId;

	public int QuicklySellRatio;

	public int BackpackUseSize
	{
		get
		{
			int num = 0;
			foreach (List<int> posDataDoubly in PosDataDoublyList)
			{
				foreach (int item in posDataDoubly)
				{
					if (item > 0)
					{
						num++;
					}
				}
			}
			return num;
		}
	}

	public int BackpackSize
	{
		get
		{
			int num = 0;
			foreach (List<int> posDataDoubly in PosDataDoublyList)
			{
				foreach (int item in posDataDoubly)
				{
					if (item > -1)
					{
						num++;
					}
				}
			}
			return num;
		}
	}

	private void PrintPosDataLog()
	{
		if (!DockyardModel.Instance.IsPrintLog)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DockyardItemBlockOriginalData value in ItemDataMap.Values)
		{
			stringBuilder.Append(value.IncId);
			stringBuilder.Append(':');
			stringBuilder.Append(value.ItemId);
			stringBuilder.Append(',');
		}
		foreach (List<int> posDataDoubly in PosDataDoublyList)
		{
			stringBuilder.Append('\n');
			foreach (int item in posDataDoubly)
			{
				stringBuilder.Append(item.ToString().PadLeft(4, ' '));
				stringBuilder.Append(',');
			}
		}
		Log.Instance.Info((ELogModule)256, (ELogAuthor)10, "捕鱼背包数据", new ReadOnlySpan<(string, object)>(("道具以及格子数据", (object)stringBuilder.ToString())));
	}

	public void RefreshPosData()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		PosDataDoublyList.Clear();
		int fishingCabinShape = DockyardModel.Instance.FishingCabinShape;
		FishingGridItemShape fishingShapeConfig = FishingConfig.Instance.GetFishingShapeConfig(fishingCabinShape);
		for (int i = 0; i < 7; i++)
		{
			PosDataDoublyList.Add(new List<int>());
			for (int j = 0; j < 8; j++)
			{
				int[] arrayIntArray = fishingShapeConfig.FillState()[i].GetArrayIntArray();
				if (j >= arrayIntArray.Length || arrayIntArray[j] == 0)
				{
					PosDataDoublyList[i].Add(-1);
				}
				else
				{
					PosDataDoublyList[i].Add(0);
				}
			}
		}
		foreach (DockyardItemBlockOriginalData value in ItemDataMap.Values)
		{
			List<List<int>> list = DockyardPanelUtil.RotateOriginalPosData(value.PosDoublyList, value.Rotate);
			int num = 0;
			int count = list.Count;
			int num2 = 0;
			int count2 = list[0].Count;
			for (int k = num; k < count; k++)
			{
				for (int l = num2; l < count2; l++)
				{
					if (list[k][l] == 1)
					{
						int index = k + value.GetServerData().Pos.Y;
						int index2 = l + value.GetServerData().Pos.X;
						PosDataDoublyList[index][index2] = value.IncId;
					}
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.FishingRefreshBackpackData);
		PrintPosDataLog();
	}

	public void SetQuicklySellData(int shapeId, int ratio)
	{
		QuicklySellDataId = shapeId;
		QuicklySellRatio = ratio;
	}

	public void SetBackpackDataListFromServer(IEnumerable<FishingItemInfo> dataList)
	{
		ItemDataMap.Clear();
		foreach (FishingItemInfo data in dataList)
		{
			DockyardItemBlockOriginalData value = new DockyardItemBlockOriginalData(data);
			ItemDataMap.Add(data.IncrId, value);
		}
	}

	public List<DockyardItemBlockOriginalData> GetBackpackItemList()
	{
		return new List<DockyardItemBlockOriginalData>(ItemDataMap.Values);
	}

	public DockyardItemBlockOriginalData? GetBackpackItemData(int uniqueId)
	{
		return ItemDataMap.GetValueOrDefault(uniqueId);
	}

	public int GetItemCountByItemId(int itemId)
	{
		int num = 0;
		foreach (DockyardItemBlockOriginalData value in ItemDataMap.Values)
		{
			if (value.ItemId == itemId)
			{
				num++;
			}
		}
		return num;
	}

	public List<DockyardItemBlockOriginalData> GetItemListByItemId(int itemId)
	{
		List<DockyardItemBlockOriginalData> list = new List<DockyardItemBlockOriginalData>();
		foreach (DockyardItemBlockOriginalData value in ItemDataMap.Values)
		{
			if (value.ItemId == itemId)
			{
				list.Add(value);
			}
		}
		return list;
	}
}
