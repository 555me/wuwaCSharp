using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameWeatherDescriptionPanel : SyncGridProxyAbstract<string>
{
	private enum EComponents
	{
		DescriptionText
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(string data)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(data, true);
		}
	}
}
