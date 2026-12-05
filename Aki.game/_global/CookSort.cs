using CSharpScript.Game.Module.Cook;

public class CookSort : CommonSort<ECookSortWayType>
{
	private int SortMenu(object a, object b, bool isAscending, object[]? param = null)
	{
		ICookingData cookingData = a as ICookingData;
		ICookingData cookingData2 = b as ICookingData;
		if (cookingData.SubType != cookingData2.SubType)
		{
			return (cookingData2.SubType - cookingData.SubType) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMake(object a, object b, bool isAscending, object[]? param = null)
	{
		ICookingData cookingData = a as ICookingData;
		ICookingData cookingData2 = b as ICookingData;
		if (cookingData2.IsUnLock != cookingData.IsUnLock)
		{
			int num = (cookingData2.IsUnLock ? 1 : (-1));
			if (!isAscending)
			{
				return -num;
			}
			return num;
		}
		if (cookingData2.IsCook != cookingData.IsCook)
		{
			int num2 = cookingData2.IsCook - cookingData.IsCook;
			if (!isAscending)
			{
				return -num2;
			}
			return num2;
		}
		return 0;
	}

	private int SortMakeMachining(object a, object b, bool isAscending, object[]? param = null)
	{
		IMachiningData machiningData = a as IMachiningData;
		IMachiningData machiningData2 = b as IMachiningData;
		int num = 0;
		if (machiningData.IsUnLock == machiningData2.IsUnLock)
		{
			num = machiningData2.IsMachining - machiningData.IsMachining;
		}
		else if (machiningData.IsUnLock)
		{
			num = -1;
		}
		else if (machiningData2.IsUnLock)
		{
			num = 1;
		}
		return isAscending ? num : (num * -1);
	}

	private int SortQuality(object a, object b, bool isAscending, object[]? param = null)
	{
		ICookItemData cookItemData = a as ICookItemData;
		ICookItemData cookItemData2 = b as ICookItemData;
		if (cookItemData.Quality != cookItemData2.Quality)
		{
			return (cookItemData2.Quality - cookItemData.Quality) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortItemId(object a, object b, bool isAscending, object[]? param = null)
	{
		ICookItemData cookItemData = a as ICookItemData;
		ICookItemData cookItemData2 = b as ICookItemData;
		if (cookItemData.ItemId != cookItemData2.ItemId)
		{
			return cookItemData.ItemId - cookItemData2.ItemId;
		}
		return 0;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(ECookSortWayType.Menu, SortMenu);
		SortMap.Add(ECookSortWayType.MakeMachining, SortMakeMachining);
		SortMap.Add(ECookSortWayType.Quality, SortQuality);
		SortMap.Add(ECookSortWayType.ItemId, SortItemId);
		SortMap.Add(ECookSortWayType.Make, SortMake);
	}
}
