using System;

public class GetWayItemData : IGetWayItemData
{
	public int Id { get; set; }

	public EGetWayItemType Type { get; set; }

	public string Text { get; set; }

	public int SortIndex { get; set; }

	public Action Function { get; set; }

	public GetWayItemData(int id, EGetWayItemType type, string text, int sortIndex, Action function)
	{
		Id = id;
		Type = type;
		Text = text;
		SortIndex = sortIndex;
		Function = function;
	}
}
