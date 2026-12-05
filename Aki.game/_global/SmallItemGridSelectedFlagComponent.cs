public class SmallItemGridSelectedFlagComponent : SmallItemGridVisibleComponent
{
	protected override string? GetResourceId()
	{
		return "UiItem_ItemBRoleSel";
	}

	protected override void OnRefresh(object bVisible)
	{
		base.OnRefresh(bVisible);
		SetUiActive((bool)bVisible);
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
