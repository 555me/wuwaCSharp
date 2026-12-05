using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorActivityOpenView : UiViewBase
{
	public SpringManorActivityOpenView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
