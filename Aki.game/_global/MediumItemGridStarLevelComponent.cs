using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridStarLevelComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int VerticalItem = 0;

		public const int StarSprite = 1;
	}

	private UUIItem? VerticalItem;

	private readonly List<AUIBaseActor> StarSpriteActorList = new List<AUIBaseActor>();

	private int StarLevel;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnActivate()
	{
		VerticalItem = GetItem(0);
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	protected override void OnDeactivate()
	{
		StarSpriteActorList.Clear();
		VerticalItem = null;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemTagStar";
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is int num))
		{
			return;
		}
		if (StarLevel == num)
		{
			SetActive(visibility: true);
			return;
		}
		StarLevel = num;
		UUISprite? sprite = GetSprite(1);
		AActor obj = ((sprite != null) ? ((UActorComponent)sprite).GetOwner() : null);
		AUIBaseActor actor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		HiddenAllStar();
		for (int i = 0; i < num; i++)
		{
			AUIBaseActor val = null;
			if (i < StarSpriteActorList.Count)
			{
				val = StarSpriteActorList[i];
			}
			if (val == null || !((UnrealObject)val).IsValid())
			{
				AActor? val2 = LguiUtil.Instance.DuplicateActor((AActor)(object)actor, (USceneComponent?)(object)VerticalItem);
				val = (AUIBaseActor)(object)((val2 is AUIBaseActor) ? val2 : null);
				if (i < StarSpriteActorList.Count)
				{
					StarSpriteActorList[i] = val;
				}
				else
				{
					StarSpriteActorList.Add(val);
				}
			}
			if (val != null)
			{
				UUIItem uIItem = val.GetUIItem();
				if (uIItem != null)
				{
					uIItem.SetUIActive(true);
				}
			}
		}
		SetActive(visibility: true);
	}

	private void HiddenAllStar()
	{
		foreach (AUIBaseActor starSpriteActor in StarSpriteActorList)
		{
			if (starSpriteActor != null)
			{
				UUIItem uIItem = starSpriteActor.GetUIItem();
				if (uIItem != null)
				{
					uIItem.SetUIActive(false);
				}
			}
		}
	}
}
