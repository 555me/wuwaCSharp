using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

public class FightPhotoAngleItem : AutoAttachItem<int?>
{
	private enum EComponents
	{
		SpriteMarkShort,
		SpriteMarkLong,
		ItemMarkOriginPoint
	}

	public Action<int>? OnSelectCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnRefreshItem(int? angle)
	{
		if (!angle.HasValue)
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			return;
		}
		bool flag = angle % 10 == 0;
		bool uIActive = angle == 0;
		UUIItem? item4 = GetItem(0);
		if (item4 != null)
		{
			item4.SetUIActive(!flag);
		}
		UUIItem? item5 = GetItem(1);
		if (item5 != null)
		{
			item5.SetUIActive(flag);
		}
		UUIItem? item6 = GetItem(2);
		if (item6 != null)
		{
			item6.SetUIActive(uIActive);
		}
	}

	public override void OnSelect()
	{
		if (AllData != null && CurrentShowItemIndex >= 0 && CurrentShowItemIndex < AllData.Length)
		{
			int? num = AllData[CurrentShowItemIndex];
			if (num.HasValue)
			{
				OnSelectCallback?.Invoke(num.Value);
			}
		}
	}

	protected override void OnUnSelect()
	{
	}

	protected override void OnMoveItem()
	{
	}

	public FightPhotoAngleItem()
		: base((AActor?)null)
	{
	}
}
