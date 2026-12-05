using System;

public interface IRefineAttrSelectViewOpenParam
{
	int IncId { get; set; }

	bool DataConfirmed { get; set; }

	IRefineAttrItemData? SelectAttribute { get; set; }

	Action<IRefineAttrItemData?>? Callback { get; set; }

	Func<int[]>? GetSelectedPropItemIdList { get; set; }
}
