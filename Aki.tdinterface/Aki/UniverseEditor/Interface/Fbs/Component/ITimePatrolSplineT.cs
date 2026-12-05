using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimePatrolSplineT
{
	public ESplineType Type { get; set; }

	public List<ITimePatrolSplinePointT> Points { get; set; }

	public ITimePatrolSplineT()
	{
		Type = ESplineType.Common;
		Points = null;
	}
}
