using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameBadgeSelectDotItem : DiceGameEntryGrid<DiceGameBadgeSelectDotData>
{
	private class EComponents
	{
		public const int TogDot = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(DiceGameBadgeSelectDotData data, bool isSelected, int gridIndex)
	{
		SetDotState(data.Selected);
	}

	public override void Clear()
	{
		SetDotState(selected: false);
	}

	private void SetDotState(bool selected)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(selected ? 1 : 0), false, false, false);
		}
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(false);
		}
	}
}
