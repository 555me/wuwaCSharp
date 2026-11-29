using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleSkillInputDescItem : GridProxyAbstract<string>
{
	private enum EComponent
	{
		Desc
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

	public override void Refresh(string data, bool isSelected, int gridIndex)
	{
		GetText(0).ShowTextNew(data);
	}
}
