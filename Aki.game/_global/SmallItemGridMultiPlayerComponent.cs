using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class SmallItemGridMultiPlayerComponent : SmallItemGridComponent
{
	private static class EComponent
	{
		public const int SpriteIcon = 0;
	}

	private readonly List<UUISprite> IconSprites = new List<UUISprite>();

	protected override string GetResourceId()
	{
		return "UiItem_PlayerIcon";
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(object? @params)
	{
		List<SmallItemMultiPlayerSlot> list = (@params as SmallItemMultiPlayer)?.Players;
		if (list == null || list.Count == 0)
		{
			SetActive(visibility: false);
			return;
		}
		EnsureIconCount(list.Count);
		for (int i = 0; i < IconSprites.Count; i++)
		{
			UUISprite val = IconSprites[i];
			if (i < list.Count)
			{
				SmallItemMultiPlayerSlot smallItemMultiPlayerSlot = list[i];
				string resourceId = (smallItemMultiPlayerSlot.IsSelf ? SmallItemGridDefine.SelfResIdBySlot[smallItemMultiPlayerSlot.Seat] : SmallItemGridDefine.NormalResIdBySlot[smallItemMultiPlayerSlot.Seat]);
				string path = UiResourceConfig.Instance?.GetResourcePath(resourceId) ?? "";
				SetSpriteByPath(path, val, setSize: false);
				((UUIItem)val).SetUIActive(true);
			}
			else
			{
				((UUIItem)val).SetUIActive(false);
			}
		}
		SetActive(visibility: true);
	}

	private void EnsureIconCount(int count)
	{
		if (IconSprites.Count == 0)
		{
			IconSprites.Add(GetSprite(0));
		}
		UUISprite item = IconSprites[0];
		UUIItem rootItem = GetRootItem();
		while (IconSprites.Count < count)
		{
			UUIItem val = LguiUtil.Instance.CopyItem((UUIItem)(object)item, (USceneComponent?)(object)rootItem);
			UUISprite item2 = (UUISprite)(object)((val is UUISprite) ? val : null);
			IconSprites.Add(item2);
		}
	}
}
