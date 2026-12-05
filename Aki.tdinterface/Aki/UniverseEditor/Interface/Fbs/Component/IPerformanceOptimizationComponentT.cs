using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPerformanceOptimizationComponentT
{
	public bool Disabled { get; set; }

	public List<TPerformanceOptimizationTypeUnion> PerformanceOptimizationList { get; set; }

	public byte NullMask { get; set; }

	public IPerformanceOptimizationComponentT()
	{
		Disabled = false;
		PerformanceOptimizationList = null;
		NullMask = 0;
	}
}
