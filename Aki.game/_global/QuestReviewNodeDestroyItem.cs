using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class QuestReviewNodeDestroyItem : QuestReviewNodeItemBase
{
	private class ENodeDestroyComponentDefine
	{
		public const int SpriteLineHorizontal = 0;

		public const int SpriteStartPoint = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IQuestReviewNodeParam param)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		GetRootItem().SetAlpha(1f);
		((UUIItem)GetSprite(0)).SetAlpha(0.5f);
		((UUIItem)GetSprite(1)).SetAlpha(0.5f);
		((UUIItem)GetSprite(1)).SetUIActive(!param.IsLastSlotEmpty);
		SetSpriteByPath(param.RoundIcon, GetSprite(1), setSize: false);
		FColor color = FColor.FromHex(param.LineColorHex);
		((UUIItem)GetSprite(0)).SetColor(color);
	}
}
