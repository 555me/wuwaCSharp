using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class IRecallConditionByGroup_SetValue
{
	public ERecallConditionType Type;

	public ERecallOperation Operation;

	public List<int> GroupIds;
}
