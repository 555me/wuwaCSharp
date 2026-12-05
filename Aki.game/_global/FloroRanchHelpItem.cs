using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class FloroRanchHelpItem : GridProxyAbstract<HelpText>
{
	private enum EFloroRanchHelpItemComponents
	{
		TextContent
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

	public override void Refresh(HelpText data, bool isSelected, int gridIndex)
	{
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, data.Content);
	}
}
