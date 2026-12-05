using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IJigsawItemMatchedConfig_SetValue
{
	public IPieceIndex TargetIndex;

	public List<int> JigsawItemIds;

	public List<ActionInfo>? Actions;

	public List<IConditionAction>? ConditionActions;

	public List<ActionInfo>? UnmatchedActions;
}
