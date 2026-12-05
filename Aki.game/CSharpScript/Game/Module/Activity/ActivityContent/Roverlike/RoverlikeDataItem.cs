using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeDataItem : GridProxyAbstract<IRoverlikeSettleDataItemData>
{
	private class EComponents
	{
		public const int TxtDataName = 0;

		public const int TxtDataNum = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IRoverlikeSettleDataItemData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.NameTextId);
		GetText(1).SetText(data.ValueText, true);
	}

	public override object GetKey(IRoverlikeSettleDataItemData data, int gridIndex)
	{
		return gridIndex;
	}
}
