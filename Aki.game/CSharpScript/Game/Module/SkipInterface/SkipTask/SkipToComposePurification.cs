using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToComposePurification : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		_ = (string)data[0];
		_ = (string)data[1];
		_ = (string)data[2];
		int p = (int)data[3];
		if (UiManager.Instance.IsViewShow(EUiViewName.ComposeCarryOnView))
		{
			EventSystem.Instance.Emit(EEventName.ComposeSwitchType, EComposeListType.Purification, p);
			if (UiManager.Instance.IsViewShow(EUiViewName.ItemTipsView))
			{
				UiManager.Instance.CloseView(EUiViewName.ItemTipsView);
			}
			return;
		}
		ComposeViewOpenData composeViewOpenData = new ComposeViewOpenData();
		composeViewOpenData.Type = EComposeListType.Purification;
		composeViewOpenData.SelectData = ComposeModel.Instance.ComposeSelectItem;
		UiManager.Instance.OpenView(EUiViewName.ComposeCarryOnView, composeViewOpenData);
		ComposeModel.Instance.ComposeSelectItem = null;
		if (UiManager.Instance.IsViewShow(EUiViewName.ItemTipsView))
		{
			UiManager.Instance.CloseView(EUiViewName.ItemTipsView);
		}
		Finish();
	}
}
