using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class ICameraFlowTemplateConfigT
{
	public List<ICameraTemplateT> List { get; set; }

	public ICameraFlowTemplateConfigT()
	{
		List = null;
	}
}
