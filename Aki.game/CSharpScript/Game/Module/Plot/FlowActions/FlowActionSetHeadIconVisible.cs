using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionSetHeadIconVisible : FlowActionBase
{
	private bool Active;

	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		SetHeadIconVisible config = (SetHeadIconVisible)(object)((val is SetHeadIconVisible) ? val : null);
		Active = true;
		PlotController.Instance.PlotViewManager.UpdatePortraitVisible(config, OnFinishSet);
	}

	private void OnFinishSet()
	{
		if (this != null && Active)
		{
			Active = false;
			FinishExecute(isSuccess: true);
		}
	}

	protected override void OnInterruptExecute()
	{
		Active = false;
		FinishExecute(isSuccess: true);
	}
}
