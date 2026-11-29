using CSharpScript.Game.Ui;

public class CalabashTabItem : CommonTabItem, ITabViewRegister
{
	public void RegisterViewModule(UiTabViewBase tabView)
	{
		tabView.AddUiTabViewBehavior<UiTabSequence>().SetRootItem(tabView);
	}
}
