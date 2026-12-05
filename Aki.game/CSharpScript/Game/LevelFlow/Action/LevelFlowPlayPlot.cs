using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowPlayPlot : LevelFlowActionBase
{
	private string FlowListName = string.Empty;

	private int FlowId;

	private int StateId;

	private GeneralContext? Context;

	private int FlowIncId;

	private bool IsServerNotify;

	private bool IsAsync;

	private bool IsSkip;

	private Vector? Pos;

	public LevelFlowPlayPlot Init(string flowListName, int flowId, int stateId, GeneralContext? context = null, int? flowIncId = null, bool? isAsync = null, bool? isSkip = null, Vector? pos = null)
	{
		FlowListName = flowListName;
		FlowId = flowId;
		StateId = stateId;
		Context = context;
		FlowIncId = flowIncId ?? (-1);
		IsServerNotify = false;
		IsAsync = isAsync == true;
		IsSkip = isSkip == true;
		Pos = pos;
		return this;
	}

	protected override void OnExecute()
	{
		FlowController.Instance.StartFlow(FlowListName, FlowId, StateId, Context, FlowIncId, IsServerNotify, IsAsync, IsSkip, Pos);
		FinishExecute(isSuccess: true);
	}
}
