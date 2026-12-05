public class MediumItemGridDisableComponent : MediumItemGridVisibleComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_ItemDark";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
