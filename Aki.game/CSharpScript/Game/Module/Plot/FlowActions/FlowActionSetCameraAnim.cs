using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionSetCameraAnim : FlowActionBase
{
	protected override void OnExecute()
	{
		PlotModel instance = PlotModel.Instance;
		ActionParams val = ActionInfo.Params;
		instance.PlayCameraAnim((SetCameraAnim)(object)((val is SetCameraAnim) ? val : null));
	}
}
