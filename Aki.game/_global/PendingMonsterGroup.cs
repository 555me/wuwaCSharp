using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

public class PendingMonsterGroup : IPendingMonsterGroup
{
	public GroupAiComponent? GroupComp { get; set; }

	public HashSet<int> RegisteredPbDataIds { get; set; } = new HashSet<int>();
}
