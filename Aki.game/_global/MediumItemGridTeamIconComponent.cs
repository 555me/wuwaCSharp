public class MediumItemGridTeamIconComponent : MediumItemGridComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_ItemTeam";
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is bool) || !(bool)data)
		{
			SetActive(visibility: false);
		}
		else
		{
			SetActive(visibility: true);
		}
	}
}
