using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameAssemblyBadgeItem : DiceGameEntryGrid<DiceGameAssemblyBadgeSlotData>
{
	private class EComponents
	{
		public const int TexIcon = 0;

		public const int PnlLock = 1;

		public const int EmptyAdd = 2;

		public const int SprDis = 3;

		public const int Toggle = 4;
	}

	private DiceGameAssemblyBadgeSlotData Data;

	private bool Selected;

	private LevelSequencePlayer? UnlockPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnToggleStateChanged));
		BtnBindInfo = list2;
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		DiceGameEntryBadgeData badge = Data.Badge;
		DiceGameEntryGrid<DiceGameAssemblyBadgeSlotData>.SetToggleChecked(GetExtendToggle(4), IsChecked(Selected, Data));
		if (badge.Interactive && !badge.Locked)
		{
			badge.OnClick?.Invoke(badge.ConfigId);
		}
	}

	internal void PlayUnlock()
	{
		if (UnlockPlayer == null)
		{
			UnlockPlayer = new LevelSequencePlayer(GetRootItem());
		}
		UnlockPlayer?.PlayLevelSequenceByName("Unlock", blockClick: true);
	}

	public override void Refresh(DiceGameAssemblyBadgeSlotData data, bool isSelected, int gridIndex)
	{
		Data = data;
		Selected = isSelected;
		DiceGameEntryBadgeData badge = data.Badge;
		UUITexture texture = GetTexture(0);
		string badgeAssemblyIcon = DiceGamePresentationConfig.GetBadgeAssemblyIcon(badge.ConfigId);
		bool flag = !badge.Locked && !string.IsNullOrEmpty(badgeAssemblyIcon);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag)
		{
			SetTextureByPath(badgeAssemblyIcon, texture);
		}
		bool flag2 = !badge.Locked && badge.ConfigId == 0;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(badge.Locked);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(badge.ShowEmptyAdd & flag2);
		}
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(badge.ShowUnused & flag2);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		DiceGameEntryGrid<DiceGameAssemblyBadgeSlotData>.SetToggleChecked(extendToggle, IsChecked(isSelected, data));
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(badge.Interactive && !badge.Locked && badge.OnClick != null);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		Selected = true;
		DiceGameEntryGrid<DiceGameAssemblyBadgeSlotData>.SetToggleChecked(GetExtendToggle(4), isChecked: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		Selected = false;
		DiceGameEntryGrid<DiceGameAssemblyBadgeSlotData>.SetToggleChecked(GetExtendToggle(4), IsChecked(isSelected: false, Data));
	}

	private static bool IsChecked(bool isSelected, DiceGameAssemblyBadgeSlotData data)
	{
		if (!isSelected)
		{
			if (data.HighlightEquipped && !data.Badge.Locked)
			{
				return data.Badge.ConfigId > 0;
			}
			return false;
		}
		return true;
	}

	public override void Clear()
	{
		Data = default;
		Selected = false;
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		DiceGameEntryGrid<DiceGameAssemblyBadgeSlotData>.SetToggleChecked(extendToggle, isChecked: false);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(false);
		}
	}
}
