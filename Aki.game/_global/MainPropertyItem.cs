using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MainPropertyItem : GridProxyAbstract<FilterItemData>
{
	private class EMainPropertyItemDefine
	{
		public const int Item = 0;

		public const int TxtCost = 1;

		public const int TxtPropertyName = 2;

		public const int BtnDelete = 3;
	}

	public FilterItemData? Data;

	public Action<int>? OnDeleteCallback;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickDelete));
		BtnBindInfo = list2;
	}

	private void OnClickDelete()
	{
		if (Data != null && OnDeleteCallback != null)
		{
			OnDeleteCallback(Data.FilterId);
		}
	}

	public override void Refresh(FilterItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UUIText text = GetText(2);
		if (text != null)
		{
			text.SetText(data.Content ?? "", true);
		}
		UUIText text2 = GetText(1);
		if (text2 == null)
		{
			return;
		}
		IReadOnlyList<int> costByMainMainProp = FilterConfig.Instance.GetCostByMainMainProp(data.FilterId);
		if (costByMainMainProp.Count > 1)
		{
			text2.SetText("-", true);
			return;
		}
		switch (costByMainMainProp[0])
		{
		case 1:
			text2.ShowTextNew("Cost1");
			break;
		case 3:
			text2.ShowTextNew("Cost3");
			break;
		case 4:
			text2.ShowTextNew("Cost4");
			break;
		case 2:
			break;
		}
	}

	public void SetDeleteCallback(Action<int> callback)
	{
		OnDeleteCallback = callback;
	}
}
