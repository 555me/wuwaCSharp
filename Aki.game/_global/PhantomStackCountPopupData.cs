using System;

public class PhantomStackCountPopupData
{
	public string FrameTitleText = "";

	public string TitleText = "";

	public int IncId;

	public int MaxCount = 1;

	public int MinCount = 1;

	public int InitCount = 1;

	public string? TipsText;

	public Func<int, TableTextArgNew>? GetCountText;

	public string? ConfirmText;

	public string? CancelText;

	public Action<int>? OnConfirm;

	public Action? OnCancel;
}
