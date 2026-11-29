using System;

public class MainPropertyFilterViewData : IMainPropertyFilterViewData
{
	public int UniqueId { get; set; }

	public int DefaultSelectCostTab { get; set; }

	public Action? ConfirmFunction { get; set; }

	public int? CurrentFetterId { get; set; }
}
