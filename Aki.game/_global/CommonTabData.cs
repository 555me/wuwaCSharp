public class CommonTabData
{
	private readonly string Icon;

	private readonly CommonTabTitleData? TitleData;

	private readonly CommonTabTitleData? TabItemTitleData;

	private string SmallIcon = "";

	public CommonTabData(string icon, CommonTabTitleData? titleData, CommonTabTitleData? tabItemTitleData = null)
	{
		Icon = icon;
		TitleData = titleData;
		TabItemTitleData = tabItemTitleData;
	}

	public void SetSmallIcon(string icon)
	{
		SmallIcon = icon;
	}

	public string GetSmallIcon()
	{
		if (string.IsNullOrEmpty(SmallIcon))
		{
			return GetIcon();
		}
		return SmallIcon;
	}

	public string GetIcon()
	{
		return Icon;
	}

	public CommonTabTitleData? GetTitleData()
	{
		return TitleData;
	}

	public CommonTabTitleData? GetTabItemTitleData()
	{
		return TabItemTitleData;
	}
}
