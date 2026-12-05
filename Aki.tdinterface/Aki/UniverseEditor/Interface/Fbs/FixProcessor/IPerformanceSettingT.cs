using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public class IPerformanceSettingT
{
	public string Author { get; set; }

	public string Note { get; set; }

	public bool EnableOptimize { get; set; }

	public List<int> RangeEntities { get; set; }

	public IHighPerformanceModeT Mode { get; set; }

	public IPerformanceSettingT()
	{
		Author = null;
		Note = null;
		EnableOptimize = false;
		RangeEntities = null;
		Mode = null;
	}
}
