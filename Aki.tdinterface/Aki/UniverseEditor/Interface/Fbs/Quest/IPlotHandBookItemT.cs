using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPlotHandBookItemT
{
	public int Id { get; set; }

	public List<IPlotHandBookNodeT> Nodes { get; set; }

	public IPlotHandBookItemT()
	{
		Id = 0;
		Nodes = null;
	}
}
