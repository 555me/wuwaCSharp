using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal class DiceGameEntryBadgePanel : DiceGameEntryGrid<DiceGameEntryBadgeData>
{
	protected class EComponents
	{
		public const int TexIcon = 0;

		public const int PnlLock = 1;

		public const int EmptyAdd = 2;

		public const int SprDis = 3;

		public const int BtnAccessoriesItem = 4;
	}

	private int ConfigId;

	private Action<int>? Click;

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
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(ShowDetails));
		BtnBindInfo = list2;
	}

	public override void Refresh(DiceGameEntryBadgeData data, bool isSelected, int gridIndex)
	{
		ConfigId = data.ConfigId;
		Click = data.OnClick;
		UUITexture texture = GetTexture(0);
		string iconPath = GetIconPath(data.ConfigId);
		bool flag = !data.Locked && !string.IsNullOrEmpty(iconPath);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (texture != null)
		{
			((UUIItem)texture).SetAlpha(data.IconAlpha);
		}
		if (flag)
		{
			SetTextureByPath(iconPath, texture);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(data.Locked);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(data.ShowEmptyAdd && IsEmptySlot(data));
		}
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(data.Interactive && !data.Locked && data.OnClick != null);
		}
	}

	protected virtual string GetIconPath(int configId)
	{
		return DiceGamePresentationConfig.GetItemIcon(configId);
	}

	protected static bool IsEmptySlot(DiceGameEntryBadgeData data)
	{
		if (!data.Locked)
		{
			return data.ConfigId == 0;
		}
		return false;
	}

	private void ShowDetails()
	{
		Click?.Invoke(ConfigId);
	}

	public override void Clear()
	{
		ConfigId = 0;
		Click = null;
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetAlpha(1f);
		}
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
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
	}
}
