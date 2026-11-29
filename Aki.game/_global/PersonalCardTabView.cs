using CSharpScript.Game.Ui;

public class PersonalCardTabView : UiTabViewBase
{
	private PersonalCardComponent? PersonalCardComponent;

	protected override void OnStart()
	{
		if (PersonalCardComponent == null)
		{
			PersonalCardComponent = new PersonalCardComponent(RootItem, isPreview: true, ExtraParams as PersonalInfoData);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (PersonalCardComponent != null)
		{
			PersonalCardComponent.Destroy();
			PersonalCardComponent = null;
		}
	}
}
