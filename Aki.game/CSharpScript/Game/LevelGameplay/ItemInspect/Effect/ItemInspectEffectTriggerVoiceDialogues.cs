using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.ItemInspect.View;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.Effect;

public class ItemInspectEffectTriggerVoiceDialogues : ItemInspectEffectBase
{
	protected override void Execute(IInteractEffect @params)
	{
		EUiViewName? viewName = ItemInspectModel.Instance.GetViewName();
		if (!viewName.HasValue)
		{
			FinishExecute(result: true);
			return;
		}
		(UiManager.Instance.GetViewByName(viewName.Value) as ItemInspectViewBase)?.ExecuteTriggerVoiceDialogues((ITriggerVoiceDialogues)(object)((@params is ITriggerVoiceDialogues) ? @params : null), () =>
		{
			FinishExecute(result: true);
		});
	}
}
