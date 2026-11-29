using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITemplateMatrixRowT
{
	public List<ISpawnTemplateEntityConfigT> Items { get; set; }

	public ITemplateMatrixRowT()
	{
		Items = null;
	}
}
