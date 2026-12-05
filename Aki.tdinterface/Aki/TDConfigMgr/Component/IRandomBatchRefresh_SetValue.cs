using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IRandomBatchRefresh_SetValue
{
	public EEntityBatchRefreshMode Type;

	public List<IEntityListBatch> EntityBatches;
}
