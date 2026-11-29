using System;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.Sequence;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionPhoneSystemInteract : FlowActionLevelAsyncAction
{
	protected override void OnExecute()
	{
		EPlotLevel? plotLevel = PlotModel.Instance.PlotConfig.PlotLevel;
		if (plotLevel != EPlotLevel.LevelA && plotLevel != EPlotLevel.LevelB && plotLevel != EPlotLevel.LevelC)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)27, "PhoneSystemInteract只允许在剧情A/B/C级别中执行", new ReadOnlySpan<(string, object)>(("PlotLevel", (object)plotLevel)));
			FinishExecute(isSuccess: false);
			return;
		}
		if (SequenceModel.Instance.IsPlaying)
		{
			FlowController.Instance.EnableSkip(enable: false);
		}
		base.OnExecute();
	}

	protected override void OnBackgroundExecute()
	{
		FinishExecute(isSuccess: true);
	}

	protected override void OnActionFinish(bool result)
	{
		if (SequenceModel.Instance.IsPlaying)
		{
			FlowController.Instance.EnableSkip(enable: true);
		}
		FinishExecute(isSuccess: true);
	}
}
