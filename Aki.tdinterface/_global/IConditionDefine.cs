using System.Collections.Generic;

public static class IConditionDefine
{
	public static readonly IReadOnlyDictionary<string, string> countNameMap = new Dictionary<string, string>
	{
		["[EConditionCount.All]"] = "全部满足",
		["[EConditionCount.Any]"] = "任意满足",
		["[EConditionCount.Two]"] = "满足2个",
		["[EConditionCount.Three]"] = "满足3个",
		["[EConditionCount.Four]"] = "满足4个",
		["[EConditionCount.Five]"] = "满足5个"
	};
}
