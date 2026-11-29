using CSharpScript.Game.Module.Manufacture.Compose;

public class ComposePurificationSort : CommonSort<EComposePurificationSortWayType>
{
	private int SortMake(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IPurificationData purificationData))
		{
			return 0;
		}
		if (!(b is IPurificationData purificationData2))
		{
			return 0;
		}
		if (purificationData.IsUnlock != purificationData2.IsUnlock)
		{
			return (purificationData2.IsUnlock - purificationData.IsUnlock) * ((!isAscending) ? 1 : (-1));
		}
		int isUnlock = purificationData.IsUnlock;
		int isUnlock2 = purificationData2.IsUnlock;
		if (isUnlock != isUnlock2)
		{
			if (!isAscending)
			{
				return isUnlock - isUnlock2;
			}
			return isUnlock2 - isUnlock;
		}
		int num = ((!ComposeModel.Instance.CheckBaseItemData(purificationData)) ? 1 : 0);
		int num2 = ((!ComposeModel.Instance.CheckBaseItemData(purificationData2)) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		return purificationData.SortId - purificationData2.SortId;
	}

	private int SortQuality(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IPurificationData purificationData))
		{
			return 0;
		}
		if (!(b is IPurificationData purificationData2))
		{
			return 0;
		}
		if (purificationData2.IsUnlock != purificationData.IsUnlock)
		{
			int num = purificationData2.IsUnlock - purificationData.IsUnlock;
			if (!isAscending)
			{
				return -num;
			}
			return num;
		}
		if (purificationData.Quality != purificationData2.Quality)
		{
			return (purificationData2.Quality - purificationData.Quality) * ((!isAscending) ? 1 : (-1));
		}
		return purificationData.ConfigId - purificationData2.ConfigId;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EComposePurificationSortWayType.Make, SortMake);
		SortMap.Add(EComposePurificationSortWayType.Quality, SortQuality);
	}
}
