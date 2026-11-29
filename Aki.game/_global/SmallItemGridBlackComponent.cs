public class SmallItemGridBlackComponent : SmallItemGridComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_ItemBDark";
	}

	protected override void OnRefresh(object bVisible)
	{
		SetActive(bVisible as bool? == true);
	}
}
