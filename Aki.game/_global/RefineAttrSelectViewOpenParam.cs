using System;

public class RefineAttrSelectViewOpenParam : IRefineAttrSelectViewOpenParam
{
	public int IncId { get; set; }

	public bool DataConfirmed { get; set; }

	public IRefineAttrItemData? SelectAttribute { get; set; }

	public Action<IRefineAttrItemData?>? Callback { get; set; }

	public Func<int[]>? GetSelectedPropItemIdList { get; set; }
}
