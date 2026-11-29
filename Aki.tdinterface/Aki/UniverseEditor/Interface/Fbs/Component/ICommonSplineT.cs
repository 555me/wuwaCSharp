using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICommonSplineT
{
	public ESplineType Type { get; set; }

	public List<ICommonSplinePointT> Points { get; set; }

	public ICommonSplineT()
	{
		Type = ESplineType.Common;
		Points = null;
	}
}
