using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionChangeActorTalker : FlowActionBase
{
	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		ChangeActorTalker val2 = (ChangeActorTalker)(object)((val is ChangeActorTalker) ? val : null);
		if (val2 != null)
		{
			PlotModel.Instance.SetActorName(val2);
		}
	}
}
