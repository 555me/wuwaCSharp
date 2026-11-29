using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaDiyCustomPresetItem : UiPanelBase
{
	private enum EComponents
	{
		PresetToggle,
		PresetNameTxt
	}

	private int ListIndex = -1;

	private Action? ClickCallback;

	public MechaDiyCustomPresetItem(UUIItem uiItem)
	{
		SkipDestroyActor = true;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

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
		span2[num] = (0, new Action<EToggleState>(OnPresetToggleChanged));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		ListIndex = -1;
		ClickCallback = null;
	}

	public void Refresh(string name, int listIndex, Action clickCallback)
	{
		ListIndex = listIndex;
		ClickCallback = clickCallback;
		GetText(1).SetText(name, true);
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(true);
	}

	public void SetSelected(bool selected)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, false);
	}

	public int GetListIndex()
	{
		return ListIndex;
	}

	private void OnPresetToggleChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ClickCallback?.Invoke();
		}
	}
}
