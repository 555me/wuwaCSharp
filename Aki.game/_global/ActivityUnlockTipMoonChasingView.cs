using CSharpScript.Game.Ui;

public class ActivityUnlockTipMoonChasingView : UiViewBase
{
	public ActivityUnlockTipMoonChasingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
