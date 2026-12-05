using System;
using CSharpScript.Game.Module.Plot.Sequence;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionChangeFormation : FlowActionServerAction
{
	protected override void OnExecute()
	{
		if (!PlotModel.Instance.IsInSequencePlot() || !SequenceModel.Instance.IsPlaying)
		{
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)27, "禁止在非Seq剧情中使用切编队", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: true);
		}
		else
		{
			PlotController.Instance.ChangeFormation();
			RequestServerAction();
			FinishExecute(isSuccess: true);
		}
	}

	protected override void OnBackgroundExecute()
	{
		FinishExecute(isSuccess: true);
	}
}
