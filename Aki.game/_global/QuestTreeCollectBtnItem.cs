using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestTreeCollectBtnItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int BtnCollect = 0;

		public const int ItemRedDot = 1;

		public const int ItemNew = 2;
	}

	private QuestTreeChapterData Data;

	public QuestTreeCollectBtnItem(QuestTreeChapterData data)
	{
		Data = data;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnCollectClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Refresh();
	}

	public void Refresh()
	{
		List<QuestTreeNodeData> acceptableNodeList = Data.GetAcceptableNodeList(onlyMainAndRole: true);
		bool uIActive = false;
		foreach (QuestTreeNodeData item in acceptableNodeList)
		{
			if (item.HasNewTag())
			{
				uIActive = true;
				break;
			}
		}
		GetItem(2).SetUIActive(uIActive);
	}

	public void RefreshByData(QuestTreeChapterData data)
	{
		Data = data;
		Refresh();
	}

	private void OnCollectClick()
	{
		List<QuestTreeNodeData> acceptableNodeList = Data.GetAcceptableNodeList(onlyMainAndRole: true);
		if (acceptableNodeList.Count != 0)
		{
			QuestTreeController.Instance.OpenAvailableListView(acceptableNodeList);
			GetItem(2).SetUIActive(false);
			QuestTreeClickAcceptableLogEvent questTreeClickAcceptableLogEvent = new QuestTreeClickAcceptableLogEvent();
			questTreeClickAcceptableLogEvent.i_chapter_id = Data.Id;
			LogReportController.Instance.LogReport(questTreeClickAcceptableLogEvent);
		}
	}
}
