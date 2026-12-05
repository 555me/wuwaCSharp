public class SmallItemGridCookUpComponent : SmallItemGridVisibleComponent
{
	protected override string? GetResourceId()
	{
		return "UiItem_ItemBCooking";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
