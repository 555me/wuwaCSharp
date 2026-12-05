using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToCompose : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		string s = (string)data[0];
		string text = (string)data[1];
		_ = (string)data[2];
		int num = ((data.Length > 3 && data[3] != null) ? ((int)data[3]) : 0);
		int num2 = int.Parse(s);
		int num3 = ((text != null) ? int.Parse(text) : 0);
		if (UiManager.Instance.IsViewShow(EUiViewName.ComposeCarryOnView))
		{
			EventSystem.Instance.Emit(EEventName.ComposeSwitchType, (EComposeListType)num2, num);
			if (UiManager.Instance.IsViewShow(EUiViewName.ItemTipsView))
			{
				UiManager.Instance.CloseView(EUiViewName.ItemTipsView);
			}
			return;
		}
		ComposeViewOpenData composeViewOpenData = new ComposeViewOpenData();
		composeViewOpenData.Type = (EComposeListType)num2;
		composeViewOpenData.SkipSourceView = ComposeModel.Instance.ComposeSkipSourceView;
		if (ComposeModel.Instance.ComposeSelectItem != null)
		{
			composeViewOpenData.SelectData = ComposeModel.Instance.ComposeSelectItem;
		}
		else if (num != 0)
		{
			composeViewOpenData.SelectData = new SelectedData
			{
				ItemId = num,
				IncId = 0,
				Count = 0,
				SelectedCount = 0
			};
		}
		else if (num3 != 0)
		{
			composeViewOpenData.SelectData = new SelectedData
			{
				ItemId = num3,
				IncId = 0,
				Count = 0,
				SelectedCount = 0
			};
		}
		UiManager.Instance.OpenView(EUiViewName.ComposeCarryOnView, composeViewOpenData);
		ComposeModel.Instance.ComposeSelectItem = null;
		ComposeModel.Instance.ComposeSkipSourceView = null;
		if (UiManager.Instance.IsViewShow(EUiViewName.ItemTipsView))
		{
			UiManager.Instance.CloseView(EUiViewName.ItemTipsView);
		}
		Finish();
	}
}
