using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInfoOverviewTabItem : CommonTabItemBase
{
	private class EComponent
	{
		public const int Toggle = 0;

		public const int Icon = 1;

		public const int RedDot = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleStateChanged));
		BtnBindInfo = list2;
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectedCallBack?.Invoke(GridIndex);
		}
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
		if (!string.IsNullOrEmpty(iconPath))
		{
			SetSpriteByPath(iconPath, GetSprite(1), setSize: false);
		}
	}

	protected override void OnSetToggleState(EToggleState state, bool fireEvent)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(state, fireEvent, false, false);
		}
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(0);
	}

	public void SetRedDotVisible(bool visible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}
}
