using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

internal sealed class DiceGameRewardTabItem : DiceGameEntryGrid<UiDynamicTab>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int Icon = 1;

		public const int RedDot = 2;

		public const int TitleText = 3;

		public const int IconTransition = 4;
	}

	private readonly Action<int> OnSelect;

	private bool Selected;

	internal DiceGameRewardTabItem(Action<int> onSelect)
	{
		OnSelect = onSelect;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggleSpriteTransition));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleStateChanged));
		BtnBindInfo = list2;
	}

	public override void Refresh(UiDynamicTab data, bool isSelected, int gridIndex)
	{
		Selected = isSelected;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.TabName);
		DiceGameEntryGrid<UiDynamicTab>.SetToggleChecked(GetExtendToggle(0), isSelected);
		if (!string.IsNullOrEmpty(data.Icon))
		{
			SetSpriteByPath(data.Icon, GetSprite(1), setSize: false, null, RefreshIconTransition);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		Selected = true;
		DiceGameEntryGrid<UiDynamicTab>.SetToggleChecked(GetExtendToggle(0), isChecked: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		Selected = false;
		DiceGameEntryGrid<UiDynamicTab>.SetToggleChecked(GetExtendToggle(0), isChecked: false);
	}

	internal void SetRedDotState(bool visible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if (Selected)
		{
			DiceGameEntryGrid<UiDynamicTab>.SetToggleChecked(GetExtendToggle(0), isChecked: true);
		}
		else if ((int)state == 1)
		{
			OnSelect(GridIndex);
		}
	}

	private void RefreshIconTransition(bool succeeded)
	{
		if (succeeded && !IsDestroyOrDestroying)
		{
			UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(4);
			if (uiExtendToggleSpriteTransition != null)
			{
				uiExtendToggleSpriteTransition.SetAllStateSprite(((UUISpriteBase)GetSprite(1)).GetSprite());
			}
		}
	}
}
