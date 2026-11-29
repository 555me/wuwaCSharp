using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class QualityToggleGridProxy : GridProxyAbstract<FilterItemData>
{
	private class EQualityToggleDefine
	{
		public const int Toggle = 0;

		public const int QualityText = 1;
	}

	private TQualityToggleFunction? ToggleFunction;

	public FilterItemData? Data;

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
		span2[num] = (0, new Action<EToggleState>(OnToggleChanged));
		BtnBindInfo = list2;
	}

	private void OnToggleChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool isChecked = (int)state == 1;
		if (ScrollViewDelegate != null && ToggleFunction != null)
		{
			FilterItemData filterItemData = (ScrollViewDelegate as ScrollViewDelegate<QualityToggleGridProxy, FilterItemData>)?.TryGetCachedData(GridIndex);
			if (filterItemData != null)
			{
				ToggleFunction(isChecked, filterItemData.FilterId, filterItemData.Content ?? "");
			}
		}
	}

	public override void Refresh(FilterItemData data, bool isSelected, int gridIndex)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIText text = GetText(1);
		if (text != null)
		{
			text.SetText(data.Content ?? "", true);
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	public void SetToggleFunction(TQualityToggleFunction func)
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
}
