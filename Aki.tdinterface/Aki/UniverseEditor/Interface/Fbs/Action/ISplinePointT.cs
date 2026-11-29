using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISplinePointT
{
	public string Spline { get; set; }

	public List<IVectorInfoT> Points { get; set; }

	public ISplinePointT()
	{
		Spline = null;
		Points = null;
	}
}
