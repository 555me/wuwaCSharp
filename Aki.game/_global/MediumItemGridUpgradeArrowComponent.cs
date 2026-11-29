public class MediumItemGridUpgradeArrowComponent : MediumItemGridComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_UpgradeArrow";
	}

	protected override void OnRefresh(object? data)
	{
		if (data is bool active)
		{
			SetActive(active);
		}
	}
}
