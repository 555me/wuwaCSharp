using System;
using System.Collections.Generic;

public class SdkLoginViewData
{
	public string DescTextId = "";

	public Action EnterCallback = () =>
	{
	};

	public Action CancelCallback = () =>
	{
	};

	public List<SdkLoginViewLayoutData> LayoutData = new List<SdkLoginViewLayoutData>();

	public static SdkLoginViewData Create(string descTextId, Action enterCallback, Action cancelCallback, List<SdkLoginViewLayoutData> layoutData)
	{
		return new SdkLoginViewData
		{
			DescTextId = descTextId,
			EnterCallback = enterCallback,
			CancelCallback = cancelCallback,
			LayoutData = layoutData
		};
	}
}
