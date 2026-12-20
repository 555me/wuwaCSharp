using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameAssemblyDiceButtonPanel : UiPanelBase
{
	private const int SlotCount = 6;

	internal Action<int>? Clicked;

	private readonly List<UUIButtonComponent> Buttons = new List<UUIButtonComponent>(6);

	private int ActiveCount = -1;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Buttons.Clear();
		for (int i = 0; i < 6; i++)
		{
			UUIButtonComponent button = GetButton(i);
			if (button != null && ((UnrealObject)button).IsValid())
			{
				int slot = Buttons.Count;
				UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
				if (val != null)
				{
					val.SetBubbleUpToParent(false);
				}
				button.OnClickCallBack.Bind((Action)(() =>
				{
					OnClicked(slot);
				}));
				Buttons.Add(button);
			}
		}
		SetActiveCount(0);
	}

	internal bool SetActiveCount(int count)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		count = Math.Clamp(count, 0, Buttons.Count);
		if (count == ActiveCount)
		{
			return false;
		}
		ActiveCount = count;
		for (int i = 0; i < Buttons.Count; i++)
		{
			UUIButtonComponent val = Buttons[i];
			if (((UnrealObject)val).IsValid())
			{
				((UUISelectableComponent)val).SetSelfInteractive(i < count);
				UUIItem val2 = ((ULGUIBehaviour)val).RootUIComp.Get();
				if (val2 != null)
				{
					val2.SetUIActive(i < count);
				}
			}
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(count > 0);
		}
		return true;
	}

	internal void Place(int slotIndex, FVector2D screenPosition, UUIItem canvasRoot)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (slotIndex >= 0 && slotIndex < ActiveCount)
		{
			UUIItem val = (((UnrealObject)Buttons[slotIndex]).IsValid() ? ((ULGUIBehaviour)Buttons[slotIndex]).RootUIComp.Get() : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				DiceGameDieLabel.PlaceAtScreenPosition(val, screenPosition, canvasRoot, 0f);
			}
		}
	}

	private void OnClicked(int slotIndex)
	{
		if (Info.Instance.IsInGamepad())
		{
			Clicked?.Invoke(slotIndex);
		}
	}

	protected override void OnBeforeDestroy()
	{
		foreach (UUIButtonComponent button in Buttons)
		{
			if (((UnrealObject)button).IsValid())
			{
				((FScriptDelegate)button.OnClickCallBack).Unbind();
			}
		}
		Buttons.Clear();
		ActiveCount = -1;
		Clicked = null;
	}
}
