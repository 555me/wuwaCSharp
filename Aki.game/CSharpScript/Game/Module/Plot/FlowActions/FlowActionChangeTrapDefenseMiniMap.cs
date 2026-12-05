using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionChangeTrapDefenseMiniMap : FlowActionBase
{
	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		TrapDefenseChangeMiniMap val2 = (TrapDefenseChangeMiniMap)(object)((val is TrapDefenseChangeMiniMap) ? val : null);
		TrapDefenseController.Instance.ChangeMap(val2.MiniMapId);
	}
}
