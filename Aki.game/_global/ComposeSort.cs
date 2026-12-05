using CSharpScript.Game.Module.Manufacture.Compose;

public class ComposeSort : CommonSort<EComposeSortWayType>
{
	private int SortMenu(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IReagentProductionData reagentProductionData))
		{
			return 0;
		}
		if (!(b is IReagentProductionData reagentProductionData2))
		{
			return 0;
		}
		if (reagentProductionData.SubType != reagentProductionData2.SubType)
		{
			return (reagentProductionData2.SubType - reagentProductionData.SubType) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMake(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IReagentProductionData reagentProductionData))
		{
			return 0;
		}
		if (!(b is IReagentProductionData reagentProductionData2))
		{
			return 0;
		}
		if (reagentProductionData2.IsUnlock != reagentProductionData.IsUnlock)
		{
			int num = reagentProductionData2.IsUnlock - reagentProductionData.IsUnlock;
			if (!isAscending)
			{
				return -num;
			}
			return num;
		}
		int num2 = ((!ComposeModel.Instance.CheckBaseItemData(reagentProductionData)) ? 1 : 0);
		int num3 = ((!ComposeModel.Instance.CheckBaseItemData(reagentProductionData2)) ? 1 : 0);
		if (num2 != num3)
		{
			return num2 - num3;
		}
		return reagentProductionData.SortId - reagentProductionData2.SortId;
	}

	private int SortQuality(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IReagentProductionData reagentProductionData))
		{
			return 0;
		}
		if (!(b is IReagentProductionData reagentProductionData2))
		{
			return 0;
		}
		if (reagentProductionData2.IsUnlock != reagentProductionData.IsUnlock)
		{
			int num = reagentProductionData2.IsUnlock - reagentProductionData.IsUnlock;
			if (!isAscending)
			{
				return -num;
			}
			return num;
		}
		if (reagentProductionData.Quality != reagentProductionData2.Quality)
		{
			return (reagentProductionData2.Quality - reagentProductionData.Quality) * ((!isAscending) ? 1 : (-1));
		}
		return reagentProductionData.SortId - reagentProductionData2.SortId;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EComposeSortWayType.Menu, SortMenu);
		SortMap.Add(EComposeSortWayType.Make, SortMake);
		SortMap.Add(EComposeSortWayType.Quality, SortQuality);
	}
}
