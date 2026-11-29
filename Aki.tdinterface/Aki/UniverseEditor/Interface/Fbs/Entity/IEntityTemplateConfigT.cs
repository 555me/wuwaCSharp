using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityTemplateConfigT
{
	public List<IEntityTemplateT> Templates { get; set; }

	public IEntityTemplateConfigT()
	{
		Templates = null;
	}
}
