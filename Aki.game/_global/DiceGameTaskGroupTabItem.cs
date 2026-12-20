using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameTaskGroupTabItem : DiceGameEntryGrid<DiceGameTaskGroupTabData>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int TitleText = 1;

		public const int RedDot = 2;

		public const int SelectedSprite = 3;
	}

	private DiceGameTaskGroupTabData Data;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleStateChanged));
		BtnBindInfo = list2;
	}

	public override void Refresh(DiceGameTaskGroupTabData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(data.HasRedDot);
		}
		DiceGameEntryGrid<DiceGameTaskGroupTabData>.SetToggleChecked(GetExtendToggle(0), isSelected);
		RefreshTitle();
	}

	public override object GetKey(DiceGameTaskGroupTabData data, int gridIndex)
	{
		return data.GroupId;
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, fireEvent, false, false);
		}
		RefreshTitle();
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, fireEvent, false, false);
		}
		RefreshTitle();
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			Data.OnSelect(Data.GroupId);
		}
	}

	private void RefreshTitle()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), Data.Title);
	}
}
