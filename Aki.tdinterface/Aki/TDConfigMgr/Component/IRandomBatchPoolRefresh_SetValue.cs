using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IRandomBatchPoolRefresh_SetValue
{
	public EEntityBatchRefreshMode Type;

	public List<IEntityListBatch> EntityBatches;

	public bool? IsRestartAfterAllBatchesFinished;
}
