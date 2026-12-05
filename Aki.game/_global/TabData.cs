using System;

internal class TabData
{
	public DangoAbyssActivityData? ActivityData;

	public int CurrentSelectTabId;

	public int TabId;

	public Action<int>? ClickCallBack;
}
