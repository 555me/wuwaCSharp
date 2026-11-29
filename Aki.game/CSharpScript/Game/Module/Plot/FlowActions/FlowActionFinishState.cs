using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionFinishState : FlowActionBase
{
	protected override void OnExecute()
	{
		Context.IsBreakdown = true;
		if (Context.CurShowTalk != null)
		{
			FlowActionRunner? runner = Runner;
			FinishExecute(isSuccess: true, isContinue: false);
			runner.FinishTalk();
		}
		else
		{
			FinishExecute(isSuccess: true);
		}
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}
}
