using System;

public class PhantomSmartDiscardViewData : IPhantomSmartDiscardViewData
{
	public Action? OnConfirm { get; set; }

	public Action? OnCancel { get; set; }
}
