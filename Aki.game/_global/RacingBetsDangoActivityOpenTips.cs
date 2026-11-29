using CSharpScript.Game.Ui;

public class RacingBetsDangoActivityOpenTips : UiViewBase
{
	public RacingBetsDangoActivityOpenTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
