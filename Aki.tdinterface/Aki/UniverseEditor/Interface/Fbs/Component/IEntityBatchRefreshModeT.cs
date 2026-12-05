using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityBatchRefreshModeT
{
	public EEntityBatchRefreshMode Type { get; set; }

	public List<IEntityListBatchT> EntityBatches { get; set; }

	public IEntityBatchRefreshModeT()
	{
		Type = EEntityBatchRefreshMode.SequenceBatch;
		EntityBatches = null;
	}
}
