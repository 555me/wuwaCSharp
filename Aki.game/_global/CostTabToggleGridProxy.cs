using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CostTabToggleGridProxy : GridProxyAbstract<int>
{
	private class ECostTabToggleDefine
	{
		public const int Toggle = 0;

		public const int TabText = 1;

		public const int ItemChecked = 2;
	}

	public Dictionary<int, string> visionRefineCostTextIdRecord = new Dictionary<int, string>
	{
		{ 1, "Cost1" },
		{ 3, "Cost3" },
		{ 4, "Cost4" }
	};

	private TCostTabToggleFunction? ToggleFunction;

	public int Cost;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleChanged));
		BtnBindInfo = list2;
	}

	private void OnToggleChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && ToggleFunction != null)
		{
			ToggleFunction(Cost);
		}
	}

	public override void Refresh(int cost, bool isSelected, int gridIndex)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Cost = cost;
		UUIText text = GetText(1);
		if (text != null && visionRefineCostTextIdRecord.TryGetValue(cost, out string value))
		{
			text.ShowTextNew(value);
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	public void SetToggleFunction(TCostTabToggleFunction func)
	{
		ToggleFunction = func;
	}

	public void SetSelectedState(bool isSelected)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	public void SetMarkVisible(bool visible)
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}
}
