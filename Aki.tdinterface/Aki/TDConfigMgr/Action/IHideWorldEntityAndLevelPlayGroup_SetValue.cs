using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IHideWorldEntityAndLevelPlayGroup_SetValue
{
	public EHideType Type;

	public List<int> HideRangeEntities;

	public List<int>? ExcludeEntities;

	public List<int>? ExcludeLevelPlays;

	public List<int>? AppendEntities;

	public List<int>? AppendLevelPlays;
}
