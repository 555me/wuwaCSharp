using CSharpScript.Game.Ui;

public class PersonalTabItem : CommonTabItem, ITabViewRegister
{
	public void RegisterViewModule(UiTabViewBase tabView)
	{
		tabView.AddUiTabViewBehavior<UiTabSequence>().SetRootItem(tabView);
	}
}
