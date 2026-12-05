using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.WuwaGo.View;

public class WuWaGoPopupView : UiViewBase
{
	public WuWaGoPopupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterPlayStartSequence()
	{
		LastHide = true;
		CloseMe();
	}
}
