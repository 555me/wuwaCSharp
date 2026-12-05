public class AssemblyGridSort : CommonSort<EAssemblyGridSortWayType>
{
	private int SortConfigIdAscending(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is AssemblyGridData assemblyGridData))
		{
			return 0;
		}
		if (!(b is AssemblyGridData assemblyGridData2))
		{
			return 0;
		}
		int id = assemblyGridData.Id;
		int id2 = assemblyGridData2.Id;
		return id - id2;
	}

	private int SortConfigId(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is AssemblyGridData assemblyGridData))
		{
			return 0;
		}
		if (!(b is AssemblyGridData assemblyGridData2))
		{
			return 0;
		}
		int id = assemblyGridData.Id;
		return (assemblyGridData2.Id - id) * ((!isAscending) ? 1 : (-1));
	}

	private int SortSortIndex(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is AssemblyGridData assemblyGridData))
		{
			return 0;
		}
		if (!(b is AssemblyGridData assemblyGridData2))
		{
			return 0;
		}
		int sortId = assemblyGridData.SortId;
		int sortId2 = assemblyGridData2.SortId;
		return (sortId - sortId2) * ((!isAscending) ? 1 : (-1));
	}

	private int SortQuality(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is AssemblyGridData assemblyGridData))
		{
			return 0;
		}
		if (!(b is AssemblyGridData assemblyGridData2))
		{
			return 0;
		}
		int num = 0;
		if (assemblyGridData.GridType == ERouletteGridType.EquipItem && assemblyGridData is AssemblyEquipItemGridData assemblyEquipItemGridData && assemblyGridData2 is AssemblyEquipItemGridData assemblyEquipItemGridData2)
		{
			int qualityId = assemblyEquipItemGridData.QualityId;
			num = assemblyEquipItemGridData2.QualityId - qualityId;
		}
		return num * ((!isAscending) ? 1 : (-1));
	}

	private int SortCount(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is AssemblyGridData assemblyGridData))
		{
			return 0;
		}
		if (!(b is AssemblyGridData assemblyGridData2))
		{
			return 0;
		}
		int num = 0;
		if (assemblyGridData.GridType == ERouletteGridType.EquipItem && assemblyGridData is AssemblyEquipItemGridData assemblyEquipItemGridData && assemblyGridData2 is AssemblyEquipItemGridData assemblyEquipItemGridData2)
		{
			int itemNum = assemblyEquipItemGridData.ItemNum;
			int itemNum2 = assemblyEquipItemGridData2.ItemNum;
			num = itemNum - itemNum2;
		}
		return num * ((!isAscending) ? 1 : (-1));
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EAssemblyGridSortWayType.ConfigId, SortConfigId);
		SortMap.Add(EAssemblyGridSortWayType.ConfigIdAscending, SortConfigIdAscending);
		SortMap.Add(EAssemblyGridSortWayType.SortIndex, SortSortIndex);
		SortMap.Add(EAssemblyGridSortWayType.Quality, SortQuality);
		SortMap.Add(EAssemblyGridSortWayType.Count, SortCount);
	}
}
