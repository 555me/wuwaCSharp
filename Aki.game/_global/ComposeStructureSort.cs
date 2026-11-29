using CSharpScript.Game.Module.Manufacture.Compose;

public class ComposeStructureSort : CommonSort<EComposeStructureSortWayType>
{
	private int SortMenu(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IStructureData structureData))
		{
			return 0;
		}
		if (!(b is IStructureData structureData2))
		{
			return 0;
		}
		if (structureData.SubType != structureData2.SubType)
		{
			return (structureData2.SubType - structureData.SubType) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortMake(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IStructureData structureData))
		{
			return 0;
		}
		if (!(b is IStructureData structureData2))
		{
			return 0;
		}
		int isUnlock = structureData.IsUnlock;
		int isUnlock2 = structureData2.IsUnlock;
		if (isUnlock != isUnlock2)
		{
			if (!isAscending)
			{
				return isUnlock - isUnlock2;
			}
			return isUnlock2 - isUnlock;
		}
		int num = ((!ComposeModel.Instance.CheckBaseItemData(structureData)) ? 1 : 0);
		int num2 = ((!ComposeModel.Instance.CheckBaseItemData(structureData2)) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		return structureData.SortId - structureData2.SortId;
	}

	private int SortQuality(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IStructureData structureData))
		{
			return 0;
		}
		if (!(b is IStructureData structureData2))
		{
			return 0;
		}
		if (structureData2.IsUnlock != structureData.IsUnlock)
		{
			int num = structureData2.IsUnlock - structureData.IsUnlock;
			if (!isAscending)
			{
				return -num;
			}
			return num;
		}
		if (structureData.Quality != structureData2.Quality)
		{
			return (structureData2.Quality - structureData.Quality) * ((!isAscending) ? 1 : (-1));
		}
		return structureData.SortId - structureData2.SortId;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EComposeStructureSortWayType.Menu, SortMenu);
		SortMap.Add(EComposeStructureSortWayType.Make, SortMake);
		SortMap.Add(EComposeStructureSortWayType.Quality, SortQuality);
	}
}
