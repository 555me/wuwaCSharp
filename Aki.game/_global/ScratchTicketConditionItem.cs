using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ScratchTicketConditionItem : GridProxyAbstract<ScratchTicketConditionData>
{
	private class EComponent
	{
		public const int FinishItem = 0;

		public const int ConditionDesc = 1;

		public const int ConditionTypeName = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ScratchTicketConditionData data, bool isSelected, int gridIndex)
	{
		GetItem(0).SetUIActive(data.IsFinish());
		GetText(1).SetText(data.GetConditionDesc(), true);
		GetText(2).SetText(data.GetConditionTypeName(), true);
	}
}
