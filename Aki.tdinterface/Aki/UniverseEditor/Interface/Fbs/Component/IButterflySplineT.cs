using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IButterflySplineT
{
	public ESplineType Type { get; set; }

	public List<IButterflySplinePointT> Points { get; set; }

	public IButterflySplineT()
	{
		Type = ESplineType.Common;
		Points = null;
	}
}
