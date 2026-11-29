using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionTakePlotPhoto : FlowActionBase
{
	protected override void OnExecute()
	{
		if (!(ActionInfo.Params is TakePlotPhoto))
		{
			FinishExecute(isSuccess: true);
		}
		else if (!UiManager.Instance.IsViewShow(EUiViewName.PlotPhotoView))
		{
			UiManager.Instance.OpenView(EUiViewName.PlotPhotoView, new Action(OnViewClose));
		}
	}

	private void OnViewClose()
	{
		FinishExecute(isSuccess: true);
	}
}
