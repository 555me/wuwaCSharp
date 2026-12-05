using CSharpScript.Game.Ui;

public class KurotatoTabItem : CommonTabItem, ITabViewRegister
{
	public void RegisterViewModule(UiTabViewBase tabView)
	{
		tabView.AddUiTabViewBehavior<UiTabSequence>().SetRootItem(tabView);
	}
}
