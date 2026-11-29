using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionStopUiScreenEffect : FlowActionBase
{
	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		StopUiScreenEffect val2 = (StopUiScreenEffect)(object)((val is StopUiScreenEffect) ? val : null);
		ScreenEffectModel.Instance.EndScreenEffectByPath(val2.EffectDaPath);
	}
}
