using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

public interface IPendingMonsterGroup
{
	GroupAiComponent? GroupComp { get; set; }

	HashSet<int> RegisteredPbDataIds { get; set; }
}
