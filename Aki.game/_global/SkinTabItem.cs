using CSharpScript.Game.Ui;

public class SkinTabItem : CommonTabItem, ITabViewRegister
{
	public override void BindRedDot(ERedDotName redDotName, int? uId = 0)
	{
		if (uId != 0 && uId.HasValue)
		{
			RedDotController.Instance.UnBindRedDotAndClearData(redDotName);
		}
		base.BindRedDot(redDotName, uId);
	}

	public void RegisterViewModule(UiTabViewBase tabView)
	{
		tabView.AddUiTabViewBehavior<UiTabCamera>().SetTabData((EUiTabViewName)tabView.GetViewName());
		tabView.AddUiTabViewBehavior<UiTabSequence>().SetRootItem(tabView);
	}
}
