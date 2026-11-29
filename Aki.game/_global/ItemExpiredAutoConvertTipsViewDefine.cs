using System;
using System.Collections.Generic;

public class ItemExpiredAutoConvertTipsViewDefine
{
	public string TitleText = "";

	public string BeforeTitleText = "";

	public string AfterTitleText = "";

	public IReadOnlyList<TItem> BeforeItemList = Array.Empty<TItem>();

	public IReadOnlyList<TItem> AfterItemList = Array.Empty<TItem>();

	public string CancelButtonText = "";

	public string ConfirmButtonText = "";

	public Action<int>? OnCancelCallBack;

	public Action<int>? OnConfirmCallBack;
}
