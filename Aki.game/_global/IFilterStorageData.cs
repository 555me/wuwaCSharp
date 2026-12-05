using System.Collections.Generic;
using FilterDefine;

public interface IFilterStorageData
{
	int ConfigId { get; set; }

	Dictionary<FilterDefine.EFilterType, List<int>> SelectRuleMap { get; set; }
}
