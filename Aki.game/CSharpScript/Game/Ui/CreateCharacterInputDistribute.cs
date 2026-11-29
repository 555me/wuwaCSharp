using System;

namespace CSharpScript.Game.Ui;

public class CreateCharacterInputDistribute : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.CreateCharacterView))
		{
			return false;
		}
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]在创角中，则设置输入分发tag为 UiInputRootTag", default(ReadOnlySpan<(string, object)>));
		SetInputDistributeTag("UiInputRoot");
		return true;
	}
}
