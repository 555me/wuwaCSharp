using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class IRecallConditionByTemplate_SetValue
{
	public ERecallConditionType Type;

	public ERecallOperation Operation;

	public List<string> Templates;

	public List<int> AreaIds;
}
