using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionFinishTalk : FlowActionBase
{
	protected override void OnExecute()
	{
		FlowActionRunner? runner = Runner;
		FinishExecute(isSuccess: true, isContinue: false);
		runner.FinishTalk();
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}
}
