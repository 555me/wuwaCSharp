using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BabelTowerTeamTabItem : GridProxyAbstract<string>
{
	private class ETabItem
	{
		public const int Toggle = 0;

		public const int Name = 1;

		public const int RedDot = 2;
	}

	private Action<EBabelTowerTeamTabType>? ToggleClickCallback;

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
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override void Refresh(string data, bool isSelected, int gridIndex)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(data);
		}
		SetSelected(isSelected);
	}

	public void SetToggleClickCallback(Action<EBabelTowerTeamTabType> callback)
	{
		ToggleClickCallback = callback;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ToggleClickCallback?.Invoke((EBabelTowerTeamTabType)GridIndex);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(selected: true);
		if (fireEvent)
		{
			ToggleClickCallback?.Invoke((EBabelTowerTeamTabType)GridIndex);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(selected: false);
	}

	private void SetSelected(bool selected)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, false);
		}
	}
}
