using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionShowCenterText : FlowActionBase
{
	protected override void OnExecute()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("id", Context.FormatId);
		buffer[1] = ("action", ActionInfo.ActionId);
		instance.Warn((ELogModule)115, (ELogAuthor)27, "黑屏白字行为不再维护，请策划使用ShowTalk形式的黑幕白字", (ReadOnlySpan<(string, object)>)buffer);
		ActionParams val = ActionInfo.Params;
		ShowCenterText inShowCenterText = (ShowCenterText)(object)((val is ShowCenterText) ? val : null);
		PlotModel.Instance.ShowCenterText(inShowCenterText, OnShowCenterTextFinished);
	}

	private void OnShowCenterTextFinished()
	{
		Runner.FinishShowCenterTextAction(() =>
		{
			FinishExecute(isSuccess: true);
		});
	}

	protected override void OnInterruptExecute()
	{
		EventSystem.Instance.Emit(EEventName.OnPlotTransitionRemoveCallback);
		if (UiManager.Instance.IsViewShow(EUiViewName.PlotTransitionView))
		{
			UiManager.Instance.CloseView(EUiViewName.PlotTransitionView);
		}
		FinishExecute(isSuccess: true);
	}
}
