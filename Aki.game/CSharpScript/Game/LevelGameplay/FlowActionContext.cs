using System;
using Aki.Protocol;

namespace CSharpScript.Game.LevelGamePlay;

public class FlowActionContext : GeneralContext
{
	public int FlowActionId;

	public string FlowListName = "";

	public int FlowId;

	public int StateId;

	public FlowActionContext()
	{
		Type = EGeneralContextType.FlowAction;
	}

	public override void Reset()
	{
		FlowActionId = 0;
		FlowListName = "";
		FlowId = 0;
		StateId = 0;
	}

	public static FlowActionContext Create(FlowActionCtxPb gameCtx, Nullable subType = null)
	{
		FlowActionContext obj = GeneralContext.GetObj(EGeneralContextType.FlowAction, subType, () => new FlowActionContext()) as FlowActionContext;
		obj.FlowActionId = gameCtx.ActionId;
		obj.FlowListName = gameCtx.FlowListName;
		obj.FlowId = gameCtx.FlowId;
		obj.StateId = gameCtx.StateId;
		return obj;
	}
}
