using System;
using UnrealEngine;

public class CommonTabComponentData<TTabItem> where TTabItem : CommonTabItemBase
{
	public Func<UUIItem?, int?, TTabItem> ProxyCreate { get; }

	public Action<int> ToggleCallBack { get; }

	public Func<int, CommonTabData?> GetCommonData { get; }

	public CommonTabComponentData(Func<UUIItem?, int?, TTabItem> proxyCreate, Action<int> toggleCallBack, Func<int, CommonTabData?> getCommonData)
	{
		ProxyCreate = proxyCreate;
		ToggleCallBack = toggleCallBack;
		GetCommonData = getCommonData;
	}
}
