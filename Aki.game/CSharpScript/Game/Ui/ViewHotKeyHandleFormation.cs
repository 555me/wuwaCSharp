namespace CSharpScript.Game.Ui;

public class ViewHotKeyHandleFormation : ViewHotKeyHandle
{
	public override EUiViewName? ViewName => FormationController.Instance.GetUseFormation3DView() ? EUiViewName.Formation3DView : EUiViewName.Formation2DView;

	public ViewHotKeyHandleFormation(IOpenAndCloseViewHotKey parameters)
		: base(parameters)
	{
	}

	protected override void OnOpenViewImplement()
	{
		FormationController.Instance.OpenFormationView((ViewParam.Length != 0) ? ViewParam : null);
	}
}
