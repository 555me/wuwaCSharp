using System.Collections.Generic;

public interface IBabelTowerMutexGroupData
{
	int MutexId { get; set; }

	int GroupId { get; set; }

	List<int> DeTermList { get; set; }

	bool? IsNecessary { get; set; }

	int? CurrentDeTermId { get; set; }
}
