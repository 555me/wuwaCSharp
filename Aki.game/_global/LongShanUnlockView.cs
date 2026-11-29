using CSharpScript.Game.Ui;

public class LongShanUnlockView : UiViewBase
{
	public LongShanUnlockView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
