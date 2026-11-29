using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonBottomTipItem : GridProxyAbstract<InstanceDungeonBottomTipItemData>
{
	private enum EComponent
	{
		DescText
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

	public override void Refresh(InstanceDungeonBottomTipItemData data, bool isSelected, int gridIndex)
	{
		string textId = data.TextId;
		string[] textArgs = data.TextArgs;
		if (textArgs != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, textArgs);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), textId);
		}
	}
}
