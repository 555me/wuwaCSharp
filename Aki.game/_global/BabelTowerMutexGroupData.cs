using System.Collections.Generic;

public class BabelTowerMutexGroupData : IBabelTowerMutexGroupData
{
	public int MutexId { get; set; }

	public int GroupId { get; set; }

	public List<int> DeTermList { get; set; }

	public bool? IsNecessary { get; set; }

	public int? CurrentDeTermId { get; set; }
}
