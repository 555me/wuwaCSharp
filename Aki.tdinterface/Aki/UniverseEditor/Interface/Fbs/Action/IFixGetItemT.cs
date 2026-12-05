using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFixGetItemT
{
	public List<IItemDataT> Items { get; set; }

	public IFixGetItemT()
	{
		Items = null;
	}
}
