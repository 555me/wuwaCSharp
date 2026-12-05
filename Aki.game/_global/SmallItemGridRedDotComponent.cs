public class SmallItemGridRedDotComponent : SmallItemGridVisibleComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_ItemRedDot";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Top;
	}
}
