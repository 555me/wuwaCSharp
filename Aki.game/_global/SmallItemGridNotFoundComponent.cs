public class SmallItemGridNotFoundComponent : SmallItemGridVisibleComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_ItemBNotFound";
	}

	protected override void OnRefresh(object bVisible)
	{
		base.OnRefresh(bVisible);
		SetActive(bVisible as bool? == true);
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
