using System.Collections.Generic;

public static class SubPackageDefineClearTypeToTipsNumber
{
	[StaticVariableRuleIgnore]
	public static Dictionary<ESubPackageDownLoadPackageType, int> clearTypeToTipsNumber = new Dictionary<ESubPackageDownLoadPackageType, int>
	{
		[ESubPackageDownLoadPackageType.Key] = 0,
		[ESubPackageDownLoadPackageType.Expand] = 0,
		[ESubPackageDownLoadPackageType.OptionalPlot] = 1,
		[ESubPackageDownLoadPackageType.OptionalScene] = 2,
		[ESubPackageDownLoadPackageType.Voice] = 3
	};
}
