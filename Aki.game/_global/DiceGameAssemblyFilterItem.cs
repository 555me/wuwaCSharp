using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameAssemblyFilterItem : DiceGameEntryGrid<DiceGameAssemblyFilterChoice>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int TxtContent = 1;
	}

	private DiceGameAssemblyFilterChoice? Data;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action<EToggleState>)((EToggleState state) =>
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Invalid comparison between Unknown and I4
			DiceGameAssemblyFilterChoice? data = Data;
			if (data.HasValue)
			{
				DiceGameAssemblyFilterChoice valueOrDefault = data.GetValueOrDefault();
				if ((int)state == 1)
				{
					valueOrDefault.Selected[valueOrDefault.Id] = valueOrDefault.Name;
				}
				else
				{
					valueOrDefault.Selected.Remove(valueOrDefault.Id);
				}
			}
		}));
		BtnBindInfo = list2;
	}

	public override void Refresh(DiceGameAssemblyFilterChoice data, bool isSelected, int gridIndex)
	{
		Data = data;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(data.Name, true);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(data.Selected.ContainsKey(data.Id) ? 1 : 0), false, false, false);
		}
	}

	public override void Clear()
	{
		Data = null;
	}

	public override object GetKey(DiceGameAssemblyFilterChoice data, int gridIndex)
	{
		return data.Id;
	}
}
