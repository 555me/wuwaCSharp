public class MediumItemGridWarningTipsComponent : MediumItemGridComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_WarningIcon";
	}

	protected override void OnRefresh(object? data)
	{
		if (data is bool active)
		{
			SetActive(active);
		}
	}
}
