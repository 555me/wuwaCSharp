using CSharpScript.Game.Ui;

public class HonamiStoryUnlockTipView : UiViewBase
{
	public HonamiStoryUnlockTipView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
