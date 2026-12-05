using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToSummonShowView : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.ItemTipsView))
		{
			UiManager.Instance.CloseView(EUiViewName.ItemTipsView);
		}
		int num = Convert.ToInt32(data[0]);
		UiManager.Instance.OpenView(EUiViewName.SpecialItemSummonShowView, num);
		Finish();
	}
}
