using System.Collections.Generic;

public class MotorcycleArrowCollectionTypeItemData
{
	public int Type;

	public int TotalCount;

	public Dictionary<int, int> ItemQualityToNumMap = new Dictionary<int, int>();

	public List<MotorcycleArrowCollectionItemData> ItemList = new List<MotorcycleArrowCollectionItemData>();

	public void AddItemData(MotorcycleArrowCollectionItemData itemData, bool newItem)
	{
		TotalCount++;
		int quality = itemData.Config.Quality;
		ItemQualityToNumMap.TryGetValue(quality, out var value);
		ItemQualityToNumMap[quality] = value + 1;
		if (newItem)
		{
			ItemList.Add(itemData);
		}
		else
		{
			itemData.Num++;
		}
	}

	public int GetItemNumWithQuality(int quality)
	{
		if (!ItemQualityToNumMap.TryGetValue(quality, out var value))
		{
			return 0;
		}
		return value;
	}

	public MotorcycleArrowCollectionTypeItemData(int type)
	{
		Type = type;
	}
}
