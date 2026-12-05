using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.MapMarkToggle;

public class MapMarkToggleItem : GridProxyAbstract<IMapMarkToggleItemData>
{
	public static class EChildType
	{
		public const int Toggle = 0;

		public const int TxtName = 1;
	}

	private IMapMarkToggleItemData? DataParam;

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
		span2[num] = (0, new Action<EToggleState>(OnToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(IMapMarkToggleItemData data, bool isSelected, int gridIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		DataParam = data;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			Func<EToggleState> getToggleResultCallback = data.GetToggleResultCallback;
			extendToggle.SetToggleState((EToggleState)((getToggleResultCallback != null) ? ((int)getToggleResultCallback()) : 0), false, false, false);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(data.NameId);
		}
	}

	private void OnToggle(EToggleState state)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		DataParam?.SetToggleStateCallback?.Invoke(state);
	}
}
