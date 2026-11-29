using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionPlaySpine : FlowActionBase
{
	protected override void OnExecute()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ActionParams val = ActionInfo.Params;
		SetSpineAnimation val2 = (SetSpineAnimation)(object)((val is SetSpineAnimation) ? val : null);
		if (val2 != null && (int)((ISetSpineAnimationType)val2.Config).Type == 0)
		{
			EventSystem.Instance.Emit(EEventName.PlayPlotSpine, val2.Config.Name, val2.Config.IsLoop);
		}
	}

	protected override void OnBackgroundExecute()
	{
	}
}
