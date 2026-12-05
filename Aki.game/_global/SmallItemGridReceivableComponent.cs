public class SmallItemGridReceivableComponent : SmallItemGridVisibleComponent
{
	protected override string? GetResourceId()
	{
		return "UiItem_ItemBReceivable";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
