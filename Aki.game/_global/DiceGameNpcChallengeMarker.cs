using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using UnrealEngine;

internal sealed class DiceGameNpcChallengeMarker : DiceGameEntryGrid<DiceGameChallengeStatus>
{
	private enum EComponents
	{
		Available,
		Completed,
		Locked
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
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(DiceGameChallengeStatus data, bool isSelected, int gridIndex)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive((int)data == 0);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive((int)data == 1);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive((int)data == 2);
		}
	}
}
