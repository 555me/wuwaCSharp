using System.Collections.Generic;

public interface ISortStorageData
{
	int ConfigId { get; set; }

	int? SelectBaseSort { get; set; }

	List<int>? SelectAttributeSort { get; set; }

	bool IsAscending { get; set; }
}
