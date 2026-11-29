using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPointGroupT
{
	public IPointGroupByLayerT GroupConfig { get; set; }

	public List<IVectorInfoT> Points { get; set; }

	public IPointGroupT()
	{
		GroupConfig = null;
		Points = null;
	}
}
