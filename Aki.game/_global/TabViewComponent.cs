using CSharpScript.Game.Ui;
using UnrealEngine;

public sealed class TabViewComponent<TData> : GenericTabViewComponent
{
	public TabViewComponent(UUIItem RootViewItem, EKeyMode KeyMode = EKeyMode.Default)
		: base(RootViewItem, KeyMode)
	{
	}

	public void ToggleCallBackNew(TData data, EUiTabViewName viewName, CommonTabItemBase? tabItem = null, object? extraParams = null, int? index = null)
	{
		ToggleCallBackNew((object)data, viewName, tabItem, extraParams, index);
	}

	public void ToggleCallBack(TData data, EUiTabViewName viewName, CommonTabItemBase? tabItem = null, object? extraParams = null, int? index = null)
	{
		ToggleCallBack((object)data, viewName, tabItem, extraParams, index);
	}
}
