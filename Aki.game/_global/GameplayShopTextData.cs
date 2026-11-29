public class GameplayShopTextData
{
	public string Content = "";

	public TableTextArgNew? Data;

	public void SetContent(string content)
	{
		Content = content;
		Data = null;
	}

	public void SetData(TableTextArgNew? data)
	{
		Data = data;
		Content = "";
	}
}
