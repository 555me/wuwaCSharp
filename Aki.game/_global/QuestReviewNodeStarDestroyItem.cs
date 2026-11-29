using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class QuestReviewNodeStarDestroyItem : QuestReviewNodeItemBase
{
	private class ENodeStarDestroyComponentDefine
	{
		public const int SpriteLineHorizontal = 0;

		public const int SpriteStartPoint = 1;

		public const int ItemAnimRound = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IQuestReviewNodeParam param)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		GetRootItem().SetAlpha(1f);
		((UUIItem)GetSprite(0)).SetAlpha(0.5f);
		((UUIItem)GetSprite(1)).SetAlpha(0.5f);
		((UUIItem)GetSprite(1)).SetUIActive(!param.IsLastSlotEmpty);
		GetItem(2).SetUIActive(!param.IsLastSlotEmpty);
		SetSpriteByPath(param.RoundIcon, GetSprite(1), setSize: false);
		FColor color = FColor.FromHex(param.LineColorHex);
		((UUIItem)GetSprite(0)).SetColor(color);
		int num = ((!param.IsLastSlot) ? (-190) : 0);
		((UUIItem)GetSprite(0)).SetStretchRight((float)num);
	}
}
