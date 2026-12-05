using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Manufacture.Compose;

public class ComposeViewOpenData
{
	public EComposeListType Type = EComposeListType.Purification;

	public ISelectedData? SelectData;

	public EUiViewName? SkipSourceView;
}
