using System.Collections.Generic;
using FilterDefine;

public class FilterStorageData : IFilterStorageData
{
	public int ConfigId { get; set; }

	public Dictionary<FilterDefine.EFilterType, List<int>> SelectRuleMap { get; set; }
}
