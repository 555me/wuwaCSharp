using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ISearchTargetCfg_SetValue
{
	public List<IEntityAngleWeight> AngleWeight;

	public List<IEntityCategoryWeight> LockConditions;

	public bool? IgnoreDistanceWeight;
}
