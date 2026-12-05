using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class IFlowTemplateConfigT
{
	public List<IFlowTemplateDataT> List { get; set; }

	public IFlowTemplateConfigT()
	{
		List = null;
	}
}
