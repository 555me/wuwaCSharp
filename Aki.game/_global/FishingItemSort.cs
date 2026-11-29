using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingItemSort : CommonSort<EFishingItemSortWayType>
{
	private int SortGetState(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IFishingHandBookItemData fishingHandBookItemData))
		{
			return 0;
		}
		if (!(b is IFishingHandBookItemData fishingHandBookItemData2))
		{
			return 0;
		}
		int num = (FishingModel.Instance.FishingItemHandBookDataMap.ContainsKey(fishingHandBookItemData.Id) ? 1 : 0);
		int num2 = (FishingModel.Instance.FishingItemHandBookDataMap.ContainsKey(fishingHandBookItemData2.Id) ? 1 : 0);
		if (num != num2)
		{
			int num3 = num - num2;
			if (!isAscending)
			{
				return -num3;
			}
			return num3;
		}
		int num4 = fishingHandBookItemData2.HandBookId - fishingHandBookItemData.HandBookId;
		if (!isAscending)
		{
			return -num4;
		}
		return num4;
	}

	private int SortHandBookId(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IFishingHandBookItemData fishingHandBookItemData))
		{
			return 0;
		}
		if (!(b is IFishingHandBookItemData fishingHandBookItemData2))
		{
			return 0;
		}
		int num = fishingHandBookItemData2.HandBookId - fishingHandBookItemData.HandBookId;
		if (!isAscending)
		{
			return -num;
		}
		return num;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EFishingItemSortWayType.GetState, SortGetState);
		SortMap.Add(EFishingItemSortWayType.HandBookId, SortHandBookId);
	}
}
