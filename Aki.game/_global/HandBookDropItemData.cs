public class HandBookDropItemData
{
	public string Title;

	public string Place;

	public TItem[] ItemData;

	public HandBookDropItemData(string title, string place, TItem[] itemData)
	{
		Title = title;
		Place = place;
		ItemData = itemData;
	}
}
