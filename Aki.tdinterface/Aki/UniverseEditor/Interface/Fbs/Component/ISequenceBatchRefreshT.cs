using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISequenceBatchRefreshT
{
	public EEntityBatchRefreshMode Type { get; set; }

	public List<IEntityListBatchT> EntityBatches { get; set; }

	public bool IsRestartAfterAllBatchesFinished { get; set; }

	public byte NullMask { get; set; }

	public ISequenceBatchRefreshT()
	{
		Type = EEntityBatchRefreshMode.SequenceBatch;
		EntityBatches = null;
		IsRestartAfterAllBatchesFinished = false;
		NullMask = 0;
	}
}
