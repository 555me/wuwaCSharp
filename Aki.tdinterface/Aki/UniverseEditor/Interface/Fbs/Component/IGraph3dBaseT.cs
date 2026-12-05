using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGraph3dBaseT
{
	public EGraph3dType Type { get; set; }

	public List<IGraph3dNodeBaseT> Nodes { get; set; }

	public List<IGraph3dEdgeBaseT> Edges { get; set; }

	public IGraph3dBaseT()
	{
		Type = EGraph3dType.Normal;
		Nodes = null;
		Edges = null;
	}
}
