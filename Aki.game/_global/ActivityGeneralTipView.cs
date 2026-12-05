using CSharpScript.Game.Ui;

public class ActivityGeneralTipView : UiViewBase
{
	protected override void OnAfterShow()
	{
		CloseMe();
	}

	public ActivityGeneralTipView(UiViewInfo info)
		: base(info)
	{
	}
}
