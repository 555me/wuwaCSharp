using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityListBatchT
{
	public EEntityBatchType Type { get; set; }

	public List<int> EntityIds { get; set; }

	public IEntityListBatchT()
	{
		Type = EEntityBatchType.EntityList;
		EntityIds = null;
	}
}
