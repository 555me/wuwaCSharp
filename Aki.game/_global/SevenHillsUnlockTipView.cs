using CSharpScript.Game.Ui;

public class SevenHillsUnlockTipView : UiViewBase
{
	public SevenHillsUnlockTipView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
