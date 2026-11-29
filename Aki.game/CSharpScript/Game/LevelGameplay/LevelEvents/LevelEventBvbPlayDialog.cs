using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventBvbPlayDialog : LevelEventBase
{
	public LevelEventBvbPlayDialog(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		BvbPlayDialog val = (BvbPlayDialog)(object)((inParams is BvbPlayDialog) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: true);
			return;
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.PhantomArenaBattleDetailsView);
		if (viewByName != null)
		{
			(viewByName.OpenParam as PhantomArenaBattleDetailsViewProxy).DialogManager.NotifyDialogType(val.DialogType);
			FinishExecute(value: true);
			return;
		}
		UiViewBase viewByName2 = UiManager.Instance.GetViewByName(EUiViewName.PhantomArenaBattleView);
		if (viewByName2 != null)
		{
			(viewByName2.OpenParam as PhantomArenaBattleProxy).DialogManager.NotifyDialogType(val.DialogType);
		}
		FinishExecute(value: true);
	}
}
