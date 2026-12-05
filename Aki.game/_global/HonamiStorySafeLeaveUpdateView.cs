using CSharpScript.Game.Ui;

public class HonamiStorySafeLeaveUpdateView : UiViewBase
{
	public HonamiStorySafeLeaveUpdateView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
