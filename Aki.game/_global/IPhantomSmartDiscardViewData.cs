using System;

public interface IPhantomSmartDiscardViewData
{
	Action? OnConfirm { get; set; }

	Action? OnCancel { get; set; }
}
