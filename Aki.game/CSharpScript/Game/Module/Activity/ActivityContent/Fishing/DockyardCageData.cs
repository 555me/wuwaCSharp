using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardCageData
{
	public readonly OneFishCage Data;

	private readonly Dictionary<int, DockyardItemBlockOriginalData> ItemDataMap = new Dictionary<int, DockyardItemBlockOriginalData>();

	public DockyardCageData(OneFishCage data)
	{
		Data = data;
		foreach (FishingItemInfo item in data.Items)
		{
			DockyardItemBlockOriginalData dockyardItemBlockOriginalData = new DockyardItemBlockOriginalData(item);
			ItemDataMap.Add(dockyardItemBlockOriginalData.IncId, dockyardItemBlockOriginalData);
		}
	}

	public DockyardItemBlockOriginalData GetData(int uniqueId)
	{
		return ItemDataMap[uniqueId];
	}

	public List<DockyardItemBlockOriginalData> GetDataList()
	{
		return new List<DockyardItemBlockOriginalData>(ItemDataMap.Values);
	}
}
