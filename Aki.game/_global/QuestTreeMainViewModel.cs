using System;
using System.Collections.Generic;
using UnrealEngine;

public class QuestTreeMainViewModel
{
	public QuestTreeNodeLocatingHelper? LocatingHelper;

	public bool ShouldLocateToDefaultNode = true;

	private List<Action<QuestTreeChapterData?, bool>> DelegatesOnLocatingNode = new List<Action<QuestTreeChapterData, bool>>();

	protected QuestTreeMainViewModel()
	{
	}

	public static QuestTreeMainViewModel Create()
	{
		return new QuestTreeMainViewModel();
	}

	public void InitLocatingHelper(UUIScrollViewComponent scroll)
	{
		if (LocatingHelper == null)
		{
			LocatingHelper = new QuestTreeNodeLocatingHelper(scroll);
		}
	}

	public void OnViewClose()
	{
		Clear();
	}

	public void Clear()
	{
		DelegatesOnLocatingNode.Clear();
		if (LocatingHelper != null)
		{
			LocatingHelper.Clear();
			LocatingHelper = null;
		}
	}

	public List<List<QuestTreeChapterData>> GetViewDataList()
	{
		List<List<QuestTreeChapterData>> list = new List<List<QuestTreeChapterData>>();
		List<QuestTreeChapterData> visibleChapterDataList = QuestTreeModel.Instance.GetVisibleChapterDataList();
		for (int i = 0; i < visibleChapterDataList.Count; i += 5)
		{
			int count = Math.Min(5, visibleChapterDataList.Count - i);
			List<QuestTreeChapterData> range = visibleChapterDataList.GetRange(i, count);
			list.Add(range);
		}
		return list;
	}

	public void AddOnLocatingNode(Action<QuestTreeChapterData?, bool> action)
	{
		DelegatesOnLocatingNode.Add(action);
	}

	public void RemoveOnLocatingNode(Action<QuestTreeChapterData?, bool> action)
	{
		DelegatesOnLocatingNode.Remove(action);
	}

	public void LocateNode(QuestTreeChapterData? data, bool tween = true)
	{
		foreach (Action<QuestTreeChapterData, bool> item in DelegatesOnLocatingNode)
		{
			item(data, tween);
		}
	}

	public QuestTreeChapterData? GetDefaultLocatingNode()
	{
		List<QuestTreeChapterData> visibleChapterDataList = QuestTreeModel.Instance.GetVisibleChapterDataList();
		QuestTreeChapterData questTreeChapterData = null;
		foreach (QuestTreeChapterData item in visibleChapterDataList)
		{
			if (item.IsTracking)
			{
				return item;
			}
			if (item.IsUnlock)
			{
				questTreeChapterData = item;
			}
		}
		QuestTreeChapterData questTreeChapterData2 = questTreeChapterData;
		if (questTreeChapterData2 == null)
		{
			if (visibleChapterDataList.Count <= 0)
			{
				return null;
			}
			questTreeChapterData2 = visibleChapterDataList[visibleChapterDataList.Count - 1];
		}
		return questTreeChapterData2;
	}

	public void SetShouldLocateToDefaultNode(bool should)
	{
		ShouldLocateToDefaultNode = should;
	}
}
