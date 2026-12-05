public class SmallItemGridStarReceivableComponent : SmallItemGridVisibleComponent
{
	protected override string? GetResourceId()
	{
		return "UiItem_ItemBReceivableA";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
