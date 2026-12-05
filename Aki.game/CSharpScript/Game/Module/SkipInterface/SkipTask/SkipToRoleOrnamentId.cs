using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToRoleOrnamentId : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.ItemTipsView))
		{
			UiManager.Instance.CloseView(EUiViewName.ItemTipsView);
		}
		int ornamentId = Convert.ToInt32(data[0]);
		RoleController.Instance.OpenOrnamentPreviewView(ornamentId, null);
		Finish();
	}
}
