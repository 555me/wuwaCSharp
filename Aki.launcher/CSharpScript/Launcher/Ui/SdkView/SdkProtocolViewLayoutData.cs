using System;

namespace CSharpScript.Launcher.Ui.SdkView;

public class SdkProtocolViewLayoutData
{
	public string TextId = "";

	public string KeyShortCut = "";

	public Action<SdkProtocolView>? ClickCallBack;

	public static SdkProtocolViewLayoutData CreateLayoutData(string textId, string keyShortCut, Action<SdkProtocolView> clickCallBack)
	{
		return new SdkProtocolViewLayoutData
		{
			TextId = textId,
			KeyShortCut = keyShortCut,
			ClickCallBack = clickCallBack
		};
	}
}
