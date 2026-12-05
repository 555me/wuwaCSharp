using System;

namespace CSharpScript.Game.Ui;

public class UiInputDistribute : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		if (UiManager.Instance.IsViewShow(UiModel.Instance.MainViewName))
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新UI输入时，主界面已经打开，设置输入分发Tag为 UiInputRootTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("UiInputRoot");
			return true;
		}
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新UI输入时，主界面没有打开，设置输入分发Tag为 ShortcutKeyTag，MouseInputTag，NavigationTag", default(ReadOnlySpan<(string, object)>));
		SetInputDistributeTags(new string[3] { "UiInputRoot.ShortcutKeyTag", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" });
		return true;
	}
}
