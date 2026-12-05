using System;

namespace CSharpScript.Game.Ui;

public class LoginInputDistribute : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		if (WorldModel.Instance.IsStandalone || !IsLogin())
		{
			return false;
		}
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新登录状态输入Tag时", default(ReadOnlySpan<(string, object)>));
		SetInputDistributeTags(new string[2] { "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" });
		return true;
	}

	private bool IsLogin()
	{
		return !LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.EnterGameRet);
	}
}
