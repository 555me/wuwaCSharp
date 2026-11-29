public class MediumItemGridUpgradeComponent : MediumItemGridComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_Upgrade";
	}

	protected override void OnRefresh(object? data)
	{
		if (data is bool active)
		{
			SetActive(active);
		}
	}
}
