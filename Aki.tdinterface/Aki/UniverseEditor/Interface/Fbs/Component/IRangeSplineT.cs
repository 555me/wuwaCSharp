using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRangeSplineT
{
	public ESplineType Type { get; set; }

	public float Height { get; set; }

	public List<ICommonSplinePointT> Points { get; set; }

	public IRangeSplineT()
	{
		Type = ESplineType.Common;
		Height = 0f;
		Points = null;
	}
}
