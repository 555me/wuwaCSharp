public class FilterItemData
{
	private bool IsShowIcon = true;

	public bool NeedChangeColor;

	public int FilterId;

	public string? Content;

	private readonly string? IconPath;

	public string? ChangeColor;

	public FilterItemData(int filterId = 0, string? content = null, string? iconPath = null)
	{
		FilterId = filterId;
		Content = content;
		IconPath = iconPath;
	}

	public void SetIsShowIcon(bool value)
	{
		IsShowIcon = value;
	}

	public string? GetIconPath()
	{
		if (IsShowIcon)
		{
			return IconPath;
		}
		return null;
	}
}
