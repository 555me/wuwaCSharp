using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.ItemInspect.View;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.Effect;

public class ItemInspectEffectModifyTipText : ItemInspectEffectBase
{
	protected override void Execute(IInteractEffect @params)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		EUiViewName? viewName = ItemInspectModel.Instance.GetViewName();
		if (!viewName.HasValue)
		{
			FinishExecute(result: true);
			return;
		}
		(UiManager.Instance.GetViewByName(viewName.Value) as ItemInspectViewBase)?.ExecuteModifyTipText(((IModifyTipText)@params).TipText, () =>
		{
			FinishExecute(result: true);
		});
	}
}
