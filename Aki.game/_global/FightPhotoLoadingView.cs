using CSharpScript.Game.Ui;

public class FightPhotoLoadingView : UiViewBase
{
	public FightPhotoLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterShow()
	{
		UiManager.Instance.OpenView(EUiViewName.FightPhotoMainView, OpenParam, (bool _, int _) =>
		{
			CloseMe();
		});
	}
}
