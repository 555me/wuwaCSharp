using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class IRecallConditionByEntityType_SetValue
{
	public ERecallConditionType Type;

	public ERecallOperation Operation;

	public List<string> EntityTypes;

	public List<int> AreaIds;
}
