using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionJumpTalk : FlowActionBase
{
	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		JumpTalk val2 = (JumpTalk)(object)((val is JumpTalk) ? val : null);
		FlowActionRunner? runner = Runner;
		FinishExecute(isSuccess: true, isContinue: false);
		runner.JumpTalk(val2.TalkId);
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}
}
