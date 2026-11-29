using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowWaitPlotEnd : LevelFlowActionBase
{
	private string FlowListName = string.Empty;

	private int FlowId;

	private int StateId;

	public LevelFlowWaitPlotEnd Init(string flowListName, int flowId, int stateId)
	{
		FlowListName = flowListName;
		FlowId = flowId;
		StateId = stateId;
		return this;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
	}

	private void OnPlotNetworkEnd(PlotResultInfo plotResult)
	{
		if (plotResult.FlowListName == FlowListName && plotResult.FlowId == FlowId && plotResult.StateId == StateId)
		{
			FinishExecute(isSuccess: true);
		}
	}
}
