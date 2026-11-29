using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

internal sealed class DiceGameBadgeSelectItem : AutoAttachItem<DiceGameBadgeSelectItemData>
{
	private class EComponents
	{
		public const int TogCoreBadge = 0;

		public const int TexIcon = 1;

		public const int TexIconPoint = 2;

		public const int NewTag = 3;
	}

	private int ConfigId;

	private int Generation;

	internal Action<DiceGameBadgeSelectItem>? OnClick;

	internal Action<int, int>? OnSelected;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override UUIExtendToggle? GetSelectToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnRefreshItem(DiceGameBadgeSelectItemData data)
	{
		ConfigId = data.ConfigId;
		Generation = data.Generation;
		string itemIcon = DiceGamePresentationConfig.GetItemIcon(data.ConfigId);
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!string.IsNullOrEmpty(itemIcon));
		}
		if (!string.IsNullOrEmpty(itemIcon) && texture != null)
		{
			SetTextureByPath(itemIcon, texture);
		}
		UUITexture? texture2 = GetTexture(2);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(data.ConfigId == 80894003);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(data.ActivityId > 0 && DiceGameModel.Instance.IsCoreBadgeNew(data.ActivityId, data.ConfigId));
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(data.ConfigId > 0);
		}
	}

	protected override void OnSelectToggleClick()
	{
		if (ConfigId > 0)
		{
			OnClick?.Invoke(this);
		}
	}

	public override void OnSelect()
	{
		if (ConfigId > 0)
		{
			OnSelected?.Invoke(ConfigId, Generation);
		}
	}

	protected override void OnUnSelect()
	{
	}

	protected override void OnMoveItem()
	{
	}

	public DiceGameBadgeSelectItem()
		: base((AActor?)null)
	{
	}
}
