using System;

public interface IGetWayItemData
{
	int Id { get; set; }

	EGetWayItemType Type { get; set; }

	string Text { get; set; }

	int SortIndex { get; set; }

	Action Function { get; set; }
}
