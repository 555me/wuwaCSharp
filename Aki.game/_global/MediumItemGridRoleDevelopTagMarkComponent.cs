public class MediumItemGridRoleDevelopTagMarkComponent : MediumItemGridVisibleComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_RoleDevelopTagMark";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
