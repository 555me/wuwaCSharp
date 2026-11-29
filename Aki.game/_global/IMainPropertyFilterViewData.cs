using System;

public interface IMainPropertyFilterViewData
{
	int UniqueId { get; set; }

	int DefaultSelectCostTab { get; set; }

	Action? ConfirmFunction { get; set; }

	int? CurrentFetterId { get; set; }
}
