using System.Collections.Generic;

public class SortStorageData : ISortStorageData
{
	public int ConfigId { get; set; }

	public int? SelectBaseSort { get; set; }

	public List<int>? SelectAttributeSort { get; set; }

	public bool IsAscending { get; set; }
}
