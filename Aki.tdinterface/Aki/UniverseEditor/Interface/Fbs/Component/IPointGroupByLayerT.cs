using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPointGroupByLayerT
{
	public EPointGroupGenerateType Type { get; set; }

	public IVectorInfoT Space { get; set; }

	public List<IParkourPointLayerConfigT> Layers { get; set; }

	public IPointGroupByLayerT()
	{
		Type = EPointGroupGenerateType.Layer;
		Space = null;
		Layers = null;
	}
}
