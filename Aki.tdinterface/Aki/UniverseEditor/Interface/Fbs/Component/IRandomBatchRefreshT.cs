using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRandomBatchRefreshT
{
	public EEntityBatchRefreshMode Type { get; set; }

	public List<IEntityListBatchT> EntityBatches { get; set; }

	public IRandomBatchRefreshT()
	{
		Type = EEntityBatchRefreshMode.SequenceBatch;
		EntityBatches = null;
	}
}
