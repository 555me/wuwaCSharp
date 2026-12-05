using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class QuestReviewNodeStarItem : QuestReviewNodeItemBase
{
	private class ENodeStarComponentDefine
	{
		public const int SpriteLineHorizontalSolid = 0;

		public const int SpriteStartPoint = 1;

		public const int SpriteLineHorizontalDotted = 2;

		public const int SpriteIcon = 3;
	}

	private UUISprite SpriteLineHorizontal => GetSprite(0);

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IQuestReviewNodeParam param)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		GetRootItem().SetAlpha(1f);
		((UUIItem)GetSprite(0)).SetAlpha(0.5f);
		((UUIItem)GetSprite(2)).SetAlpha(0.5f);
		((UUIItem)GetSprite(1)).SetAlpha(0.5f);
		((UUIItem)GetSprite(1)).SetUIActive(!param.IsLastSlotEmpty);
		SetSpriteByPath(param.RoundIcon, GetSprite(1), setSize: false);
		SetSpriteByPath(param.StarIcon, GetSprite(3), setSize: false);
		((UUIItem)GetSprite(0)).SetUIActive(true);
		((UUIItem)GetSprite(2)).SetUIActive(false);
		int num = ((!param.IsLastSlot) ? (-190) : 0);
		((UUIItem)SpriteLineHorizontal).SetStretchRight((float)num);
		FColor color = FColor.FromHex(param.LineColorHex);
		((UUIItem)SpriteLineHorizontal).SetColor(color);
	}
}
