using System.Collections.Generic;
using CSharpScript.Launcher.Util;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate;

public class OptionalPackSelector
{
	public static SelectionDecision Select(IReadOnlyList<IResourceTypeModule> modules, ResourceSelectionContext context, ETier tier = ETier.None)
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		List<ResPackageInfo> list2 = new List<ResPackageInfo>();
		long num = 0L;
		long num2 = 0L;
		foreach (IResourceTypeModule module in modules)
		{
			PackClassification packClassification = module.ClassifyPacks(context, tier);
			list.AddRange(packClassification.MinPacks);
			list2.AddRange(packClassification.MaxPacks);
			num += packClassification.MinSize;
			num2 += packClassification.MaxSize;
		}
		return new SelectionDecision
		{
			MinSize = num,
			MaxSize = num2,
			MinPacks = list,
			MaxPacks = list2
		};
	}

	public static SelectionDecision SelectMax(IReadOnlyList<IResourceTypeModule> modules, ResourceSelectionContext context, ETier tier = ETier.None)
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		long num = 0L;
		foreach (IResourceTypeModule module in modules)
		{
			PackClassification packClassification = module.ClassifyPacks(context, tier, forceMax: true);
			list.AddRange(packClassification.MaxPacks);
			num += packClassification.MaxSize;
		}
		return new SelectionDecision
		{
			MinSize = num,
			MaxSize = num,
			MinPacks = list,
			MaxPacks = list
		};
	}
}
