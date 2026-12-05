public class SmallItemGridOrnamentConflictComponent : SmallItemGridVisibleComponent
{
	protected override string? GetResourceId()
	{
		return "UiItem_ItemAccessoriesTag";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
