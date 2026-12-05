using System;

namespace CSharpScript.Game.Ui;

public class ReconnectInputDistribute : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		if (!IsReConnect())
		{
			return false;
		}
		if (CanClickInReconnect())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新重连状态输入Tag时，可点击鼠标", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[2] { "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" });
		}
		else
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]刷新重连状态输入Tag时，禁用所有操作", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("BlockAllInputTag");
		}
		return true;
	}

	private bool CanClickInReconnect()
	{
		return UiManager.Instance.GetViewByName(EUiViewName.NetWorkConfirmBoxView) != null;
	}

	private bool IsReConnect()
	{
		return ReConnectModel.Instance.GetReConnectStatus() == EReConnectStatus.ReConnectDoing;
	}
}
