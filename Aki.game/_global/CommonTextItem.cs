using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CommonTextItem : GridProxyAbstract<TableTextArgNew>
{
	private class EComponent
	{
		public const int Text = 0;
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

	public void SetTextByTextId(string textId, params IReadOnlyList<object?> args)
	{
		LguiUtil.Instance.SetLocalText(GetText(0), textId, args);
	}

	public override void Refresh(TableTextArgNew data, bool isSelected, int gridIndex)
	{
		string textKey = data.TextKey;
		if (textKey != null)
		{
			SetTextByTextId(textKey, data.Params);
		}
	}
}
