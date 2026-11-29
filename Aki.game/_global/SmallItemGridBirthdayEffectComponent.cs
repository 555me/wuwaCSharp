public class SmallItemGridBirthdayEffectComponent : SmallItemGridVisibleComponent
{
	protected override string? GetResourceId()
	{
		return "UiItem_ItemBShinning";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Top;
	}
}
