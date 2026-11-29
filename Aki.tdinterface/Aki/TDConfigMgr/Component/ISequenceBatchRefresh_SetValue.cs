using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ISequenceBatchRefresh_SetValue
{
	public EEntityBatchRefreshMode Type;

	public List<IEntityListBatch> EntityBatches;

	public bool? IsRestartAfterAllBatchesFinished;
}
