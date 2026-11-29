using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class DestroyEntityActionRecord : ActionRecord
{
	public Dictionary<int, int> EntityStateTagIdMap;

	public DestroyEntityActionRecord(ActionInfo actionInfo, Dictionary<int, int> entityStateTagIdMap)
	{
		ActionInfo = actionInfo;
		EntityStateTagIdMap = entityStateTagIdMap;
	}
}
