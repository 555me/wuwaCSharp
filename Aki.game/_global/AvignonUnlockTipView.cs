using CSharpScript.Game.Ui;

public class AvignonUnlockTipView : UiViewBase
{
	public AvignonUnlockTipView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
