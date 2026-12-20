using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameSideDicePanel : UiPanelBase
{
	private enum EComponents
	{
		Slot0,
		Slot1,
		Slot2,
		Slot3,
		Slot4,
		Slot5,
		Slot6,
		Slot7
	}

	private const float SideDiceHeightOffset = 0f;

	internal Action<int>? DiceClicked;

	private readonly List<UUIButtonComponent> SlotButtons = new List<UUIButtonComponent>(8);

	private readonly int[] BoundIncIds = new int[8];

	private readonly Action[] SlotClickHandlers = new Action[8];

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		SlotButtons.Clear();
		for (int i = 0; i < 8; i++)
		{
			UUIButtonComponent button = GetButton(i);
			if (button != null && ((UnrealObject)button).IsValid())
			{
				int capturedSlot = SlotButtons.Count;
				Action action = () =>
				{
					OnSlotClicked(capturedSlot);
				};
				SlotClickHandlers[capturedSlot] = action;
				UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
				if (val != null)
				{
					val.SetBubbleUpToParent(false);
				}
				button.OnClickCallBack.Bind(action);
				SlotButtons.Add(button);
			}
		}
		ClearBindings();
	}

	internal void ClearBindings()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < BoundIncIds.Length; i++)
		{
			BoundIncIds[i] = 0;
		}
		for (int j = 0; j < SlotButtons.Count; j++)
		{
			UUIButtonComponent val = SlotButtons[j];
			if (((UnrealObject)val).IsValid())
			{
				((UUISelectableComponent)val).SetSelfInteractive(false);
				UUIItem val2 = ((ULGUIBehaviour)val).RootUIComp.Get();
				if (val2 != null)
				{
					val2.SetUIActive(false);
				}
			}
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
	}

	internal void RefreshBindings(IReadOnlyList<(int IncId, FVector2D ScreenPosition)> sideDice, UUIItem canvasRoot)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (IsDestroyOrDestroying || RootItem == null || !((UnrealObject)RootItem).IsValid())
		{
			return;
		}
		bool flag = sideDice.Count > 0 && SlotButtons.Count > 0;
		RootItem.SetUIActive(flag);
		if (!flag)
		{
			ClearBindings();
			return;
		}
		int num = Math.Min(sideDice.Count, SlotButtons.Count);
		for (int i = 0; i < SlotButtons.Count; i++)
		{
			UUIButtonComponent val = SlotButtons[i];
			if (!((UnrealObject)val).IsValid())
			{
				BoundIncIds[i] = 0;
				continue;
			}
			UUIItem val2 = ((ULGUIBehaviour)val).RootUIComp.Get();
			if (i < num)
			{
				(int, FVector2D) tuple = sideDice[i];
				BoundIncIds[i] = tuple.Item1;
				if (val2 != null && ((UnrealObject)val2).IsValid())
				{
					DiceGameDieLabel.PlaceAtScreenPosition(val2, tuple.Item2, canvasRoot, 0f);
					val2.SetUIActive(true);
				}
				((UUISelectableComponent)val).SetSelfInteractive(true);
			}
			else
			{
				BoundIncIds[i] = 0;
				((UUISelectableComponent)val).SetSelfInteractive(false);
				if (val2 != null)
				{
					val2.SetUIActive(false);
				}
			}
		}
	}

	internal void UpdatePositions(DiceGameBoardPresentation presenter, UUIItem canvasRoot)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (IsDestroyOrDestroying || RootItem == null || !((UnrealObject)RootItem).IsValid() || !RootItem.IsUIActiveSelf())
		{
			return;
		}
		for (int i = 0; i < SlotButtons.Count; i++)
		{
			int num = BoundIncIds[i];
			if (num > 0)
			{
				UUIButtonComponent val = SlotButtons[i];
				UUIItem val2 = (((UnrealObject)val).IsValid() ? ((ULGUIBehaviour)val).RootUIComp.Get() : null);
				if (val2 != null && ((UnrealObject)val2).IsValid() && presenter.GetDieScreenPosition(num, out var position))
				{
					DiceGameDieLabel.PlaceAtScreenPosition(val2, position, canvasRoot, 0f);
				}
			}
		}
	}

	internal bool TryGetBoundIncIdByOwner(AActor? owner, out int incId)
	{
		incId = 0;
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			return false;
		}
		for (int i = 0; i < SlotButtons.Count; i++)
		{
			int num = BoundIncIds[i];
			if (num > 0)
			{
				UUIButtonComponent val = SlotButtons[i];
				if (((UnrealObject)val).IsValid() && ((UActorComponent)val).GetOwner() == owner)
				{
					incId = num;
					return true;
				}
			}
		}
		return false;
	}

	internal UUIItem? GetSlotRootItemByIncId(int incId)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (incId <= 0 || IsDestroyOrDestroying || RootItem == null || !((UnrealObject)RootItem).IsValid() || !RootItem.IsUIActiveSelf())
		{
			return null;
		}
		for (int i = 0; i < SlotButtons.Count; i++)
		{
			if (BoundIncIds[i] == incId)
			{
				UUIButtonComponent val = SlotButtons[i];
				UUIItem val2 = (((UnrealObject)val).IsValid() ? ((ULGUIBehaviour)val).RootUIComp.Get() : null);
				if (val2 != null && ((UnrealObject)val2).IsValid() && val2.IsUIActiveInHierarchy())
				{
					return val2;
				}
			}
		}
		return null;
	}

	internal UUIItem? GetFirstActiveSlotRootItem()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (IsDestroyOrDestroying || RootItem == null || !((UnrealObject)RootItem).IsValid() || !RootItem.IsUIActiveSelf())
		{
			return null;
		}
		for (int i = 0; i < SlotButtons.Count; i++)
		{
			if (BoundIncIds[i] > 0)
			{
				UUIButtonComponent val = SlotButtons[i];
				UUIItem val2 = (((UnrealObject)val).IsValid() ? ((ULGUIBehaviour)val).RootUIComp.Get() : null);
				if (val2 != null && ((UnrealObject)val2).IsValid() && val2.IsUIActiveInHierarchy())
				{
					return val2;
				}
			}
		}
		return null;
	}

	private void OnSlotClicked(int slotIndex)
	{
		if (Info.Instance.IsInGamepad())
		{
			int num = ((slotIndex >= 0 && slotIndex < BoundIncIds.Length) ? BoundIncIds[slotIndex] : 0);
			if (num > 0)
			{
				DiceClicked?.Invoke(num);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearBindings();
		for (int i = 0; i < SlotButtons.Count; i++)
		{
			UUIButtonComponent val = SlotButtons[i];
			if (((UnrealObject)val).IsValid())
			{
				((FScriptDelegate)val.OnClickCallBack).Unbind();
			}
			SlotClickHandlers[i] = null;
		}
		SlotButtons.Clear();
		DiceClicked = null;
	}
}
