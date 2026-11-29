using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TowerStarsComplexItem : GridProxyAbstract<(bool, TowerTarget)>
{
	private enum EChildType
	{
		StarItem,
		DescriptionText
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh((bool, TowerTarget) data, bool isSelected, int gridIndex)
	{
		GetItem(0).SetUIActive(data.Item1);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Item2.DesText, data.Item2.Params());
	}
}
