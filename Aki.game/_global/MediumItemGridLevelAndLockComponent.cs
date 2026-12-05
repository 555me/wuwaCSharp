using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridLevelAndLockComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int LockSprite = 0;

		public const int LevelItem = 1;

		public const int LevelText = 2;

		public const int VisionLevelItem = 3;

		public const int VisionLevelText = 4;

		public const int DeprecateSprite = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnActivate()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnRefresh(object? data)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!(data is IMediumLevelAndLock mediumLevelAndLock))
		{
			SetActive(visibility: false);
			return;
		}
		SetLevel(mediumLevelAndLock.Level, mediumLevelAndLock.IsUseVision, mediumLevelAndLock.IsLevelInfinite);
		SetLock(mediumLevelAndLock.IsLockVisible);
		SetDeprecate(mediumLevelAndLock.IsDeprecate);
		UUIText text = GetText(2);
		if (text != null)
		{
			bool valueOrDefault = mediumLevelAndLock.IsLevelUseChangeColor == true;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(valueOrDefault, ref val);
		}
		SetActive(visibility: true);
	}

	public void SetLock(bool? bLock)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(bLock == true);
		}
	}

	public void SetDeprecate(bool? isDeprecate)
	{
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isDeprecate == true);
		}
	}

	public void SetLevel(int? level, bool? useVision = false, bool? isLevelInfinite = null)
	{
		if (useVision == true)
		{
			SetNormalLevel(null);
			SetVisionLevel(level);
		}
		else
		{
			SetVisionLevel(null);
			SetNormalLevel(level, isLevelInfinite);
		}
	}

	private void SetNormalLevel(int? level, bool? isLevelInfinite = null)
	{
		UUIItem item = GetItem(1);
		if (!level.HasValue && isLevelInfinite != true)
		{
			if (item != null && item.IsUIActiveSelf())
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText((isLevelInfinite == true) ? "∞" : level.Value.ToString(), true);
		}
		if (item != null && !item.IsUIActiveSelf())
		{
			item.SetUIActive(true);
		}
	}

	private void SetVisionLevel(int? level)
	{
		UUIItem item = GetItem(3);
		if (!level.HasValue)
		{
			if (item != null && item.IsUIActiveSelf())
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(level.Value.ToString(), true);
		}
		if (item != null && !item.IsUIActiveSelf())
		{
			item.SetUIActive(true);
		}
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemState";
	}
}
