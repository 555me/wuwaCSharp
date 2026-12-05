using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class QuestReviewLineItem : GridProxyAbstract<QuestReviewLineData>
{
	private class EQuestLineComponentDefine
	{
		public const int LayoutSelf = 0;

		public const int ItemNode = 1;
	}

	private GenericLayout<QuestReviewNodeItem, QuestReviewNodeParam> LayoutLine;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LayoutLine = new GenericLayout<QuestReviewNodeItem, QuestReviewNodeParam>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateNodeItem);
	}

	public override void Refresh(QuestReviewLineData data, bool isSelected, int gridIndex)
	{
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected Obj, but got Unknown
		if (!QuestReviewModel.Instance.IsQuestLineHasAnyVisibleNode(data.Id))
		{
			GetRootItem().SetUIActive(false);
			return;
		}
		GetRootItem().SetUIActive(true);
		if (data.IsTempLine)
		{
			LayoutLine.RefreshByData(new List<QuestReviewNodeParam>());
			return;
		}
		List<int> nodeIdListByQuestLineId = QuestReviewModel.Instance.GetNodeIdListByQuestLineId(data.Id);
		List<QuestReviewNodeParam> list = new List<QuestReviewNodeParam>();
		bool flag = QuestReviewModel.Instance.HasQuestLineFused();
		for (int i = 0; i < nodeIdListByQuestLineId.Count; i++)
		{
			int num = nodeIdListByQuestLineId[i];
			QuestReviewNodeData questReviewNodeDataById = QuestReviewModel.Instance.GetQuestReviewNodeDataById(num);
			bool isLastSlotEmpty = i > 0 && (nodeIdListByQuestLineId[i - 1] == 0 || !QuestReviewModel.Instance.IsNodeVisible(nodeIdListByQuestLineId[i - 1]));
			bool isDestroy = data.IsDestroy;
			bool flag2 = QuestReviewModel.Instance.IsNodeVisible(num);
			bool shouldHide = questReviewNodeDataById == null || !flag2;
			for (int j = i + 1; j < nodeIdListByQuestLineId.Count; j++)
			{
				int num2 = nodeIdListByQuestLineId[j];
				if (num2 != 0 && QuestReviewModel.Instance.IsNodeVisible(num2))
				{
					shouldHide = false;
					break;
				}
			}
			if (num == 3604 && !flag)
			{
				shouldHide = true;
			}
			QuestReviewNodeParam item = new QuestReviewNodeParam
			{
				Data = questReviewNodeDataById,
				IsLastSlotEmpty = isLastSlotEmpty,
				IsDestroy = isDestroy,
				IsLastSlot = (i == nodeIdListByQuestLineId.Count - 1),
				LineColorHex = data.LineColorHex,
				StarIcon = data.StarIcon,
				RoundIcon = data.RoundIcon,
				LineId = data.Id,
				ShouldHide = shouldHide,
				SlotIndex = i
			};
			list.Add(item);
		}
		LayoutLine.RefreshByData(list);
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			if (data.IsShow)
			{
				data.IsFirstTimeShow = false;
			}
			if (data.IsDestroy)
			{
				data.IsFirstTimeDestroy = false;
			}
			if (data.SkipAnim)
			{
				data.SkipAnim = false;
			}
		}), (Stat)null, (string)null);
	}

	private QuestReviewNodeItem CreateNodeItem()
	{
		return new QuestReviewNodeItem();
	}
}
