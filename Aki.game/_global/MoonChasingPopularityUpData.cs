public class MoonChasingPopularityUpData
{
	public int RoleId;

	public int LastPopularity;

	public int CurrentPopularity;

	public string DialogName = string.Empty;

	public string Title;

	public MoonChasingPopularityUpData(int roleId, int lastPopularity, int currentPopularity, string dialogName, string title)
	{
		RoleId = roleId;
		LastPopularity = lastPopularity;
		CurrentPopularity = currentPopularity;
		DialogName = dialogName;
		Title = title;
	}
}
