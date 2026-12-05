using CSharpScript.Game.Ui;

public class FightPhotoUnlockTipView : UiViewBase
{
	public FightPhotoUnlockTipView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
