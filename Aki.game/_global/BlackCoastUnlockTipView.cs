using CSharpScript.Game.Ui;

public class BlackCoastUnlockTipView : UiViewBase
{
	public BlackCoastUnlockTipView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
