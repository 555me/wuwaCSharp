using CSharpScript.Game.Ui;

public class FloroRanchUnlockTipView : UiViewBase
{
	public FloroRanchUnlockTipView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
