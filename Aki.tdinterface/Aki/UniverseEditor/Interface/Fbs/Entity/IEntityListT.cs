using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityListT
{
	public int EntityListId { get; set; }

	public List<IEntityListElementT> Entities { get; set; }

	public IEntityListT()
	{
		EntityListId = 0;
		Entities = null;
	}
}
