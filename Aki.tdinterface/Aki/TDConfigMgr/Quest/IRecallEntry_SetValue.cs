using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class IRecallEntry_SetValue
{
	public int RecallId;

	public List<int> IncludeGroups;

	public List<int> ExcludeGroups;
}
